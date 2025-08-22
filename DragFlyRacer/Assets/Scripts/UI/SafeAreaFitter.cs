using UnityEngine;

namespace DragFlyRacer.UI
{
	[ExecuteAlways]
	public class SafeAreaFitter : MonoBehaviour
	{
		[SerializeField] private RectTransform target;
		private Rect _lastSafe;
		private Vector2Int _lastScreen;

		private void OnEnable()
		{
			Apply();
		}

		private void Update()
		{
			if (Screen.safeArea != _lastSafe || _lastScreen.x != Screen.width || _lastScreen.y != Screen.height)
			{
				Apply();
			}
		}

		private void Apply()
		{
			if (target == null) target = GetComponent<RectTransform>();
			if (target == null) return;

			_lastSafe = Screen.safeArea;
			_lastScreen = new Vector2Int(Screen.width, Screen.height);

			var anchorMin = _lastSafe.position;
			var anchorMax = _lastSafe.position + _lastSafe.size;
			anchorMin.x /= Screen.width;
			anchorMin.y /= Screen.height;
			anchorMax.x /= Screen.width;
			anchorMax.y /= Screen.height;

			target.anchorMin = anchorMin;
			target.anchorMax = anchorMax;
			target.offsetMin = Vector2.zero;
			target.offsetMax = Vector2.zero;
		}
	}
}
