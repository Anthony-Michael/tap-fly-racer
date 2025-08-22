using System;
using System.Collections.Generic;
using UnityEngine;

namespace DragFlyRacer.Game.Race
{
	[Serializable]
	public class LaunchAction
	{
		// milliseconds offset from green light; negative = early
		public int launchTimingMs = 0; 
	}

	[Serializable]
	public class AfterburnerAction
	{
		// time in ms when player tapped boost
		public int timeMs;
	}

	[Serializable]
	public class LaneChangeAction
	{
		// time in ms when player invoked lane change, and direction (-1 left, +1 right)
		public int timeMs;
		public int deltaLane; // -1, +1
	}

	[Serializable]
	public class PlayerActions
	{
		public LaunchAction launch = new LaunchAction();
		public List<AfterburnerAction> afterburners = new List<AfterburnerAction>();
		public List<LaneChangeAction> laneChanges = new List<LaneChangeAction>();
	}
}
