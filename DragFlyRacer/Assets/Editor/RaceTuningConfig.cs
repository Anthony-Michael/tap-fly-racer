using UnityEngine;

namespace DragFlyRacer.EditorTools
{
	[CreateAssetMenu(menuName = "DragFlyRacer/RaceTuningConfig", fileName = "RaceTuningConfig")]
	public class RaceTuningConfig : ScriptableObject
	{
		[Header("Timing Windows (ms)")]
		public float launchPerfect = 25f;
		public float launchGood = 75f;
		public float abPerfect = 50f;
		public float abGood = 120f;

		[Header("Penalties/Bonuses")]
		public float overheatThresholdMs = 1600f;
		public float boostRingAccelBonus = 0.35f;
		public float slowCloudAccelPenalty = 0.3f;
		public float crosswindLateralPenalty = 0.2f;
	}
}
