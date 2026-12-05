using System.Collections.Generic;
using BunkerEscape.Core;
using BunkerEscape.Gameplay;
using BunkerEscape.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

namespace BunkerEscape.Editor
{
    public static class BunkerProjectBuilder
    {
        private const string SceneMenu = "Assets/Scenes/00_MainMenu.unity";
        private const string SceneIntro = "Assets/Scenes/01_IntroCutscene.unity";
        private const string SceneGameplay = "Assets/Scenes/02_BunkerGameplay.unity";
        private const string SceneEnding = "Assets/Scenes/03_MeadowEnding.unity";

        [MenuItem("BunkerEscape/Build All Scenes & Assets")]
        public static void BuildAll()
        {
            PlayerSettings.productName = "What's Left For One";
            BunkerAssetFactory.EnsureDirectories();
            BunkerAssetFactory.ImportTmpEssentialsIfMissing();

            Dictionary<string, Sprite> sprites = BunkerAssetFactory.GenerateRetroSprites();
            Dictionary<string, Material> mats = BunkerAssetFactory.CreateMaterials();

            BuildMainMenuScene(sprites, mats);
            BuildIntroCutsceneScene(sprites);
            BuildGameplayScene(sprites, mats);
            BuildMeadowEndingScene(sprites, mats);

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(SceneMenu, true),
                new EditorBuildSettingsScene(SceneIntro, true),
                new EditorBuildSettingsScene(SceneGameplay, true),
                new EditorBuildSettingsScene(SceneEnding, true)
            };

            AssetDatabase.SaveAssets();
            EditorSceneManager.OpenScene(SceneMenu, OpenSceneMode.Single);
            Debug.Log("[BunkerProjectBuilder] Successfully built all 4 scenes, materials, and uGUI screens.");
        }

        private static void BuildMainMenuScene(Dictionary<string, Sprite> sprites, Dictionary<string, Material> mats)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Render Settings: stormy twilight sky fog
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.08f, 0.11f, 0.12f, 1f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.06f, 0.08f, 0.09f, 1f);
            RenderSettings.fogDensity = 0.065f;

            // 3D Live Exterior Bunker Backdrop
            var envRoot = new GameObject("ExteriorBackdrop").transform;
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "HillsideGround";
            ground.transform.SetParent(envRoot, false);
            ground.transform.localScale = new Vector3(4f, 1f, 4f);
            ground.GetComponent<Renderer>().sharedMaterial = mats["ConcreteWet"];

            var wallLeft = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wallLeft.transform.SetParent(envRoot, false);
            wallLeft.transform.position = new Vector3(-1.96f, 1.75f, 0f);
            wallLeft.transform.localScale = new Vector3(2.8f, 3.5f, 0.6f);
            wallLeft.GetComponent<Renderer>().sharedMaterial = mats["ConcreteWet"];

            var wallRight = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wallRight.transform.SetParent(envRoot, false);
            wallRight.transform.position = new Vector3(1.96f, 1.75f, 0f);
            wallRight.transform.localScale = new Vector3(2.8f, 3.5f, 0.6f);
            wallRight.GetComponent<Renderer>().sharedMaterial = mats["ConcreteWet"];

            var header = GameObject.CreatePrimitive(PrimitiveType.Cube);
            header.transform.SetParent(envRoot, false);
            header.transform.position = new Vector3(0f, 3.06f, 0f);
            header.transform.localScale = new Vector3(2.8f, 1.15f, 0.6f);
            header.GetComponent<Renderer>().sharedMaterial = mats["ConcreteHazard"];

            var doorBacking = GameObject.CreatePrimitive(PrimitiveType.Cube);
            doorBacking.name = "ExteriorDoorBacking";
            doorBacking.transform.SetParent(envRoot, false);
            doorBacking.transform.position = new Vector3(0f, 1.35f, 0.12f);
            doorBacking.transform.localScale = new Vector3(1.36f, 2.75f, 0.15f);
            doorBacking.GetComponent<Renderer>().sharedMaterial = mats["SteelDark"];

            var mdFrame = BunkerAssetFactory.SpawnSubMesh("Assets/Models/COL_BlastDoor_Entry.fbx", "BlastDoor_Frame", envRoot, new Vector3(0f, 0f, -0.18f), Vector3.zero, mats["KitFrame"]);
            BunkerAssetFactory.PlaceBottomAt(mdFrame, 0f);
            var mdLeaf = BunkerAssetFactory.SpawnSubMesh("Assets/Models/COL_BlastDoor_Entry.fbx", "BlastDoor_Leaf", envRoot, new Vector3(0f, 0f, -0.22f), Vector3.zero, mats["KitDoor"]);
            BunkerAssetFactory.PlaceBottomAt(mdLeaf, 0.03f);
            var mdWheel = BunkerAssetFactory.SpawnSubMesh("Assets/Models/COL_BlastDoor_Entry.fbx", "BlastDoor_Wheel", envRoot, new Vector3(0f, 0f, -0.34f), Vector3.zero, mats["KitWheel"]);
            BunkerAssetFactory.AlignCenterXYTo(mdWheel, mdLeaf);
            BunkerAssetFactory.SpawnSubMesh("Assets/Models/COL_Props_Lighting.fbx", "BulkheadLight_Base", envRoot, new Vector3(0f, 2.85f, -0.35f), Vector3.zero, mats["KitLightBase"]);
            BunkerAssetFactory.SpawnSubMesh("Assets/Models/COL_Props_Lighting.fbx", "BulkheadLight_Glass", envRoot, new Vector3(0f, 2.85f, -0.38f), Vector3.zero, mats["KitLightGlass"]);

            var lightGo = new GameObject("ExteriorBulkheadLight");
            lightGo.transform.SetParent(envRoot, false);
            lightGo.transform.position = new Vector3(0f, 2.75f, -0.75f);
            var bulkheadLight = lightGo.AddComponent<Light>();
            bulkheadLight.type = LightType.Point;
            bulkheadLight.color = RetroPalette.FluorescentSick;
            bulkheadLight.intensity = 9.0f;
            bulkheadLight.range = 12f;

            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            camGo.transform.position = new Vector3(-1.35f, 1.55f, -4.4f);
            camGo.transform.rotation = Quaternion.Euler(-4f, 14f, 0f);
            var cam = camGo.AddComponent<Camera>();
            cam.fieldOfView = 45f;
            cam.backgroundColor = new Color(0.05f, 0.07f, 0.08f, 1f);
            cam.clearFlags = CameraClearFlags.SolidColor;
            camGo.AddComponent<AudioListener>();
            camGo.AddComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>().renderPostProcessing = true;

            var volGo = new GameObject("Global Volume");
            var vol = volGo.AddComponent<Volume>();
            vol.isGlobal = true;
            vol.profile = BunkerAssetFactory.CreateVolumeProfile("MainMenuVolumeProfile", false);

            // Persistent Core Root
            var flowGo = new GameObject("GameFlowManager");
            var flow = flowGo.AddComponent<GameFlowManager>();
            var so = new SerializedObject(flow);
            so.FindProperty("stormClip").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/01_storm_rain_wind.wav");
            so.FindProperty("collapseClip").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/02_dam_crack_collapse.wav");
            so.FindProperty("roarClip").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/03_tsunami_roar.wav");
            so.FindProperty("footstepsClip").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/04_footsteps_sprint.wav");
            so.FindProperty("blastSlamClip").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/05_blastdoor_slam_impact.wav");
            so.FindProperty("waterGroanClip").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/06_water_pressure_groan.wav");
            so.FindProperty("fluorescentHumClip").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/07_fluorescent_hum_alcove.wav");
            so.ApplyModifiedPropertiesWithoutUndo();

            // MainMenu Canvas (uGUI + TMP)
            Canvas canvas = BunkerAssetFactory.CreateOverlayCanvas("MainMenuCanvas", 10);
            BunkerAssetFactory.EnsureEventSystem();

            var leftScrim = BunkerAssetFactory.CreatePanel(
                canvas.transform,
                "TitleScrim",
                Color.white,
                sprites["UI_ScrimGradient"],
                new Vector2(0f, 0f),
                new Vector2(0.64f, 1f),
                Vector2.zero,
                Vector2.zero);

            BunkerAssetFactory.CreateTmp(
                leftScrim, "TitleHeading", "WHAT'S LEFT\nFOR ONE", 62f, RetroPalette.TextPrimary, TMPro.TextAlignmentOptions.Left,
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(340f, -195f), new Vector2(560f, 180f), TMPro.FontStyles.Bold);
            BunkerAssetFactory.CreateTmp(
                leftScrim, "SubTitle", "STAY DRY  •  FIND A WAY UP", 20f, RetroPalette.AccentOchre, TMPro.TextAlignmentOptions.Left,
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(340f, -315f), new Vector2(560f, 38f), TMPro.FontStyles.Bold);

            var btnPanel = BunkerAssetFactory.CreatePanel(
                leftScrim, "MenuButtonStack", Color.clear, null,
                new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(240f, -95f), new Vector2(360f, 320f));

            var playBtn = BunkerAssetFactory.CreateRetroButton(btnPanel, "PlayButton", "PLAY", sprites["UI_Panel"], new Vector2(0f, 105f), new Vector2(340f, 64f), 26f, new Color(0.26f, 0.29f, 0.21f, 1f));
            var settingsBtn = BunkerAssetFactory.CreateRetroButton(btnPanel, "SettingsButton", "SETTINGS", sprites["UI_Panel"], new Vector2(0f, 25f), new Vector2(340f, 58f), 22f);
            var controlsBtn = BunkerAssetFactory.CreateRetroButton(btnPanel, "ControlsButton", "CONTROLS", sprites["UI_Panel"], new Vector2(0f, -50f), new Vector2(340f, 58f), 22f);
            var quitBtn = BunkerAssetFactory.CreateRetroButton(btnPanel, "QuitButton", "QUIT", sprites["UI_Panel"], new Vector2(0f, -125f), new Vector2(340f, 58f), 22f, new Color(0.24f, 0.13f, 0.13f, 1f));

            // Quit Confirmation Modal
            var quitModal = BunkerAssetFactory.CreatePanel(canvas.transform, "QuitConfirmModal", RetroPalette.ScrimDark, sprites["UI_Flat"], Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            quitModal.GetComponent<UnityEngine.UI.Image>().raycastTarget = true;
            var qBox = BunkerAssetFactory.CreatePanel(quitModal, "Box", RetroPalette.PanelDark, sprites["UI_Panel"], new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(560f, 280f));
            BunkerAssetFactory.CreateTmp(qBox, "Prompt", "EXIT WHAT'S LEFT FOR ONE?", 28f, RetroPalette.TextPrimary, TMPro.TextAlignmentOptions.Center,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 45f), new Vector2(480f, 80f), TMPro.FontStyles.Bold);
            var qYes = BunkerAssetFactory.CreateRetroButton(qBox, "YesButton", "QUIT TO DESKTOP", sprites["UI_Panel"], new Vector2(-120f, -65f), new Vector2(210f, 54f), 18f, new Color(0.32f, 0.14f, 0.14f, 1f));
            var qCancel = BunkerAssetFactory.CreateRetroButton(qBox, "CancelButton", "CANCEL", sprites["UI_Panel"], new Vector2(120f, -65f), new Vector2(190f, 54f), 20f);
            quitModal.gameObject.SetActive(false);

            SettingsOverlayController settingsCtrl = BunkerAssetFactory.BuildSettingsOverlay(canvas.transform, sprites);
            ControlsOverlayController controlsCtrl = BunkerAssetFactory.BuildControlsOverlay(canvas.transform, sprites);

            var menuCtrl = canvas.gameObject.AddComponent<MainMenuController>();
            menuCtrl.Configure(btnPanel.gameObject, quitModal.gameObject, settingsCtrl, controlsCtrl, playBtn, settingsBtn, controlsBtn, quitBtn, qYes, qCancel, cam, bulkheadLight, leftScrim.gameObject);

            EditorSceneManager.SaveScene(scene, SceneMenu);
        }

        private static void BuildIntroCutsceneScene(Dictionary<string, Sprite> sprites)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = RetroPalette.FadeBlack;
            camGo.AddComponent<AudioListener>();

            Canvas canvas = BunkerAssetFactory.CreateOverlayCanvas("IntroCutsceneCanvas", 10);
            BunkerAssetFactory.EnsureEventSystem();

            var bg = BunkerAssetFactory.CreatePanel(canvas.transform, "Backdrop", Color.black, sprites["UI_Flat"], Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var rawGo = new GameObject("VideoScreen");
            rawGo.transform.SetParent(bg, false);
            var rawRt = rawGo.AddComponent<RectTransform>();
            rawRt.anchorMin = Vector2.zero;
            rawRt.anchorMax = Vector2.one;
            rawRt.offsetMin = Vector2.zero;
            rawRt.offsetMax = Vector2.zero;
            var rawImg = rawGo.AddComponent<UnityEngine.UI.RawImage>();
            rawImg.color = Color.white;
            rawImg.raycastTarget = false;

            var vp = canvas.gameObject.AddComponent<VideoPlayer>();

            // Subtle bottom-right [HOLD SPACE / ESC TO SKIP] with radial fill ring
            var skipBox = BunkerAssetFactory.CreatePanel(canvas.transform, "SkipPromptBox", new Color(0.043f, 0.051f, 0.055f, 0.72f), sprites["UI_Panel"],
                new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-200f, 54f), new Vector2(330f, 56f));
            var skipGroup = skipBox.gameObject.AddComponent<CanvasGroup>();

            var ringGo = new GameObject("SkipRadialFill");
            ringGo.transform.SetParent(skipBox, false);
            var ringRt = ringGo.AddComponent<RectTransform>();
            ringRt.anchorMin = new Vector2(0f, 0.5f);
            ringRt.anchorMax = new Vector2(0f, 0.5f);
            ringRt.anchoredPosition = new Vector2(30f, 0f);
            ringRt.sizeDelta = new Vector2(34f, 34f);
            var ringImg = ringGo.AddComponent<UnityEngine.UI.Image>();
            ringImg.sprite = sprites["UI_Ring"];
            ringImg.type = UnityEngine.UI.Image.Type.Filled;
            ringImg.fillMethod = UnityEngine.UI.Image.FillMethod.Radial360;
            ringImg.fillOrigin = (int)UnityEngine.UI.Image.Origin360.Top;
            ringImg.color = RetroPalette.AccentOchre;
            ringImg.raycastTarget = false;

            var skipLbl = BunkerAssetFactory.CreateTmp(skipBox, "SkipLabel", "HOLD SPACE / ESC TO SKIP", 18f, RetroPalette.TextPrimary, TMPro.TextAlignmentOptions.Left,
                new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(30f, 0f), new Vector2(-72f, 0f), TMPro.FontStyles.Bold);

            var ctrl = canvas.gameObject.AddComponent<IntroCutsceneController>();
            ctrl.Configure(vp, rawImg, skipGroup, ringImg, skipLbl);

            EditorSceneManager.SaveScene(scene, SceneIntro);
        }

        private static void BuildGameplayScene(Dictionary<string, Sprite> sprites, Dictionary<string, Material> mats)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.05f, 0.06f, 0.065f, 1f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.03f, 0.04f, 0.045f, 1f);
            RenderSettings.fogDensity = 0.045f;

            Canvas canvas = BunkerAssetFactory.CreateOverlayCanvas("GameplayCanvas", 20);
            BunkerAssetFactory.EnsureEventSystem();

            // 1. Gameplay HUD
            var hudRoot = BunkerAssetFactory.CreatePanel(canvas.transform, "GameplayHUD", Color.clear, null, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            hudRoot.gameObject.AddComponent<CanvasGroup>();
            var dotRt = BunkerAssetFactory.CreatePanel(hudRoot, "ReticleDot", new Color(RetroPalette.TextPrimary.r, RetroPalette.TextPrimary.g, RetroPalette.TextPrimary.b, 0.72f),
                sprites["UI_Dot"], new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(8f, 8f));
            var ringRt = BunkerAssetFactory.CreatePanel(hudRoot, "ReticleRing", RetroPalette.AccentOchre,
                sprites["UI_Ring"], new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(24f, 24f));

            var promptBox = BunkerAssetFactory.CreatePanel(hudRoot, "InteractPromptBox", new Color(0.043f, 0.051f, 0.055f, 0.85f), sprites["UI_Panel"],
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -54f), new Vector2(480f, 44f));
            var promptTxt = BunkerAssetFactory.CreateTmp(promptBox, "PromptText", "[E] INTERACT", 20f, RetroPalette.TextPrimary, TMPro.TextAlignmentOptions.Center,
                Vector2.zero, Vector2.one, Vector2.zero, new Vector2(-16f, -6f), TMPro.FontStyles.Bold);

            var subBox = BunkerAssetFactory.CreatePanel(hudRoot, "SubtitleBox", new Color(0.043f, 0.051f, 0.055f, 0.86f), sprites["UI_Panel"],
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 84f), new Vector2(980f, 88f));
            var subTxt = BunkerAssetFactory.CreateTmp(subBox, "SubtitleText", "", 22f, RetroPalette.TextPrimary, TMPro.TextAlignmentOptions.Center,
                Vector2.zero, Vector2.one, Vector2.zero, new Vector2(-32f, -12f));
            subTxt.textWrappingMode = TMPro.TextWrappingModes.Normal;

            var badgeBox = BunkerAssetFactory.CreatePanel(hudRoot, "InventoryBadge", RetroPalette.PanelDark, sprites["UI_Panel"],
                new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-175f, -44f), new Vector2(270f, 44f));
            var badgeTxt = BunkerAssetFactory.CreateTmp(badgeBox, "BadgeText", "[TAB] INVENTORY (0)", 18f, RetroPalette.AccentOchre, TMPro.TextAlignmentOptions.Center,
                Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, TMPro.FontStyles.Bold);

            var hintBox = BunkerAssetFactory.CreatePanel(hudRoot, "ControlsHintBox", new Color(0.043f, 0.051f, 0.055f, 0.78f), sprites["UI_Panel"],
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 178f), new Vector2(600f, 40f));
            BunkerAssetFactory.CreateTmp(hintBox, "HintText", "WASD MOVE   •   MOUSE LOOK   •   [E] INTERACT   •   [ESC] PAUSE", 17f, RetroPalette.TextSecondary, TMPro.TextAlignmentOptions.Center,
                Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            var hudCtrl = hudRoot.gameObject.AddComponent<GameplayHUDController>();

            // 2. Readable Flippable Multi-Page Document Overlay (no transcript toggle)
            var noteRoot = BunkerAssetFactory.CreatePanel(canvas.transform, "NoteOverlay", RetroPalette.ScrimDark, sprites["UI_Flat"], Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            noteRoot.GetComponent<UnityEngine.UI.Image>().raycastTarget = true;
            var noteBox = BunkerAssetFactory.CreatePanel(noteRoot, "NoteCard", RetroPalette.PanelDark, sprites["UI_Panel"], new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(760f, 760f));
            var noteTitle = BunkerAssetFactory.CreateTmp(noteBox, "NoteTitle", "DOCUMENT", 26f, RetroPalette.AccentOchre, TMPro.TextAlignmentOptions.Left,
                new Vector2(0f, 1f), new Vector2(0.75f, 1f), new Vector2(20f, -38f), new Vector2(-40f, 44f), TMPro.FontStyles.Bold);
            var pageIndicator = BunkerAssetFactory.CreateTmp(noteBox, "PageIndicator", "FRONT (1 / 2)", 18f, RetroPalette.TextSecondary, TMPro.TextAlignmentOptions.Right,
                new Vector2(0.65f, 1f), new Vector2(1f, 1f), new Vector2(-20f, -38f), new Vector2(-40f, 40f), TMPro.FontStyles.Bold);

            var rawNoteGo = new GameObject("NotePreviewRaw");
            rawNoteGo.transform.SetParent(noteBox, false);
            var rnRt = rawNoteGo.AddComponent<RectTransform>();
            rnRt.anchoredPosition = new Vector2(0f, 10f);
            rnRt.sizeDelta = new Vector2(520f, 520f);
            var noteRaw = rawNoteGo.AddComponent<UnityEngine.UI.RawImage>();
            noteRaw.raycastTarget = false;

            var flipBtn = BunkerAssetFactory.CreateRetroButton(noteBox, "FlipPageBtn", "[A / D] FLIP TO BACK", sprites["UI_Panel"], new Vector2(-145f, -315f), new Vector2(260f, 52f), 18f, new Color(0.24f, 0.30f, 0.21f, 1f));
            var flipBtnLbl = flipBtn.GetComponentInChildren<TMPro.TextMeshProUGUI>();
            var noteCloseBtn = BunkerAssetFactory.CreateRetroButton(noteBox, "CloseNoteBtn", "[E / ESC] CLOSE", sprites["UI_Panel"], new Vector2(155f, -315f), new Vector2(230f, 52f), 20f);
            var noteCtrl = noteRoot.gameObject.AddComponent<NoteOverlayController>();
            noteCtrl.Configure(noteTitle, pageIndicator, noteRaw, flipBtn, flipBtnLbl, noteCloseBtn);

            // 3. Inventory Overlay (seamless selection + click-to-combine)
            var invRoot = BunkerAssetFactory.CreatePanel(canvas.transform, "InventoryOverlay", RetroPalette.ScrimDark, sprites["UI_Flat"], Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            invRoot.GetComponent<UnityEngine.UI.Image>().raycastTarget = true;
            var invBox = BunkerAssetFactory.CreatePanel(invRoot, "InvPanel", RetroPalette.PanelDark, sprites["UI_Panel"], new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(840f, 650f));
            BunkerAssetFactory.CreateTmp(invBox, "InvHeader", "INVENTORY", 34f, RetroPalette.AccentOchre, TMPro.TextAlignmentOptions.Left,
                new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -38f), new Vector2(-72f, 48f), TMPro.FontStyles.Bold);
            BunkerAssetFactory.CreateTmp(invBox, "InvSubHint", "Click an item to hold it. Click two compatible parts to combine.", 16.5f, RetroPalette.TextSecondary, TMPro.TextAlignmentOptions.Left,
                new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -76f), new Vector2(-72f, 32f));

            var slotBtns = new UnityEngine.UI.Button[6];
            var slotLbls = new TMPro.TextMeshProUGUI[6];
            var slotIcons = new UnityEngine.UI.Image[6];
            var slotBorders = new UnityEngine.UI.Image[6];
            for (int i = 0; i < 6; i++)
            {
                int col = i % 3;
                int row = i / 3;
                float x = -256f + col * 256f;
                float y = 115f - row * 134f;
                var b = BunkerAssetFactory.CreateRetroButton(invBox, $"ItemSlot_{i}", "", sprites["UI_Panel"], new Vector2(x, y), new Vector2(236f, 116f), 15f);
                var iconRt = BunkerAssetFactory.CreatePanel(b.transform, "Icon", Color.white, sprites["Icon_RedFuse"], new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(38f, 0f), new Vector2(54f, 54f));
                slotIcons[i] = iconRt.GetComponent<UnityEngine.UI.Image>();
                slotLbls[i] = BunkerAssetFactory.CreateTmp(b.transform, "Name", "EMPTY", 15.5f, RetroPalette.TextMuted, TMPro.TextAlignmentOptions.Left,
                    new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(36f, 0f), new Vector2(-88f, -14f), TMPro.FontStyles.Bold);
                slotLbls[i].textWrappingMode = TMPro.TextWrappingModes.Normal;
                var borderRt = BunkerAssetFactory.CreatePanel(b.transform, "SelectedBorder", Color.white, sprites["UI_YellowBorder"], Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
                borderRt.gameObject.SetActive(false);
                slotBorders[i] = borderRt.GetComponent<UnityEngine.UI.Image>();
                slotBtns[i] = b;
            }

            var descBox = BunkerAssetFactory.CreatePanel(invBox, "DescBox", RetroPalette.PanelMid, sprites["UI_Panel"], new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -158f), new Vector2(748f, 152f));
            var itemTitleTmp = BunkerAssetFactory.CreateTmp(descBox, "ItemTitle", "NO ITEM SELECTED", 19f, RetroPalette.AccentOchre, TMPro.TextAlignmentOptions.TopLeft,
                Vector2.zero, Vector2.one, new Vector2(0f, -10f), new Vector2(-28f, -20f), TMPro.FontStyles.Bold);
            var itemDescTmp = BunkerAssetFactory.CreateTmp(descBox, "ItemDesc", "", 15f, RetroPalette.TextPrimary, TMPro.TextAlignmentOptions.TopLeft,
                Vector2.zero, Vector2.one, new Vector2(-94f, -38f), new Vector2(-220f, -72f));
            itemDescTmp.textWrappingMode = TMPro.TextWrappingModes.Normal;
            itemDescTmp.overflowMode = TMPro.TextOverflowModes.Ellipsis;
            var combFeedback = BunkerAssetFactory.CreateTmp(descBox, "Feedback", "", 15.5f, RetroPalette.AccentOchre, TMPro.TextAlignmentOptions.Left,
                new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(272f, 22f), new Vector2(512f, 26f), TMPro.FontStyles.Bold);
            combFeedback.textWrappingMode = TMPro.TextWrappingModes.NoWrap;
            combFeedback.overflowMode = TMPro.TextOverflowModes.Ellipsis;
            var readDocBtn = BunkerAssetFactory.CreateRetroButton(descBox, "ReadDocBtn", "READ PAPER", sprites["UI_Panel"], new Vector2(268f, -38f), new Vector2(176f, 44f), 16f, new Color(0.24f, 0.30f, 0.21f, 1f));
            readDocBtn.gameObject.SetActive(false);

            var invCloseBtn = BunkerAssetFactory.CreateRetroButton(invBox, "CloseInvBtn", "[TAB / ESC] CLOSE", sprites["UI_Panel"], new Vector2(0f, -276f), new Vector2(280f, 50f), 20f);
            var invCtrl = invRoot.gameObject.AddComponent<InventoryUIController>();
            foreach (var kv in sprites)
            {
                if (kv.Key.StartsWith("Icon_")) invCtrl.RegisterIcon(kv.Key, kv.Value);
            }

            // 4. Dial Lock Focus Overlay (Zone 3 Security Gate Padlock)
            var dialRoot = BunkerAssetFactory.CreatePanel(canvas.transform, "DialLockOverlay", new Color(0.043f, 0.051f, 0.055f, 0.50f), sprites["UI_Flat"], Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            dialRoot.GetComponent<UnityEngine.UI.Image>().raycastTarget = true;
            var dialBox = BunkerAssetFactory.CreatePanel(dialRoot, "DialBox", RetroPalette.PanelDark, sprites["UI_Panel"], new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -150f), new Vector2(620f, 340f));
            BunkerAssetFactory.CreateTmp(dialBox, "DialHeader", "3-WHEEL PADLOCK  [A/D SELECT  •  W/S TURN]", 20f, RetroPalette.AccentOchre, TMPro.TextAlignmentOptions.Center,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -32f), new Vector2(580f, 36f), TMPro.FontStyles.Bold);
            var dTexts = new TMPro.TextMeshProUGUI[3];
            var dUps = new UnityEngine.UI.Button[3];
            var dDowns = new UnityEngine.UI.Button[3];
            for (int i = 0; i < 3; i++)
            {
                float dx = -140f + i * 140f;
                dUps[i] = BunkerAssetFactory.CreateRetroButton(dialBox, $"DrumUp_{i}", "▲", sprites["UI_Panel"], new Vector2(dx, 68f), new Vector2(90f, 44f), 22f);
                var drumBg = BunkerAssetFactory.CreatePanel(dialBox, $"DrumDigitBox_{i}", RetroPalette.PanelMid, sprites["UI_Panel"], new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(dx, 2f), new Vector2(90f, 70f));
                dTexts[i] = BunkerAssetFactory.CreateTmp(drumBg, "Digit", "0", 42f, RetroPalette.TextPrimary, TMPro.TextAlignmentOptions.Center, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, TMPro.FontStyles.Bold);
                dDowns[i] = BunkerAssetFactory.CreateRetroButton(dialBox, $"DrumDown_{i}", "▼", sprites["UI_Panel"], new Vector2(dx, -64f), new Vector2(90f, 44f), 22f);
            }
            var dialBackBtn = BunkerAssetFactory.CreateRetroButton(dialBox, "StepBackBtn", "[ESC] STEP BACK", sprites["UI_Panel"], new Vector2(0f, -132f), new Vector2(240f, 46f), 18f);
            var dialCtrl = dialRoot.gameObject.AddComponent<DialLockUIController>();
            dialCtrl.Configure(dTexts, dUps, dDowns, dialBackBtn, null);

            // 5. Pause Menu + Shared Settings/Controls Overlays
            var pauseRoot = BunkerAssetFactory.CreatePanel(canvas.transform, "PauseMenuOverlay", RetroPalette.ScrimDark, sprites["UI_Flat"], Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            pauseRoot.GetComponent<UnityEngine.UI.Image>().raycastTarget = true;
            var pauseBox = BunkerAssetFactory.CreatePanel(pauseRoot, "PauseBox", RetroPalette.PanelDark, sprites["UI_Panel"], new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(520f, 520f));
            BunkerAssetFactory.CreateTmp(pauseBox, "PauseTitle", "PAUSED", 38f, RetroPalette.AccentOchre, TMPro.TextAlignmentOptions.Center,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -44f), new Vector2(440f, 52f), TMPro.FontStyles.Bold);

            var pResume = BunkerAssetFactory.CreateRetroButton(pauseBox, "ResumeBtn", "RESUME", sprites["UI_Panel"], new Vector2(0f, 110f), new Vector2(340f, 56f), 22f, new Color(0.24f, 0.30f, 0.21f, 1f));
            var pSettings = BunkerAssetFactory.CreateRetroButton(pauseBox, "SettingsBtn", "SETTINGS", sprites["UI_Panel"], new Vector2(0f, 38f), new Vector2(340f, 52f), 20f);
            var pControls = BunkerAssetFactory.CreateRetroButton(pauseBox, "ControlsBtn", "CONTROLS", sprites["UI_Panel"], new Vector2(0f, -34f), new Vector2(340f, 52f), 20f);
            var pRestart = BunkerAssetFactory.CreateRetroButton(pauseBox, "RestartBtn", "RESTART ZONE", sprites["UI_Panel"], new Vector2(0f, -106f), new Vector2(340f, 52f), 20f);
            var pMenu = BunkerAssetFactory.CreateRetroButton(pauseBox, "MainMenuBtn", "MAIN MENU", sprites["UI_Panel"], new Vector2(0f, -178f), new Vector2(340f, 52f), 20f, new Color(0.25f, 0.14f, 0.14f, 1f));

            var pConfirm = BunkerAssetFactory.CreatePanel(pauseRoot, "PauseConfirmModal", RetroPalette.ScrimDark, sprites["UI_Flat"], Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            pConfirm.GetComponent<UnityEngine.UI.Image>().raycastTarget = true;
            var pcBox = BunkerAssetFactory.CreatePanel(pConfirm, "Box", RetroPalette.PanelDark, sprites["UI_Panel"], new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(580f, 290f));
            var pcMsg = BunkerAssetFactory.CreateTmp(pcBox, "ConfirmText", "", 24f, RetroPalette.TextPrimary, TMPro.TextAlignmentOptions.Center,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 45f), new Vector2(520f, 100f));
            var pcYes = BunkerAssetFactory.CreateRetroButton(pcBox, "YesBtn", "CONFIRM", sprites["UI_Panel"], new Vector2(-120f, -72f), new Vector2(200f, 52f), 20f, new Color(0.32f, 0.14f, 0.14f, 1f));
            var pcCancel = BunkerAssetFactory.CreateRetroButton(pcBox, "CancelBtn", "CANCEL", sprites["UI_Panel"], new Vector2(120f, -72f), new Vector2(200f, 52f), 20f);

            SettingsOverlayController pauseSettings = BunkerAssetFactory.BuildSettingsOverlay(pauseRoot, sprites);
            ControlsOverlayController pauseControls = BunkerAssetFactory.BuildControlsOverlay(pauseRoot, sprites);

            var pauseCtrl = pauseRoot.gameObject.AddComponent<PauseMenuController>();
            pauseCtrl.Configure(pauseBox.gameObject, pConfirm.gameObject, pcMsg, pauseSettings, pauseControls, pResume, pSettings, pControls, pRestart, pMenu, pcYes, pcCancel);

            // Build World & Connect Player References
            BunkerZoneBuilder.BuildGameplayWorld(mats, hudCtrl, noteCtrl, invCtrl, dialCtrl, pauseCtrl);

            var inv = Object.FindAnyObjectByType<PlayerInventory>();
            hudCtrl.Configure(inv, dotRt.GetComponent<UnityEngine.UI.Image>(), ringRt.GetComponent<UnityEngine.UI.Image>(),
                promptBox.gameObject, promptTxt, subBox.gameObject, subTxt, badgeBox.gameObject, badgeTxt, hintBox.gameObject);
            invCtrl.Configure(
                inv, hudCtrl, slotBtns, slotLbls, slotIcons, slotBorders,
                itemTitleTmp, itemDescTmp, invCloseBtn, combFeedback,
                noteCtrl, readDocBtn,
                AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Textures/Tex_Sign_PowerNotice.png"),
                AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Textures/Tex_Sign_PowerNotice_Back.png"));

            EditorSceneManager.SaveScene(scene, SceneGameplay);
        }

        private static void BuildMeadowEndingScene(Dictionary<string, Sprite> sprites, Dictionary<string, Material> mats)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.68f, 0.80f, 0.92f, 1f);
            RenderSettings.ambientEquatorColor = new Color(0.55f, 0.62f, 0.45f, 1f);
            RenderSettings.ambientGroundColor = new Color(0.25f, 0.32f, 0.18f, 1f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = new Color(0.84f, 0.89f, 0.92f, 1f);
            RenderSettings.fogStartDistance = 24f;
            RenderSettings.fogEndDistance = 85f;

            var sunGo = new GameObject("Directional Sun");
            sunGo.transform.rotation = Quaternion.Euler(28f, -35f, 0f);
            var sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1.0f, 0.94f, 0.82f, 1f);
            sun.intensity = 1.65f;
            sun.shadows = LightShadows.Soft;

            var meadow = new GameObject("MeadowWorld").transform;
            var turf = GameObject.CreatePrimitive(PrimitiveType.Plane);
            turf.name = "MeadowGround";
            turf.transform.SetParent(meadow, false);
            turf.transform.localScale = new Vector3(10f, 1f, 10f);
            turf.GetComponent<Renderer>().sharedMaterial = mats["MeadowTurf"];

            BunkerAssetFactory.PlaceBottomAt(BunkerAssetFactory.SpawnSubMesh("Assets/Models/COL_Meadow_Ending.fbx", "Meadow_HatchExitMound", meadow, new Vector3(0f, 0f, -1.5f), Vector3.zero, mats["ConcreteWet"]), -0.05f);

            // Grass & Wildflower clusters around clearing
            for (int i = 0; i < 18; i++)
            {
                float gx = -7f + (i % 6) * 2.8f;
                float gz = 2f + (i / 6) * 3.8f;
                BunkerAssetFactory.PlaceBottomAt(BunkerAssetFactory.SpawnSubMesh("Assets/Models/COL_Meadow_Ending.fbx", "Meadow_GrassCluster", meadow, new Vector3(gx, 0f, gz), new Vector3(0f, i * 37f, 0f), mats["MeadowGrass"]), 0f);
                BunkerAssetFactory.PlaceBottomAt(BunkerAssetFactory.SpawnSubMesh("Assets/Models/COL_Meadow_Ending.fbx", "Meadow_WildflowerCluster", meadow, new Vector3(gx + 0.7f, 0f, gz + 0.5f), new Vector3(0f, i * 53f, 0f), mats["MeadowFlower"]), 0f);
            }

            Vector3[] treeSpots = { new Vector3(-6.5f, 0f, 11f), new Vector3(7.2f, 0f, 12.5f), new Vector3(-4.0f, 0f, 17f), new Vector3(4.5f, 0f, 18f) };
            foreach (var tp in treeSpots)
            {
                BunkerAssetFactory.PlaceBottomAt(BunkerAssetFactory.SpawnSubMesh("Assets/Models/COL_Meadow_Ending.fbx", "Meadow_HillsideTree", meadow, tp, Vector3.zero, mats["MeadowCanopy"]), 0f);
            }

            // Uninjured Father (bandage hidden!) & Daughter waving happily ahead
            var father = BunkerAssetFactory.SpawnWholeFbx("Assets/Models/Char_Father.fbx", meadow, new Vector3(-0.65f, 0f, 8.2f), new Vector3(0f, 180f, 0f), mats["CharFather"], "Ending_Father");
            foreach (var r in father.GetComponentsInChildren<Renderer>(true))
            {
                if (r.name.Contains("Bandage")) r.gameObject.SetActive(false);
            }
            BunkerAssetFactory.PoseCharacterWaving(father.transform);
            BunkerAssetFactory.PlaceBottomAt(father, 0f);

            var daughter = BunkerAssetFactory.SpawnWholeFbx("Assets/Models/Char_Daughter.fbx", meadow, new Vector3(0.60f, 0f, 7.9f), new Vector3(0f, 180f, 0f), mats["CharDaughter"], "Ending_Daughter");
            BunkerAssetFactory.PoseCharacterWaving(daughter.transform);
            BunkerAssetFactory.PlaceBottomAt(daughter, 0f);

            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            camGo.transform.position = new Vector3(0f, 1.55f, 0.2f);
            camGo.transform.rotation = Quaternion.Euler(2f, 0f, 0f);
            var cam = camGo.AddComponent<Camera>();
            cam.fieldOfView = 48f;
            cam.backgroundColor = new Color(0.75f, 0.85f, 0.94f, 1f);
            cam.clearFlags = CameraClearFlags.SolidColor;
            camGo.AddComponent<AudioListener>();
            camGo.AddComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>().renderPostProcessing = true;

            var volGo = new GameObject("Global Volume");
            var vol = volGo.AddComponent<Volume>();
            vol.isGlobal = true;
            vol.profile = BunkerAssetFactory.CreateVolumeProfile("MeadowEndingProfile", true);

            Canvas canvas = BunkerAssetFactory.CreateOverlayCanvas("MeadowEndingCanvas", 10);
            BunkerAssetFactory.EnsureEventSystem();

            var subBox = BunkerAssetFactory.CreatePanel(canvas.transform, "ReunionSubtitleBox", new Color(0.043f, 0.051f, 0.055f, 0.78f), sprites["UI_Panel"],
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 84f), new Vector2(780f, 68f));
            var subTxt = BunkerAssetFactory.CreateTmp(subBox, "SubtitleText", "", 24f, RetroPalette.TextPrimary, TMPro.TextAlignmentOptions.Center,
                Vector2.zero, Vector2.one, Vector2.zero, new Vector2(-24f, -10f));

            var credPanel = BunkerAssetFactory.CreatePanel(canvas.transform, "CreditsCard", new Color(0.043f, 0.051f, 0.055f, 0.76f), sprites["UI_Panel"],
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -20f), new Vector2(820f, 520f));
            credPanel.gameObject.SetActive(false);
            BunkerAssetFactory.CreateTmp(credPanel, "Title", "WHAT'S LEFT FOR ONE", 44f, RetroPalette.TextPrimary, TMPro.TextAlignmentOptions.Center,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -54f), new Vector2(740f, 56f), TMPro.FontStyles.Bold);
            BunkerAssetFactory.CreateTmp(credPanel, "Epilogue", "Out into the sunlight. They were waiting on the ridge.", 22f, RetroPalette.AccentOchre, TMPro.TextAlignmentOptions.Center,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -110f), new Vector2(720f, 40f));
            var statsTxt = BunkerAssetFactory.CreateTmp(credPanel, "StatsText", "ESCAPE TIME: 00:00   |   PUZZLES SOLVED: 4 / 4", 22f, RetroPalette.TextPrimary, TMPro.TextAlignmentOptions.Center,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 35f), new Vector2(720f, 48f), TMPro.FontStyles.Bold);
            BunkerAssetFactory.CreateTmp(credPanel, "Credits", "Created for Computer Graphics ALP\nRetro Psychological Escape Narrative  •  Unity URP", 19f, RetroPalette.TextSecondary, TMPro.TextAlignmentOptions.Center,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -38f), new Vector2(720f, 80f));

            var menuBtn = BunkerAssetFactory.CreateRetroButton(credPanel, "MainMenuBtn", "RETURN TO MAIN MENU", sprites["UI_Panel"], new Vector2(-235f, -170f), new Vector2(240f, 54f), 17f);
            var replayBtn = BunkerAssetFactory.CreateRetroButton(credPanel, "PlayAgainBtn", "PLAY AGAIN", sprites["UI_Panel"], new Vector2(10f, -170f), new Vector2(210f, 54f), 19f, new Color(0.24f, 0.30f, 0.21f, 1f));
            var quitBtn = BunkerAssetFactory.CreateRetroButton(credPanel, "QuitBtn", "QUIT", sprites["UI_Panel"], new Vector2(235f, -170f), new Vector2(170f, 54f), 19f, new Color(0.25f, 0.14f, 0.14f, 1f));

            var ctrl = canvas.gameObject.AddComponent<MeadowEndingController>();
            ctrl.Configure(cam, father.transform, daughter.transform, subBox.gameObject, subTxt, credPanel.gameObject, statsTxt, menuBtn, replayBtn, quitBtn);

            EditorSceneManager.SaveScene(scene, SceneEnding);
        }
    }
}
