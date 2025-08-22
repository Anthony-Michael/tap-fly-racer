using System;
using System.Collections.Generic;
using UnityEngine;

namespace DragFlyRacer.Game.Race
{
	[Serializable]
	public class TrackTrigger
	{
		public enum TriggerType { BoostRing, SlowCloud, Crosswind }
		public TriggerType type = TriggerType.BoostRing;
		public float distanceMeters = 0f; // along track
		public int laneIndex = 0;         // 0-based lane index
		[Min(0f)] public float magnitude = 1f; // intensity scaling
	}

	[CreateAssetMenu(menuName = "DragFlyRacer/TrackData", fileName = "TrackData")]
	public class TrackData : ScriptableObject
	{
		public float trackLengthMeters = 1000f;
		public List<TrackTrigger> triggers = new List<TrackTrigger>();
	}
}
