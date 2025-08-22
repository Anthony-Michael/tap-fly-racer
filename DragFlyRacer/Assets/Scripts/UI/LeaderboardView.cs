using System.Collections.Generic;using UnityEngine;using TMPro;using DragFlyRacer.Online;

namespace DragFlyRacer.UI
{
	public class LeaderboardView : MonoBehaviour
	{
		[SerializeField] private TextMeshProUGUI title;
		[SerializeField] private TextMeshProUGUI entriesText;
		[SerializeField] private string trackId = "HarborRun";

		private async void OnEnable()
		{
			var svc = OnlineServiceLocator.GetLeaderboards();
			await svc.InitializeAsync();
			var (top, rank) = await svc.FetchTopAsync(trackId, 50);
			Render(top, rank);
		}

		private void Render(List<LeaderboardEntry> list, int? rank)
		{
			if (title) title.text = "Leaderboard - Top 50" + (rank.HasValue ? ("  (Your rank: " + rank.Value + ")") : "");
			if (entriesText)
			{
				System.Text.StringBuilder sb = new System.Text.StringBuilder();
				int i = 0; foreach (var e in list){ i++; sb.AppendLine(i.ToString().PadLeft(2,' ')+". "+ (e.displayName ?? e.userId) + "  " + (e.finishTimeMs/1000f).ToString("0.000") + "s"); }
				if (list.Count == 0) sb.AppendLine("No entries yet.");
				entriesText.text = sb.ToString();
			}
		}
	}
}
