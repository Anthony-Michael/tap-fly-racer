using UnityEngine;

namespace DragFlyRacer.Game.Race
{
	public class GhostPlayback : MonoBehaviour
	{
		[SerializeField] private PlaneStats ghostStats;
		[SerializeField] private TrackData track;
		[SerializeField] private RaceSimulator.Config simConfig = new RaceSimulator.Config();
		[SerializeField] private Color ghostTint = new Color(1f,1f,1f,0.6f);
		[SerializeField] private LineRenderer trail;

		private RaceResult _ghostResult;
		private float _clockMs;
		private int _eventIndex;
		private Transform _model;

		public void Initialize(GhostRun run)
		{
			if (ghostStats == null) ghostStats = new PlaneStats();
			if (track == null) return;
			var sim = new RaceSimulator(simConfig);
			_ghostResult = sim.Simulate(ghostStats, track, run.actions, run.randomSeed);

			// Visual
			_model = new GameObject("GhostPlane").transform;
			_model.SetParent(transform, false);
			var sr = _model.gameObject.AddComponent<SpriteRenderer>();
			sr.color = ghostTint;
			SetupTrail();
		}

		private void SetupTrail()
		{
			if (trail == null)
			{
				trail = gameObject.AddComponent<LineRenderer>();
			}
			trail.positionCount = 0;
			trail.startColor = ghostTint; trail.endColor = ghostTint;
			trail.widthMultiplier = 0.05f;
			trail.textureMode = LineTextureMode.Tile;
		}

		private void Update()
		{
			if (_ghostResult == null) return;
			_clockMs += Time.deltaTime * 1000f;
			// Map time to distance by walking eventLog's Finish or interpolate by splits
			float t = Mathf.Clamp01(_clockMs / Mathf.Max(1, _ghostResult.finishTimeMs));
			float totalDist = track.trackLengthMeters;
			float dist = t * totalDist;
			_model.localPosition = new Vector3(dist, 0f, 0f);

			// Grow dashed trail
			int pc = trail.positionCount;
			trail.positionCount = pc + 1;
			trail.SetPosition(pc, _model.position);
		}
	}
}
