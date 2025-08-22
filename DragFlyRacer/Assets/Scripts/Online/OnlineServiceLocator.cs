using UnityEngine;

namespace DragFlyRacer.Online
{
	public static class OnlineServiceLocator
	{
		private static ILeaderboardService _leaderboards;

		public static ILeaderboardService GetLeaderboards()
		{
			if (_leaderboards != null) return _leaderboards;
			var cfg = Resources.Load<OnlineConfig>("OnlineConfig");
#if UNITY_EDITOR
			bool useMock = cfg == null || cfg.forceMockInEditor;
#else
			bool useMock = false;
#endif
			if (useMock)
			{
				_leaderboards = new MockLeaderboardService();
			}
			else
			{
				_leaderboards = new FirebaseLeaderboardService();
			}
			return _leaderboards;
		}
	}
}
