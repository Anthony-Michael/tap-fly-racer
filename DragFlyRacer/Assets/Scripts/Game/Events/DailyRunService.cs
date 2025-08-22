using System;using UnityEngine;using DragFlyRacer.Core;using DragFlyRacer.Game.Race;

namespace DragFlyRacer.Game.Events
{
	public static class DailyRunService
	{
		public static string GetTodayYmdUtc(){ return DateTime.UtcNow.ToString("yyyyMMdd"); }

		public static string GetTodayTrackId(EventPlaylist playlist)
		{
			if (playlist == null || playlist.trackIds.Count == 0) return "HarborRun";
			var dayIndex = (int)(DateTime.UtcNow - new DateTime(2024,1,1)).TotalDays;
			int idx = Mathf.Abs(dayIndex) % playlist.trackIds.Count;
			return playlist.trackIds[idx];
		}

		public static bool GrantDailyBonusIfEligible(int amount)
		{
			var pd = DataService.LoadOrCreate();
			string today = GetTodayYmdUtc();
			if (pd.lastDailyBonusYmd == today) return false;
			pd.lastDailyBonusYmd = today;
			pd.coins += Mathf.Max(0, amount);
			DataService.Save(pd);
			return true;
		}
	}
}
