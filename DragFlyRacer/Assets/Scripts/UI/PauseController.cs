using UnityEngine;
using UnityEngine.UI;
using DragFlyRacer.Core;

namespace DragFlyRacer.UI
{
	public class PauseController : MonoBehaviour
	{
		[SerializeField] private GameObject panel;
		[SerializeField] private Button resumeButton;
		[SerializeField] private Button quitButton;

		private void Awake()
		{
			Hide();
			if (resumeButton) resumeButton.onClick.AddListener(Resume);
			if (quitButton) quitButton.onClick.AddListener(QuitToMenu);
		}

		public void Toggle()
		{
			if (panel == null) return;
			bool toShow = !panel.activeSelf;
			panel.SetActive(toShow);
			Time.timeScale = toShow ? 0f : 1f;
		}

		public void Hide()
		{
			if (panel) panel.SetActive(false);
			Time.timeScale = 1f;
		}

		private void Resume() { Hide(); }
		private void QuitToMenu() { Time.timeScale = 1f; SceneLoader.Load(SceneNames.MainMenu); }
	}
}
