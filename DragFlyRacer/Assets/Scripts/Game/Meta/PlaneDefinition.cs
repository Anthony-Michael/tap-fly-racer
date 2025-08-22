using System;
using System.Collections.Generic;
using UnityEngine;
using DragFlyRacer.Game.Race;

namespace DragFlyRacer.Game.Meta
{
	[CreateAssetMenu(menuName = "DragFlyRacer/PlaneDefinition", fileName = "PlaneDefinition")]
	public class PlaneDefinition : ScriptableObject
	{
		public string planeId = "starter_falcon";
		public string displayName = "Starter Falcon";
		public Rarity rarity = Rarity.Common;
		public PlaneStats baseStats = new PlaneStats();
		public List<PartSlot> allowedSlots = new List<PartSlot> { PartSlot.Engine, PartSlot.Aero, PartSlot.FuelMix };
	}
}
