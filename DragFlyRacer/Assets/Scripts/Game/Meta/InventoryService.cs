using System.Collections.Generic;
using UnityEngine;
using DragFlyRacer.Core;

namespace DragFlyRacer.Game.Meta
{
	public static class InventoryService
	{
		public static PlayerData Load() => DataService.LoadOrCreate();

		public static void Save(PlayerData data) => DataService.Save(data);

		public static PlaneInstance GetSelectedPlaneInstance(PlayerData data, DefinitionCatalog catalog)
		{
			if (data == null || data.ownedPlanes.Count == 0 || catalog == null) return null;
			var planeLookup = catalog.BuildPlaneLookup();
			var partLookup = catalog.BuildPartLookup();

			var owned = data.ownedPlanes[0]; // simplistic: first plane as selected
			var instance = new PlaneInstance { planeId = owned.planeId, equipped = new EquippedParts
			{
				enginePartId = owned.equippedEnginePartId,
				aeroPartId = owned.equippedAeroPartId,
				fuelMixPartId = owned.equippedFuelMixPartId
			}};

			if (!planeLookup.TryGetValue(instance.planeId, out var def)) return null;
			var finalStats = instance.ComputeFinalStats(def, partLookup);
			return instance; // caller can recompute as needed
		}
	}
}
