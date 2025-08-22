using UnityEngine;

namespace DragFlyRacer.Visual
{
	public class ParallaxBackground : MonoBehaviour
	{
		[System.Serializable]
		public struct Layer
		{
			public Transform transform;
			public float speedScale;
		}

		[SerializeField] private Layer[] layers;
		[SerializeField] private float baseSpeed = 10f;
		[SerializeField] private float tileWidth = 20f;

		private float _currentSpeed;

		public void SetSpeed(float velocity)
		{
			_currentSpeed = velocity;
		}

		private void Update()
		{
			if (layers == null) return;
			float dx = -_currentSpeed * baseSpeed * Time.deltaTime;
			for (int i = 0; i < layers.Length; i++)
			{
				var l = layers[i];
				if (l.transform == null) continue;
				l.transform.localPosition += new Vector3(dx * l.speedScale, 0f, 0f);
				if (l.transform.localPosition.x <= -tileWidth)
				{
					var p = l.transform.localPosition; p.x += tileWidth; l.transform.localPosition = p;
				}
			}
		}
	}
}
