using System.Threading.Tasks;using UnityEngine;

namespace DragFlyRacer.Monetization
{
	public class MockMonetizationService : IMonetizationService
	{
		public bool IsAvailable() => true;
		public async Task<bool> ShowRewarded(RewardedReason reason)
		{
			Debug.Log("MOCK Rewarded shown: " + reason);
			await Task.Delay(800);
			return true;
		}
	}
}
