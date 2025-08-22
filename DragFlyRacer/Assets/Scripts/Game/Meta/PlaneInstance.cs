using System;
using System.Collections.Generic;
using UnityEngine;
using DragFlyRacer.Game.Race;

namespace DragFlyRacer.Game.Meta
{
	[Serializable]
	public class EquippedParts
	{
		public string enginePartId;
		public string aeroPartId;
		public string fuelMixPartId;
	}

	[Serializable]
	public class PlaneInstance
	{
		public string planeId;
		public EquippedParts equipped = new EquippedParts();

		public PlaneStats ComputeFinalStats(PlaneDefinition def, Dictionary<string, PartDefinition> partLookup)
		{
			var stats = new PlaneStats
			{
				thrust = def.baseStats.thrust,
				drag = def.baseStats.drag,
				weight = def.baseStats.weight,
				grip = def.baseStats.grip,
				lanes = def.baseStats.lanes,
				afterburnerBoost = def.baseStats.afterburnerBoost,
				overheatPenalty = def.baseStats.overheatPenalty
			};

			Apply(stats, equipped.enginePartId, partLookup);
			Apply(stats, equipped.aeroPartId, partLookup);
			Apply(stats, equipped.fuelMixPartId, partLookup);

			return stats;
		}

		private static void Apply(PlaneStats stats, string partId, Dictionary<string, PartDefinition> lookup)
		{
			if (string.IsNullOrEmpty(partId) || lookup == null) return;
			if (!lookup.TryGetValue(partId, out var part)) return;

			stats.thrust *= part.thrustMultiplier;
			stats.drag *= part.dragMultiplier;
			stats.weight *= part.weightMultiplier;
			stats.grip *= part.gripMultiplier;
			stats.afterburnerBoost *= part.afterburnerBoostMultiplier;
			stats.overheatPenalty *= part.overheatPenaltyMultiplier;
		}
	}
}
