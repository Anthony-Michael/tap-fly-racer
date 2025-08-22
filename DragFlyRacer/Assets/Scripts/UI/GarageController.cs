using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DragFlyRacer.Game.Meta;
using DragFlyRacer.Game.Flow;
using DragFlyRacer.Core;
using DragFlyRacer.Monetization;

namespace DragFlyRacer.UI
{
	public class GarageController : MonoBehaviour
	{
		[SerializeField] private Button equipButton;
		[SerializeField] private Button upgradeButton;
		[SerializeField] private Button backButton;
		[SerializeField] private Button freeChestButton;
		[SerializeField] private TextMeshProUGUI coinsText;

		private DefinitionCatalog _catalog;
		private PlayerData _pd;

		private void Start()
		{
			_catalog = Resources.Load<DefinitionCatalog>("Definitions/Catalog");
			_pd = DataService.LoadOrCreate();
			RefreshCoins();

			if (equipButton) equipButton.onClick.AddListener(EquipNextEngine);
			if (upgradeButton) upgradeButton.onClick.AddListener(UpgradeEngineLevel1);
			if (backButton) backButton.onClick.AddListener(() => DragFlyRacer.Core.SceneLoader.Load(DragFlyRacer.Core.SceneNames.MainMenu));

			if (freeChestButton != null)
			{
				var ads = MonetizationServiceLocator.Get();
				freeChestButton.gameObject.SetActive(ads.IsAvailable());
				freeChestButton.onClick.AddListener(async () =>
				{
					if (await ads.ShowRewarded(RewardedReason.Garage_FreeChest))
					{
						WalletService.AddCoins(100);
						RefreshCoins();
						freeChestButton.interactable = false;
					}
				});
			}
		}

		private void RefreshCoins()
		{
			if (coinsText) coinsText.text = WalletService.GetCoins() + " coins";
		}

		private void EquipNextEngine()
		{
			if (_pd.ownedPlanes.Count == 0) return;
			var plane = _pd.ownedPlanes[0];
			plane.equippedEnginePartId = plane.equippedEnginePartId == "engine_lv1" ? "engine_lv2" : "engine_lv1";
			DataService.Save(_pd);
		}

		private void UpgradeEngineLevel1()
		{
			int cost = UpgradeService.GetUpgradeCost(Game.Meta.Rarity.Common, 1);
			int coins = WalletService.GetCoins();
			if (coins >= cost)
			{
				WalletService.AddCoins(-cost);
				_pd.ownedParts.Add(new DragFlyRacer.Core.OwnedPart{ partId = "engine_lv3"});
				DataService.Save(_pd);
				RefreshCoins();
			}
		}
	}
}
