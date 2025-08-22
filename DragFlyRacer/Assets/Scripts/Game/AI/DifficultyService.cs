using System;
using UnityEngine;
using DragFlyRacer.Game.Race;

namespace DragFlyRacer.Game.AI
{
	public static class DifficultyService
	{
		// playerPower: normalized [0..1], recentWinRate: [0..1]
		public static OpponentProfile SelectProfile(OpponentCatalog catalog, float playerPower, float recentWinRate)
		{
			if (catalog == null || catalog.profiles.Count == 0) return null;

			// Target shift: if player is winning >55%, increase difficulty; if <45%, decrease
			float bias = Mathf.Clamp(recentWinRate - 0.5f, -0.2f, 0.2f);
			float targetSkill = Mathf.Clamp01(playerPower + bias);

			OpponentProfile best = catalog.profiles[0];
			float bestDist = float.MaxValue;
			foreach (var p in catalog.profiles)
			{
				if (p == null) continue;
				float dist = Mathf.Abs(p.reactionSkill - targetSkill) + 0.001f * p.errorVarianceMs;
				if (dist < bestDist)
				{
					best = p;
					bestDist = dist;
				}
			}
			return best;
		}

		// Estimate expected win chance using time deltas from simulated median actions
		public static float EstimateWinChance(PlaneStats playerStats, PlaneStats aiStats, TrackData track, OpponentProfile aiProfile)
		{
			var sim = new RaceSimulator();
			var aiActions = AIActionsGenerator.GenerateActions(aiProfile, track, seed: 12345);
			var playerActions = AIActionsGenerator.GenerateActions(new OpponentProfile{ reactionSkill = 0.8f, errorVarianceMs = 30f }, track, seed: 54321);

			var aiResult = sim.Simulate(aiStats, track, aiActions, 1);
			var playerResult = sim.Simulate(playerStats, track, playerActions, 2);

			int delta = aiResult.finishTimeMs - playerResult.finishTimeMs;
			// Convert delta to probability via logistic
			float p = 1f / (1f + Mathf.Exp(delta / 200f));
			return p;
		}
	}
}
