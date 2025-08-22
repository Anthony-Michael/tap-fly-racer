using System.IO;
using UnityEngine;

namespace DragFlyRacer.Core
{
	public static class DataService
	{
		private const string FileName = "player.json";

		public static string GetSavePath()
		{
			return Path.Combine(Application.persistentDataPath, FileName);
		}

		public static PlayerData LoadOrCreate()
		{
			try
			{
				var path = GetSavePath();
				if (!File.Exists(path))
				{
					var created = PlayerData.CreateDefault();
					Save(created);
					return created;
				}

				var json = File.ReadAllText(path);
				if (string.IsNullOrWhiteSpace(json))
				{
					var created = PlayerData.CreateDefault();
					Save(created);
					return created;
				}

				var data = JsonUtility.FromJson<PlayerData>(json);
				return data ?? PlayerData.CreateDefault();
			}
			catch
			{
				return PlayerData.CreateDefault();
			}
		}

		public static void Save(PlayerData data)
		{
			try
			{
				var json = JsonUtility.ToJson(data, true);
				File.WriteAllText(GetSavePath(), json);
			}
			catch { }
		}
	}
}
