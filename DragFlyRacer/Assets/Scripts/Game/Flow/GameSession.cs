using UnityEngine;
using DragFlyRacer.Game.AI;
using DragFlyRacer.Game.Race;

namespace DragFlyRacer.Game.Flow
{
	public class GameSession : MonoBehaviour
	{
		public static GameSession Instance { get; private set; }

		public OpponentProfile selectedOpponent;
		public RaceResult lastRaceResult;
		public string overrideTrackId;

		private void Awake()
		{
			if (Instance != null && Instance != this)
			{
				Destroy(gameObject);
				return;
			}
			Instance = this;
			DontDestroyOnLoad(gameObject);
		}
	}
}
