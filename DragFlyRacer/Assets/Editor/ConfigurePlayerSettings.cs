#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public static class ConfigurePlayerSettings
{
	static ConfigurePlayerSettings()
	{
		EditorApplication.update -= Apply;
		EditorApplication.update += Apply;
	}

	private static void Apply()
	{
		EditorApplication.update -= Apply;
		SetProductCompany();
		EnsureIcons();
	}

	private static void SetProductCompany()
	{
		PlayerSettings.companyName = "your studio";
		PlayerSettings.productName = "DragFlyRacer";
		PlayerSettings.defaultScreenWidth = 1920;
		PlayerSettings.defaultScreenHeight = 1080;
	}

	private static void EnsureIcons()
	{
		const string iconDir = "Assets/Icons";
		if (!AssetDatabase.IsValidFolder(iconDir))
		{
			AssetDatabase.CreateFolder("Assets", "Icons");
		}
		string iconPath = iconDir + "/app_icon.png";
		if (!File.Exists(iconPath))
		{
			var tex = new Texture2D(256, 256, TextureFormat.RGBA32, false);
			var col = new Color32(30, 180, 240, 255);
			var data = tex.GetRawTextureData<Color32>();
			for (int i = 0; i < data.Length; i++) data[i] = col;
			tex.Apply();
			var png = tex.EncodeToPNG();
			File.WriteAllBytes(iconPath, png);
			Object.DestroyImmediate(tex);
			AssetDatabase.ImportAsset(iconPath);
		}
		var iconTex = AssetDatabase.LoadAssetAtPath<Texture2D>(iconPath);
		if (iconTex != null)
		{
			// Assign same icon for all groups
			foreach (BuildTargetGroup g in (BuildTargetGroup[])System.Enum.GetValues(typeof(BuildTargetGroup)))
			{
				if (g == BuildTargetGroup.Unknown) continue;
				try { PlayerSettings.SetIconsForTargetGroup(g, new[] { iconTex }); } catch {}
			}
		}
	}
}
#endif
