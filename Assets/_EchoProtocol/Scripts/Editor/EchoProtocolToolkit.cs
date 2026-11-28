#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace EchoProtocol.Editor
{
    /// <summary>
    /// Echo Protocol Development Toolkit — an EditorWindow providing project-wide
    /// validation, level shortcuts, puzzle inspection, and scene generation tools.
    /// </summary>
    public class EchoProtocolToolkit : EditorWindow
    {
        private Vector2 _scrollPos;
        private string _validationLog = "";

        [MenuItem("Tools/Echo Protocol/Development Toolkit", priority = 200)]
        public static void ShowWindow()
        {
            var window = GetWindow<EchoProtocolToolkit>("Echo Protocol Toolkit");
            window.minSize = new Vector2(400, 500);
        }

        private void OnGUI()
        {
            _scrollPos = EditorGUILayout.BeginScrollView(_scrollPos);

            DrawHeader();
            EditorGUILayout.Space(10);
            DrawProjectStats();
            EditorGUILayout.Space(10);
            DrawLevelShortcuts();
            EditorGUILayout.Space(10);
            DrawAssetGeneration();
            EditorGUILayout.Space(10);
            DrawValidation();
            EditorGUILayout.Space(10);
            DrawSceneInspection();

            EditorGUILayout.EndScrollView();
        }

        private void DrawHeader()
        {
            var style = new GUIStyle(EditorStyles.boldLabel)
            {
                fontSize = 18,
                alignment = TextAnchor.MiddleCenter
            };
            EditorGUILayout.LabelField("⚡ Echo Protocol Development Toolkit", style, GUILayout.Height(30));
            EditorGUILayout.LabelField("Unity 6000.1.17f1 | URP | Input System", EditorStyles.centeredGreyMiniLabel);
        }

        private void DrawProjectStats()
        {
            EditorGUILayout.LabelField("Project Statistics", EditorStyles.boldLabel);
            EditorGUI.indentLevel++;

            int scripts = AssetDatabase.FindAssets("t:MonoScript", new[] { "Assets/_EchoProtocol/Scripts" }).Length;
            int prefabs = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/_EchoProtocol/Prefabs" }).Length;
            int materials = AssetDatabase.FindAssets("t:Material", new[] { "Assets/_EchoProtocol/Art/Materials" }).Length;
            int scenes = AssetDatabase.FindAssets("t:Scene", new[] { "Assets/_EchoProtocol/Scenes" }).Length;
            int tests = AssetDatabase.FindAssets("t:MonoScript", new[] { "Assets/_EchoProtocol/Tests" }).Length;

            EditorGUILayout.LabelField($"Scripts: {scripts}");
            EditorGUILayout.LabelField($"Prefabs: {prefabs}");
            EditorGUILayout.LabelField($"Materials: {materials}");
            EditorGUILayout.LabelField($"Scenes: {scenes}");
            EditorGUILayout.LabelField($"Tests: {tests}");

            EditorGUI.indentLevel--;
        }

        private void DrawLevelShortcuts()
        {
            EditorGUILayout.LabelField("Open Levels", EditorStyles.boldLabel);
            EditorGUILayout.BeginHorizontal();

            for (int i = 0; i < LevelManager.CampaignLevelCount; i++)
            {
                if (i == 5)
                {
                    EditorGUILayout.EndHorizontal();
                    EditorGUILayout.BeginHorizontal();
                }

                string sceneName = LevelManager.GetCampaignSceneName(i);
                if (GUILayout.Button($"L{i + 1}", GUILayout.Width(40)))
                {
                    string path = $"Assets/_EchoProtocol/Scenes/Levels/{sceneName}.unity";
                    if (System.IO.File.Exists(path))
                    {
                        if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                            EditorSceneManager.OpenScene(path);
                    }
                    else
                    {
                        EditorUtility.DisplayDialog("Scene Not Found",
                            $"Scene '{sceneName}' does not exist yet.\nUse 'Generate All Level Scenes' to create it.", "OK");
                    }
                }
            }

            if (GUILayout.Button("Menu", GUILayout.Width(50)))
            {
                string menuPath = "Assets/_EchoProtocol/Scenes/MainMenu/MainMenu.unity";
                if (System.IO.File.Exists(menuPath))
                {
                    if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                        EditorSceneManager.OpenScene(menuPath);
                }
            }

            EditorGUILayout.EndHorizontal();
        }

        private void DrawAssetGeneration()
        {
            EditorGUILayout.LabelField("Asset Generation", EditorStyles.boldLabel);

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Generate Materials"))
                AssetGenerator.GenerateAllAssets(forceOverwrite: false);
            if (GUILayout.Button("Generate Audio"))
                AudioGenerator.GenerateAllAudio(forceOverwrite: false);
            if (GUILayout.Button("Generate Prefabs"))
                PrefabGenerator.GenerateAllPrefabs(forceOverwrite: false);
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Setup Camera"))
                CameraSetup.SetupIsometricCamera(forceOverwriteProfile: false);
            if (GUILayout.Button("Generate UI Prefabs"))
                UIGenerator.GenerateAllUIPrefabs(forceOverwrite: false);
            if (GUILayout.Button("Generate All Levels"))
                LevelBuilder.GenerateAllLevels();
            EditorGUILayout.EndHorizontal();

            if (GUILayout.Button("Build Complete Prototype (Full Refresh)"))
            {
                LevelBuilder.BuildCompletePrototype();
            }

            if (GUILayout.Button("Generate Level Template Scene"))
            {
                LevelSceneGenerator.GenerateLevelTemplate();
            }
        }

        private void DrawValidation()
        {
            EditorGUILayout.LabelField("Validation", EditorStyles.boldLabel);

            if (GUILayout.Button("Validate Project"))
            {
                _validationLog = RunValidation();
            }

            if (!string.IsNullOrEmpty(_validationLog))
            {
                EditorGUILayout.HelpBox(_validationLog, MessageType.Info);
            }
        }

        private void DrawSceneInspection()
        {
            EditorGUILayout.LabelField("Current Scene Inspection", EditorStyles.boldLabel);

            if (GUILayout.Button("List Resettable Objects"))
            {
                var resettables = FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None)
                    .Where(mb => mb is IResettable)
                    .ToArray();

                _validationLog = $"Found {resettables.Length} IResettable objects:\n";
                foreach (var r in resettables)
                    _validationLog += $"  • {r.gameObject.name} ({r.GetType().Name})\n";
            }

            if (GUILayout.Button("Check Puzzle Connections"))
            {
                var doors = FindObjectsByType<DoorController>(FindObjectsSortMode.None);
                _validationLog = $"Found {doors.Length} DoorController(s):\n";
                foreach (var door in doors)
                {
                    var sourcesField = typeof(DoorController).GetField("activationSources",
                        System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    if (sourcesField != null)
                    {
                        var sources = sourcesField.GetValue(door) as System.Collections.IList;
                        int count = sources != null ? sources.Count : 0;
                        bool hasNull = false;
                        if (sources != null)
                            foreach (var s in sources)
                                if (s == null) hasNull = true;

                        _validationLog += $"  • {door.gameObject.name}: {count} source(s)";
                        if (hasNull) _validationLog += " ⚠️ has null references";
                        _validationLog += "\n";
                    }
                }
            }
        }

        private string RunValidation()
        {
            var log = "=== Project Validation ===\n";
            int issues = 0;

            // Check assembly definitions
            if (AssetDatabase.LoadAssetAtPath<Object>("Assets/_EchoProtocol/Scripts/EchoProtocol.asmdef") == null)
            { log += "❌ Missing runtime assembly definition\n"; issues++; }
            else { log += "✅ Runtime assembly definition exists\n"; }

            if (AssetDatabase.LoadAssetAtPath<Object>("Assets/_EchoProtocol/Scripts/Editor/EchoProtocol.Editor.asmdef") == null)
            { log += "❌ Missing editor assembly definition\n"; issues++; }
            else { log += "✅ Editor assembly definition exists\n"; }

            // Check input actions
            if (AssetDatabase.LoadAssetAtPath<Object>("Assets/_EchoProtocol/Settings/EchoProtocolActions.inputactions") == null)
            { log += "❌ Missing input actions asset\n"; issues++; }
            else { log += "✅ Input actions asset exists\n"; }

            // Check key prefabs
            string[] requiredPrefabs = { "Characters/Player", "Echoes/Echo" };
            foreach (var p in requiredPrefabs)
            {
                string path = $"Assets/_EchoProtocol/Prefabs/{p}.prefab";
                if (AssetDatabase.LoadAssetAtPath<GameObject>(path) == null)
                { log += $"⚠️ Missing prefab: {p} (run Generate Prefabs)\n"; issues++; }
                else { log += $"✅ Prefab exists: {p}\n"; }
            }

            // Check materials
            int matCount = AssetDatabase.FindAssets("t:Material", new[] { "Assets/_EchoProtocol/Art/Materials" }).Length;
            if (matCount == 0)
            { log += "⚠️ No materials found (run Generate Assets)\n"; issues++; }
            else { log += $"✅ {matCount} materials found\n"; }

            log += $"\n{(issues == 0 ? "✅ No issues found!" : $"⚠️ {issues} issue(s) found")}";
            return log;
        }
    }

    /// <summary>
    /// Generates template level scenes with floor, walls, camera, lighting, and player spawn.
    /// </summary>
    public static class LevelSceneGenerator
    {
        [MenuItem("Tools/Echo Protocol/Generate Level Template", priority = 130)]
        public static void GenerateLevelTemplate()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Camera
            CameraSetup.SetupIsometricCamera(forceOverwriteProfile: false);

            // Directional light
            var lightObj = new GameObject("Directional Light");
            var light = lightObj.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(1f, 0.97f, 0.92f, 1f);
            light.intensity = 1.2f;
            lightObj.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            light.shadows = LightShadows.Soft;

            // Floor (10x10 grid of 2x2 tiles)
            var floorParent = new GameObject("Floor");
            for (int x = -4; x <= 4; x += 2)
            {
                for (int z = -4; z <= 4; z += 2)
                {
                    var tile = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    tile.name = "FloorTile";
                    tile.transform.SetParent(floorParent.transform);
                    tile.transform.localScale = new Vector3(2f, 0.1f, 2f);
                    tile.transform.localPosition = new Vector3(x, 0f, z);
                }
            }

            // Walls
            var wallParent = new GameObject("Walls");
            CreateWall(wallParent.transform, new Vector3(0, 1.5f, -5.1f), new Vector3(10, 3, 0.2f), 0);
            CreateWall(wallParent.transform, new Vector3(0, 1.5f, 5.1f), new Vector3(10, 3, 0.2f), 0);
            CreateWall(wallParent.transform, new Vector3(-5.1f, 1.5f, 0), new Vector3(0.2f, 3, 10), 0);
            CreateWall(wallParent.transform, new Vector3(5.1f, 1.5f, 0), new Vector3(0.2f, 3, 10), 0);

            // Player spawn marker
            var spawnMarker = new GameObject("PlayerSpawn");
            spawnMarker.transform.position = new Vector3(-3f, 0.1f, -3f);

            // Systems root
            var systemsRoot = new GameObject("--- SYSTEMS ---");
            systemsRoot.AddComponent<LoopClock>();
            systemsRoot.AddComponent<TimeLoopManager>();
            systemsRoot.AddComponent<ActionRecorder>();
            systemsRoot.AddComponent<EchoManager>();

            EditorSceneManager.MarkSceneDirty(scene);
            Debug.Log("[LevelSceneGenerator] Template scene created. Save it to Assets/_EchoProtocol/Scenes/Levels/");
        }

        private static void CreateWall(Transform parent, Vector3 pos, Vector3 scale, float yRot)
        {
            var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.name = "Wall";
            wall.transform.SetParent(parent);
            wall.transform.localPosition = pos;
            wall.transform.localScale = scale;
            if (yRot != 0) wall.transform.localRotation = Quaternion.Euler(0, yRot, 0);
        }
    }
}
#endif
