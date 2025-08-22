using System;using System.IO;using System.Threading.Tasks;using UnityEngine;#if USE_FIREBASEusing Firebase;using Firebase.Auth;using Firebase.Firestore;#endif
using DragFlyRacer.Game.Race;using DragFlyRacer.Core;

namespace DragFlyRacer.Telemetry
{
	public static class TelemetryService
	{
		private static readonly string FilePath = Path.Combine(Application.persistentDataPath, "telemetry.json");
		private static TelemetryEnvelope _env;

		public static TelemetryEnvelope Load()
		{
			if (_env != null) return _env;
			try
			{
				if (File.Exists(FilePath))
				{
					var json = File.ReadAllText(FilePath);
					_env = JsonUtility.FromJson<TelemetryEnvelope>(json);
				}
			}
			catch {}
			if (_env == null) _env = new TelemetryEnvelope();
			return _env;
		}

		public static void Save()
		{
			try
			{
				_env.updatedAt = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
				var json = JsonUtility.ToJson(_env, true);
				File.WriteAllText(FilePath, json);
			}
			catch {}
		}

		public static void TrackFunnel(string step)
		{
			var e = Load();
			e.funnelSteps.Add(step);
			Save();
		}

		public static void TrackRaceStarted()
		{
			var e = Load();
			e.aggregates.racesStarted++;
			Save();
		}

		public static void TrackRaceFinished(int finishMs)
		{
			var a = Load().aggregates;
			a.racesFinished++;
			if (finishMs > 0 && finishMs < a.bestFinishMs) a.bestFinishMs = finishMs;
			Save();
		}

		public static void TrackOutcome(bool won)
		{
			var a = Load().aggregates;
			if (won) a.racesWon++; else a.racesLost++;
			Save();
		}

		public static void RecordRaceEvent(RaceEventType type, string detail)
		{
			var a = Load().aggregates;
			switch (type)
			{
				case RaceEventType.LaunchPerfect: a.launchPerfect++; break;
				case RaceEventType.LaunchGood: a.launchGood++; break;
				case RaceEventType.AfterburnerPerfect: a.afterburnerPerfect++; break;
				case RaceEventType.AfterburnerGood: a.afterburnerGood++; break;
				case RaceEventType.TriggerHit:
					if (detail == "BoostRing") a.triggerBoostRing++;
					else if (detail == "SlowCloud") a.triggerSlowCloud++;
					else if (detail == "Crosswind") a.triggerCrosswind++;
					break;
			}
			Save();
		}

		public static async Task SyncIfAvailable()
		{
			var pd = DataService.LoadOrCreate();
			if (!pd.telemetryOptIn) { await Task.CompletedTask; return; }
#if USE_FIREBASE
			try
			{
				await FirebaseApp.CheckAndFixDependenciesAsync();
				var auth = FirebaseAuth.DefaultInstance;
				if (auth.CurrentUser == null) await auth.SignInAnonymouslyAsync();
				var db = FirebaseFirestore.DefaultInstance;
				var uid = auth.CurrentUser.UserId ?? SystemInfo.deviceUniqueIdentifier;
				var env = Load();
				var data = new { env.aggregates.sessions, env.aggregates.racesStarted, env.aggregates.racesFinished, env.aggregates.racesWon, env.aggregates.racesLost, env.aggregates.launchPerfect, env.aggregates.launchGood, env.aggregates.afterburnerPerfect, env.aggregates.afterburnerGood, env.aggregates.triggerBoostRing, env.aggregates.triggerSlowCloud, env.aggregates.triggerCrosswind, env.aggregates.bestFinishMs, funnelStepsCount = env.funnelSteps.Count, updatedAt = env.updatedAt };
				await db.Collection("telemetry").Document(uid).SetAsync(data, SetOptions.MergeAll);
			}
			catch (Exception ex)
			{
				Debug.LogWarning("Telemetry sync failed: " + ex.Message);
			}
#else
			await Task.CompletedTask;
#endif
		}
	}
}
