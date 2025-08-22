using System.Security.Cryptography;using System.Text;using UnityEngine;using DragFlyRacer.Game.Meta;using DragFlyRacer.Game.Race;using DragFlyRacer.Online;

namespace DragFlyRacer.Core
{
	public static class AntiTamper
	{
		private static string _lastHash;
		private static bool _ok = true;

		public static bool IsValid() => _ok;

		public static string ComputeHash()
		{
			var sb = new StringBuilder();
			var planes = Resources.LoadAll<PlaneDefinition>("Definitions");
			foreach (var p in planes) if (p != null) sb.Append(p.planeId).Append(p.baseStats.thrust).Append(p.baseStats.drag).Append(p.baseStats.weight).Append(p.baseStats.afterburnerBoost);
			var tracks = Resources.LoadAll<TrackDefinition>("Tracks");
			foreach (var t in tracks) if (t != null) { sb.Append(t.trackId).Append(t.lengthMeters); foreach (var tr in t.triggers) { sb.Append((int)tr.type).Append(tr.distanceMeters).Append(tr.laneIndex).Append(tr.magnitude); } }
			using (var sha = SHA256.Create())
			{
				var bytes = Encoding.UTF8.GetBytes(sb.ToString());
				return System.BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-", "").ToLowerInvariant();
			}
		}

		public static void ValidateAndApply()
		{
			var current = ComputeHash();
			_ok = true;
			// Optionally compare against a baked known hash loaded from Resources (not implemented here)
			_lastHash = current;
		}

		public static void DisableSubmissions()
		{
			_ok = false;
		}
	}
}
