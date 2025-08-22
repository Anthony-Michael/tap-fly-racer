#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using DragFlyRacer.Core;
using DragFlyRacer.Game.Race;
using DragFlyRacer.Game.Meta;
using DragFlyRacer.Game.AI;
using DragFlyRacer.Game.Events;
using DragFlyRacer.Monetization;
using DragFlyRacer.UI;
using DragFlyRacer.Visual;

[InitializeOnLoad]
public static class AutoProjectSetup
{
	private const string SentinelPath = "Assets/Editor/.auto_setup_done";

	static AutoProjectSetup()
	{
		EditorApplication.update -= TryRun;
		EditorApplication.update += TryRun;
	}

	private static void TryRun()
	{
		EditorApplication.update -= TryRun;
		if (File.Exists(SentinelPath)) return;

		RunSetup();
		File.WriteAllText(SentinelPath, "done");
		AssetDatabase.ImportAsset(SentinelPath);
	}

	private static void RunSetup()
	{
		EnsureInputSystemEnabled();
		EnsureFolders();
		CreateScenes();
		WireBuildSettings();
		CreateRaceHUDPrefab();
		CreateBackgroundPrefabs();
		CreateSampleTracks();
		CreateTracksResourceCopies();
		PlaceHUDInRaceScene();
		PlaceTrackLoaderInRaceScene();
		CreateStarterPlanesAndParts();
		CreateDefinitionCatalog();
		CreateAIProfilesAndCatalog();
		CreateBasicSceneUIs();
		CreateGhostPlanePrefab();
		PlaceGhostInRaceScene();
		CreateEventPlaylist();
		WireDailyRunButton();
		CreateMonetizationConfig();
		WireMonetizationButtons();
		ApplySafeAreaAndLargeHitboxes();
		CreatePauseUIInRace();
		PlaceMobileQualityOnBoot();
		BuildParallaxAndSpeedlinesInRace();
		AddQuickRaceButton();
		AddTutorialInRace();
	}

	private static void EnsureFolders()
	{
		string[] folders =
		{
			"Assets/Art",
			"Assets/Audio",
			"Assets/Prefabs",
			"Assets/Scenes",
			"Assets/Scripts/Core",
			"Assets/Scripts/Core/Input",
			"Assets/Scripts/Game",
			"Assets/Scripts/Game/Race",
			"Assets/Scripts/Game/Meta",
			"Assets/Scripts/Game/AI",
			"Assets/Scripts/UI",
			"Assets/ScriptableObjects",
			"Assets/Resources",
			"Assets/Resources/Backgrounds",
			"Assets/Resources/Definitions",
			"Assets/Resources/AI",
			"Assets/Data"
		};
		foreach (var f in folders)
		{
			if (!AssetDatabase.IsValidFolder(f))
			{
				var parent = Path.GetDirectoryName(f).Replace("\\", "/");
				var leaf = Path.GetFileName(f);
				AssetDatabase.CreateFolder(parent, leaf);
			}
		}
	}

	private static void CreateScenes()
	{
		CreateBootScene();
		CreateEmptyScene(SceneNames.MainMenu);
		CreateRaceScene();
		CreateEmptyScene(SceneNames.Garage);
		CreateEmptyScene(SceneNames.Results);
		CreateEmptyScene(SceneNames.OpponentSelect);
	}

	private static void CreateBootScene()
	{
		var path = $"Assets/Scenes/{SceneNames.Boot}.unity";
		if (File.Exists(path)) return;

		var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
		var cam = new GameObject("Main Camera");
		cam.AddComponent<Camera>();
		cam.tag = "MainCamera";

		var go = new GameObject("Bootstrapper");
		go.AddComponent<Bootstrapper>();

		EditorSceneManager.SaveScene(scene, path);
	}

	private static void CreateRaceScene()
	{
		var path = $"Assets/Scenes/{SceneNames.Race}.unity";
		if (File.Exists(path)) return;

		var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
		var cam = new GameObject("Main Camera");
		cam.AddComponent<Camera>();
		cam.tag = "MainCamera";

		var controllerGO = new GameObject("RaceController");
		controllerGO.AddComponent<RaceController>();

		EditorSceneManager.SaveScene(scene, path);
	}

	private static void CreateEmptyScene(string sceneName)
	{
		var path = $"Assets/Scenes/{sceneName}.unity";
		if (File.Exists(path)) return;

		var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
		var cam = new GameObject("Main Camera");
		cam.AddComponent<Camera>();
		cam.tag = "MainCamera";
		EditorSceneManager.SaveScene(scene, path);
	}

	private static void WireBuildSettings()
	{
		var scenes = new[]
		{
			$"Assets/Scenes/{SceneNames.Boot}.unity",
			$"Assets/Scenes/{SceneNames.MainMenu}.unity",
			$"Assets/Scenes/{SceneNames.Garage}.unity",
			$"Assets/Scenes/{SceneNames.Race}.unity",
			$"Assets/Scenes/{SceneNames.Results}.unity",
		};
		var list = new EditorBuildSettingsScene[scenes.Length];
		for (int i = 0; i < scenes.Length; i++)
		{
			list[i] = new EditorBuildSettingsScene(scenes[i], true);
		}
		EditorBuildSettings.scenes = list;
		AssetDatabase.SaveAssets();
	}

	private static void EnsureInputSystemEnabled()
	{
		SetActiveInputHandler(1, BuildTargetGroup.Standalone);
		SetActiveInputHandler(1, BuildTargetGroup.iOS);
		SetActiveInputHandler(1, BuildTargetGroup.Android);
	}

	private static void SetActiveInputHandler(int value, BuildTargetGroup group)
	{
		PlayerSettings.SetPropertyInt("activeInputHandler", value, group);
	}

	private static void CreateRaceHUDPrefab()
	{
		var prefabPath = "Assets/Prefabs/RaceHUD.prefab";
		if (File.Exists(prefabPath)) return;

		var canvasGO = new GameObject("RaceHUD");
		var canvas = canvasGO.AddComponent<Canvas>();
		canvas.renderMode = RenderMode.ScreenSpaceOverlay;
		canvasGO.AddComponent<CanvasScaler>();
		canvasGO.AddComponent<GraphicRaycaster>();

		var hud = canvasGO.AddComponent<RaceHUD>();

		var launch = new GameObject("LaunchMeter").AddComponent<RectTransform>();
		launch.SetParent(canvasGO.transform, false);
		var green = new GameObject("GreenWindow").AddComponent<Image>();
		green.color = new Color(0.2f, 1f, 0.2f, 0.4f);
		green.rectTransform.SetParent(launch, false);

		var ab = new GameObject("AfterburnerIndicator").AddComponent<RectTransform>();
		ab.SetParent(canvasGO.transform, false);
		var abPrompt = new GameObject("AfterburnerPrompt");
		abPrompt.transform.SetParent(canvasGO.transform, false);

		var btnGO = new GameObject("AfterburnerButton");
		btnGO.transform.SetParent(canvasGO.transform, false);
		var btn = btnGO.AddComponent<Button>();
		btnGO.AddComponent<Image>();

		var lanesGO = new GameObject("LaneContainer").AddComponent<RectTransform>();
		lanesGO.SetParent(canvasGO.transform, false);
		var dotPrefab = new GameObject("LaneDot");
		dotPrefab.AddComponent<Image>();

		var finish = new GameObject("FinishTape");
		finish.transform.SetParent(canvasGO.transform, false);

		var speedlines = new GameObject("Speedlines").AddComponent<CanvasGroup>();
		speedlines.transform.SetParent(canvasGO.transform, false);

		var feedback = new GameObject("Feedback").AddComponent<TMPro.TextMeshProUGUI>();
		feedback.transform.SetParent(canvasGO.transform, false);

		SerializedObject so = new SerializedObject(hud);
		so.FindProperty("launchMeter").objectReferenceValue = launch;
		so.FindProperty("launchGreenWindow").objectReferenceValue = green;
		so.FindProperty("afterburnerIndicator").objectReferenceValue = ab;
		so.FindProperty("afterburnerPrompt").objectReferenceValue = abPrompt;
		so.FindProperty("afterburnerButton").objectReferenceValue = btn;
		so.FindProperty("laneContainer").objectReferenceValue = lanesGO;
		so.FindProperty("laneDotPrefab").objectReferenceValue = dotPrefab;
		so.FindProperty("finishTapeUI").objectReferenceValue = finish;
		so.FindProperty("speedlines").objectReferenceValue = speedlines;
		so.FindProperty("feedbackLabel").objectReferenceValue = feedback;
		so.ApplyModifiedPropertiesWithoutUndo();

		var prefab = PrefabUtility.SaveAsPrefabAsset(canvasGO, prefabPath);
		Object.DestroyImmediate(canvasGO);
		AssetDatabase.SaveAssets();
	}

	private static void CreateBackgroundPrefabs()
	{
		CreateSimpleBG("Harbor");
		CreateSimpleBG("Desert");
	}

	private static void CreateSimpleBG(string name)
	{
		var path = $"Assets/Resources/Backgrounds/{name}.prefab";
		if (File.Exists(path)) return;

		var go = new GameObject(name + "BG");
		var sr = go.AddComponent<SpriteRenderer>();
		sr.color = name == "Harbor" ? new Color(0.2f,0.4f,0.8f,1f) : new Color(0.8f,0.7f,0.4f,1f);
		PrefabUtility.SaveAsPrefabAsset(go, path);
		Object.DestroyImmediate(go);
	}

	private static void CreateSampleTracks()
	{
		CreateTrack("HarborRun", "Harbor Run", 1000f, "Harbor", "HarborTheme",
			new (TrackTrigger.TriggerType,float,int,float)[] {
				(TrackTrigger.TriggerType.BoostRing, 200f, 0, 1f),
				(TrackTrigger.TriggerType.SlowCloud, 350f, 0, 0.7f),
				(TrackTrigger.TriggerType.Crosswind, 600f, 1, 1.2f),
			});
		CreateTrack("DesertWind", "Desert Wind", 1200f, "Desert", "DesertTheme",
			new (TrackTrigger.TriggerType,float,int,float)[] {
				(TrackTrigger.TriggerType.Crosswind, 250f, 1, 1.5f),
				(TrackTrigger.TriggerType.BoostRing, 500f, 1, 1.0f),
				(TrackTrigger.TriggerType.SlowCloud, 900f, 0, 0.6f),
			});
	}

	private static void CreateTrack(string id, string name, float len, string bg, string music, (TrackTrigger.TriggerType,float,int,float)[] defs)
	{
		var path = $"Assets/ScriptableObjects/{id}.asset";
		if (File.Exists(path)) return;

		var td = ScriptableObject.CreateInstance<TrackDefinition>();
		td.trackId = id;
		td.displayName = name;
		td.lengthMeters = len;
		td.backgroundId = bg;
		td.musicCue = music;
		foreach (var d in defs)
		{
			var trig = new TriggerDefinition
			{
				type = d.Item1,
				distanceMeters = d.Item2,
				laneIndex = d.Item3,
				magnitude = d.Item4
			};
			td.triggers.Add(trig);
		}
		AssetDatabase.CreateAsset(td, path);
		AssetDatabase.SaveAssets();
	}

	private static void CreateTracksResourceCopies()
	{
		if (!AssetDatabase.IsValidFolder("Assets/Resources/Tracks")) AssetDatabase.CreateFolder("Assets/Resources", "Tracks");
		CopyTrackIfExists("Assets/ScriptableObjects/HarborRun.asset", "Assets/Resources/Tracks/HarborRun.asset");
		CopyTrackIfExists("Assets/ScriptableObjects/DesertWind.asset", "Assets/Resources/Tracks/DesertWind.asset");
	}

	private static void CopyTrackIfExists(string src, string dst)
	{
		if (!File.Exists(src)) return;
		if (File.Exists(dst)) return;
		AssetDatabase.CopyAsset(src, dst);
	}

	private static void PlaceHUDInRaceScene()
	{
		var path = $"Assets/Scenes/{SceneNames.Race}.unity";
		var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
		var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/RaceHUD.prefab");
		if (prefab != null)
		{
			var existing = GameObject.FindObjectOfType<RaceHUD>();
			if (existing == null)
			{
				PrefabUtility.InstantiatePrefab(prefab, scene);
			}
		}
		EditorSceneManager.SaveScene(scene);
	}

	private static void PlaceTrackLoaderInRaceScene()
	{
		var path = $"Assets/Scenes/{SceneNames.Race}.unity";
		var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
		var loader = GameObject.FindObjectOfType<TrackLoader>();
		if (loader == null)
		{
			var go = new GameObject("TrackLoader");
			loader = go.AddComponent<TrackLoader>();
		}
		// Bind HarborRun by default
		var harbor = AssetDatabase.LoadAssetAtPath<TrackDefinition>("Assets/ScriptableObjects/HarborRun.asset");
		if (harbor != null)
		{
			SerializedObject so = new SerializedObject(loader);
			so.FindProperty("track").objectReferenceValue = harbor;
			so.ApplyModifiedPropertiesWithoutUndo();
		}
		EditorSceneManager.SaveScene(scene);
	}

	private static void CreateStarterPlanesAndParts()
	{
		// Starter planes
		CreatePlane("starter_falcon", "Starter Falcon", DragFlyRacer.Game.Meta.Rarity.Common, 55f, 0.018f, 10.5f, 0.7f, 3, 0.25f, 0.3f);
		CreatePlane("starter_coyote", "Starter Coyote", DragFlyRacer.Game.Meta.Rarity.Common, 52f, 0.017f, 9.8f, 0.72f, 3, 0.23f, 0.28f);

		// Parts level 1-3 per slot
		for (int lv = 1; lv <= 3; lv++)
		{
			CreatePart($"engine_lv{lv}", PartSlot.Engine, lv, Rarity.Common, thrustMul: 1.0f + 0.05f * lv);
			CreatePart($"aero_lv{lv}", PartSlot.Aero, lv, Rarity.Common, dragMul: 1.0f - 0.03f * lv, gripMul: 1.0f + 0.04f * lv);
			CreatePart($"fuelmix_lv{lv}", PartSlot.FuelMix, lv, Rarity.Common, abMul: 1.0f + 0.06f * lv, overheatMul: 1.0f - 0.02f * lv);
		}
	}

	private static void CreatePlane(string id, string name, Rarity rarity, float thrust, float drag, float weight, float grip, int lanes, float ab, float overheat)
	{
		var path = $"Assets/Resources/Definitions/{id}.asset";
		if (File.Exists(path)) return;
		var pd = ScriptableObject.CreateInstance<PlaneDefinition>();
		pd.planeId = id;
		pd.displayName = name;
		pd.rarity = rarity;
		pd.baseStats.thrust = thrust;
		pd.baseStats.drag = drag;
		pd.baseStats.weight = weight;
		pd.baseStats.grip = grip;
		pd.baseStats.lanes = lanes;
		pd.baseStats.afterburnerBoost = ab;
		pd.baseStats.overheatPenalty = overheat;
		AssetDatabase.CreateAsset(pd, path);
	}

	private static void CreatePart(string id, PartSlot slot, int level, Rarity rarity, float thrustMul = 1f, float dragMul = 1f, float weightMul = 1f, float gripMul = 1f, float abMul = 1f, float overheatMul = 1f)
	{
		var path = $"Assets/Resources/Definitions/{id}.asset";
		if (File.Exists(path)) return;
		var part = ScriptableObject.CreateInstance<PartDefinition>();
		part.partId = id;
		part.slot = slot;
		part.level = level;
		part.rarity = rarity;
		part.thrustMultiplier = thrustMul;
		part.dragMultiplier = dragMul;
		part.weightMultiplier = weightMul;
		part.gripMultiplier = gripMul;
		part.afterburnerBoostMultiplier = abMul;
		part.overheatPenaltyMultiplier = overheatMul;
		AssetDatabase.CreateAsset(part, path);
	}

	private static void CreateDefinitionCatalog()
	{
		var path = "Assets/Resources/Definitions/Catalog.asset";
		if (File.Exists(path)) return;
		var cat = ScriptableObject.CreateInstance<DefinitionCatalog>();
		// Load all definitions under Resources/Definitions
		var allPlanes = Resources.LoadAll<PlaneDefinition>("Definitions");
		var allParts = Resources.LoadAll<PartDefinition>("Definitions");
		cat.planes.AddRange(allPlanes);
		cat.parts.AddRange(allParts);
		AssetDatabase.CreateAsset(cat, path);
	}

	private static void CreateAIProfilesAndCatalog()
	{
		CreateAIProfile("AI_Beginner", 0.5f, 90f, 1.0f, 0.6f, 0.4f);
		CreateAIProfile("AI_Intermediate", 0.7f, 60f, 1.2f, 0.7f, 0.5f);
		CreateAIProfile("AI_Expert", 0.9f, 30f, 1.5f, 0.8f, 0.6f);

		var path = "Assets/Resources/AI/OpponentCatalog.asset";
		if (!File.Exists(path))
		{
			var cat = ScriptableObject.CreateInstance<OpponentCatalog>();
			cat.profiles.Add(Resources.Load<OpponentProfile>("AI/AI_Beginner"));
			cat.profiles.Add(Resources.Load<OpponentProfile>("AI/AI_Intermediate"));
			cat.profiles.Add(Resources.Load<OpponentProfile>("AI/AI_Expert"));
			AssetDatabase.CreateAsset(cat, path);
		}
	}

	private static void CreateAIProfile(string name, float reaction, float varianceMs, float boostWt, float avoidSlow, float avoidWind)
	{
		var path = $"Assets/Resources/AI/{name}.asset";
		if (File.Exists(path)) return;
		var p = ScriptableObject.CreateInstance<OpponentProfile>();
		p.name = name;
		p.reactionSkill = reaction;
		p.errorVarianceMs = varianceMs;
		p.prioritizeBoostWeight = boostWt;
		p.avoidSlowWeight = avoidSlow;
		p.avoidCrosswindWeight = avoidWind;
		AssetDatabase.CreateAsset(p, path);
	}

	private static void CreateBasicSceneUIs()
	{
		CreateSimpleUIInScene(SceneNames.MainMenu, new []{"PlayButton","GarageButton"});
		CreateSimpleUIInScene(SceneNames.OpponentSelect, new []{"NextOpponent","Back"});
		CreateSimpleUIInScene(SceneNames.Results, new []{"Retry","Upgrade","NextOpponent"});
		CreateSimpleUIInScene(SceneNames.Garage, new []{"Equip","Upgrade","Back"});
	}

	private static void CreateSimpleUIInScene(string sceneName, string[] buttonNames)
	{
		var path = $"Assets/Scenes/{sceneName}.unity";
		var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
		if (GameObject.FindObjectOfType<Canvas>() == null)
		{
			var canvasGO = new GameObject("Canvas");
			var canvas = canvasGO.AddComponent<Canvas>();
			canvas.renderMode = RenderMode.ScreenSpaceOverlay;
			canvasGO.AddComponent<UnityEngine.UI.CanvasScaler>();
			canvasGO.AddComponent<UnityEngine.UI.GraphicRaycaster>();
		}
		var canvasRoot = Object.FindObjectOfType<Canvas>().transform;
		foreach (var n in buttonNames)
		{
			if (GameObject.Find(n) != null) continue;
			var go = new GameObject(n);
			go.transform.SetParent(canvasRoot, false);
			var img = go.AddComponent<UnityEngine.UI.Image>();
			img.color = new Color(0.2f,0.2f,0.2f,0.8f);
			var btn = go.AddComponent<UnityEngine.UI.Button>();
		}
		EditorSceneManager.SaveScene(scene);
	}

	private static void CreateGhostPlanePrefab()
	{
		var path = "Assets/Prefabs/GhostPlane.prefab";
		if (File.Exists(path)) return;
		var go = new GameObject("GhostPlaneRoot");
		var gp = go.AddComponent<GhostPlayback>();
		var sr = new GameObject("Model").AddComponent<SpriteRenderer>();
		sr.transform.SetParent(go.transform, false);
		sr.color = new Color(1f,1f,1f,0.6f);
		go.AddComponent<LineRenderer>();
		PrefabUtility.SaveAsPrefabAsset(go, path);
		Object.DestroyImmediate(go);
	}

	private static void PlaceGhostInRaceScene()
	{
		var path = $"Assets/Scenes/{SceneNames.Race}.unity";
		var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
		if (GameObject.FindObjectOfType<GhostPlayback>() == null)
		{
			var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/GhostPlane.prefab");
			if (prefab != null)
			{
				PrefabUtility.InstantiatePrefab(prefab, scene);
			}
		}
		EditorSceneManager.SaveScene(scene);
	}

	private static void CreateEventPlaylist()
	{
		var path = "Assets/Resources/EventPlaylist.asset";
		if (File.Exists(path)) return;
		var ep = ScriptableObject.CreateInstance<EventPlaylist>();
		ep.trackIds.Add("HarborRun");
		ep.trackIds.Add("DesertWind");
		AssetDatabase.CreateAsset(ep, path);
	}

	private static void WireDailyRunButton()
	{
		var path = $"Assets/Scenes/{SceneNames.MainMenu}.unity";
		var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
		var canvas = GameObject.FindObjectOfType<Canvas>();
		if (canvas != null && GameObject.Find("DailyRunButton") == null)
		{
			var go = new GameObject("DailyRunButton");
			go.transform.SetParent(canvas.transform, false);
			go.AddComponent<UnityEngine.UI.Image>();
			go.AddComponent<UnityEngine.UI.Button>();
		}
		EditorSceneManager.SaveScene(scene);
	}

	private static void CreateMonetizationConfig()
	{
		var path = "Assets/Resources/MonetizationConfig.asset";
		if (!File.Exists(path))
		{
			var cfg = ScriptableObject.CreateInstance<MonetizationConfig>();
			AssetDatabase.CreateAsset(cfg, path);
		}
	}

	private static void WireMonetizationButtons()
	{
		// Results scene: DoubleRewardButton
		var resPath = $"Assets/Scenes/{SceneNames.Results}.unity";
		var resScene = EditorSceneManager.OpenScene(resPath, OpenSceneMode.Single);
		var resCanvas = GameObject.FindObjectOfType<Canvas>();
		if (resCanvas != null && GameObject.Find("DoubleRewardButton") == null)
		{
			var go = new GameObject("DoubleRewardButton");
			go.transform.SetParent(resCanvas.transform, false);
			go.AddComponent<UnityEngine.UI.Image>();
			go.AddComponent<UnityEngine.UI.Button>();
		}
		EditorSceneManager.SaveScene(resScene);

		// Garage scene: FreeChestButton
		var garPath = $"Assets/Scenes/{SceneNames.Garage}.unity";
		var garScene = EditorSceneManager.OpenScene(garPath, OpenSceneMode.Single);
		var garCanvas = GameObject.FindObjectOfType<Canvas>();
		if (garCanvas != null && GameObject.Find("FreeChestButton") == null)
		{
			var go = new GameObject("FreeChestButton");
			go.transform.SetParent(garCanvas.transform, false);
			go.AddComponent<UnityEngine.UI.Image>();
			go.AddComponent<UnityEngine.UI.Button>();
		}
		EditorSceneManager.SaveScene(garScene);
	}

	private static void ApplySafeAreaAndLargeHitboxes()
	{
		foreach (var sceneName in new []{ SceneNames.MainMenu, SceneNames.OpponentSelect, SceneNames.Results, SceneNames.Garage })
		{
			var path = $"Assets/Scenes/{sceneName}.unity";
			var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
			var canvas = GameObject.FindObjectOfType<Canvas>();
			if (canvas != null)
			{
				var fitter = canvas.GetComponent<SafeAreaFitter>();
				if (fitter == null) canvas.gameObject.AddComponent<SafeAreaFitter>();
				// Enlarge all Buttons
				var buttons = Object.FindObjectsOfType<UnityEngine.UI.Button>();
				foreach (var b in buttons)
				{
					var rt = b.GetComponent<RectTransform>();
					if (rt != null)
					{
						var s = rt.sizeDelta;
						s.x = Mathf.Max(s.x, 280f);
						s.y = Mathf.Max(s.y, 90f);
						rt.sizeDelta = s;
					}
				}
			}
			EditorSceneManager.SaveScene(scene);
		}
	}

	private static void CreatePauseUIInRace()
	{
		var path = $"Assets/Scenes/{SceneNames.Race}.unity";
		var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
		var existing = GameObject.FindObjectOfType<PauseController>();
		if (existing == null)
		{
			var canvas = GameObject.FindObjectOfType<Canvas>();
			if (canvas == null)
			{
				var cgo = new GameObject("Canvas");
				var c = cgo.AddComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay;
				cgo.AddComponent<UnityEngine.UI.CanvasScaler>();
				cgo.AddComponent<UnityEngine.UI.GraphicRaycaster>();
				canvas = c;
			}
			var pauseGO = new GameObject("PauseUI");
			pauseGO.transform.SetParent(canvas.transform, false);
			var panel = new GameObject("Panel"); panel.transform.SetParent(pauseGO.transform, false);
			var panelImg = panel.AddComponent<UnityEngine.UI.Image>(); panelImg.color = new Color(0f,0f,0f,0.6f);
			var resume = new GameObject("Resume"); resume.transform.SetParent(pauseGO.transform, false); resume.AddComponent<UnityEngine.UI.Image>(); var resumeBtn = resume.AddComponent<UnityEngine.UI.Button>();
			var quit = new GameObject("Quit"); quit.transform.SetParent(pauseGO.transform, false); quit.AddComponent<UnityEngine.UI.Image>(); var quitBtn = quit.AddComponent<UnityEngine.UI.Button>();
			var pc = pauseGO.AddComponent<PauseController>();
			SerializedObject so = new SerializedObject(pc);
			so.FindProperty("panel").objectReferenceValue = panel;
			so.FindProperty("resumeButton").objectReferenceValue = resumeBtn;
			so.FindProperty("quitButton").objectReferenceValue = quitBtn;
			so.ApplyModifiedPropertiesWithoutUndo();
		}
		EditorSceneManager.SaveScene(scene);
	}

	private static void PlaceMobileQualityOnBoot()
	{
		var path = $"Assets/Scenes/{SceneNames.Boot}.unity";
		var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
		var mq = GameObject.FindObjectOfType<MobileQuality>();
		if (mq == null)
		{
			new GameObject("MobileQuality").AddComponent<MobileQuality>();
		}
		EditorSceneManager.SaveScene(scene);
	}

	private static void BuildParallaxAndSpeedlinesInRace()
	{
		var path = $"Assets/Scenes/{SceneNames.Race}.unity";
		var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
		var parallax = GameObject.FindObjectOfType<ParallaxBackground>();
		if (parallax == null)
		{
			var go = new GameObject("Parallax");
			parallax = go.AddComponent<ParallaxBackground>();
		}
		var speed = GameObject.FindObjectOfType<SpeedlinesScroller>();
		if (speed == null)
		{
			var go = new GameObject("Speedlines");
			var sr = go.AddComponent<SpriteRenderer>();
			sr.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Speedlines.mat");
			if (sr.sharedMaterial == null)
			{
				var mat = new Material(Shader.Find("DragFlyRacer/SpeedlinesUnlit"));
				AssetDatabase.CreateAsset(mat, "Assets/Materials/Speedlines.mat");
				sr.sharedMaterial = mat;
			}
			speed = go.AddComponent<SpeedlinesScroller>();
		}
		EditorSceneManager.SaveScene(scene);
	}

	private static void AddQuickRaceButton()
	{
		var path = $"Assets/Scenes/{SceneNames.MainMenu}.unity";
		var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
		var canvas = GameObject.FindObjectOfType<Canvas>();
		if (canvas != null && GameObject.Find("QuickRaceButton") == null)
		{
			var go = new GameObject("QuickRaceButton");
			go.transform.SetParent(canvas.transform, false);
			go.AddComponent<UnityEngine.UI.Image>();
			go.AddComponent<UnityEngine.UI.Button>();
		}
		EditorSceneManager.SaveScene(scene);
	}

	private static void AddTutorialInRace()
	{
		var path = $"Assets/Scenes/{SceneNames.Race}.unity";
		var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
		var canvas = GameObject.FindObjectOfType<Canvas>();
		if (canvas == null)
		{
			var cgo = new GameObject("Canvas");
			var c = cgo.AddComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay;
			cgo.AddComponent<UnityEngine.UI.CanvasScaler>();
			cgo.AddComponent<UnityEngine.UI.GraphicRaycaster>();
			canvas = c;
		}
		if (GameObject.FindObjectOfType<TutorialController>() == null)
		{
			var root = new GameObject("Tutorial");
			root.transform.SetParent(canvas.transform, false);
			var panel = new GameObject("Panel").AddComponent<UnityEngine.UI.Image>(); panel.color = new Color(0f,0f,0f,0.35f); panel.rectTransform.SetParent(root.transform, false);
			var label = new GameObject("Label").AddComponent<TMPro.TextMeshProUGUI>(); label.rectTransform.SetParent(root.transform, false);
			var skip = new GameObject("Skip").AddComponent<UnityEngine.UI.Button>(); skip.gameObject.AddComponent<UnityEngine.UI.Image>(); skip.transform.SetParent(root.transform, false);
			var tut = root.AddComponent<TutorialController>();
			SerializedObject so = new SerializedObject(tut);
			so.FindProperty("panel").objectReferenceValue = panel.GetComponent<CanvasGroup>() ?? panel.gameObject.AddComponent<CanvasGroup>();
			so.FindProperty("tipLabel").objectReferenceValue = label;
			so.FindProperty("skipButton").objectReferenceValue = skip;
			so.ApplyModifiedPropertiesWithoutUndo();
		}
		EditorSceneManager.SaveScene(scene);
	}
}
#endif
