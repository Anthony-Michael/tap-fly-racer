using System;
using System.Collections.Generic;
using UnityEngine;
using DragFlyRacer.Core;

namespace DragFlyRacer.Game.Meta
{
	public static class UpgradeService
	{
		// Cost curve: base * level^alpha
		public static int GetUpgradeCost(Rarity rarity, int currentLevel)
		{
			int baseCost = rarity switch
			{
				Rarity.Common => 100,
				Rarity.Rare => 250,
				Rarity.Epic => 600,
				Rarity.Legendary => 1200,
				_ => 100
			};
			float alpha = 1.2f; // slightly superlinear cost
			int nextLevel = Mathf.Max(1, currentLevel + 1);
			return Mathf.RoundToInt(baseCost * Mathf.Pow(nextLevel, alpha));
		}

		// Sublinear stat growth: multiplier = 1 + k * (1 - e^{-level/b})
		public static float StatMultiplierForLevel(int level, float k = 0.25f, float b = 3f)
		{
			level = Mathf.Max(0, level);
			return 1f + k * (1f - Mathf.Exp(-level / Mathf.Max(0.001f, b)));
		}

		public static PartDefinition CreateUpgradedPart(PartDefinition basePart, int targetLevel)
		{
			var p = ScriptableObject.CreateInstance<PartDefinition>();
			p.partId = basePart.partId + "_lv" + targetLevel;
			p.slot = basePart.slot;
			p.level = targetLevel;
			p.rarity = basePart.rarity;

			float m = StatMultiplierForLevel(targetLevel);
			p.thrustMultiplier = basePart.thrustMultiplier * m;
			p.dragMultiplier = Mathf.Lerp(basePart.dragMultiplier, basePart.dragMultiplier * 0.9f, targetLevel / 10f);
			p.weightMultiplier = Mathf.Lerp(basePart.weightMultiplier, basePart.weightMultiplier * 0.95f, targetLevel / 10f);
			p.gripMultiplier = basePart.gripMultiplier * m;
			p.afterburnerBoostMultiplier = basePart.afterburnerBoostMultiplier * (1f + 0.1f * targetLevel);
			p.overheatPenaltyMultiplier = Mathf.Lerp(basePart.overheatPenaltyMultiplier, basePart.overheatPenaltyMultiplier * 0.9f, targetLevel / 10f);
			return p;
		}
	}
}
