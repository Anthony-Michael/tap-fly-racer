using UnityEngine;using UnityEngine.UI;using DragFlyRacer.Core;

namespace DragFlyRacer.UI
{
	public class PrivacyController : MonoBehaviour
	{
		[SerializeField] private Toggle telemetryToggle;

		private void Start()
		{
			var pd = DataService.LoadOrCreate();
			if (telemetryToggle != null)
			{
				telemetryToggle.isOn = pd.telemetryOptIn;
				telemetryToggle.onValueChanged.AddListener(v => { pd.telemetryOptIn = v; DataService.Save(pd); });
			}
		}
	}
}
