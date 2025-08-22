using System;
using System.Collections.Generic;
using UnityEngine;
using DragFlyRacer.Game.Race;

namespace DragFlyRacer.Game.AI
{
	public static class AIActionsGenerator
	{
		public static PlayerActions GenerateActions(OpponentProfile profile, TrackData track, int seed)
		{
			var rng = new System.Random(seed);
			var actions = new PlayerActions();

			// Launch timing: closer to 0 with better reactionSkill, plus Gaussian noise
			float sigma = Mathf.Max(1f, profile.errorVarianceMs) * (1f - profile.reactionSkill);
			int launch = Mathf.RoundToInt((float)SampleGaussian(rng, 0.0, sigma));
			actions.launch.launchTimingMs = launch;

			// Afterburners: plan two boosts around 1.2s and 2.6s with noise scaled by skill
			int ab1 = 1200 + Mathf.RoundToInt((float)SampleGaussian(rng, 0.0, sigma));
			int ab2 = 2600 + Mathf.RoundToInt((float)SampleGaussian(rng, 0.0, sigma));
			actions.afterburners.Add(new AfterburnerAction { timeMs = Mathf.Max(200, ab1) });
			actions.afterburners.Add(new AfterburnerAction { timeMs = Mathf.Max(1200, ab2) });

			// Lane changes: look ahead and bias toward BoostRing lane, avoid SlowCloud/Crosswind
			int currentLane = 0;
			foreach (var trig in track.triggers)
			{
				if (trig.distanceMeters > profile.planningHorizonMeters) break;
				if (trig.type == TrackTrigger.TriggerType.BoostRing)
				{
					if (trig.laneIndex != currentLane)
					{
						int t = Mathf.Max(0, Mathf.RoundToInt((trig.distanceMeters * 40f)) - Mathf.RoundToInt(profile.laneChangeLeadTimeMs));
						actions.laneChanges.Add(new LaneChangeAction { timeMs = t, deltaLane = trig.laneIndex > currentLane ? +1 : -1 });
						currentLane = trig.laneIndex;
					}
				}
			}

			return actions;
		}

		private static double SampleGaussian(System.Random rng, double mean, double stddev)
		{
			// Box-Muller
			double u1 = 1.0 - rng.NextDouble();
			double u2 = 1.0 - rng.NextDouble();
			double randStdNormal = Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Sin(2.0 * Math.PI * u2);
			return mean + stddev * randStdNormal;
		}
	}
}
