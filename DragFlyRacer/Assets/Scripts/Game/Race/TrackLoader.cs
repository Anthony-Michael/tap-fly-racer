using UnityEngine;
using DragFlyRacer.Game.Flow;

namespace DragFlyRacer.Game.Race
{
	public class TrackLoader : MonoBehaviour
	{
		[SerializeField] private TrackDefinition track;
		[SerializeField] private RaceController raceController;
		[SerializeField] private Transform backgroundRoot;

		public TrackDefinition CurrentTrack => track;

		private void Awake()
		{
			if (raceController == null) raceController = FindObjectOfType<RaceController>();
		}

		private void Start()
		{
			// Daily/event override from session
			var gs = GameSession.Instance;
			if (gs != null && !string.IsNullOrEmpty(gs.overrideTrackId))
			{
				var overrideDef = Resources.Load<TrackDefinition>("Tracks/" + gs.overrideTrackId);
				if (overrideDef != null) track = overrideDef;
			}

			if (track == null)
			{
				Debug.LogWarning("TrackLoader has no TrackDefinition; aborting.");
				return;
			}

			LoadBackground(track.backgroundId);
			ApplyTrackToRaceController();
		}

		private void LoadBackground(string backgroundId)
		{
			if (string.IsNullOrEmpty(backgroundId)) return;
			var prefab = Resources.Load<GameObject>("Backgrounds/" + backgroundId);
			if (prefab == null)
			{
				Debug.LogWarning($"Background prefab not found: {backgroundId}");
				return;
			}
			var parent = backgroundRoot != null ? backgroundRoot : transform;
			Instantiate(prefab, parent);
		}

		private void ApplyTrackToRaceController()
		{
			if (raceController == null) return;
			var td = ScriptableObject.CreateInstance<TrackData>();
			td.trackLengthMeters = Mathf.Max(1f, track.lengthMeters);
			foreach (var trg in track.triggers)
			{
				td.triggers.Add(new TrackTrigger
				{
					type = trg.type,
					distanceMeters = trg.distanceMeters,
					laneIndex = trg.laneIndex,
					magnitude = Mathf.Max(0f, trg.magnitude)
				});
			}
			raceController.GetType().GetField("track", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public)?.SetValue(raceController, td);
		}
	}
}
