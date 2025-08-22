using System;
using UnityEngine;
using DragFlyRacer.Game.Race;

namespace DragFlyRacer.Game.Meta
{
	[CreateAssetMenu(menuName = "DragFlyRacer/PartDefinition", fileName = "PartDefinition")]
	public class PartDefinition : ScriptableObject
	{
		public string partId = "engine_lv1";
		public PartSlot slot = PartSlot.Engine;
		public int level = 1;
		public Rarity rarity = Rarity.Common;

		// Multiplicative modifiers (1.0 = no change)
		public float thrustMultiplier = 1.0f;
		public float dragMultiplier = 1.0f;
		public float weightMultiplier = 1.0f;
		public float gripMultiplier = 1.0f;
		public float afterburnerBoostMultiplier = 1.0f;
		public float overheatPenaltyMultiplier = 1.0f;
	}
}
