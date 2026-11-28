#if UNITY_EDITOR
using System;
using TMPro;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.InputSystem;

namespace EchoProtocol.Editor
{
    /// <summary>
    /// Generates Player, Echo, Environment, and PuzzleObject prefabs in Assets/_EchoProtocol/Prefabs/.
    /// Attaches and wires all required runtime components and materials cleanly.
    /// </summary>
    public static class PrefabGenerator
    {
        private const string CharactersFolder = "Assets/_EchoProtocol/Prefabs/Characters";
        private const string EchoesFolder = "Assets/_EchoProtocol/Prefabs/Echoes";
        private const string EnvironmentFolder = "Assets/_EchoProtocol/Prefabs/Environment";
        private const string PuzzleObjectsFolder = "Assets/_EchoProtocol/Prefabs/PuzzleObjects";
        private const string InputActionsPath = "Assets/_EchoProtocol/Settings/EchoProtocolActions.inputactions";

        [MenuItem("Tools/Echo Protocol/Generate Prefabs", priority = 110)]
        public static void GeneratePrefabsMenu()
        {
            GenerateAllPrefabs(forceOverwrite: false);
        }

        [MenuItem("Tools/Echo Protocol/Regenerate Prefabs (Overwrite)", priority = 111)]
        public static void RegeneratePrefabsMenu()
        {
            GenerateAllPrefabs(forceOverwrite: true);
        }

        /// <summary>
        /// Ensures materials exist, ensures required tags/layers exist, and generates all prefabs.
        /// Existing prefabs are preserved unless forceOverwrite is true.
        /// </summary>
        public static void GenerateAllPrefabs(bool forceOverwrite = false)
        {
            AssetGenerator.GenerateAllAssets(forceOverwrite: false);

            AssetGenerator.EnsureFolderExists("Assets/_EchoProtocol/Prefabs");
            AssetGenerator.EnsureFolderExists(CharactersFolder);
            AssetGenerator.EnsureFolderExists(EchoesFolder);
            AssetGenerator.EnsureFolderExists(EnvironmentFolder);
            AssetGenerator.EnsureFolderExists(PuzzleObjectsFolder);

            EnsureTagExists("Player");
            EnsureTagExists("Echo");
            int playerLayer = EnsureLayerExists("Player");

            int createdCount = 0;
            int skippedCount = 0;

            try
            {
                // Characters & Echoes
                Track(CreatePrefab($"{CharactersFolder}/Player.prefab", forceOverwrite, () => BuildPlayerObject(playerLayer)), ref createdCount, ref skippedCount);
                Track(CreatePrefab($"{EchoesFolder}/Echo.prefab", forceOverwrite, BuildEchoObject), ref createdCount, ref skippedCount);

                // Environment
                Track(CreatePrefab($"{EnvironmentFolder}/FloorTile.prefab", forceOverwrite, () => BuildPrimitive("FloorTile", PrimitiveType.Cube, new Vector3(2f, 0.1f, 2f), "Mat_Floor_Lab", keepCollider: true)), ref createdCount, ref skippedCount);
                Track(CreatePrefab($"{EnvironmentFolder}/WallSegment.prefab", forceOverwrite, () => BuildPrimitive("WallSegment", PrimitiveType.Cube, new Vector3(2f, 3f, 0.2f), "Mat_Wall_Lab", keepCollider: true)), ref createdCount, ref skippedCount);
                Track(CreatePrefab($"{EnvironmentFolder}/WallCorner.prefab", forceOverwrite, BuildWallCornerObject), ref createdCount, ref skippedCount);
                Track(CreatePrefab($"{EnvironmentFolder}/MetalPanel.prefab", forceOverwrite, () => BuildPrimitive("MetalPanel", PrimitiveType.Cube, new Vector3(1f, 1.5f, 0.1f), "Mat_Metal_Panel", keepCollider: true)), ref createdCount, ref skippedCount);
                Track(CreatePrefab($"{EnvironmentFolder}/Pillar.prefab", forceOverwrite, () => BuildPrimitive("Pillar", PrimitiveType.Cylinder, new Vector3(0.3f, 3f, 0.3f), "Mat_Metal_Panel", keepCollider: true)), ref createdCount, ref skippedCount);
                Track(CreatePrefab($"{EnvironmentFolder}/Railing.prefab", forceOverwrite, () => BuildPrimitive("Railing", PrimitiveType.Cube, new Vector3(2f, 0.9f, 0.08f), "Mat_Metal_Panel", keepCollider: true)), ref createdCount, ref skippedCount);

                // Puzzle Objects (with full runtime scripts & materials wired)
                Track(CreatePrefab($"{PuzzleObjectsFolder}/PressurePlate.prefab", forceOverwrite, BuildPressurePlateObject), ref createdCount, ref skippedCount);
                Track(CreatePrefab($"{PuzzleObjectsFolder}/Door.prefab", forceOverwrite, BuildDoorObject), ref createdCount, ref skippedCount);
                Track(CreatePrefab($"{PuzzleObjectsFolder}/TimedSwitch.prefab", forceOverwrite, BuildTimedSwitchObject), ref createdCount, ref skippedCount);
                Track(CreatePrefab($"{PuzzleObjectsFolder}/LaserEmitter.prefab", forceOverwrite, BuildLaserEmitterObject), ref createdCount, ref skippedCount);
                Track(CreatePrefab($"{PuzzleObjectsFolder}/MovingPlatform.prefab", forceOverwrite, BuildMovingPlatformObject), ref createdCount, ref skippedCount);
                Track(CreatePrefab($"{PuzzleObjectsFolder}/ExitPortal.prefab", forceOverwrite, BuildExitPortalObject), ref createdCount, ref skippedCount);
            }
            finally
            {
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
            }

            Debug.Log($"[PrefabGenerator] Completed. Created/Updated: {createdCount}, Skipped existing: {skippedCount}.");
        }

        private static void Track(bool created, ref int createdCount, ref int skippedCount)
        {
            if (created) createdCount++;
            else skippedCount++;
        }

        private static bool CreatePrefab(string assetPath, bool forceOverwrite, Func<GameObject> buildFunc)
        {
            if (!forceOverwrite && AssetDatabase.LoadAssetAtPath<GameObject>(assetPath) != null)
                return false;

            GameObject instance = null;
            try
            {
                instance = buildFunc();
                PrefabUtility.SaveAsPrefabAsset(instance, assetPath);
                return true;
            }
            finally
            {
                if (instance != null)
                    UnityEngine.Object.DestroyImmediate(instance);
            }
        }

        private static GameObject BuildPlayerObject(int playerLayer)
        {
            GameObject root = new GameObject("Player");
            root.tag = "Player";
            if (playerLayer >= 0)
                root.layer = playerLayer;

            CharacterController cc = root.AddComponent<CharacterController>();
            cc.height = 1.0f;
            cc.radius = 0.3f;
            cc.center = new Vector3(0f, 0.5f, 0f);

            PlayerController pc = root.AddComponent<PlayerController>();
            PlayerInteraction pi = root.AddComponent<PlayerInteraction>();
            PlayerInputHandler pih = root.AddComponent<PlayerInputHandler>();
            root.AddComponent<PlayerAnimationController>();

            InputActionAsset inputActions = AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputActionsPath);
            SerializedObject pihSo = new SerializedObject(pih);
            pihSo.FindProperty("_playerController").objectReferenceValue = pc;
            pihSo.FindProperty("_playerInteraction").objectReferenceValue = pi;
            if (inputActions != null)
                pihSo.FindProperty("_inputActions").objectReferenceValue = inputActions;
            pihSo.ApplyModifiedPropertiesWithoutUndo();

            AddEngineerModel(root, LoadMaterial("HeadworksEnamel"));

            GameObject interactionPoint = new GameObject("InteractionPoint");
            interactionPoint.transform.SetParent(root.transform, false);
            interactionPoint.transform.localPosition = new Vector3(0f, 0f, 1.2f);
            if (playerLayer >= 0)
                interactionPoint.layer = playerLayer;

            return root;
        }

        private static GameObject BuildEchoObject()
        {
            GameObject root = new GameObject("Echo");
            root.tag = "Echo";

            // Kinematic trigger collider lets Echoes activate PressurePlates without blocking the player
            CapsuleCollider triggerCollider = root.AddComponent<CapsuleCollider>();
            triggerCollider.isTrigger = true;
            triggerCollider.height = 1.0f;
            triggerCollider.radius = 0.3f;
            triggerCollider.center = new Vector3(0f, 0.5f, 0f);

            Rigidbody rb = root.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;

            root.AddComponent<EchoReplayController>();

            AddEngineerModel(root, LoadMaterial("Mat_Echo_Hologram"));

            GameObject labelObj = new GameObject("EchoNumber");
            labelObj.transform.SetParent(root.transform, false);
            labelObj.transform.localPosition = new Vector3(0f, 1.65f, 0f);
            labelObj.transform.rotation = Quaternion.Euler(40f, 45f, 0f);

            TextMeshPro tmp = labelObj.AddComponent<TextMeshPro>();
            tmp.text = "#1";
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.fontSize = 4f;
            tmp.color = new Color(0.659f, 0.475f, 1.0f, 1.0f);

            RectTransform rect = labelObj.GetComponent<RectTransform>();
            if (rect != null)
                rect.sizeDelta = new Vector2(2f, 0.6f);

            return root;
        }

        private static GameObject BuildWallCornerObject()
        {
            GameObject root = new GameObject("WallCorner");
            Material wallMat = LoadMaterial("Mat_Wall_Lab");

            GameObject sideA = GameObject.CreatePrimitive(PrimitiveType.Cube);
            sideA.name = "WallSegmentA";
            sideA.transform.SetParent(root.transform, false);
            sideA.transform.localScale = new Vector3(2f, 3f, 0.2f);
            sideA.transform.localPosition = new Vector3(0f, 0f, -0.9f);
            AssignMaterial(sideA, wallMat);

            GameObject sideB = GameObject.CreatePrimitive(PrimitiveType.Cube);
            sideB.name = "WallSegmentB";
            sideB.transform.SetParent(root.transform, false);
            sideB.transform.localScale = new Vector3(0.2f, 3f, 2f);
            sideB.transform.localPosition = new Vector3(-0.9f, 0f, 0f);
            AssignMaterial(sideB, wallMat);

            return root;
        }

        private static GameObject BuildPressurePlateObject()
        {
            Material activeMat = LoadMaterial("Mat_PressurePlate_Active");
            Material inactiveMat = LoadMaterial("Mat_PressurePlate_Inactive");

            GameObject plate = new GameObject("PressurePlate");
            BoxCollider trigger = plate.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.center = new Vector3(0f, 0.35f, 0f);
            trigger.size = new Vector3(1.5f, 0.7f, 1.5f);

            CreateVisualChild(plate.transform, "Treadle Frame", PrimitiveType.Cylinder,
                Vector3.zero, new Vector3(1.5f, .035f, 1.5f), LoadMaterial("Lab_Chassis"), -1);
            GameObject pad = CreateVisualChild(plate.transform, "PlatePad", PrimitiveType.Cylinder,
                new Vector3(0f, .09f, 0f), new Vector3(1.34f, .04f, 1.34f), inactiveMat, -1);

            PressurePlate comp = plate.AddComponent<PressurePlate>();
            SerializedObject so = new SerializedObject(comp);
            so.FindProperty("activeMaterial").objectReferenceValue = activeMat;
            so.FindProperty("inactiveMaterial").objectReferenceValue = inactiveMat;
            so.FindProperty("plateRenderer").objectReferenceValue = pad.GetComponent<MeshRenderer>();
            var stroke = so.FindProperty("_actuator");
            stroke.FindPropertyRelative("_part").objectReferenceValue = pad.transform;
            stroke.FindPropertyRelative("_travel").vector3Value = Vector3.down * .085f;
            so.ApplyModifiedPropertiesWithoutUndo();

            return plate;
        }

        private static GameObject BuildDoorObject()
        {
            // Keep root at scale (1,1,1) and stationary so the doorway safety trigger never rises above the player
            GameObject door = new GameObject("Door");

            BoxCollider safetyTrigger = door.AddComponent<BoxCollider>();
            safetyTrigger.isTrigger = true;
            safetyTrigger.center = new Vector3(0f, -0.5f, 0f);
            safetyTrigger.size = new Vector3(1.9f, 2.0f, 1.8f);

            GameObject doorPanel = BuildPrimitive("DoorPanel", PrimitiveType.Cube, new Vector3(2.05f, 3f, 0.3f), "Mat_Door", keepCollider: true);
            doorPanel.transform.SetParent(door.transform, false);
            doorPanel.transform.localPosition = Vector3.zero;

            DoorController dc = door.AddComponent<DoorController>();
            SerializedObject so = new SerializedObject(dc);
            so.FindProperty("_movingPart").objectReferenceValue = doorPanel.transform;
            so.ApplyModifiedPropertiesWithoutUndo();

            return door;
        }

        private static GameObject BuildTimedSwitchObject()
        {
            Material activeMat = LoadMaterial("Mat_Switch_Active");
            Material inactiveMat = LoadMaterial("Mat_Switch_Inactive");

            // Keep root scale (1,1,1) so Trigger and world-space CountdownText remain un-stretched
            GameObject root = new GameObject("TimedSwitch");

            BoxCollider interactTrigger = root.AddComponent<BoxCollider>();
            interactTrigger.isTrigger = true;
            interactTrigger.center = new Vector3(0f, 0.5f, 0f);
            interactTrigger.size = new Vector3(1.5f, 1.2f, 1.5f);

            BoxCollider solidBase = root.AddComponent<BoxCollider>();
            solidBase.isTrigger = false;
            solidBase.center = new Vector3(0f, 0.4f, 0f);
            solidBase.size = new Vector3(0.45f, 0.8f, 0.45f);

            GameObject pedestal = CreateVisualChild(root.transform, "Pedestal", PrimitiveType.Cube,
                new Vector3(0f, 0.4f, 0f), new Vector3(0.4f, 0.8f, 0.4f), inactiveMat, -1);

            Transform lever = new GameObject("Lever Pivot").transform;
            lever.SetParent(root.transform, false);
            lever.localPosition = new Vector3(0f, .81f, 0f);
            lever.localRotation = Quaternion.Euler(0f, 0f, 39f);
            CreateVisualChild(lever, "Lever Stem", PrimitiveType.Cube,
                new Vector3(0f, .16f, 0f), new Vector3(.075f, .34f, .085f), LoadMaterial("Lab_Trim"), -1);
            GameObject grip = CreateVisualChild(lever, "ButtonCap", PrimitiveType.Cylinder,
                new Vector3(0f, .33f, 0f), new Vector3(.15f, .16f, .15f), activeMat, -1);
            grip.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);

            GameObject labelObj = new GameObject("CountdownText");
            labelObj.transform.SetParent(root.transform, false);
            labelObj.transform.localPosition = new Vector3(0f, 1.45f, 0f);
            labelObj.transform.rotation = Quaternion.Euler(40f, 45f, 0f);

            TextMeshPro tmp = labelObj.AddComponent<TextMeshPro>();
            tmp.text = "";
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.fontSize = 4f;
            tmp.color = new Color(0.298f, 0.878f, 0.627f, 1f);

            RectTransform rt = labelObj.GetComponent<RectTransform>();
            if (rt != null)
                rt.sizeDelta = new Vector2(2f, 0.6f);

            ObjectIdentifier id = root.AddComponent<ObjectIdentifier>();
            id.GenerateNewGuid();

            TimedSwitch ts = root.AddComponent<TimedSwitch>();
            SerializedObject so = new SerializedObject(ts);
            so.FindProperty("_activeMaterial").objectReferenceValue = activeMat;
            so.FindProperty("_inactiveMaterial").objectReferenceValue = inactiveMat;
            so.FindProperty("_meshRenderer").objectReferenceValue = pedestal.GetComponent<MeshRenderer>();
            var stroke = so.FindProperty("_actuator");
            stroke.FindPropertyRelative("_part").objectReferenceValue = lever;
            stroke.FindPropertyRelative("_turn").vector3Value = new Vector3(0f, 0f, -78f);
            so.FindProperty("_countdownText").objectReferenceValue = tmp;
            so.ApplyModifiedPropertiesWithoutUndo();

            return root;
        }

        private static GameObject BuildLaserEmitterObject()
        {
            GameObject emitter = BuildPrimitive("LaserEmitter", PrimitiveType.Cylinder, new Vector3(0.22f, 0.5f, 0.22f), "Mat_Metal_Panel", keepCollider: true);
            Material laserMat = LoadMaterial("Mat_Laser");

            LineRenderer lr = emitter.AddComponent<LineRenderer>();
            lr.useWorldSpace = true;
            lr.positionCount = 2;
            lr.startWidth = 0.09f;
            lr.endWidth = 0.09f;
            lr.SetPosition(0, Vector3.zero);
            lr.SetPosition(1, new Vector3(0f, 0f, 2f));
            if (laserMat != null)
                lr.sharedMaterial = laserMat;

            GameObject startPoint = new GameObject("StartPoint");
            startPoint.transform.SetParent(emitter.transform, false);
            startPoint.transform.localPosition = Vector3.zero;

            GameObject endPoint = new GameObject("EndPoint");
            endPoint.transform.SetParent(emitter.transform, false);
            endPoint.transform.localPosition = new Vector3(0f, 0f, 10f);

            return emitter;
        }

        private static GameObject BuildMovingPlatformObject()
        {
            // Keep root scale (1,1,1) so SetParent(transform) never distorts Player or Echoes
            GameObject platform = new GameObject("MovingPlatform");

            BoxCollider solid = platform.AddComponent<BoxCollider>();
            solid.isTrigger = false;
            solid.center = Vector3.zero;
            solid.size = new Vector3(3f, 0.3f, 3f);

            BoxCollider riderTrigger = platform.AddComponent<BoxCollider>();
            riderTrigger.isTrigger = true;
            riderTrigger.center = new Vector3(0f, 0.55f, 0f);
            riderTrigger.size = new Vector3(2.9f, 0.9f, 2.9f);

            CreateVisualChild(platform.transform, "Deck", PrimitiveType.Cube,
                Vector3.zero, new Vector3(3f, 0.3f, 3f), LoadMaterial("Mat_Metal_Panel"), -1);

            CreateVisualChild(platform.transform, "Trim", PrimitiveType.Cube,
                new Vector3(0f, 0.14f, 0f), new Vector3(2.7f, 0.04f, 2.7f), LoadMaterial("Mat_PressurePlate_Active"), -1);

            platform.AddComponent<MovingPlatform>();
            return platform;
        }

        private static GameObject BuildExitPortalObject()
        {
            Material activeMat = LoadMaterial("Mat_ExitPortal_Active");
            Material inactiveMat = LoadMaterial("Mat_ExitPortal_Inactive");

            GameObject portal = new GameObject("ExitPortal");
            SphereCollider trigger = portal.AddComponent<SphereCollider>();
            trigger.isTrigger = true;
            trigger.center = new Vector3(0f, 0.5f, 0f);
            trigger.radius = 0.9f;

            GameObject basePad = CreateVisualChild(portal.transform, "PortalDisc", PrimitiveType.Cylinder,
                Vector3.zero, new Vector3(1.6f, 0.08f, 1.6f), activeMat, -1);

            CreateVisualChild(portal.transform, "PortalRing", PrimitiveType.Cylinder,
                new Vector3(0f, -0.02f, 0f), new Vector3(1.9f, 0.04f, 1.9f), LoadMaterial("Mat_Metal_Panel"), -1);

            ExitPortal ep = portal.AddComponent<ExitPortal>();
            SerializedObject so = new SerializedObject(ep);
            so.FindProperty("_activeMaterial").objectReferenceValue = activeMat;
            so.FindProperty("_inactiveMaterial").objectReferenceValue = inactiveMat;
            so.FindProperty("_meshRenderer").objectReferenceValue = basePad.GetComponent<MeshRenderer>();
            so.ApplyModifiedPropertiesWithoutUndo();

            return portal;
        }

        private static GameObject BuildPrimitive(string name, PrimitiveType primitiveType, Vector3 scale, string materialName, bool keepCollider)
        {
            GameObject obj = GameObject.CreatePrimitive(primitiveType);
            obj.name = name;
            obj.transform.localScale = scale;

            if (!keepCollider)
                RemoveCollider(obj);

            AssignMaterial(obj, LoadMaterial(materialName));
            return obj;
        }

        private static void AddEngineerModel(GameObject parent, Material material)
        {
            const string path = "Assets/_EchoProtocol/Art/Characters/StationEngineer.asset";
            var model = new GameObject("Station Engineer") { layer = parent.layer };
            model.transform.SetParent(parent.transform, false);
            model.AddComponent<MeshFilter>().sharedMesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            model.AddComponent<MeshRenderer>().sharedMaterial = material;
            model.AddComponent<EngineerLocomotion>();
        }

        private static GameObject CreateVisualChild(Transform parent, string name, PrimitiveType primitiveType, Vector3 localPosition, Vector3 localScale, Material mat, int layer)
        {
            GameObject child = GameObject.CreatePrimitive(primitiveType);
            child.name = name;
            child.transform.SetParent(parent, false);
            child.transform.localPosition = localPosition;
            child.transform.localScale = localScale;
            if (layer >= 0)
                child.layer = layer;

            RemoveCollider(child);
            AssignMaterial(child, mat);
            return child;
        }

        private static void RemoveCollider(GameObject obj)
        {
            Collider col = obj.GetComponent<Collider>();
            if (col != null)
                UnityEngine.Object.DestroyImmediate(col);
        }

        private static void AssignMaterial(GameObject obj, Material mat)
        {
            if (mat == null)
                return;

            Renderer renderer = obj.GetComponent<Renderer>();
            if (renderer != null)
                renderer.sharedMaterial = mat;
        }

        private static Material LoadMaterial(string materialName)
        {
            string path = $"{AssetGenerator.MaterialsFolder}/{materialName}.mat";
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
                Debug.LogWarning($"[PrefabGenerator] Missing material at '{path}'. Run Tools > Echo Protocol > Generate Assets.");

            return mat;
        }

        private static void EnsureTagExists(string tag)
        {
            if (Array.IndexOf(InternalEditorUtility.tags, tag) >= 0)
                return;

            UnityEngine.Object[] assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset");
            if (assets == null || assets.Length == 0)
                return;

            SerializedObject tagManager = new SerializedObject(assets[0]);
            SerializedProperty tagsProp = tagManager.FindProperty("tags");
            if (tagsProp == null)
                return;

            for (int i = 0; i < tagsProp.arraySize; i++)
            {
                if (tagsProp.GetArrayElementAtIndex(i).stringValue == tag)
                    return;
            }

            tagsProp.InsertArrayElementAtIndex(tagsProp.arraySize);
            tagsProp.GetArrayElementAtIndex(tagsProp.arraySize - 1).stringValue = tag;
            tagManager.ApplyModifiedProperties();
        }

        private static int EnsureLayerExists(string layerName)
        {
            int existing = LayerMask.NameToLayer(layerName);
            if (existing >= 0)
                return existing;

            UnityEngine.Object[] assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset");
            if (assets == null || assets.Length == 0)
                return -1;

            SerializedObject tagManager = new SerializedObject(assets[0]);
            SerializedProperty layersProp = tagManager.FindProperty("layers");
            if (layersProp == null)
                return -1;

            for (int i = 6; i < layersProp.arraySize; i++)
            {
                SerializedProperty layerSP = layersProp.GetArrayElementAtIndex(i);
                if (string.IsNullOrEmpty(layerSP.stringValue))
                {
                    layerSP.stringValue = layerName;
                    tagManager.ApplyModifiedProperties();
                    return i;
                }
            }

            Debug.LogWarning($"[PrefabGenerator] No free layer slot found to add layer '{layerName}'.");
            return -1;
        }
    }
}
#endif
