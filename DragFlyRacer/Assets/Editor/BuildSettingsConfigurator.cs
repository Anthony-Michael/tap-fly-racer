#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

[InitializeOnLoad]
public static class BuildSettingsConfigurator
{
	static BuildSettingsConfigurator()
	{
		EditorApplication.update -= Apply;
		EditorApplication.update += Apply;
	}

	private static void Apply()
	{
		EditorApplication.update -= Apply;
		// Scripting backends
		PlayerSettings.SetScriptingBackend(BuildTargetGroup.Standalone, ScriptingImplementation.IL2CPP);
		PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
		PlayerSettings.SetScriptingBackend(BuildTargetGroup.iOS, ScriptingImplementation.IL2CPP);

		// Stripping
		PlayerSettings.stripEngineCode = true;
		PlayerSettings.SetManagedStrippingLevel(BuildTargetGroup.Standalone, ManagedStrippingLevel.High);
		PlayerSettings.SetManagedStrippingLevel(BuildTargetGroup.Android, ManagedStrippingLevel.High);
		PlayerSettings.SetManagedStrippingLevel(BuildTargetGroup.iOS, ManagedStrippingLevel.High);

		// Android R8 minify
#if UNITY_ANDROID
		PlayerSettings.Android.minifyRelease = true;
		PlayerSettings.Android.minifyDebug = true;
#endif
		// iOS specific: dead code stripping is covered by managed/engine strip; bitcode disabled is default in recent Unity, ensure Xcode later if needed.
	}
}
#endif
