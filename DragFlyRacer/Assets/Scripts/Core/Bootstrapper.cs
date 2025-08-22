using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DragFlyRacer.Core
{
	public class Bootstrapper : MonoBehaviour
	{
		public float waitSecondsBeforeMenu = 0.1f;

		private void Awake()
		{
			Application.targetFrameRate = 60;
			DontDestroyOnLoad(gameObject);

			InputController.Ensure();

			var data = DataService.LoadOrCreate();
			Debug.unityLogger.Log("Bootstrapper", $"Loaded player data. Coins={data.coins}, Car={data.selectedCarId}");
		}

		private void Start()
		{
			StartCoroutine(LoadMenuRoutine());
		}

		private IEnumerator LoadMenuRoutine()
		{
			if (waitSecondsBeforeMenu > 0f)
			{
				yield return new WaitForSeconds(waitSecondsBeforeMenu);
			}
			yield return SceneManager.LoadSceneAsync(SceneNames.MainMenu, LoadSceneMode.Single);
		}
	}
}
