using System.Collections.Generic;
using UnityEngine;

namespace DragFlyRacer.Game.Events
{
	[CreateAssetMenu(menuName = "DragFlyRacer/EventPlaylist", fileName = "EventPlaylist")]
	public class EventPlaylist : ScriptableObject
	{
		public List<string> trackIds = new List<string>();
	}
}
