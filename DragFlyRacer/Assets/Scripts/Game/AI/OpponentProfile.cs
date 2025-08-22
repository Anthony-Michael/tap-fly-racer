using System;
using System.Collections.Generic;
using UnityEngine;

namespace DragFlyRacer.Game.AI
{
	[CreateAssetMenu(menuName = "DragFlyRacer/OpponentProfile", fileName = "OpponentProfile")]
	public class OpponentProfile : ScriptableObject
	{
		[Range(0f,1f)] public float reactionSkill = 0.7f; // 1 = perfect, 0 = random
		[Min(0f)] public float errorVarianceMs = 60f;     // timing noise stddev in ms
		[Header("Lane Heuristic")]
		[Min(0f)] public float prioritizeBoostWeight = 1.0f;
		[Min(0f)] public float avoidSlowWeight = 0.6f;
		[Min(0f)] public float avoidCrosswindWeight = 0.4f;
		[Min(0f)] public float planningHorizonMeters = 400f;
		[Min(0f)] public float laneChangeLeadTimeMs = 400f; // how early before trigger to change lane
	}

	[CreateAssetMenu(menuName = "DragFlyRacer/OpponentCatalog", fileName = "OpponentCatalog")]
	public class OpponentCatalog : ScriptableObject
	{
		public List<OpponentProfile> profiles = new List<OpponentProfile>();
	}
}
