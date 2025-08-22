#if UNITY_EDITOR
using UnityEditor;using UnityEngine;using System.IO;

public static class BuildProfiles
{
	[MenuItem("Build/Windows x64")]
	public static void BuildWindows(){ BuildPlayer(BuildTarget.StandaloneWindows64, "Builds/Windows/DragFlyRacer.exe"); }

	[MenuItem("Build/macOS Universal")]
	public static void BuildMac(){ BuildPlayer(BuildTarget.StandaloneOSX, "Builds/macOS/DragFlyRacer.app"); }

	[MenuItem("Build/Android (APK)")]
	public static void BuildAndroid(){ EditorUserBuildSettings.buildAppBundle = false; BuildPlayer(BuildTarget.Android, "Builds/Android/DragFlyRacer.apk"); }

	[MenuItem("Build/WebGL")]
	public static void BuildWebGL(){ BuildPlayer(BuildTarget.WebGL, "Builds/WebGL"); }

	private static void BuildPlayer(BuildTarget target, string location)
	{
		Directory.CreateDirectory(Path.GetDirectoryName(location));
		var scenes = EditorBuildSettings.scenes;
		BuildPipeline.BuildPlayer(scenes, location, target, BuildOptions.None);
	}
}
#endif
