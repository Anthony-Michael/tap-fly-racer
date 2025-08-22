using UnityEngine;
using System.Collections;

namespace DragFlyRacer.Game.Race
{
	public static class CameraShaker
	{
		public static void Shake(Camera camera, float amplitude, float duration)
		{
			if (camera == null) return;
			var shaker = camera.GetComponent<CameraShakeBehaviour>();
			if (shaker == null) shaker = camera.gameObject.AddComponent<CameraShakeBehaviour>();
			shaker.Play(amplitude, duration);
		}
	}

	public class CameraShakeBehaviour : MonoBehaviour
	{
		private float _amp;
		private float _time;
		private float _dur;
		private Vector3 _origin;

		public void Play(float amplitude, float duration)
		{
			_amp = amplitude;
			_dur = Mathf.Max(0.01f, duration);
			_time = 0f;
			_origin = transform.localPosition;
		}

		private void LateUpdate()
		{
			if (_time < _dur)
			{
				_time += Time.unscaledDeltaTime;
				float t = 1f - Mathf.Clamp01(_time / _dur);
				float offX = (Random.value - 0.5f) * 2f * _amp * t;
				float offY = (Random.value - 0.5f) * 2f * _amp * t;
				transform.localPosition = _origin + new Vector3(offX, offY, 0f);
			}
			else if (transform.localPosition != _origin)
			{
				transform.localPosition = _origin;
			}
		}
	}
}
