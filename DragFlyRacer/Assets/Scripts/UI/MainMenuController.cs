using UnityEngine;
using UnityEngine.UI;
using DragFlyRacer.Core;
using DragFlyRacer.Game.Events;
using DragFlyRacer.Game.Flow;
using DragFlyRacer.Game.AI;

namespace DragFlyRacer.UI
{
	public class MainMenuController : MonoBehaviour
	{
		[SerializeField] private Button playButton;
		[SerializeField] private Button garageButton;
		[SerializeField] private Button dailyRunButton;
		[SerializeField] private Button quickRaceButton;

		private void Awake()
		{
			if (playButton != null) playButton.onClick.AddListener(QuickStartRace);
			if (garageButton != null) garageButton.onClick.AddListener(() => SceneLoader.Load(DragFlyRacer.Core.SceneNames.Garage));
			if (dailyRunButton == null)
			{
				var go = GameObject.Find("DailyRunButton");
				if (go != null) dailyRunButton = go.GetComponent<Button>();
			}
			if (dailyRunButton != null)
			{
				dailyRunButton.onClick.AddListener(StartDailyRun);
				var ep = Resources.Load<DragFlyRacer.Game.Events.EventPlaylist>("EventPlaylist");
				dailyRunButton.gameObject.SetActive(ep != null);
			}
			if (quickRaceButton == null)
			{
				var go = GameObject.Find("QuickRaceButton");
				if (go != null) quickRaceButton = go.GetComponent<Button>();
			}
			if (quickRaceButton != null)
			{
				quickRaceButton.onClick.AddListener(QuickStartRace);
			}
		}

		private void Update()
		{
#if ENABLE_INPUT_SYSTEM
			var kb = UnityEngine.InputSystem.Keyboard.current;
			var gp = UnityEngine.InputSystem.Gamepad.current;
			if ((kb != null && (kb.enterKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame)) ||
				(gp != null && gp.buttonSouth.wasPressedThisFrame))
			{
				QuickStartRace();
			}
#endif
		}

		private void QuickStartRace()
		{
			var gs = FindObjectOfType<GameSession>();
			if (gs == null)
			{
				var go = new GameObject("GameSession");
				gs = go.AddComponent<GameSession>();
			}
			var catalog = Resources.Load<OpponentCatalog>("AI/OpponentCatalog");
			gs.selectedOpponent = DifficultyService.SelectProfile(catalog, playerPower: 0.6f, recentWinRate: 0.5f);
			SceneLoader.Load(SceneNames.Race);
		}

		private void StartDailyRun()
		{
			var ep = Resources.Load<DragFlyRacer.Game.Events.EventPlaylist>("EventPlaylist");
			if (ep == null) { SceneLoader.Load(SceneNames.OpponentSelect); return; }
			string trackId = DailyRunService.GetTodayTrackId(ep);
			var gs = FindObjectOfType<GameSession>();
			if (gs == null)
			{
				var go = new GameObject("GameSession");
				gs = go.AddComponent<GameSession>();
			}
			gs.overrideTrackId = trackId;
			DailyRunService.GrantDailyBonusIfEligible(50);
			SceneLoader.Load(SceneNames.Race);
		}
	}
}
