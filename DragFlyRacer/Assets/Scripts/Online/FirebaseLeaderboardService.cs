using System;using System.Collections.Generic;using System.Linq;using System.Threading.Tasks;using UnityEngine;#if USE_FIREBASEusing Firebase;using Firebase.Auth;using Firebase.Firestore;#endif

namespace DragFlyRacer.Online
{
	public class FirebaseLeaderboardService : ILeaderboardService
	{
#if USE_FIREBASE
		private FirebaseAuth _auth;
		private FirebaseFirestore _db;
		private string _userId;
#endif
		public async Task InitializeAsync()
		{
#if USE_FIREBASE
			await FirebaseApp.CheckAndFixDependenciesAsync();
			_auth = FirebaseAuth.DefaultInstance;
			_db = FirebaseFirestore.DefaultInstance;
			if (_auth.CurrentUser == null) await _auth.SignInAnonymouslyAsync();
			_userId = _auth.CurrentUser.UserId;
#else
			await Task.CompletedTask;
#endif
		}

		public async Task<string> SubmitAsync(string trackId, LeaderboardEntry entry)
		{
#if USE_FIREBASE
			if (_db == null) throw new Exception("Firebase not init");
			var dateStr = System.DateTime.UtcNow.ToString("yyyyMMdd");
			var col = _db.Collection("leaderboards").Document(trackId).Collection("daily-" + dateStr);
			var data = new Dictionary<string, object>
			{
				{"userId", _auth.CurrentUser?.UserId ?? entry.userId},
				{"displayName", entry.displayName ?? "Anon"},
				{"planeId", entry.planeId ?? "unknown"},
				{"finishTimeMs", entry.finishTimeMs},
				{"seedHash", entry.seedHash ?? ""},
				{"ghostPayloadBase64", entry.ghostPayloadBase64 ?? ""},
				{"createdAt", FieldValue.ServerTimestamp}
			};
			var doc = await col.AddAsync(data);
			return doc.Id;
#else
			throw new Exception("USE_FIREBASE not defined");
#endif
		}

		public async Task<(List<LeaderboardEntry> top, int? playerRank)> FetchTopAsync(string trackId, int limit = 50)
		{
#if USE_FIREBASE
			var dateStr = System.DateTime.UtcNow.ToString("yyyyMMdd");
			var col = _db.Collection("leaderboards").Document(trackId).Collection("daily-" + dateStr);
			var snap = await col.OrderBy("finishTimeMs").Limit(limit).GetSnapshotAsync();
			var list = new List<LeaderboardEntry>();
			foreach (var doc in snap.Documents)
			{
				var d = doc.ToDictionary();
				list.Add(new LeaderboardEntry{
					userId = d.ContainsKey("userId") ? d["userId"].ToString() : "",
					displayName = d.ContainsKey("displayName") ? d["displayName"].ToString() : "",
					planeId = d.ContainsKey("planeId") ? d["planeId"].ToString() : "",
					finishTimeMs = d.ContainsKey("finishTimeMs") ? Convert.ToInt32(d["finishTimeMs"]) : 0,
					seedHash = d.ContainsKey("seedHash") ? d["seedHash"].ToString() : "",
					ghostPayloadBase64 = d.ContainsKey("ghostPayloadBase64") ? d["ghostPayloadBase64"].ToString() : "",
					createdAt = 0
				});
			}
			// Rank query (inefficient fallback):
			int? rank = null;
			var me = _auth.CurrentUser?.UserId;
			if (!string.IsNullOrEmpty(me))
			{
				var allSnap = await col.OrderBy("finishTimeMs").GetSnapshotAsync();
				int i = 0; foreach (var doc in allSnap.Documents){ i++; if (doc.ContainsField("userId") && doc.GetValue<string>("userId") == me){ rank = i; break; } }
			}
			return (list, rank);
#else
			return (new List<LeaderboardEntry>(), null);
#endif
		}
	}
}
