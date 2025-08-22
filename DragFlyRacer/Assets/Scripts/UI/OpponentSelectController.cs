using UnityEngine;
using UnityEngine.UI;
using DragFlyRacer.Core;
using DragFlyRacer.Game.AI;
using DragFlyRacer.Game.Flow;

namespace DragFlyRacer.UI
{
	public class OpponentSelectController : MonoBehaviour
	{
		[SerializeField] private Button nextOpponentButton;
		[SerializeField] private Button backButton;

		private OpponentCatalog _catalog;

		private void Start()
		{
			_catalog = Resources.Load<OpponentCatalog>("AI/OpponentCatalog");
			if (nextOpponentButton != null) nextOpponentButton.onClick.AddListener(SelectAndStartRace);
			if (backButton != null) backButton.onClick.AddListener(() => SceneLoader.Load(SceneNames.MainMenu));
		}

		private void SelectAndStartRace()
		{
			var gs = FindObjectOfType<GameSession>();
			if (gs == null)
			{
				var go = new GameObject("GameSession");
				gs = go.AddComponent<GameSession>();
			}
			var profile = DifficultyService.SelectProfile(_catalog, playerPower: 0.6f, recentWinRate: 0.5f);
			gs.selectedOpponent = profile;
			SceneLoader.Load(SceneNames.Race);
		}
	}
}
