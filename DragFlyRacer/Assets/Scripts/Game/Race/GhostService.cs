using System;using System.IO;using UnityEngine;

namespace DragFlyRacer.Game.Race
{
	public static class GhostService
	{
		private static string PathFor(string trackId) => System.IO.Path.Combine(Application.persistentDataPath, $"ghost_{trackId}.json");

		public static GhostRun LoadBest(string trackId)
		{
			try
			{
				var path = PathFor(trackId);
				if (!File.Exists(path)) return null;
				var json = File.ReadAllText(path);
				return JsonUtility.FromJson<GhostRun>(json);
			}
			catch { return null; }
		}

		public static void SaveIfBest(GhostRun run)
		{
			try
			{
				var best = LoadBest(run.trackId);
				if (best == null || run.finishTimeMs < best.finishTimeMs)
				{
					var json = JsonUtility.ToJson(run, true);
					File.WriteAllText(PathFor(run.trackId), json);
				}
			}
			catch { }
		}
	}
}
