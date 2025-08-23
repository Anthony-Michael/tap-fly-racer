using System;
using System.Collections.Generic;
using DragFlyRacer.Core;
using UnityEngine;

namespace DragFlyRacer.Game.Race
{
	/// <summary>
	/// Deterministic race simulator using FixedQ16 math with a fixed timestep.
	/// </summary>
	public class RaceSimulator
	{
		public class Config { }

		/// <summary>Simulate a race with fixed-point state; returns result with finish time and 50m splits.</summary>
		public RaceResult Simulate(PlaneStats plane, TrackData track, PlayerActions actions, int seed)
		{
			SimConstants.Load();
			var dtMs = FixedQ16.FromFloat(Mathf.Max(1f, SimConstants.DtMs.ToFloat()));
			FixedQ16 timeMs = FixedQ16.Zero;
			FixedQ16 distance = FixedQ16.Zero;
			FixedQ16 velocity = FixedQ16.Zero;
			int lane = Mathf.Clamp(0, 0, Mathf.Max(0, plane.lanes - 1));

			var result = new RaceResult();
			int totalSplits = Mathf.CeilToInt(track.trackLengthMeters / 50f);
			result.per50mSplitsMs = new List<int>(new int[totalSplits]);
			int splitIndex = 0;
			FixedQ16 nextSplit = FixedQ16.FromFloat(50f);

			var triggers = new List<TrackTrigger>(track.triggers);
			triggers.Sort((a,b) => a.distanceMeters.CompareTo(b.distanceMeters));

			int nextAB = 0;
			int nextLC = 0;
			FixedQ16 boostUntil = FixedQ16.FromInt(-1);
			FixedQ16 overheatUntil = FixedQ16.FromInt(-1);
			FixedQ16 lastBoostStart = FixedQ16.FromInt(-1000000);

			int launchMs = actions?.launch?.launchTimingMs ?? 0;
			FixedQ16 launchScale = FixedQ16.One - FixedQ16.FromFloat(Mathf.Clamp01(Mathf.Abs(launchMs) / (SimConstants.LaunchGoodWindowMs.ToFloat() * 2f)));

			FixedQ16 trackLen = FixedQ16.FromFloat(track.trackLengthMeters);
			FixedQ16 fifty = FixedQ16.FromFloat(50f);
			FixedQ16 five = FixedQ16.FromFloat(5f);

			while (distance < trackLen)
			{
				if (actions != null && nextLC < actions.laneChanges.Count)
				{
					var lc = actions.laneChanges[nextLC];
					if (timeMs.Raw >= (lc.timeMs << FixedQ16.FractionalBits))
					{
						lane = Mathf.Clamp(lane + Mathf.Clamp(lc.deltaLane, -1, 1), 0, plane.lanes - 1);
						nextLC++;
					}
				}

				if (actions != null && nextAB < actions.afterburners.Count)
				{
					var ab = actions.afterburners[nextAB];
					if (timeMs.Raw >= (ab.timeMs << FixedQ16.FractionalBits))
					{
						if ((timeMs - lastBoostStart) < SimConstants.OverheatThresholdMs)
						{
							overheatUntil = timeMs + SimConstants.AbDurationMs * FixedQ16.FromFloat(0.75f);
						}
						else
						{
							boostUntil = timeMs + SimConstants.AbDurationMs;
							lastBoostStart = timeMs;
						}
						nextAB++;
					}
				}

				FixedQ16 accel = FixedQ16.FromFloat(plane.thrust / plane.weight) * launchScale - FixedQ16.FromFloat(plane.drag) * velocity * velocity;
				bool boosted = timeMs < boostUntil && timeMs >= FixedQ16.Zero;
				bool overheated = timeMs < overheatUntil && timeMs >= FixedQ16.Zero;
				if (boosted) accel = accel * (FixedQ16.One + SimConstants.BoostRingAccelBonus);
				if (overheated) accel = accel * (FixedQ16.One - SimConstants.SlowCloudAccelPenalty);

				for (int i = 0; i < triggers.Count; i++)
				{
					var t = triggers[i];
					FixedQ16 trigDist = FixedQ16.FromFloat(t.distanceMeters);
					if (trigDist <= distance) continue;
					if (trigDist > distance + velocity * (dtMs / FixedQ16.FromFloat(1000f)) + five) break;
					if (t.laneIndex != lane) continue;
					FixedQ16 mag = FixedQ16.FromFloat(Mathf.Max(0f, t.magnitude));
					switch (t.type)
					{
						case TrackTrigger.TriggerType.BoostRing:
							accel = accel * (FixedQ16.One + SimConstants.BoostRingAccelBonus * mag);
							break;
						case TrackTrigger.TriggerType.SlowCloud:
							accel = accel * (FixedQ16.One - SimConstants.SlowCloudAccelPenalty * mag);
							break;
						case TrackTrigger.TriggerType.Crosswind:
							FixedQ16 wind = (FixedQ16.One - FixedQ16.FromFloat(plane.grip)) * SimConstants.CrosswindPenalty * mag;
							accel = accel * (FixedQ16.One - wind);
							break;
					}
				}

				FixedQ16 dt = dtMs / FixedQ16.FromFloat(1000f);
				velocity = FixedQ16.FromInt(Mathf.Max(0, (velocity + accel * dt).Raw)) / FixedQ16.One; // clamp non-negative
				FixedQ16 newDistance = distance + velocity * dt;
				timeMs += dtMs;

				while (splitIndex < result.per50mSplitsMs.Count && newDistance >= nextSplit)
				{
					result.per50mSplitsMs[splitIndex] = timeMs.ToIntFloor();
					splitIndex++;
					nextSplit += fifty;
				}

				distance = newDistance;
			}

			result.finishTimeMs = timeMs.ToIntFloor();
			return result;
		}
	}
}
