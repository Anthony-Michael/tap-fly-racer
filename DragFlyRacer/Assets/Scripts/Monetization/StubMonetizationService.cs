using System.Threading.Tasks;using UnityEngine;

namespace DragFlyRacer.Monetization
{
	public class StubMonetizationService : IMonetizationService
	{
		public bool IsAvailable() { Debug.unityLogger.Log("Ads", "Stub service unavailable"); return false; }
		public async Task<bool> ShowRewarded(RewardedReason reason) { await Task.CompletedTask; return false; }
	}
}
