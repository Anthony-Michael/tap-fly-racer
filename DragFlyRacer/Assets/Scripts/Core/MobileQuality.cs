using UnityEngine;

namespace DragFlyRacer.Core
{
	public class MobileQuality : MonoBehaviour
	{
		[SerializeField] private bool applyOnAwake = true;
		[SerializeField] private int targetFps = 60;
		[SerializeField] private int vSyncCount = 0;
		[SerializeField] private int antiAliasing = 0;
		[SerializeField] private int shadowCascades = 0;
		[SerializeField] private int masterTextureLimit = 0; // 0=full res

		private void Awake()
		{
			if (applyOnAwake) Apply();
		}

		public void Apply()
		{
			Application.targetFrameRate = targetFps;
			QualitySettings.vSyncCount = vSyncCount;
			QualitySettings.antiAliasing = antiAliasing;
			QualitySettings.shadowCascades = shadowCascades;
			QualitySettings.masterTextureLimit = masterTextureLimit;
		}
	}
}
