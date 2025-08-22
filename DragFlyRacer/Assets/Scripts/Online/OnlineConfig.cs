using UnityEngine;

namespace DragFlyRacer.Online
{
	[CreateAssetMenu(menuName = "DragFlyRacer/OnlineConfig", fileName = "OnlineConfig")]
	public class OnlineConfig : ScriptableObject
	{
		public bool forceMockInEditor = true;
		public bool disableFirebase = true;
	}
}
