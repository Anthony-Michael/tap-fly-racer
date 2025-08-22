using System;
using System.Collections.Generic;
using UnityEngine;

namespace DragFlyRacer.Game.Race
{
	public enum RaceEventType
	{
		LaunchPerfect,
		LaunchGood,
		AfterburnerPerfect,
		AfterburnerGood,
		Overheat,
		TriggerHit,
		Finish
	}

	[Serializable]
	public class RaceEvent
	{
		public RaceEventType type;
		public int timeMs;
		public float distanceMeters;
		public string detail;
	}

	[Serializable]
	public class RaceResult
	{
		public int finishTimeMs;
		public List<int> per50mSplitsMs = new List<int>();
		public List<RaceEvent> eventLog = new List<RaceEvent>();
	}
}
