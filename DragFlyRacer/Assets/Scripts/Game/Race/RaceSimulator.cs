using System;
using System.Collections.Generic;
using UnityEngine;

namespace DragFlyRacer.Game.Race
{
	public static class RaceValidator
	{
		// Simple physical lower bound: no drag, max thrust, instantaneous launch
		public static bool IsFinishTimePhysicallyPossible(PlaneStats plane, float trackLengthMeters, int finishTimeMs)
		{
			if (finishTimeMs <= 0) return false;
			if (trackLengthMeters <= 0f) return false;

			// s = 1/2 a t^2 => t = sqrt(2s/a)
			float accel = Mathf.Max(0.0001f, plane.thrust / plane.weight);
			float t = Mathf.Sqrt(2f * trackLengthMeters / accel);
			int lowerBoundMs = Mathf.CeilToInt(t * 1000f);
			return finishTimeMs >= lowerBoundMs;
		}
	}

	public class RaceSimulator
	{
		public class Config
		{
			public float dtMs = 10f; // time step for integration
			public float launchPerfectWindowMs = 25f;
			public float launchGoodWindowMs = 75f;
			public float afterburnerPerfectWindowMs = 50f;
			public float afterburnerGoodWindowMs = 120f;
			public float afterburnerDurationMs = 600f;
			public float overheatThresholdMs = 1600f; // overlapping boosts beyond this time cause overheat
			public float boostRingAccelBonus = 0.35f; // temporary accel bonus when in ring
			public float slowCloudAccelPenalty = 0.3f; // temporary penalty
			public float crosswindLateralPenalty = 0.2f; // applied if not centered lane or low grip
		}

		private readonly Config _cfg;

		public RaceSimulator(Config cfg = null)
		{
			_cfg = cfg ?? new Config();
		}

		public RaceResult Simulate(PlaneStats plane, TrackData track, PlayerActions actions, int randomSeed)
		{
			var rng = new System.Random(randomSeed);
			float trackLen = track.trackLengthMeters;
			int totalSplits = Mathf.CeilToInt(trackLen / 50f);

			var result = new RaceResult();
			result.per50mSplitsMs = new List<int>(new int[totalSplits]);

			var triggers = new List<TrackTrigger>(track.triggers);
			triggers.Sort((a,b) => a.distanceMeters.CompareTo(b.distanceMeters));

			float timeMs = 0f;
			float distance = 0f;
			float velocity = 0f;
			int lane = Mathf.Clamp(0, 0, Mathf.Max(0, plane.lanes - 1));

			int nextAB = 0;
			int nextLC = 0;
			float boostUntilMs = -1f;
			float overheatedUntilMs = -1f;
			float lastBoostStart = -999999f;

			int launchMs = actions?.launch?.launchTimingMs ?? 0;
			if (Mathf.Abs(launchMs) <= _cfg.launchPerfectWindowMs) Log(result, RaceEventType.LaunchPerfect, 0, 0, $"{launchMs}ms");
			else if (Mathf.Abs(launchMs) <= _cfg.launchGoodWindowMs) Log(result, RaceEventType.LaunchGood, 0, 0, $"{launchMs}ms");
			float launchScale = 1f - Mathf.Clamp01(Mathf.Abs(launchMs) / (_cfg.launchGoodWindowMs * 2f));

			int splitIndex = 0;
			float nextSplit = 50f;

			while (distance < trackLen)
			{
				if (actions != null && nextLC < actions.laneChanges.Count)
				{
					var lc = actions.laneChanges[nextLC];
					if (timeMs >= lc.timeMs)
					{
						lane = Mathf.Clamp(lane + Mathf.Clamp(lc.deltaLane, -1, 1), 0, plane.lanes - 1);
						nextLC++;
					}
				}

				if (actions != null && nextAB < actions.afterburners.Count)
				{
					var ab = actions.afterburners[nextAB];
					if (timeMs >= ab.timeMs)
					{
						if (timeMs - lastBoostStart < _cfg.overheatThresholdMs)
						{
							Log(result, RaceEventType.Overheat, Mathf.RoundToInt(timeMs), distance, null);
							overheatedUntilMs = timeMs + _cfg.afterburnerDurationMs * 0.75f;
						}
						else
						{
							var deltaToIdeal = (ab.timeMs - launchMs);
							if (Mathf.Abs(deltaToIdeal) <= _cfg.afterburnerPerfectWindowMs) Log(result, RaceEventType.AfterburnerPerfect, Mathf.RoundToInt(timeMs), distance, null);
							else if (Mathf.Abs(deltaToIdeal) <= _cfg.afterburnerGoodWindowMs) Log(result, RaceEventType.AfterburnerGood, Mathf.RoundToInt(timeMs), distance, null);
							boostUntilMs = timeMs + _cfg.afterburnerDurationMs;
							lastBoostStart = timeMs;
						}
						nextAB++;
					}
				}

				float accel = (plane.thrust / plane.weight) * launchScale - plane.drag * velocity * velocity;

				bool boosted = timeMs < boostUntilMs && timeMs >= 0f;
				bool overheated = timeMs < overheatedUntilMs && timeMs >= 0f;
				if (boosted) accel *= (1f + plane.afterburnerBoost);
				if (overheated) accel *= (1f - plane.overheatPenalty);

				for (int i = 0; i < triggers.Count; i++)
				{
					var trig = triggers[i];
					if (trig.distanceMeters <= distance) continue;
					if (trig.distanceMeters > distance + velocity * (_cfg.dtMs / 1000f) + 5f) break;
					if (trig.laneIndex != lane) continue;

					float mag = Mathf.Max(0f, trig.magnitude);
					switch (trig.type)
					{
						case TrackTrigger.TriggerType.BoostRing:
							accel *= (1f + _cfg.boostRingAccelBonus * mag);
							Log(result, RaceEventType.TriggerHit, Mathf.RoundToInt(timeMs), distance, "BoostRing");
							break;
						case TrackTrigger.TriggerType.SlowCloud:
							accel *= (1f - _cfg.slowCloudAccelPenalty * mag);
							Log(result, RaceEventType.TriggerHit, Mathf.RoundToInt(timeMs), distance, "SlowCloud");
							break;
						case TrackTrigger.TriggerType.Crosswind:
							float windPenalty = (1f - plane.grip) * _cfg.crosswindLateralPenalty * mag;
							accel *= (1f - windPenalty);
							Log(result, RaceEventType.TriggerHit, Mathf.RoundToInt(timeMs), distance, "Crosswind");
							break;
					}
				}

				float dt = _cfg.dtMs / 1000f;
				velocity = Mathf.Max(0f, velocity + accel * dt);
				float newDistance = distance + velocity * dt;
				timeMs += _cfg.dtMs;

				while (splitIndex < result.per50mSplitsMs.Count && newDistance >= nextSplit)
				{
					result.per50mSplitsMs[splitIndex] = Mathf.RoundToInt(timeMs);
					splitIndex++;
					nextSplit += 50f;
				}

				distance = newDistance;
			}

			result.finishTimeMs = Mathf.RoundToInt(timeMs);
			Log(result, RaceEventType.Finish, result.finishTimeMs, trackLen, null);

			return result;
		}

		private static void Log(RaceResult result, RaceEventType type, int timeMs, float distance, string detail)
		{
			result.eventLog.Add(new RaceEvent
			{
				type = type,
				timeMs = timeMs,
				distanceMeters = distance,
				detail = detail
			});
		}
	}
}
