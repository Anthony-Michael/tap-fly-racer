using UnityEngine;
using UnityEngine.SceneManagement;

namespace DragFlyRacer.Core
{
	public static class SceneLoader
	{
		public static void Load(string sceneName)
		{
			SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
		}
	}
}
