using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DragFlyRacer.Game.Race;
using DragFlyRacer.Core;
using DragFlyRacer.Game.Flow;
using DragFlyRacer.Online;
using System.Text;
using DragFlyRacer.Telemetry;
using DragFlyRacer.Visual;

namespace DragFlyRacer.Game.Race
{
	public class RaceController : MonoBehaviour
	{
		[SerializeField] private RaceHUD hud;
		[SerializeField] private PlaneStats plane;
		[SerializeField] private TrackData track;
		[SerializeField] private int randomSeed = 42;

		[Header("Playback")]
		[SerializeField] private RaceSimulator.Config simConfig = new RaceSimulator.Config();
		[SerializeField] private float speedThresholdForAfterburnerUI = 15f;
		[SerializeField] private GhostPlayback ghostPlayback;
		[SerializeField] private ParallaxBackground parallax;
		[SerializeField] private SpeedlinesScroller speedlines;

		private PlayerActions _actions;
		private RaceSimulator _sim;
		private RaceResult _result;
		private int _eventIndex;
		private float _clockMs;
		private bool _finished;

		// Realtime state for HUD
		private float _distance;
		private float _velocity;
		private int _lane;
		private float _boostUntilMs = -1f;
		private float _overheatedUntilMs = -1f;
		private float _lastBoostStart = -999999f;
		private int _nextAB;
		private int _nextLC;
		private float _launchScale = 1f;
		private string _trackId = "HarborRun";

		private void Awake()
		{
			if (plane == null) plane = new PlaneStats();
			if (track == null)
			{
				track = ScriptableObject.CreateInstance<TrackData>();
				track.trackLengthMeters = 500f;
			}
			if (hud == null) hud = FindObjectOfType<RaceHUD>();
			if (parallax == null) parallax = FindObjectOfType<ParallaxBackground>();
			if (speedlines == null) speedlines = FindObjectOfType<SpeedlinesScroller>();
			_sim = new RaceSimulator(simConfig);
			AntiTamper.ValidateAndApply();
		}

		private void Start()
		{
			_actions = CreateSampleActions();
			_result = _sim.Simulate(plane, track, _actions, randomSeed);
			_eventIndex = 0;
			_clockMs = 0f;
			_distance = 0f;
			_velocity = 0f;
			_lane = 0;
			_nextAB = 0;
			_nextLC = 0;
			_launchScale = 1f - Mathf.Clamp01(Mathf.Abs(_actions.launch.launchTimingMs) / (simConfig.launchGoodWindowMs * 2f));

			var loader = FindObjectOfType<TrackLoader>();
			if (loader != null && loader.CurrentTrack != null) _trackId = loader.CurrentTrack.trackId;

			if (hud != null)
			{
				hud.Initialize(plane.lanes);
			}

			// Start ghost if exists
			var best = GhostService.LoadBest(_trackId);
			if (best != null)
			{
				if (ghostPlayback == null) ghostPlayback = FindObjectOfType<GhostPlayback>();
				if (ghostPlayback != null)
				{
					ghostPlayback.GetType().GetField("track", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public)?.SetValue(ghostPlayback, track);
					ghostPlayback.Initialize(best);
				}
			}
			TelemetryService.TrackRaceStarted();
		}

		private void Update()
		{
			if (_finished) return;
			// Progress time
			_clockMs += Time.deltaTime * 1000f;

			// Dispatch events according to eventLog
			while (_eventIndex < _result.eventLog.Count && _result.eventLog[_eventIndex].timeMs <= _clockMs)
			{
				DispatchEvent(_result.eventLog[_eventIndex]);
				_eventIndex++;
			}

			// Update realtime physics state for HUD signals
			StepRealtimePhysics();

			// HUD updates independent of events
			if (hud != null)
			{
				bool boosted = _clockMs < _boostUntilMs;
				hud.SetSpeedlines(boosted);
				hud.SetAfterburnerPrompt(_velocity >= speedThresholdForAfterburnerUI);
				hud.SetLane(_lane);
			}
			if (parallax != null){ parallax.SetSpeed(_velocity); }
			if (speedlines != null){ speedlines.SetActive(boosted); }
		}

		private async void SubmitLeaderboard()
		{
			if (!AntiTamper.IsValid()){ if (hud != null){ hud.ShowTrigger("Validation failed"); } return; }
			// Validate client-side
			if (!RaceValidator.IsFinishTimePhysicallyPossible(plane, track.trackLengthMeters, _result.finishTimeMs)) return;
			var svc = OnlineServiceLocator.GetLeaderboards();
			await svc.InitializeAsync();
			var ghost = new GhostRun{ trackId = _trackId, randomSeed = randomSeed, actions = _actions, finishTimeMs = _result.finishTimeMs, createdAt = System.DateTimeOffset.UtcNow.ToUnixTimeSeconds() };
			string ghostJson = JsonUtility.ToJson(ghost);
			string ghostBase64 = System.Convert.ToBase64String(Encoding.UTF8.GetBytes(ghostJson));
			var entry = new LeaderboardEntry{ userId = null, displayName = null, planeId = "starter_falcon", finishTimeMs = _result.finishTimeMs, seedHash = HashUtils.Sha1Hex(_trackId+":"+randomSeed+":"+_result.finishTimeMs), createdAt = 0, ghostPayloadBase64 = ghostBase64 };
			try { await svc.SubmitAsync(_trackId, entry); } catch (System.Exception ex) { Debug.LogWarning("Submit failed: "+ex.Message); }
		}

		private void DispatchEvent(RaceEvent e)
		{
			TelemetryService.RecordRaceEvent(e.type, e.detail);
			if (hud == null) return;
			switch (e.type)
			{
				case RaceEventType.LaunchPerfect:
					hud.ShowLaunchResult(true);
					CameraShaker.Shake(Camera.main, 0.2f, 0.15f);
					break;
				case RaceEventType.LaunchGood:
					hud.ShowLaunchResult(false);
					break;
				case RaceEventType.AfterburnerPerfect:
					hud.ShowAfterburnerFeedback(true);
					StartCoroutine(ShortTimeDilation(0.25f, 0.08f));
					break;
				case RaceEventType.AfterburnerGood:
					hud.ShowAfterburnerFeedback(false);
					break;
				case RaceEventType.Overheat:
					hud.ShowOverheat();
					break;
				case RaceEventType.TriggerHit:
					hud.ShowTrigger(e.detail);
					break;
				case RaceEventType.Finish:
					hud.ShowFinishTape();
					_finished = true;
					var gs = FindObjectOfType<GameSession>();
					if (gs == null)
					{
						var go = new GameObject("GameSession");
						gs = go.AddComponent<GameSession>();
					}
					gs.lastRaceResult = _result;
					// Save best ghost
					GhostService.SaveIfBest(new GhostRun{ trackId = _trackId, randomSeed = randomSeed, actions = _actions, finishTimeMs = _result.finishTimeMs, createdAt = System.DateTimeOffset.UtcNow.ToUnixTimeSeconds() });
					TelemetryService.TrackRaceFinished(_result.finishTimeMs);
					SubmitLeaderboard();
					Invoke(nameof(GoToResults), 0.75f);
					break;
			}
		}

		private void GoToResults()
		{
			SceneLoader.Load(SceneNames.Results);
		}

		private IEnumerator ShortTimeDilation(float scale, float duration)
		{
			float prev = Time.timeScale;
			Time.timeScale = Mathf.Clamp(scale, 0.01f, 1f);
			yield return new WaitForSeconds(duration * Time.timeScale);
			Time.timeScale = prev;
		}

		private void StepRealtimePhysics()
		{
			float timeMs = _clockMs;
			float dt = simConfig.dtMs / 1000f;

			// Apply scheduled lane changes
			if (_nextLC < _actions.laneChanges.Count)
			{
				var lc = _actions.laneChanges[_nextLC];
				if (timeMs >= lc.timeMs)
				{
					_lane = Mathf.Clamp(_lane + Mathf.Clamp(lc.deltaLane, -1, 1), 0, plane.lanes - 1);
					_nextLC++;
				}
			}

			// Apply scheduled afterburners
			if (_nextAB < _actions.afterburners.Count)
			{
				var ab = _actions.afterburners[_nextAB];
				if (timeMs >= ab.timeMs)
				{
					if (timeMs - _lastBoostStart < simConfig.overheatThresholdMs)
					{
						_overheatedUntilMs = timeMs + simConfig.afterburnerDurationMs * 0.75f;
					}
					else
					{
						_boostUntilMs = timeMs + simConfig.afterburnerDurationMs;
						_lastBoostStart = timeMs;
					}
					_nextAB++;
				}
			}

			float accel = (plane.thrust / plane.weight) * _launchScale - plane.drag * _velocity * _velocity;
			bool boosted = timeMs < _boostUntilMs && timeMs >= 0f;
			bool overheated = timeMs < _overheatedUntilMs && timeMs >= 0f;
			if (boosted) accel *= (1f + plane.afterburnerBoost);
			if (overheated) accel *= (1f - plane.overheatPenalty);

			// Triggers approximate: ignore for realtime speed since visualization only
			_velocity = Mathf.Max(0f, _velocity + accel * dt);
			_distance += _velocity * dt;
		}

		private PlayerActions CreateSampleActions()
		{
			var pa = new PlayerActions();
			pa.launch.launchTimingMs = 10;
			pa.afterburners = new List<AfterburnerAction>
			{
				new AfterburnerAction{ timeMs = 1200 },
				new AfterburnerAction{ timeMs = 2600 }
			};
			pa.laneChanges = new List<LaneChangeAction>
			{
				new LaneChangeAction{ timeMs = 800, deltaLane = +1 },
				new LaneChangeAction{ timeMs = 1600, deltaLane = -1 }
			};
			return pa;
		}

		public void OnAfterburnerButton()
		{
			// Optional: could capture real button press time and re-simulate
			Debug.Log("Afterburner button pressed");
		}
	}
}
