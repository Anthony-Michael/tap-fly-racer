using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DragFlyRacer.Core;
using DragFlyRacer.Game.Flow;
using DragFlyRacer.Game.Race;
using DragFlyRacer.Monetization;

namespace DragFlyRacer.UI
{
	public class ResultsController : MonoBehaviour
	{
		[SerializeField] private TextMeshProUGUI playerTime;
		[SerializeField] private TextMeshProUGUI opponentTime;
		[SerializeField] private TextMeshProUGUI deltaText;
		[SerializeField] private TextMeshProUGUI rewardText;
		[SerializeField] private Button retryButton;
		[SerializeField] private Button upgradeButton;
		[SerializeField] private Button nextOpponentButton;
		[SerializeField] private Button doubleRewardButton;

		private int _baseReward;

		private void Start()
		{
			var gs = FindObjectOfType<GameSession>();
			if (gs != null && gs.lastRaceResult != null)
			{
				var rr = gs.lastRaceResult;
				int playerMs = rr.finishTimeMs;
				int aiMs = rr.finishTimeMs + Random.Range(-150, 150);
				int delta = aiMs - playerMs;
				_baseReward = RewardService.ComputeReward(playerMs, aiMs);
				WalletService.AddCoins(_baseReward);

				if (playerTime) playerTime.text = FormatMs(playerMs);
				if (opponentTime) opponentTime.text = FormatMs(aiMs);
				if (deltaText) deltaText.text = (delta >= 0 ? "+" : "") + (delta/1000f).ToString("0.000") + "s";
				if (rewardText) rewardText.text = "+" + _baseReward + " coins";
			}

			if (retryButton) retryButton.onClick.AddListener(() => SceneLoader.Load(SceneNames.Race));
			if (upgradeButton) upgradeButton.onClick.AddListener(() => SceneLoader.Load(SceneNames.Garage));
			if (nextOpponentButton) nextOpponentButton.onClick.AddListener(() => SceneLoader.Load(SceneNames.OpponentSelect));

			if (doubleRewardButton != null)
			{
				var ads = MonetizationServiceLocator.Get();
				doubleRewardButton.gameObject.SetActive(ads.IsAvailable());
				doubleRewardButton.onClick.AddListener(async () =>
				{
					if (await ads.ShowRewarded(RewardedReason.Results_DoubleReward))
					{
						WalletService.AddCoins(_baseReward);
						if (rewardText) rewardText.text = "+" + (_baseReward * 2) + " coins";
						doubleRewardButton.interactable = false;
					}
				});
			}
		}

		private string FormatMs(int ms) => (ms/1000f).ToString("0.000") + "s";
	}
}
