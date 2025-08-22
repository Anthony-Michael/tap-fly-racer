using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DragFlyRacer.Online
{
	public class LeaderboardEntry
	{
		public string userId;
		public string displayName;
		public string planeId;
		public int finishTimeMs;
		public string seedHash;
		public long createdAt;
		public string ghostPayloadBase64; // optional compact ghost run
	}

	public interface ILeaderboardService
	{
		Task InitializeAsync();
		Task<string> SubmitAsync(string trackId, LeaderboardEntry entry);
		Task<(List<LeaderboardEntry> top, int? playerRank)> FetchTopAsync(string trackId, int limit = 50);
	}
}
