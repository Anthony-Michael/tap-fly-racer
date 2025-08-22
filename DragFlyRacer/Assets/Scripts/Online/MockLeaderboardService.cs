using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DragFlyRacer.Online
{
	public class MockLeaderboardService : ILeaderboardService
	{
		private readonly Dictionary<string, List<LeaderboardEntry>> _boards = new Dictionary<string, List<LeaderboardEntry>>();
		private string _userId = "editor-user";

		public Task InitializeAsync()
		{
			return Task.CompletedTask;
		}

		public Task<string> SubmitAsync(string trackId, LeaderboardEntry entry)
		{
			if (!_boards.TryGetValue(trackId, out var list))
			{
				list = new List<LeaderboardEntry>();
				_boards[trackId] = list;
			}
			entry.userId = _userId;
			entry.createdAt = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
			list.Add(entry);
			list.Sort((a,b) => a.finishTimeMs.CompareTo(b.finishTimeMs));
			return Task.FromResult(Guid.NewGuid().ToString());
		}

		public Task<(List<LeaderboardEntry> top, int? playerRank)> FetchTopAsync(string trackId, int limit = 50)
		{
			if (!_boards.TryGetValue(trackId, out var list))
			{
				list = new List<LeaderboardEntry>();
			}
			var top = list.Take(limit).ToList();
			int idx = list.FindIndex(e => e.userId == _userId);
			int? rank = idx >= 0 ? idx + 1 : (int?)null;
			return Task.FromResult((top, rank));
		}
	}
}
