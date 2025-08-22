using System;
using UnityEngine;

namespace DragFlyRacer.Game.Race
{
	[Serializable]
	public class GhostRun
	{
		public string trackId;
		public int randomSeed;
		public PlayerActions actions;
		public int finishTimeMs;
		public long createdAt;
	}
}
