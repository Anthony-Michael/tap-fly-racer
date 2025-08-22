#if UNITY_EDITOR
using UnityEditor;using UnityEngine;using DragFlyRacer.Game.Race;using DragFlyRacer.Game.AI;using System.Text;

namespace DragFlyRacer.EditorTools
{
	public class TuningPanel : EditorWindow
	{
		private RaceTuningConfig cfg;
		private TrackData track;
		private PlaneStats plane;
		private OpponentProfile ai;
		private string log = "";

		[MenuItem("DragFlyRacer/Tuning Panel")]
		public static void ShowPanel(){ GetWindow<TuningPanel>("Tuning"); }

		private void OnEnable()
		{
			cfg = AssetDatabase.LoadAssetAtPath<RaceTuningConfig>("Assets/Editor/RaceTuningConfig.asset");
			if (cfg == null)
			{
				cfg = CreateInstance<RaceTuningConfig>();
				AssetDatabase.CreateAsset(cfg, "Assets/Editor/RaceTuningConfig.asset");
			}
		}

		private void OnGUI()
		{
			EditorGUILayout.LabelField("Timing Windows (ms)", EditorStyles.boldLabel);
			cfg.launchPerfect = EditorGUILayout.Slider("Launch Perfect", cfg.launchPerfect, 5f, 100f);
			cfg.launchGood = EditorGUILayout.Slider("Launch Good", cfg.launchGood, 20f, 200f);
			cfg.abPerfect = EditorGUILayout.Slider("AB Perfect", cfg.abPerfect, 10f, 150f);
			cfg.abGood = EditorGUILayout.Slider("AB Good", cfg.abGood, 30f, 250f);

			EditorGUILayout.Space();
			EditorGUILayout.LabelField("Penalties/Bonuses", EditorStyles.boldLabel);
			cfg.overheatThresholdMs = EditorGUILayout.Slider("Overheat Thresh", cfg.overheatThresholdMs, 600f, 4000f);
			cfg.boostRingAccelBonus = EditorGUILayout.Slider("BoostRing Bonus", cfg.boostRingAccelBonus, 0f, 1f);
			cfg.slowCloudAccelPenalty = EditorGUILayout.Slider("SlowCloud Penalty", cfg.slowCloudAccelPenalty, 0f, 1f);
			cfg.crosswindLateralPenalty = EditorGUILayout.Slider("Crosswind Penalty", cfg.crosswindLateralPenalty, 0f, 1f);

			EditorUtility.SetDirty(cfg);

			EditorGUILayout.Space();
			track = (TrackData)EditorGUILayout.ObjectField("Track", track, typeof(TrackData), false);
			plane = (PlaneStats)EditorGUILayout.ObjectField("Plane (optional)", plane, typeof(PlaneStats), false);
			ai = (OpponentProfile)EditorGUILayout.ObjectField("AI Profile", ai, typeof(OpponentProfile), false);

			if (GUILayout.Button("Run 100 AI sims"))
			{
				RunBatch();
			}

			EditorGUILayout.Space();
			EditorGUILayout.TextArea(log, GUILayout.Height(200));
		}

		private void RunBatch()
		{
			if (track == null || ai == null){ log = "Assign Track and AI Profile"; return; }
			var sim = new RaceSimulator(new RaceSimulator.Config{
				launchPerfectWindowMs = cfg.launchPerfect,
				launchGoodWindowMs = cfg.launchGood,
				afterburnerPerfectWindowMs = cfg.abPerfect,
				afterburnerGoodWindowMs = cfg.abGood,
				overheatThresholdMs = cfg.overheatThresholdMs,
				boostRingAccelBonus = cfg.boostRingAccelBonus,
				slowCloudAccelPenalty = cfg.slowCloudAccelPenalty,
				crosswindLateralPenalty = cfg.crosswindLateralPenalty
			});
			var pstats = plane ?? new PlaneStats();
			int minMs = int.MaxValue, maxMs = 0, sumMs = 0;
			for (int i = 0; i < 100; i++)
			{
				var actions = AIActionsGenerator.GenerateActions(ai, track, 123 + i);
				var rr = sim.Simulate(pstats, track, actions, 1000 + i);
				minMs = Mathf.Min(minMs, rr.finishTimeMs);
				maxMs = Mathf.Max(maxMs, rr.finishTimeMs);
				sumMs += rr.finishTimeMs;
			}
			float avg = sumMs / 100f;
			var sb = new StringBuilder();
			sb.AppendLine($"Min: {minMs} ms  Avg: {avg:0} ms  Max: {maxMs} ms");
			log = sb.ToString();
		}
	}
}
#endif
