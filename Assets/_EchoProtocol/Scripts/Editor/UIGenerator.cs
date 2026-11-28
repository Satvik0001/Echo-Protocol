#if UNITY_EDITOR
using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace EchoProtocol.Editor
{
    /// <summary>
    /// Editor utility to generate the 4 Echo Protocol UI Canvas prefabs
    /// (MainMenu, GameplayHUD, PauseMenu, LevelComplete) under Prefabs/UI/.
    /// </summary>
    public static class UIGenerator
    {
        private const string OutputFolder = "Assets/_EchoProtocol/Prefabs/UI";

        [MenuItem("Tools/Echo Protocol/Generate UI Prefabs", priority = 125)]
        public static void GenerateUIPrefabs()
        {
            GenerateAllUIPrefabs(forceOverwrite: false);
        }

        [MenuItem("Tools/Echo Protocol/Regenerate UI Prefabs (Overwrite)", priority = 126)]
        public static void RegenerateUIPrefabsMenu()
        {
            GenerateAllUIPrefabs(forceOverwrite: true);
        }

        /// <summary>
        /// Generates all UI prefabs. Existing prefabs are preserved unless forceOverwrite is true.
        /// </summary>
        public static void GenerateAllUIPrefabs(bool forceOverwrite = false)
        {
            EnsureFolderExists(OutputFolder);

            const string menuFileName = "MainMenuCanvas.prefab";
            bool regenerateMenu = forceOverwrite;
            if (!regenerateMenu)
            {
                var menuPrefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{OutputFolder}/{menuFileName}");
                var menu = menuPrefab != null ? menuPrefab.GetComponent<MainMenuController>() : null;
                if (menu != null)
                {
                    var buttons = new SerializedObject(menu).FindProperty("_levelButtons");
                    regenerateMenu = buttons != null && buttons.arraySize != LevelManager.CampaignLevelCount;
                }
            }

            CreateUIPrefab(menuFileName, regenerateMenu, CreateMainMenuPrefab);
            CreateUIPrefab("GameplayHUDCanvas.prefab", forceOverwrite, CreateGameplayHUDPrefab);
            CreateUIPrefab("PauseMenuCanvas.prefab", forceOverwrite, CreatePauseMenuPrefab);
            CreateUIPrefab("LevelCompleteCanvas.prefab", forceOverwrite, CreateLevelCompletePrefab);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[UIGenerator] Generated all UI Canvas prefabs in " + OutputFolder);
        }

        private static void CreateUIPrefab(string fileName, bool forceOverwrite, System.Action createAction)
        {
            string path = Path.Combine(OutputFolder, fileName).Replace("\\", "/");
            if (!forceOverwrite && AssetDatabase.LoadAssetAtPath<GameObject>(path) != null)
                return;

            createAction();
        }

        private static void EnsureFolderExists(string folderPath)
        {
            AssetGenerator.EnsureFolderExists(folderPath);
        }

        private static GameObject CreateCanvasRoot(string name, int sortingOrder = 0)
        {
            GameObject root = new GameObject(name);

            Canvas canvas = root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortingOrder;

            CanvasScaler scaler = root.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            root.AddComponent<GraphicRaycaster>();
            return root;
        }

        private static TextMeshProUGUI CreateTMP(string name, Transform parent, string text, float fontSize, Color color, TextAlignmentOptions alignment = TextAlignmentOptions.Center)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.color = color;
            tmp.alignment = alignment;

            // Assign default TMP font to avoid missing font asset
            var defaultFont = TMPro.TMP_Settings.defaultFontAsset;
            if (defaultFont == null)
                defaultFont = AssetDatabase.LoadAssetAtPath<TMPro.TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
            if (defaultFont != null)
            {
                tmp.font = defaultFont;
                tmp.fontSharedMaterial = defaultFont.material;
            }

            return tmp;
        }

        private static Button CreateButton(string name, Transform parent, string label, Vector2 anchoredPos, Vector2 size, Color? bgColor = null)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);

            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;

            Image bg = go.GetComponent<Image>();
            bg.color = bgColor ?? UITheme.GraphiteGrey;

            Button btn = go.GetComponent<Button>();
            ColorBlock cb = btn.colors;
            cb.normalColor = Color.white;
            cb.highlightedColor = new Color(0.8f, 0.95f, 1f, 1f);
            cb.pressedColor = UITheme.TemporalCyan;
            cb.selectedColor = cb.highlightedColor;
            btn.colors = cb;

            TextMeshProUGUI tmp = CreateTMP("Label", go.transform, label, UITheme.BodyFontSize, UITheme.PorcelainWhite);
            RectTransform labelRt = tmp.rectTransform;
            labelRt.anchorMin = Vector2.zero;
            labelRt.anchorMax = Vector2.one;
            labelRt.offsetMin = Vector2.zero;
            labelRt.offsetMax = Vector2.zero;

            return btn;
        }

        private static GameObject CreatePanel(string name, Transform parent, Color color)
        {
            GameObject panel = new GameObject(name, typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(parent, false);

            RectTransform rt = panel.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            Image img = panel.GetComponent<Image>();
            img.color = color;
            return panel;
        }

        private static Slider CreateLabeledSlider(string name, Transform parent, string labelText, Vector2 anchoredPos)
        {
            GameObject row = new GameObject(name + "_Row", typeof(RectTransform));
            row.transform.SetParent(parent, false);
            RectTransform rowRt = row.GetComponent<RectTransform>();
            rowRt.anchoredPosition = anchoredPos;
            rowRt.sizeDelta = new Vector2(560f, 44f);

            TextMeshProUGUI label = CreateTMP("Label", row.transform, labelText, UITheme.BodyFontSize, UITheme.PorcelainWhite, TextAlignmentOptions.Left);
            label.rectTransform.anchorMin = new Vector2(0f, 0.5f);
            label.rectTransform.anchorMax = new Vector2(0f, 0.5f);
            label.rectTransform.anchoredPosition = new Vector2(120f, 0f);
            label.rectTransform.sizeDelta = new Vector2(220f, 36f);

            GameObject sliderGo = new GameObject(name, typeof(RectTransform), typeof(Slider));
            sliderGo.transform.SetParent(row.transform, false);
            RectTransform sRt = sliderGo.GetComponent<RectTransform>();
            sRt.anchorMin = new Vector2(1f, 0.5f);
            sRt.anchorMax = new Vector2(1f, 0.5f);
            sRt.anchoredPosition = new Vector2(-150f, 0f);
            sRt.sizeDelta = new Vector2(280f, 24f);

            GameObject bgGo = new GameObject("Background", typeof(RectTransform), typeof(Image));
            bgGo.transform.SetParent(sliderGo.transform, false);
            RectTransform bgRt = bgGo.GetComponent<RectTransform>();
            bgRt.anchorMin = new Vector2(0f, 0.25f);
            bgRt.anchorMax = new Vector2(1f, 0.75f);
            bgRt.offsetMin = Vector2.zero;
            bgRt.offsetMax = Vector2.zero;
            bgGo.GetComponent<Image>().color = UITheme.GraphiteGrey;

            GameObject fillArea = new GameObject("Fill Area", typeof(RectTransform));
            fillArea.transform.SetParent(sliderGo.transform, false);
            RectTransform faRt = fillArea.GetComponent<RectTransform>();
            faRt.anchorMin = new Vector2(0f, 0.25f);
            faRt.anchorMax = new Vector2(1f, 0.75f);
            faRt.offsetMin = new Vector2(5f, 0f);
            faRt.offsetMax = new Vector2(-5f, 0f);

            GameObject fillGo = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            fillGo.transform.SetParent(fillArea.transform, false);
            RectTransform fillRt = fillGo.GetComponent<RectTransform>();
            fillRt.sizeDelta = new Vector2(10f, 0f);
            fillGo.GetComponent<Image>().color = UITheme.TemporalCyan;

            GameObject handleArea = new GameObject("Handle Slide Area", typeof(RectTransform));
            handleArea.transform.SetParent(sliderGo.transform, false);
            RectTransform haRt = handleArea.GetComponent<RectTransform>();
            haRt.anchorMin = Vector2.zero;
            haRt.anchorMax = Vector2.one;
            haRt.offsetMin = new Vector2(10f, 0f);
            haRt.offsetMax = new Vector2(-10f, 0f);

            GameObject handleGo = new GameObject("Handle", typeof(RectTransform), typeof(Image));
            handleGo.transform.SetParent(handleArea.transform, false);
            RectTransform hRt = handleGo.GetComponent<RectTransform>();
            hRt.sizeDelta = new Vector2(20f, 24f);
            Image handleImg = handleGo.GetComponent<Image>();
            handleImg.color = UITheme.PorcelainWhite;

            Slider slider = sliderGo.GetComponent<Slider>();
            slider.fillRect = fillRt;
            slider.handleRect = hRt;
            slider.targetGraphic = handleImg;
            slider.direction = Slider.Direction.LeftToRight;
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = 1f;
            return slider;
        }

        private static Toggle CreateLabeledToggle(string name, Transform parent, string labelText, Vector2 anchoredPos)
        {
            GameObject row = new GameObject(name, typeof(RectTransform), typeof(Toggle));
            row.transform.SetParent(parent, false);
            RectTransform rowRt = row.GetComponent<RectTransform>();
            rowRt.anchoredPosition = anchoredPos;
            rowRt.sizeDelta = new Vector2(560f, 40f);

            TextMeshProUGUI label = CreateTMP("Label", row.transform, labelText, UITheme.BodyFontSize, UITheme.PorcelainWhite, TextAlignmentOptions.Left);
            label.rectTransform.anchorMin = new Vector2(0f, 0.5f);
            label.rectTransform.anchorMax = new Vector2(0f, 0.5f);
            label.rectTransform.anchoredPosition = new Vector2(180f, 0f);
            label.rectTransform.sizeDelta = new Vector2(340f, 36f);

            GameObject boxGo = new GameObject("Background", typeof(RectTransform), typeof(Image));
            boxGo.transform.SetParent(row.transform, false);
            RectTransform boxRt = boxGo.GetComponent<RectTransform>();
            boxRt.anchorMin = new Vector2(1f, 0.5f);
            boxRt.anchorMax = new Vector2(1f, 0.5f);
            boxRt.anchoredPosition = new Vector2(-30f, 0f);
            boxRt.sizeDelta = new Vector2(28f, 28f);
            Image boxImg = boxGo.GetComponent<Image>();
            boxImg.color = UITheme.GraphiteGrey;

            GameObject checkGo = new GameObject("Checkmark", typeof(RectTransform), typeof(Image));
            checkGo.transform.SetParent(boxGo.transform, false);
            RectTransform chkRt = checkGo.GetComponent<RectTransform>();
            chkRt.anchorMin = Vector2.zero;
            chkRt.anchorMax = Vector2.one;
            chkRt.offsetMin = new Vector2(5f, 5f);
            chkRt.offsetMax = new Vector2(-5f, -5f);
            Image checkImg = checkGo.GetComponent<Image>();
            checkImg.color = UITheme.TemporalCyan;

            Toggle toggle = row.GetComponent<Toggle>();
            toggle.targetGraphic = boxImg;
            toggle.graphic = checkImg;
            toggle.isOn = false;
            return toggle;
        }

        private static GameObject CreateSettingsPanel(Transform parent, GameObject previousPanel)
        {
            GameObject settingsPanel = CreatePanel("SettingsPanel", parent, new Color(UITheme.DarkNavy.r, UITheme.DarkNavy.g, UITheme.DarkNavy.b, 0.96f));
            SettingsController sc = settingsPanel.AddComponent<SettingsController>();

            TextMeshProUGUI header = CreateTMP("HeaderText", settingsPanel.transform, "SETTINGS", UITheme.HeaderFontSize, UITheme.TemporalCyan);
            header.rectTransform.anchoredPosition = new Vector2(0f, 240f);
            header.rectTransform.sizeDelta = new Vector2(400f, 60f);

            Slider masterSlider = CreateLabeledSlider("MasterVolumeSlider", settingsPanel.transform, "MASTER VOLUME", new Vector2(0f, 145f));
            Slider musicSlider = CreateLabeledSlider("MusicVolumeSlider", settingsPanel.transform, "MUSIC VOLUME", new Vector2(0f, 85f));
            Slider sfxSlider = CreateLabeledSlider("SFXVolumeSlider", settingsPanel.transform, "SFX VOLUME", new Vector2(0f, 25f));

            Toggle fullscreenToggle = CreateLabeledToggle("FullscreenToggle", settingsPanel.transform, "FULLSCREEN", new Vector2(0f, -45f));
            Toggle reducedVfxToggle = CreateLabeledToggle("ReducedVFXToggle", settingsPanel.transform, "REDUCED VFX", new Vector2(0f, -100f));

            Button applyBtn = CreateButton("ApplyButton", settingsPanel.transform, "APPLY", new Vector2(-120f, -195f), new Vector2(200f, 50f), new Color(0.16f, 0.35f, 0.42f, 1f));
            Button backBtn = CreateButton("BackButton", settingsPanel.transform, "BACK", new Vector2(120f, -195f), new Vector2(200f, 50f));

            SerializedObject so = new SerializedObject(sc);
            so.FindProperty("_masterVolumeSlider").objectReferenceValue = masterSlider;
            so.FindProperty("_musicVolumeSlider").objectReferenceValue = musicSlider;
            so.FindProperty("_sfxVolumeSlider").objectReferenceValue = sfxSlider;
            so.FindProperty("_fullscreenToggle").objectReferenceValue = fullscreenToggle;
            so.FindProperty("_reducedVFXToggle").objectReferenceValue = reducedVfxToggle;
            so.FindProperty("_applyButton").objectReferenceValue = applyBtn;
            so.FindProperty("_backButton").objectReferenceValue = backBtn;
            so.FindProperty("_settingsPanel").objectReferenceValue = settingsPanel;
            so.FindProperty("_previousPanel").objectReferenceValue = previousPanel;
            so.ApplyModifiedPropertiesWithoutUndo();

            settingsPanel.SetActive(false);
            return settingsPanel;
        }

        private static void SavePrefab(GameObject root, string fileName)
        {
            string path = Path.Combine(OutputFolder, fileName).Replace("\\", "/");
            PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
        }

        // ------------------------------------------------------------------ //
        //  1. MainMenu Canvas
        // ------------------------------------------------------------------ //

        private static void CreateMainMenuPrefab()
        {
            GameObject root = CreateCanvasRoot("MainMenuCanvas", sortingOrder: 0);
            MainMenuController controller = root.AddComponent<MainMenuController>();

            GameObject mainPanel = CreatePanel("MainPanel", root.transform, new Color(UITheme.DarkNavy.r, UITheme.DarkNavy.g, UITheme.DarkNavy.b, 0.88f));

            TextMeshProUGUI title = CreateTMP("TitleText", mainPanel.transform, "ECHO PROTOCOL", UITheme.TitleFontSize, UITheme.TemporalCyan);
            title.rectTransform.anchoredPosition = new Vector2(0f, 240f);
            title.rectTransform.sizeDelta = new Vector2(900f, 100f);

            TextMeshProUGUI subtitle = CreateTMP("SubtitleText", mainPanel.transform, "YOUR PAST IS YOUR GREATEST TEAMMATE", UITheme.SmallFontSize, UITheme.PorcelainWhite);
            subtitle.rectTransform.anchoredPosition = new Vector2(0f, 175f);
            subtitle.rectTransform.sizeDelta = new Vector2(700f, 36f);

            Button playBtn = CreateButton("PlayButton", mainPanel.transform, "PLAY", new Vector2(0f, 70f), new Vector2(320f, 54f), new Color(0.16f, 0.35f, 0.42f, 1f));
            Button continueBtn = CreateButton("ContinueButton", mainPanel.transform, "CONTINUE", new Vector2(0f, 2f), new Vector2(320f, 54f));
            Button levelSelectBtn = CreateButton("LevelSelectButton", mainPanel.transform, "LEVEL SELECT", new Vector2(0f, -66f), new Vector2(320f, 54f));
            Button settingsBtn = CreateButton("SettingsButton", mainPanel.transform, "SETTINGS", new Vector2(0f, -134f), new Vector2(320f, 54f));
            Button quitBtn = CreateButton("QuitButton", mainPanel.transform, "QUIT", new Vector2(0f, -202f), new Vector2(320f, 54f));

            // Level Select Panel
            GameObject levelSelectPanel = CreatePanel("LevelSelectPanel", root.transform, new Color(UITheme.DarkNavy.r, UITheme.DarkNavy.g, UITheme.DarkNavy.b, 0.96f));
            TextMeshProUGUI lsHeader = CreateTMP("HeaderText", levelSelectPanel.transform, "SELECT CHAMBER", UITheme.HeaderFontSize, UITheme.TemporalCyan);
            lsHeader.rectTransform.anchoredPosition = new Vector2(0f, 250f);
            lsHeader.rectTransform.sizeDelta = new Vector2(600f, 60f);

            Button[] lvlBtns = new Button[LevelManager.CampaignLevelCount];
            int rows = (lvlBtns.Length + 1) / 2;
            for (int i = 0; i < lvlBtns.Length; i++)
            {
                string levelTitle = $"{i + 1:00}  {LevelManager.GetCampaignTitle(i).ToUpperInvariant()}";
                float x = i < rows ? -240f : 240f;
                float y = 145f - (i % rows) * 68f;
                lvlBtns[i] = CreateButton($"LevelButton_{i + 1}", levelSelectPanel.transform, levelTitle,
                    new Vector2(x, y), new Vector2(450f, 54f));
                var label = lvlBtns[i].GetComponentInChildren<TextMeshProUGUI>();
                label.enableAutoSizing = true;
                label.fontSizeMin = UITheme.SmallFontSize;
                label.fontSizeMax = UITheme.BodyFontSize;
                label.margin = new Vector4(12f, 0f, 12f, 0f);
            }

            Button lsBackBtn = CreateButton("BackButton", levelSelectPanel.transform, "BACK", new Vector2(0f, -230f), new Vector2(240f, 50f));
            levelSelectPanel.SetActive(false);

            // Settings Panel
            GameObject settingsPanel = CreateSettingsPanel(root.transform, mainPanel);

            SerializedObject so = new SerializedObject(controller);
            so.FindProperty("_titleText").objectReferenceValue = title;
            so.FindProperty("_playButton").objectReferenceValue = playBtn;
            so.FindProperty("_continueButton").objectReferenceValue = continueBtn;
            so.FindProperty("_levelSelectButton").objectReferenceValue = levelSelectBtn;
            so.FindProperty("_settingsButton").objectReferenceValue = settingsBtn;
            so.FindProperty("_quitButton").objectReferenceValue = quitBtn;
            so.FindProperty("_mainPanel").objectReferenceValue = mainPanel;
            so.FindProperty("_levelSelectPanel").objectReferenceValue = levelSelectPanel;
            so.FindProperty("_settingsPanel").objectReferenceValue = settingsPanel;
            so.FindProperty("_levelSelectBackButton").objectReferenceValue = lsBackBtn;

            SerializedProperty levelBtnsProp = so.FindProperty("_levelButtons");
            levelBtnsProp.arraySize = lvlBtns.Length;
            for (int i = 0; i < lvlBtns.Length; i++)
                levelBtnsProp.GetArrayElementAtIndex(i).objectReferenceValue = lvlBtns[i];

            so.ApplyModifiedPropertiesWithoutUndo();

            SavePrefab(root, "MainMenuCanvas.prefab");
        }

        // ------------------------------------------------------------------ //
        //  2. GameplayHUD Canvas
        // ------------------------------------------------------------------ //

        private static void CreateGameplayHUDPrefab()
        {
            GameObject root = CreateCanvasRoot("GameplayHUDCanvas", sortingOrder: 0);
            HUDController hud = root.AddComponent<HUDController>();
            TemporalEffectsController vfx = root.AddComponent<TemporalEffectsController>();

            // Timer (Top Center)
            TextMeshProUGUI timerText = CreateTMP("TimerText", root.transform, "00:15.0", UITheme.HeaderFontSize, UITheme.TemporalCyan);
            timerText.rectTransform.anchorMin = new Vector2(0.5f, 1f);
            timerText.rectTransform.anchorMax = new Vector2(0.5f, 1f);
            timerText.rectTransform.anchoredPosition = new Vector2(0f, -45f);
            timerText.rectTransform.sizeDelta = new Vector2(260f, 60f);

            // Loop Counter (Top Left)
            TextMeshProUGUI loopText = CreateTMP("LoopNumberText", root.transform, "LOOP 01", UITheme.BodyFontSize, UITheme.PorcelainWhite, TextAlignmentOptions.Left);
            loopText.rectTransform.anchorMin = new Vector2(0f, 1f);
            loopText.rectTransform.anchorMax = new Vector2(0f, 1f);
            loopText.rectTransform.anchoredPosition = new Vector2(145f, -40f);
            loopText.rectTransform.sizeDelta = new Vector2(240f, 40f);

            // Echo Counter (Top Left below Loop)
            TextMeshProUGUI echoText = CreateTMP("EchoCountText", root.transform, $"ECHOES LEFT: {EchoManager.AttemptEchoLimit}/{EchoManager.AttemptEchoLimit}", UITheme.BodyFontSize, UITheme.EchoViolet, TextAlignmentOptions.Left);
            echoText.rectTransform.anchorMin = new Vector2(0f, 1f);
            echoText.rectTransform.anchorMax = new Vector2(0f, 1f);
            echoText.rectTransform.anchoredPosition = new Vector2(145f, -80f);
            echoText.rectTransform.sizeDelta = new Vector2(240f, 40f);

            // Level Name & Objective (Top Right)
            TextMeshProUGUI levelNameText = CreateTMP("LevelNameText", root.transform, "Level 01", UITheme.BodyFontSize, UITheme.PorcelainWhite, TextAlignmentOptions.Right);
            levelNameText.rectTransform.anchorMin = new Vector2(1f, 1f);
            levelNameText.rectTransform.anchorMax = new Vector2(1f, 1f);
            levelNameText.rectTransform.anchoredPosition = new Vector2(-210f, -40f);
            levelNameText.rectTransform.sizeDelta = new Vector2(360f, 40f);

            TextMeshProUGUI objectiveText = CreateTMP("ObjectiveText", root.transform, "Reach the Exit Portal", UITheme.SmallFontSize, UITheme.TemporalCyan, TextAlignmentOptions.Right);
            objectiveText.rectTransform.anchorMin = new Vector2(1f, 1f);
            objectiveText.rectTransform.anchorMax = new Vector2(1f, 1f);
            objectiveText.rectTransform.anchoredPosition = new Vector2(-240f, -75f);
            objectiveText.rectTransform.sizeDelta = new Vector2(420f, 35f);

            // Control Hints (Bottom Left)
            TextMeshProUGUI resetHint = CreateTMP("ResetHintText", root.transform, $"[R] Rewind / {EchoManager.EchoLifetime:0}s Echo", UITheme.SmallFontSize, UITheme.PorcelainWhite, TextAlignmentOptions.Left);
            resetHint.rectTransform.anchorMin = new Vector2(0f, 0f);
            resetHint.rectTransform.anchorMax = new Vector2(0f, 0f);
            resetHint.rectTransform.anchoredPosition = new Vector2(145f, 65f);
            resetHint.rectTransform.sizeDelta = new Vector2(240f, 30f);

            TextMeshProUGUI restartHint = CreateTMP("RestartHintText", root.transform, "[Backspace] Restart Level", UITheme.SmallFontSize, UITheme.PorcelainWhite, TextAlignmentOptions.Left);
            restartHint.rectTransform.anchorMin = new Vector2(0f, 0f);
            restartHint.rectTransform.anchorMax = new Vector2(0f, 0f);
            restartHint.rectTransform.anchoredPosition = new Vector2(165f, 35f);
            restartHint.rectTransform.sizeDelta = new Vector2(280f, 30f);

            // Interact & Pause Hints (Bottom Right)
            TextMeshProUGUI moveInteractHint = CreateTMP("ControlsHintText", root.transform, "[WASD] Move  |  [E] Interact  |  [Esc] Pause", UITheme.SmallFontSize, UITheme.PorcelainWhite, TextAlignmentOptions.Right);
            moveInteractHint.rectTransform.anchorMin = new Vector2(1f, 0f);
            moveInteractHint.rectTransform.anchorMax = new Vector2(1f, 0f);
            moveInteractHint.rectTransform.anchoredPosition = new Vector2(-240f, 45f);
            moveInteractHint.rectTransform.sizeDelta = new Vector2(430f, 30f);

            // Timeline Visualization Bar (Bottom Center)
            GameObject timelineRoot = new GameObject("TimelineBar", typeof(RectTransform), typeof(Image));
            timelineRoot.transform.SetParent(root.transform, false);
            RectTransform barRt = timelineRoot.GetComponent<RectTransform>();
            barRt.anchorMin = new Vector2(0.5f, 0f);
            barRt.anchorMax = new Vector2(0.5f, 0f);
            barRt.anchoredPosition = new Vector2(0f, 48f);
            barRt.sizeDelta = new Vector2(600f, 16f);
            timelineRoot.GetComponent<Image>().color = new Color(UITheme.GraphiteGrey.r, UITheme.GraphiteGrey.g, UITheme.GraphiteGrey.b, 0.85f);

            GameObject progressFillGo = new GameObject("ProgressFill", typeof(RectTransform), typeof(Image));
            progressFillGo.transform.SetParent(timelineRoot.transform, false);
            RectTransform fillRt = progressFillGo.GetComponent<RectTransform>();
            fillRt.anchorMin = Vector2.zero;
            fillRt.anchorMax = Vector2.one;
            fillRt.offsetMin = new Vector2(2f, 2f);
            fillRt.offsetMax = new Vector2(-2f, -2f);
            Image fillImg = progressFillGo.GetComponent<Image>();
            fillImg.color = UITheme.TemporalCyan;
            fillImg.type = Image.Type.Filled;
            fillImg.fillMethod = Image.FillMethod.Horizontal;
            fillImg.fillOrigin = 0;

            GameObject playheadGo = new GameObject("Playhead", typeof(RectTransform), typeof(Image));
            playheadGo.transform.SetParent(timelineRoot.transform, false);
            RectTransform phRt = playheadGo.GetComponent<RectTransform>();
            phRt.anchorMin = new Vector2(0.5f, 0.5f);
            phRt.anchorMax = new Vector2(0.5f, 0.5f);
            phRt.sizeDelta = new Vector2(4f, 24f);
            playheadGo.GetComponent<Image>().color = UITheme.PorcelainWhite;

            TimelineVisualization tvis = timelineRoot.AddComponent<TimelineVisualization>();
            SerializedObject tvisSo = new SerializedObject(tvis);
            tvisSo.FindProperty("_barContainer").objectReferenceValue = barRt;
            tvisSo.FindProperty("_progressFillImage").objectReferenceValue = fillImg;
            tvisSo.FindProperty("_currentTimeIndicator").objectReferenceValue = phRt;
            tvisSo.ApplyModifiedPropertiesWithoutUndo();

            // Temporal Overlay
            GameObject overlayObj = CreatePanel("TemporalOverlay", root.transform, UITheme.TemporalCyan);
            CanvasGroup overlayCg = overlayObj.AddComponent<CanvasGroup>();
            overlayCg.alpha = 0f;
            overlayCg.blocksRaycasts = false;
            Image overlayImg = overlayObj.GetComponent<Image>();
            overlayImg.raycastTarget = false;

            SerializedObject hudSo = new SerializedObject(hud);
            hudSo.FindProperty("_timerText").objectReferenceValue = timerText;
            hudSo.FindProperty("_loopNumberText").objectReferenceValue = loopText;
            hudSo.FindProperty("_echoCountText").objectReferenceValue = echoText;
            hudSo.FindProperty("_levelNameText").objectReferenceValue = levelNameText;
            hudSo.FindProperty("_objectiveText").objectReferenceValue = objectiveText;
            hudSo.FindProperty("_resetHintText").objectReferenceValue = resetHint;
            hudSo.FindProperty("_restartHintText").objectReferenceValue = restartHint;
            hudSo.ApplyModifiedPropertiesWithoutUndo();

            SerializedObject vfxSo = new SerializedObject(vfx);
            vfxSo.FindProperty("_overlayImage").objectReferenceValue = overlayImg;
            vfxSo.FindProperty("_overlayCanvasGroup").objectReferenceValue = overlayCg;
            vfxSo.ApplyModifiedPropertiesWithoutUndo();

            SavePrefab(root, "GameplayHUDCanvas.prefab");
        }

        // ------------------------------------------------------------------ //
        //  3. PauseMenu Canvas
        // ------------------------------------------------------------------ //

        private static void CreatePauseMenuPrefab()
        {
            GameObject root = CreateCanvasRoot("PauseMenuCanvas", sortingOrder: 10);
            PauseMenuController controller = root.AddComponent<PauseMenuController>();

            GameObject panel = CreatePanel("PausePanel", root.transform, new Color(UITheme.DarkNavy.r, UITheme.DarkNavy.g, UITheme.DarkNavy.b, 0.85f));
            TextMeshProUGUI header = CreateTMP("HeaderText", panel.transform, "PAUSED", UITheme.HeaderFontSize, UITheme.TemporalCyan);
            header.rectTransform.anchoredPosition = new Vector2(0f, 180f);
            header.rectTransform.sizeDelta = new Vector2(400f, 60f);

            Button resumeBtn = CreateButton("ResumeButton", panel.transform, "RESUME", new Vector2(0f, 70f), new Vector2(280f, 50f), new Color(0.16f, 0.35f, 0.42f, 1f));
            Button restartBtn = CreateButton("RestartLevelButton", panel.transform, "RESTART LEVEL", new Vector2(0f, 0f), new Vector2(280f, 50f));
            Button settingsBtn = CreateButton("SettingsButton", panel.transform, "SETTINGS", new Vector2(0f, -70f), new Vector2(280f, 50f));
            Button mainMenuBtn = CreateButton("MainMenuButton", panel.transform, "MAIN MENU", new Vector2(0f, -140f), new Vector2(280f, 50f));

            GameObject settingsPanel = CreateSettingsPanel(root.transform, panel);

            SerializedObject so = new SerializedObject(controller);
            so.FindProperty("_pausePanel").objectReferenceValue = panel;
            so.FindProperty("_settingsPanel").objectReferenceValue = settingsPanel;
            so.FindProperty("_resumeButton").objectReferenceValue = resumeBtn;
            so.FindProperty("_restartLevelButton").objectReferenceValue = restartBtn;
            so.FindProperty("_settingsButton").objectReferenceValue = settingsBtn;
            so.FindProperty("_mainMenuButton").objectReferenceValue = mainMenuBtn;
            so.ApplyModifiedPropertiesWithoutUndo();

            SavePrefab(root, "PauseMenuCanvas.prefab");
        }

        // ------------------------------------------------------------------ //
        //  4. LevelComplete Canvas
        // ------------------------------------------------------------------ //

        private static void CreateLevelCompletePrefab()
        {
            GameObject root = CreateCanvasRoot("LevelCompleteCanvas", sortingOrder: 20);
            LevelCompleteController controller = root.AddComponent<LevelCompleteController>();

            GameObject panel = CreatePanel("LevelCompletePanel", root.transform, new Color(UITheme.DarkNavy.r, UITheme.DarkNavy.g, UITheme.DarkNavy.b, 0.90f));
            CanvasGroup cg = panel.AddComponent<CanvasGroup>();

            TextMeshProUGUI header = CreateTMP("HeaderText", panel.transform, "LEVEL COMPLETE", UITheme.HeaderFontSize, UITheme.SuccessGreen);
            header.rectTransform.anchoredPosition = new Vector2(0f, 220f);
            header.rectTransform.sizeDelta = new Vector2(520f, 60f);

            TextMeshProUGUI levelName = CreateTMP("LevelNameText", panel.transform, "Level 01", UITheme.BodyFontSize, UITheme.PorcelainWhite);
            levelName.rectTransform.anchoredPosition = new Vector2(0f, 150f);
            levelName.rectTransform.sizeDelta = new Vector2(440f, 40f);

            TextMeshProUGUI loopsUsed = CreateTMP("LoopsUsedText", panel.transform, "Loops Used: 1", UITheme.BodyFontSize, UITheme.PorcelainWhite);
            loopsUsed.rectTransform.anchoredPosition = new Vector2(0f, 95f);
            loopsUsed.rectTransform.sizeDelta = new Vector2(400f, 40f);

            TextMeshProUGUI echoesCreated = CreateTMP("EchoesCreatedText", panel.transform, "Echoes Created: 0", UITheme.BodyFontSize, UITheme.EchoViolet);
            echoesCreated.rectTransform.anchoredPosition = new Vector2(0f, 45f);
            echoesCreated.rectTransform.sizeDelta = new Vector2(400f, 40f);

            TextMeshProUGUI totalTime = CreateTMP("TotalTimeText", panel.transform, "Total Time: 00:00.0", UITheme.BodyFontSize, UITheme.TemporalCyan);
            totalTime.rectTransform.anchoredPosition = new Vector2(0f, -5f);
            totalTime.rectTransform.sizeDelta = new Vector2(400f, 40f);

            Button replayBtn = CreateButton("ReplayButton", panel.transform, "REPLAY LEVEL", new Vector2(-225f, -120f), new Vector2(205f, 50f));
            Button nextBtn = CreateButton("NextLevelButton", panel.transform, "NEXT LEVEL", new Vector2(0f, -120f), new Vector2(205f, 50f), new Color(0.16f, 0.35f, 0.42f, 1f));
            Button menuBtn = CreateButton("MainMenuButton", panel.transform, "MAIN MENU", new Vector2(225f, -120f), new Vector2(205f, 50f));

            SerializedObject so = new SerializedObject(controller);
            so.FindProperty("_panel").objectReferenceValue = panel;
            so.FindProperty("_canvasGroup").objectReferenceValue = cg;
            so.FindProperty("_levelNameText").objectReferenceValue = levelName;
            so.FindProperty("_loopsUsedText").objectReferenceValue = loopsUsed;
            so.FindProperty("_echoesCreatedText").objectReferenceValue = echoesCreated;
            so.FindProperty("_totalTimeText").objectReferenceValue = totalTime;
            so.FindProperty("_replayButton").objectReferenceValue = replayBtn;
            so.FindProperty("_nextLevelButton").objectReferenceValue = nextBtn;
            so.FindProperty("_mainMenuButton").objectReferenceValue = menuBtn;
            so.ApplyModifiedPropertiesWithoutUndo();

            SavePrefab(root, "LevelCompleteCanvas.prefab");
        }
    }
}
#endif
