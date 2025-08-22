using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace DragFlyRacer.Game.Race
{
	public class RaceHUD : MonoBehaviour
	{
		[Header("Refs")]
		[SerializeField] private RectTransform launchMeter;
		[SerializeField] private Image launchGreenWindow;
		[SerializeField] private RectTransform afterburnerIndicator;
		[SerializeField] private GameObject afterburnerPrompt;
		[SerializeField] private Button afterburnerButton;
		[SerializeField] private RectTransform laneContainer;
		[SerializeField] private GameObject laneDotPrefab;
		[SerializeField] private GameObject finishTapeUI;
		[SerializeField] private CanvasGroup speedlines;
		[SerializeField] private TextMeshProUGUI feedbackLabel;

		private int _lanes = 3;
		private GameObject[] _laneDots;
		private int _currentLane = 0;

		public void Initialize(int lanes)
		{
			_lanes = Mathf.Max(1, lanes);
			BuildLaneDots();
			ShowFinishTape(false);
			SetSpeedlines(false);
			SetAfterburnerPrompt(false);
			if (afterburnerButton != null)
			{
				afterburnerButton.onClick.AddListener(() =>
				{
					var rc = FindObjectOfType<RaceController>();
					if (rc) rc.OnAfterburnerButton();
				});
			}
		}

		private void BuildLaneDots()
		{
			if (laneContainer == null || laneDotPrefab == null) return;
			foreach (Transform c in laneContainer) Destroy(c.gameObject);
			_laneDots = new GameObject[_lanes];
			for (int i = 0; i < _lanes; i++)
			{
				var dot = Instantiate(laneDotPrefab, laneContainer);
				_laneDots[i] = dot;
			}
			SetLane(0);
		}

		public void SetLane(int lane)
		{
			_currentLane = Mathf.Clamp(lane, 0, _lanes - 1);
			if (_laneDots == null) return;
			for (int i = 0; i < _laneDots.Length; i++)
			{
				var img = _laneDots[i].GetComponent<Image>();
				if (img != null) img.color = (i == _currentLane) ? Color.white : new Color(1f,1f,1f,0.3f);
			}
		}

		public void ShowLaunchResult(bool perfect)
		{
			if (feedbackLabel != null)
			{
				feedbackLabel.text = perfect ? "PERFECT LAUNCH" : "GOOD LAUNCH";
			}
		}

		public void ShowAfterburnerFeedback(bool perfect)
		{
			if (feedbackLabel != null)
			{
				feedbackLabel.text = perfect ? "PERFECT BOOST" : "GOOD BOOST";
			}
		}

		public void ShowOverheat()
		{
			if (feedbackLabel != null) feedbackLabel.text = "OVERHEAT";
		}

		public void ShowTrigger(string name)
		{
			if (feedbackLabel != null) feedbackLabel.text = name;
		}

		public void ShowFinishTape(bool show = true)
		{
			if (finishTapeUI != null) finishTapeUI.SetActive(show);
		}

		public void SetSpeedlines(bool on)
		{
			if (speedlines != null)
			{
				speedlines.alpha = on ? 1f : 0f;
			}
		}

		public void SetAfterburnerPrompt(bool show)
		{
			if (afterburnerPrompt != null) afterburnerPrompt.SetActive(show);
		}
	}
}
