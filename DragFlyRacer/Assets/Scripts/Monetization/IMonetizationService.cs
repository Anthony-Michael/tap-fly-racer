using System.Threading.Tasks;

namespace DragFlyRacer.Monetization
{
	public enum RewardedReason
	{
		Results_DoubleReward,
		Results_ExtraRetry,
		Garage_FreeChest
	}

	public interface IMonetizationService
	{
		bool IsAvailable();
		Task<bool> ShowRewarded(RewardedReason reason);
	}
}
