using DragFlyRacer.Core;

namespace DragFlyRacer.Game.Flow
{
	public static class WalletService
	{
		public static int GetCoins()
		{
			var pd = DataService.LoadOrCreate();
			return pd.coins;
		}

		public static void AddCoins(int amount)
		{
			var pd = DataService.LoadOrCreate();
			pd.coins += amount;
			DataService.Save(pd);
		}
	}
}
