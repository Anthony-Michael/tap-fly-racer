using UnityEngine;

namespace DragFlyRacer.Monetization
{
	public static class MonetizationServiceLocator
	{
		private static IMonetizationService _svc;
		public static IMonetizationService Get()
		{
			if (_svc != null) return _svc;
			var cfg = Resources.Load<MonetizationConfig>("MonetizationConfig");
			bool useMock = cfg == null || cfg.forceMock;
			_svc = useMock ? (IMonetizationService)new MockMonetizationService() : new StubMonetizationService();
			return _svc;
		}
	}
}
