using UnityEngine;

namespace DragFlyRacer.Game.Flow
{
	public static class RewardService
	{
		public static int ComputeReward(int playerMs, int aiMs)
		{
			int baseWin = 150;
			int baseLoss = 75;
			int delta = aiMs - playerMs; // positive if player is faster
			float multiplier = 1f;
			if (delta >= 0)
			{
				// Win: more reward if win by larger margin, cap 2.0x
				multiplier = Mathf.Clamp(1f + delta / 1000f, 1f, 2f);
				return Mathf.RoundToInt(baseWin * multiplier);
			}
			else
			{
				// Loss: small consolation, improved if close, 0.5x..1.0x
				multiplier = Mathf.Clamp(1f + delta / 1500f, 0.5f, 1f);
				return Mathf.RoundToInt(baseLoss * multiplier);
			}
		}
	}
}
