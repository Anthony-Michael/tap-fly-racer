using System.Collections.Generic;
using UnityEngine;

namespace DragFlyRacer.Game.Meta
{
	[CreateAssetMenu(menuName = "DragFlyRacer/DefinitionCatalog", fileName = "DefinitionCatalog")]
	public class DefinitionCatalog : ScriptableObject
	{
		public List<PlaneDefinition> planes = new List<PlaneDefinition>();
		public List<PartDefinition> parts = new List<PartDefinition>();

		public Dictionary<string, PlaneDefinition> BuildPlaneLookup()
		{
			var dict = new Dictionary<string, PlaneDefinition>();
			foreach (var p in planes) if (p != null && !string.IsNullOrEmpty(p.planeId)) dict[p.planeId] = p;
			return dict;
		}

		public Dictionary<string, PartDefinition> BuildPartLookup()
		{
			var dict = new Dictionary<string, PartDefinition>();
			foreach (var p in parts) if (p != null && !string.IsNullOrEmpty(p.partId)) dict[p.partId] = p;
			return dict;
		}

#if UNITY_EDITOR
		// Editor-only helpers can be added here
#endif
	}
}
