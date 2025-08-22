using UnityEngine;

namespace DragFlyRacer.Monetization
{
	[CreateAssetMenu(menuName = "DragFlyRacer/MonetizationConfig", fileName = "MonetizationConfig")]
	public class MonetizationConfig : ScriptableObject
	{
		public bool forceMock = true;
	}
}
