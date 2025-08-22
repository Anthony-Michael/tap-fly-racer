using System;
using System.Collections.Generic;
using UnityEngine;

namespace DragFlyRacer.Game.Race
{
	[Serializable]
	public class TriggerDefinition
	{
		public TrackTrigger.TriggerType type = TrackTrigger.TriggerType.BoostRing;
		public float distanceMeters = 0f;
		public int laneIndex = 0;
		[Min(0f)] public float magnitude = 1f;
	}

	[CreateAssetMenu(menuName = "DragFlyRacer/TrackDefinition", fileName = "TrackDefinition")]
	public class TrackDefinition : ScriptableObject
	{
		public string trackId = "HarborRun";
		public string displayName = "Harbor Run";
		public float lengthMeters = 1000f;
		public string backgroundId = "Harbor";
		public string musicCue = "HarborTheme";
		public List<TriggerDefinition> triggers = new List<TriggerDefinition>();
	}
}
