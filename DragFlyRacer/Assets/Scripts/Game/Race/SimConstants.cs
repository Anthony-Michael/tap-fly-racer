using System;
using UnityEngine;
using DragFlyRacer.Core;

namespace DragFlyRacer.Game.Race
{
	[Serializable]
	public class SimConstantsData
	{
		public float dtMs = 5f;
		public float launchPerfectWindowMs = 25f;
		public float launchGoodWindowMs = 75f;
		public float afterburnerPerfectWindowMs = 50f;
		public float afterburnerGoodWindowMs = 120f;
		public float afterburnerDurationMs = 600f;
		public float overheatThresholdMs = 1600f;
		public float boostRingAccelBonus = 0.35f;
		public float slowCloudAccelPenalty = 0.3f;
		public float crosswindLateralPenalty = 0.2f;
	}

	/// <summary>
	/// Loads simulator constants from Resources and exposes as FixedQ16.
	/// </summary>
	public static class SimConstants
	{
		private static bool _loaded;
		private static SimConstantsData _data;
		public static string RawJson { get; private set; }

		public static FixedQ16 DtMs { get; private set; }
		public static FixedQ16 LaunchPerfectWindowMs { get; private set; }
		public static FixedQ16 LaunchGoodWindowMs { get; private set; }
		public static FixedQ16 AbPerfectWindowMs { get; private set; }
		public static FixedQ16 AbGoodWindowMs { get; private set; }
		public static FixedQ16 AbDurationMs { get; private set; }
		public static FixedQ16 OverheatThresholdMs { get; private set; }
		public static FixedQ16 BoostRingAccelBonus { get; private set; }
		public static FixedQ16 SlowCloudAccelPenalty { get; private set; }
		public static FixedQ16 CrosswindPenalty { get; private set; }

		public static void Load()
		{
			if (_loaded) return;
			var ta = Resources.Load<TextAsset>("Balance/sim_constants");
			if (ta != null)
			{
				RawJson = ta.text;
				_data = JsonUtility.FromJson<SimConstantsData>(ta.text);
			}
			else
			{
				_data = new SimConstantsData();
				RawJson = JsonUtility.ToJson(_data);
			}
			DtMs = FixedQ16.FromFloat(_data.dtMs);
			LaunchPerfectWindowMs = FixedQ16.FromFloat(_data.launchPerfectWindowMs);
			LaunchGoodWindowMs = FixedQ16.FromFloat(_data.launchGoodWindowMs);
			AbPerfectWindowMs = FixedQ16.FromFloat(_data.afterburnerPerfectWindowMs);
			AbGoodWindowMs = FixedQ16.FromFloat(_data.afterburnerGoodWindowMs);
			AbDurationMs = FixedQ16.FromFloat(_data.afterburnerDurationMs);
			OverheatThresholdMs = FixedQ16.FromFloat(_data.overheatThresholdMs);
			BoostRingAccelBonus = FixedQ16.FromFloat(_data.boostRingAccelBonus);
			SlowCloudAccelPenalty = FixedQ16.FromFloat(_data.slowCloudAccelPenalty);
			CrosswindPenalty = FixedQ16.FromFloat(_data.crosswindLateralPenalty);
			_loaded = true;
		}
	}
}
