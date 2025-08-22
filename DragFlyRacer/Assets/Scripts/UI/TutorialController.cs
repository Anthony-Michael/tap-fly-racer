using System.Collections;using UnityEngine;using UnityEngine.UI;using TMPro;using DragFlyRacer.Core;

namespace DragFlyRacer.UI
{
	public class TutorialController : MonoBehaviour
	{
		[SerializeField] private CanvasGroup panel;
		[SerializeField] private TextMeshProUGUI tipLabel;
		[SerializeField] private Button skipButton;
		[SerializeField] private float totalDuration = 30f;

		private bool _running;

		private void Awake()
		{
			if (skipButton) skipButton.onClick.AddListener(Skip);
		}

		private void OnEnable()
		{
			StartCoroutine(Run());
		}

		private IEnumerator Run()
		{
			_running = true;
			float endTime = Time.time + totalDuration;
			Show("Tap at green for Perfect Launch");
			yield return new WaitForSeconds(6f);
			Show("Swipe/press left/right to change lanes");
			yield return new WaitForSeconds(8f);
			Show("Tap Afterburner at high speed for bonus");
			yield return new WaitForSeconds(8f);
			Hide();
			while (Time.time < endTime && _running) yield return null;
			Hide();
		}

		public void Skip()
		{
			_running = false;
			Hide();
		}

		private void Show(string text)
		{
			if (panel) panel.alpha = 1f; if (panel) panel.blocksRaycasts = true; if (tipLabel) tipLabel.text = text;
		}
		private void Hide()
		{
			if (panel) panel.alpha = 0f; if (panel) panel.blocksRaycasts = false;
		}
	}
}
