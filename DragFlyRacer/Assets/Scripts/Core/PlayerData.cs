using System;
using System.Collections.Generic;
using UnityEngine;

namespace DragFlyRacer.Core
{
	[Serializable]
	public class OwnedPart
	{
		public string partId;
	}

	[Serializable]
	public class OwnedPlane
	{
		public string planeId;
		public string equippedEnginePartId;
		public string equippedAeroPartId;
		public string equippedFuelMixPartId;
	}

	[Serializable]
	public class PlayerData
	{
		public int coins = 0;
		public int bestTimeMilliseconds = 0;
		public string selectedCarId = "default";
		public string lastDailyBonusYmd = "";
		public bool telemetryOptIn = false;

		public List<OwnedPlane> ownedPlanes = new List<OwnedPlane>();
		public List<OwnedPart> ownedParts = new List<OwnedPart>();

		public static PlayerData CreateDefault()
		{
			var pd = new PlayerData
			{
				coins = 500,
				bestTimeMilliseconds = 0,
				selectedCarId = "default",
				lastDailyBonusYmd = "",
				telemetryOptIn = false
			};
			pd.ownedPlanes.Add(new OwnedPlane
			{
				planeId = "starter_falcon",
				equippedEnginePartId = "engine_lv1",
				equippedAeroPartId = "aero_lv1",
				equippedFuelMixPartId = "fuelmix_lv1"
			});
			pd.ownedPlanes.Add(new OwnedPlane
			{
				planeId = "starter_coyote",
				equippedEnginePartId = "engine_lv1",
				equippedAeroPartId = "aero_lv1",
				equippedFuelMixPartId = "fuelmix_lv1"
			});
			pd.ownedParts.Add(new OwnedPart{ partId = "engine_lv2"});
			pd.ownedParts.Add(new OwnedPart{ partId = "aero_lv2"});
			pd.ownedParts.Add(new OwnedPart{ partId = "fuelmix_lv2"});
			return pd;
		}
	}
}
