#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;

namespace EchoProtocol.Editor
{
    /// <summary>
    /// Generates the Echo Protocol campaign scenes, level configurations, and build settings.
    /// </summary>
    public static class LevelBuilder
    {
        private const string LevelsFolder = "Assets/_EchoProtocol/Scenes/Levels";
        private const string MenuFolder = "Assets/_EchoProtocol/Scenes/MainMenu";
        private const string ConfigsFolder = "Assets/_EchoProtocol/ScriptableObjects";
        private const string PrefabsFolder = "Assets/_EchoProtocol/Prefabs";
        private const string InputActionsPath = "Assets/_EchoProtocol/Settings/EchoProtocolActions.inputactions";

        [MenuItem("Tools/Echo Protocol/Build Complete Prototype (Assets + Prefabs + UI + Audio + Scenes)", priority = 50)]
        public static void BuildCompletePrototype()
        {
            AssetGenerator.GenerateAllAssets(forceOverwrite: true);
            AudioGenerator.GenerateAllAudio(forceOverwrite: true);
            PrefabGenerator.GenerateAllPrefabs(forceOverwrite: true);
            UIGenerator.GenerateAllUIPrefabs(forceOverwrite: true);
            GenerateAllLevels();
            Debug.Log("[LevelBuilder] Complete Echo Protocol prototype built cleanly!");
        }

        [MenuItem("Tools/Echo Protocol/Generate All Level Scenes", priority = 140)]
        public static void GenerateAllLevels()
        {
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            AssetGenerator.EnsureFolderExists(LevelsFolder);
            AssetGenerator.EnsureFolderExists(MenuFolder);
            AssetGenerator.EnsureFolderExists(ConfigsFolder);

            // Ensure base dependencies exist before building scenes
            AssetGenerator.GenerateAllAssets(forceOverwrite: false);
            AudioGenerator.GenerateAllAudio(forceOverwrite: false);
            PrefabGenerator.GenerateAllPrefabs(forceOverwrite: false);
            UIGenerator.GenerateAllUIPrefabs(forceOverwrite: false);

            GenerateMainMenu();
            GenerateLevel1();
            GenerateLevel2();
            GenerateLevel3();
            GenerateLevel4();
            GenerateLevel5();
            GenerateLevel6();
            GenerateLevel7();
            GenerateLevel8();
            GenerateLevel9();
            GenerateLevel10();

            RegisterBuildSettings();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"[LevelBuilder] All {LevelManager.CampaignLevelCount} level scenes, MainMenu, LevelConfigs, and Build Settings updated.");
        }

        /// <summary>
        /// Batch-mode friendly entry point to compile/build Windows Standalone if build support is installed.
        /// </summary>
        [MenuItem("Tools/Echo Protocol/Build Windows Standalone", priority = 220)]
        public static void BuildWindowsStandalone()
        {
            var scenes = new System.Collections.Generic.List<string>();
            foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
            {
                if (scene.enabled)
                    scenes.Add(scene.path);
            }
            if (scenes.Count == 0)
                throw new BuildFailedException("Enable at least one scene in Build Settings before packaging.");

            string buildDir = "Builds/Windows";
            System.IO.Directory.CreateDirectory(buildDir);
            string exePath = $"{buildDir}/EchoProtocol.exe";

            var report = BuildPipeline.BuildPlayer(scenes.ToArray(), exePath, BuildTarget.StandaloneWindows64, BuildOptions.None);
            if (report.summary.result != BuildResult.Succeeded)
                throw new BuildFailedException($"Windows build {report.summary.result} with {report.summary.totalErrors} errors.");
            Debug.Log($"[LevelBuilder] Build result: {report.summary.result} (Errors: {report.summary.totalErrors}, Warnings: {report.summary.totalWarnings}, Size: {report.summary.totalSize} bytes)");
        }

        // ================================================================== //
        //  Level 1: First Echo — Tutorial (8x8)
        //  1 PressurePlate -> Door (OR). Echo holds plate, player exits.
        // ================================================================== //

        [MenuItem("Tools/Echo Protocol/Levels/Generate Level 1 - First Echo", priority = 141)]
        public static void GenerateLevel1()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            CreateLightingAndCamera(6.2f);
            CreateSolidFloorGrid(-4f, 4f, -4f, 4f);
            CreatePerimeterCutawayWalls(8f, 8f);

            Vector3 spawnPos = new Vector3(-2.5f, 0.05f, -2.5f);
            CreateSpawnPoint(spawnPos);

            // Sealed dividing wall along x = 1.5 with center doorway gap z = [-1.0, +1.0]
            CreateWall(new Vector3(1.5f, 1.5f, -2.55f), new Vector3(0.3f, 3f, 3.1f));
            CreateWall(new Vector3(1.5f, 1.5f, 2.55f), new Vector3(0.3f, 3f, 3.1f));

            var plateObj = CreatePuzzleObject("PressurePlate", new Vector3(-1.0f, 0.02f, 0f));
            var doorObj = CreatePuzzleObject("Door", new Vector3(1.5f, 1.5f, 0f), Quaternion.Euler(0f, 90f, 0f));
            CreatePuzzleObject("ExitPortal", new Vector3(2.8f, 0.05f, 0f));

            WireDoor(doorObj, DoorController.ActivationLogic.OR, plateObj.GetComponent<PressurePlate>());

            var cfg = CreateOrUpdateLevelConfig(1, "Stand on the plate, press R, let your Echo open the door", spawnPos, 15f, 6.2f);
            CreateSystemsAndUI(spawnPos, cfg);

            SaveLevel(scene, 1);
        }

        // ================================================================== //
        //  Level 2: Two of Me (12x12)
        //  2 PressurePlates -> 1 Door (AND). 2 Echoes + player exit.
        // ================================================================== //

        [MenuItem("Tools/Echo Protocol/Levels/Generate Level 2 - Two of Me", priority = 142)]
        public static void GenerateLevel2()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            CreateLightingAndCamera(7.8f);
            CreateSolidFloorGrid(-6f, 6f, -6f, 6f);
            CreatePerimeterCutawayWalls(12f, 12f);

            Vector3 spawnPos = new Vector3(-4.2f, 0.05f, -4.5f);
            CreateSpawnPoint(spawnPos);

            // Sealed exit wall at z = 3.2 with center door gap x = [-1.0, +1.0]
            CreateWall(new Vector3(-3.55f, 1.5f, 3.2f), new Vector3(5.1f, 3f, 0.3f));
            CreateWall(new Vector3(3.55f, 1.5f, 3.2f), new Vector3(5.1f, 3f, 0.3f));
            // Center divider wing separating West and East plates aesthetically
            CreateWall(new Vector3(0f, 1.5f, -1.0f), new Vector3(0.3f, 3f, 4.8f));

            var plateA = CreatePuzzleObject("PressurePlate", new Vector3(-3.2f, 0.02f, 0.5f));
            var plateB = CreatePuzzleObject("PressurePlate", new Vector3(3.2f, 0.02f, -1.5f));
            var door = CreatePuzzleObject("Door", new Vector3(0f, 1.5f, 3.2f), Quaternion.identity);
            CreatePuzzleObject("ExitPortal", new Vector3(0f, 0.05f, 4.7f));

            WireDoor(door, DoorController.ActivationLogic.AND,
                plateA.GetComponent<PressurePlate>(),
                plateB.GetComponent<PressurePlate>());

            var cfg = CreateOrUpdateLevelConfig(2, "Power BOTH plates simultaneously using two Echoes", spawnPos, 15f, 7.8f);
            CreateSystemsAndUI(spawnPos, cfg);

            SaveLevel(scene, 2);
        }

        // ================================================================== //
        //  Level 3: Perfect Timing (12x14 -> z in [-7, +8] for 5m chasm)
        //  South zone z=[-7,-1], Chasm z=[-1,+4], North zone z=[+4,+8].
        //  MovingPlatform bridges chasm; Plate + TimedSwitch open Door (AND).
        // ================================================================== //

        [MenuItem("Tools/Echo Protocol/Levels/Generate Level 3 - Perfect Timing", priority = 143)]
        public static void GenerateLevel3()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            CreateLightingAndCamera(8.8f);
            // South platform z in [-7, -1] (tiles centered at -6, -4, -2)
            CreateSolidFloorGrid(-6f, 6f, -7f, -1f);
            // North platform z in [+4, +8] (tiles centered at +5, +7)
            CreateSolidFloorGrid(-6f, 6f, 4f, 8f);
            CreateChasmHazardPit(new Vector3(0f, -0.8f, 1.5f), new Vector3(12f, 0.8f, 4.8f), new Vector3(0f, -1.8f, 1.5f), new Vector3(12f, 0.2f, 5f));

            CreatePerimeterCutawayWalls(12f, 15f, zOffset: 0.5f);

            // Safety edge railings around chasm except center 3.1m dock (x in [-1.55, +1.55])
            CreateWall(new Vector3(-3.8f, 0.55f, -1.0f), new Vector3(4.4f, 1.1f, 0.2f), "Mat_Metal_Panel");
            CreateWall(new Vector3(3.8f, 0.55f, -1.0f), new Vector3(4.4f, 1.1f, 0.2f), "Mat_Metal_Panel");
            CreateWall(new Vector3(-3.8f, 0.55f, 4.0f), new Vector3(4.4f, 1.1f, 0.2f), "Mat_Metal_Panel");
            CreateWall(new Vector3(3.8f, 0.55f, 4.0f), new Vector3(4.4f, 1.1f, 0.2f), "Mat_Metal_Panel");

            // Exit door wall on North platform at z = 5.6
            CreateWall(new Vector3(-3.55f, 1.5f, 5.6f), new Vector3(5.1f, 3f, 0.3f));
            CreateWall(new Vector3(3.55f, 1.5f, 5.6f), new Vector3(5.1f, 3f, 0.3f));

            Vector3 spawnPos = new Vector3(-4.0f, 0.05f, -5.2f);
            CreateSpawnPoint(spawnPos);

            var plate = CreatePuzzleObject("PressurePlate", new Vector3(-3.5f, 0.02f, -3.0f));
            var timedSwitch = CreatePuzzleObject("TimedSwitch", new Vector3(3.5f, 0f, -3.0f));
            ConfigureTimedSwitch(timedSwitch, 11f);

            CreateMovingPlatformWithWaypoints(
                new Vector3(0f, -0.15f, -0.15f),
                new Vector3(0f, -0.15f, 3.15f),
                2.2f, 1.5f);

            var door = CreatePuzzleObject("Door", new Vector3(0f, 1.5f, 5.6f), Quaternion.identity);
            CreatePuzzleObject("ExitPortal", new Vector3(0f, 0.05f, 6.9f));

            WireDoor(door, DoorController.ActivationLogic.AND,
                plate.GetComponent<PressurePlate>(),
                timedSwitch.GetComponent<TimedSwitch>());

            var cfg = CreateOrUpdateLevelConfig(3, "Record a plate holder, press [E] at the switch, then ride the ferry.", spawnPos, 15f, 8.8f);
            CreateSystemsAndUI(spawnPos, cfg);

            SaveLevel(scene, 3);
        }

        // ================================================================== //
        //  Level 4: Security Breach (14x14)
        //  Sealed 4-quadrant facility: Laser1, Door, Laser2, 2 Plates, 2 Switches.
        // ================================================================== //

        [MenuItem("Tools/Echo Protocol/Levels/Generate Level 4 - Security Breach", priority = 144)]
        public static void GenerateLevel4()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            CreateLightingAndCamera(8.9f);
            CreateSolidFloorGrid(-7f, 7f, -7f, 7f);
            CreatePerimeterCutawayWalls(14f, 14f);

            Vector3 spawnPos = new Vector3(-5.0f, 0.05f, -5.0f);
            CreateSpawnPoint(spawnPos);

            // Wall dividing Zone A (SW) and Zone B (SE) along x = -1.5, leaving laser gap z in [-3, -1]
            CreateWall(new Vector3(-1.5f, 1.5f, -5.0f), new Vector3(0.3f, 3f, 4.0f));
            CreateWall(new Vector3(-1.5f, 1.5f, 0.0f), new Vector3(0.3f, 3f, 2.0f));

            // Sealed wall along z = +1.0: completely solid west of -1.5, Door gap x in [+2.5, +4.5] on east
            CreateWall(new Vector3(-4.25f, 1.5f, 1.0f), new Vector3(5.6f, 3f, 0.3f));
            CreateWall(new Vector3(0.5f, 1.5f, 1.0f), new Vector3(4.0f, 3f, 0.3f));
            CreateWall(new Vector3(5.75f, 1.5f, 1.0f), new Vector3(2.6f, 3f, 0.3f));

            // Wall dividing Zone C (NE) and Exit Vault (NW) along x = +1.5, leaving laser gap z in [3.2, 5.2]
            CreateWall(new Vector3(1.5f, 1.5f, 2.1f), new Vector3(0.3f, 3f, 2.2f));
            CreateWall(new Vector3(1.5f, 1.5f, 6.1f), new Vector3(0.3f, 3f, 1.9f));

            var plateA = CreatePuzzleObject("PressurePlate", new Vector3(-4.5f, 0.02f, -1.2f));
            var laser1 = CreateLaserBarrierInScene(new Vector3(-1.5f, 0.5f, -3.0f), new Vector3(-1.5f, 0.5f, -1.0f));
            WireLaser(laser1, plateA.GetComponent<PressurePlate>());

            var plateB = CreatePuzzleObject("PressurePlate", new Vector3(1.5f, 0.02f, -4.5f));
            var switch1 = CreatePuzzleObject("TimedSwitch", new Vector3(4.8f, 0f, -4.5f));
            ConfigureTimedSwitch(switch1, 9.0f);
            var door1 = CreatePuzzleObject("Door", new Vector3(3.5f, 1.5f, 1.0f), Quaternion.identity);
            WireDoor(door1, DoorController.ActivationLogic.AND,
                plateB.GetComponent<PressurePlate>(),
                switch1.GetComponent<TimedSwitch>());

            var switch2 = CreatePuzzleObject("TimedSwitch", new Vector3(4.8f, 0f, 4.2f));
            ConfigureTimedSwitch(switch2, 9.0f);
            var laser2 = CreateLaserBarrierInScene(new Vector3(1.5f, 0.5f, 3.2f), new Vector3(1.5f, 0.5f, 5.2f));
            WireLaser(laser2, switch2.GetComponent<TimedSwitch>());

            CreatePuzzleObject("ExitPortal", new Vector3(-4.5f, 0.05f, 4.5f));

            var cfg = CreateOrUpdateLevelConfig(4, "Disable both laser grids sequentially with Echoes", spawnPos, 15f, 8.9f);
            CreateSystemsAndUI(spawnPos, cfg);

            SaveLevel(scene, 4);
        }

        // ================================================================== //
        //  Level 5: The Paradox (16x16)
        //  4-phase mastery puzzle: Plates + Switches + MovingPlatform + Lasers + Doors.
        // ================================================================== //

        [MenuItem("Tools/Echo Protocol/Levels/Generate Level 5 - The Paradox", priority = 145)]
        public static void GenerateLevel5()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            CreateLightingAndCamera(10.0f);
            // Floor: full south half [-8, 0] + NW Vault [-8, +2]x[0, +8] + NE Platform [+2, +8]x[+4, +8]
            CreateSolidFloorGrid(-8f, 8f, -8f, 0f);
            CreateSolidFloorGrid(-8f, 2f, 0f, 8f);
            CreateSolidFloorGrid(2f, 8f, 4f, 8f);
            CreateChasmHazardPit(new Vector3(5f, -0.8f, 2f), new Vector3(5.8f, 0.8f, 3.8f), new Vector3(5f, -1.8f, 2f), new Vector3(6f, 0.2f, 4f));

            CreatePerimeterCutawayWalls(16f, 16f);

            // Phase 1 walls (SW Quadrant x in [-8,-2], z in [-8,0])
            CreateWall(new Vector3(-5.0f, 1.5f, 0.0f), new Vector3(6.2f, 3f, 0.3f));
            CreateWall(new Vector3(-2.0f, 1.5f, -6.0f), new Vector3(0.3f, 3f, 4.0f));
            CreateWall(new Vector3(-2.0f, 1.5f, -1.0f), new Vector3(0.3f, 3f, 2.0f));

            // Divider z = 0 between SE and NW
            CreateWall(new Vector3(0f, 1.5f, 0.0f), new Vector3(4.2f, 3f, 0.3f));
            // Chasm edge rails around MovingPlatform dock at x in [3.45, 6.55]
            CreateWall(new Vector3(2.7f, 0.55f, 0.0f), new Vector3(1.5f, 1.1f, 0.2f), "Mat_Metal_Panel");
            CreateWall(new Vector3(7.25f, 0.55f, 0.0f), new Vector3(1.5f, 1.1f, 0.2f), "Mat_Metal_Panel");
            CreateWall(new Vector3(2.7f, 0.55f, 4.0f), new Vector3(1.5f, 1.1f, 0.2f), "Mat_Metal_Panel");
            CreateWall(new Vector3(7.25f, 0.55f, 4.0f), new Vector3(1.5f, 1.1f, 0.2f), "Mat_Metal_Panel");

            // Laser1 flank walls at z = 4.6 on NE Landing (safe landing clearance at z = 4.0..4.45)
            CreateWall(new Vector3(2.7f, 1.5f, 4.6f), new Vector3(1.4f, 3f, 0.3f));
            CreateWall(new Vector3(7.3f, 1.5f, 4.6f), new Vector3(1.4f, 3f, 0.3f));

            // Divider along x = +2 between NE Landing and NW Vault (gap z in [4.8, 6.8])
            CreateWall(new Vector3(2.0f, 1.5f, 2.4f), new Vector3(0.3f, 3f, 4.8f));
            CreateWall(new Vector3(2.0f, 1.5f, 7.4f), new Vector3(0.3f, 3f, 1.2f));

            // Final Exit Vault wall along x = -3.0 (gap z in [3.5, 5.5])
            CreateWall(new Vector3(-3.0f, 1.5f, 1.75f), new Vector3(0.3f, 3f, 3.5f));
            CreateWall(new Vector3(-3.0f, 1.5f, 6.75f), new Vector3(0.3f, 3f, 2.5f));

            Vector3 spawnPos = new Vector3(-5.0f, 0.05f, -5.1f);
            CreateSpawnPoint(spawnPos);

            // Phase 1 puzzle
            var plate1A = CreatePuzzleObject("PressurePlate", new Vector3(-6.0f, 0.02f, -2.0f));
            var plate1B = CreatePuzzleObject("PressurePlate", new Vector3(-3.8f, 0.02f, -6.0f));
            var door1 = CreatePuzzleObject("Door", new Vector3(-2.0f, 1.5f, -3.0f), Quaternion.Euler(0f, 90f, 0f));
            WireDoor(door1, DoorController.ActivationLogic.AND,
                plate1A.GetComponent<PressurePlate>(),
                plate1B.GetComponent<PressurePlate>());

            // Phase 2 puzzle
            var plate2 = CreatePuzzleObject("PressurePlate", new Vector3(1.5f, 0.02f, -5.5f));
            var switch1 = CreatePuzzleObject("TimedSwitch", new Vector3(5.5f, 0f, -3.0f));
            ConfigureTimedSwitch(switch1, 10.0f);

            CreateMovingPlatformWithWaypoints(
                new Vector3(5.0f, -0.15f, 0.85f),
                new Vector3(5.0f, -0.15f, 3.15f),
                4f, 3.3f);

            // Phase 3 puzzle
            var laser1 = CreateLaserBarrierInScene(new Vector3(3.4f, 0.5f, 4.6f), new Vector3(6.6f, 0.5f, 4.6f));
            WireLaser(laser1, switch1.GetComponent<TimedSwitch>());

            var switch2 = CreatePuzzleObject("TimedSwitch", new Vector3(5.7f, 0f, 6.0f));
            ConfigureTimedSwitch(switch2, 9.0f);

            var laser2 = CreateLaserBarrierInScene(new Vector3(2.0f, 0.5f, 4.8f), new Vector3(2.0f, 0.5f, 6.8f));
            WireLaser(laser2, plate2.GetComponent<PressurePlate>(), switch2.GetComponent<TimedSwitch>());

            // Phase 4 final door & exit
            var door2 = CreatePuzzleObject("Door", new Vector3(-3.0f, 1.5f, 4.5f), Quaternion.Euler(0f, 90f, 0f));
            WireDoor(door2, DoorController.ActivationLogic.OR, switch2.GetComponent<TimedSwitch>());
            CreatePuzzleObject("ExitPortal", new Vector3(-5.8f, 0.05f, 4.5f));

            // Decorative lab pillars
            CreateDecorativeElement("Pillar", new Vector3(-0.2f, 1.5f, 7.0f));
            CreateDecorativeElement("Pillar", new Vector3(7.0f, 1.5f, -7.0f));

            var cfg = CreateOrUpdateLevelConfig(5, "Record three plate holders and trigger both switches on the way out", spawnPos, 15f, 10.0f);
            CreateSystemsAndUI(spawnPos, cfg);

            SaveLevel(scene, 5);
        }

        [MenuItem("Tools/Echo Protocol/Levels/Generate Level 6 - Relay Run", priority = 146)]
        public static void GenerateLevel6()
        {
            const float cameraSize = 9.4f;
            var scene = BeginLevel(cameraSize, 14f, 16f);
            Vector3 spawn = new Vector3(-3f, 0.05f, -6.5f);

            // A second recording must pass the first open gate before reaching the relay plate.
            var firstPlate = CreatePuzzleObject("PressurePlate", new Vector3(-4.7f, 0.02f, -3.7f));
            var firstDoor = CreatePartitionDoor(7f, -2f, 3.5f);
            WireDoor(firstDoor, DoorController.ActivationLogic.OR, firstPlate.GetComponent<PressurePlate>());

            var relayPlate = CreatePuzzleObject("PressurePlate", new Vector3(4.6f, 0.02f, 1.4f));
            var relayDoor = CreatePartitionDoor(7f, 3f, -3.5f);
            WireDoor(relayDoor, DoorController.ActivationLogic.OR, relayPlate.GetComponent<PressurePlate>());

            CreatePuzzleObject("ExitPortal", new Vector3(-3.5f, 0.05f, 6f));
            FinishLevel(scene, 6, spawn, cameraSize, "Record a plate holder in each room, then run through both gates.");
        }

        [MenuItem("Tools/Echo Protocol/Levels/Generate Level 7 - Remote Override", priority = 147)]
        public static void GenerateLevel7()
        {
            const float cameraSize = 10.4f;
            var scene = BeginLevel(cameraSize, 18f, 16f);
            Vector3 spawn = new Vector3(0f, 0.05f, -5.8f);

            // The remote switch cannot stay active long enough for its operator to reach the beam.
            var overrideSwitch = CreatePuzzleObject("TimedSwitch", new Vector3(-7.3f, 0f, -5.6f));
            ConfigureTimedSwitch(overrideSwitch, 2.1f);
            var laser = CreatePartitionLaser(9f, -0.5f, 5.4f);
            WireLaser(laser, overrideSwitch.GetComponent<TimedSwitch>());
            CreateWall(new Vector3(-3.5f, 1.5f, -3f), new Vector3(0.3f, 3f, 5f));

            var localSwitch = CreatePuzzleObject("TimedSwitch", new Vector3(5.4f, 0f, 2.1f));
            ConfigureTimedSwitch(localSwitch, 5f);
            var exitDoor = CreatePartitionDoor(9f, 4.4f, 1.4f);
            WireDoor(exitDoor, DoorController.ActivationLogic.OR, localSwitch.GetComponent<TimedSwitch>());
            CreatePuzzleObject("ExitPortal", new Vector3(1.4f, 0.05f, 6.5f));
            FinishLevel(scene, 7, spawn, cameraSize, "Record the remote switch at about 11s remaining, then replay it to cross.");
        }

        [MenuItem("Tools/Echo Protocol/Levels/Generate Level 8 - Cross Current", priority = 148)]
        public static void GenerateLevel8()
        {
            const float cameraSize = 10.2f;
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateLightingAndCamera(cameraSize);
            CreateSolidFloorGrid(-8f, 8f, -9f, -3f);
            CreateSolidFloorGrid(-8f, 8f, 3f, 9f);
            CreatePerimeterCutawayWalls(16f, 18f);
            CreateChasmHazardPit(new Vector3(0f, -0.8f, 0f), new Vector3(16f, 0.8f, 6f),
                new Vector3(0f, -1.8f, 0f), new Vector3(16f, 0.2f, 6f));

            Vector3 spawn = new Vector3(-3f, 0.05f, -7.1f);
            var shorePlate = CreatePuzzleObject("PressurePlate", new Vector3(5.9f, 0.02f, -6.1f));
            CreateMovingPlatformWithWaypoints(new Vector3(-3f, -0.15f, -2.15f),
                new Vector3(-3f, -0.15f, 2.15f), 3f, 1.65f);
            CreateWall(new Vector3(-6.35f, 0.55f, -3f), new Vector3(3.3f, 1.1f, 0.2f), "Mat_Metal_Panel");
            CreateWall(new Vector3(3.35f, 0.55f, -3f), new Vector3(9.3f, 1.1f, 0.2f), "Mat_Metal_Panel");

            var landingLaser = CreatePartitionLaser(8f, 3.85f, -3f);
            WireLaser(landingLaser, shorePlate.GetComponent<PressurePlate>());

            var landingPlate = CreatePuzzleObject("PressurePlate", new Vector3(3.2f, 0.02f, 5.1f));
            var exitDoor = CreatePartitionDoor(8f, 6.5f, -4.8f);
            WireDoor(exitDoor, DoorController.ActivationLogic.OR, landingPlate.GetComponent<PressurePlate>());
            CreatePuzzleObject("ExitPortal", new Vector3(-4.8f, 0.05f, 8f));
            FinishLevel(scene, 8, spawn, cameraSize, "Record a plate holder on each shore. Wait for the ferry to dock before stepping off.");
        }

        [MenuItem("Tools/Echo Protocol/Levels/Generate Level 9 - Phase Lock", priority = 149)]
        public static void GenerateLevel9()
        {
            const float cameraSize = 11.7f;
            var scene = BeginLevel(cameraSize, 20f, 16f);
            Vector3 spawn = new Vector3(0f, 0.05f, -4.8f);

            var leftSwitch = CreatePuzzleObject("TimedSwitch", new Vector3(-8.2f, 0f, -4.9f));
            var rightSwitch = CreatePuzzleObject("TimedSwitch", new Vector3(8.2f, 0f, -4.9f));
            ConfigureTimedSwitch(leftSwitch, 2.7f);
            ConfigureTimedSwitch(rightSwitch, 2.7f);
            CreateWall(new Vector3(-4.4f, 1.5f, -3.5f), new Vector3(0.3f, 3f, 3.8f));
            CreateWall(new Vector3(4.4f, 1.5f, -3.5f), new Vector3(0.3f, 3f, 3.8f));

            var plate = CreatePuzzleObject("PressurePlate", new Vector3(4.5f, 0.02f, -7.0f));
            var gate = CreatePartitionLaser(10f, 0.3f, 0f);
            WireLaser(gate, leftSwitch.GetComponent<TimedSwitch>(), rightSwitch.GetComponent<TimedSwitch>(),
                plate.GetComponent<PressurePlate>());
            CreatePuzzleObject("ExitPortal", new Vector3(0f, 0.05f, 5.3f));
            FinishLevel(scene, 9, spawn, cameraSize, "Record both switches at about 10s remaining, plus an Echo for the plate.");
        }

        [MenuItem("Tools/Echo Protocol/Levels/Generate Level 10 - Convergence", priority = 150)]
        public static void GenerateLevel10()
        {
            const float cameraSize = 12.8f;
            var scene = BeginLevel(cameraSize, 20f, 20f);
            Vector3 spawn = new Vector3(0f, 0.05f, -1f);

            var southLeft = CreatePuzzleObject("PressurePlate", new Vector3(-7.2f, 0.02f, -5.7f));
            var southRight = CreatePuzzleObject("PressurePlate", new Vector3(7.2f, 0.02f, -5.7f));
            var northLeft = CreatePuzzleObject("PressurePlate", new Vector3(-7.2f, 0.02f, 3.3f));
            var northRight = CreatePuzzleObject("PressurePlate", new Vector3(7.2f, 0.02f, 3.3f));
            CreateWall(new Vector3(-6f, 1.5f, -1f), new Vector3(6.2f, 3f, 0.3f));
            CreateWall(new Vector3(6f, 1.5f, -1f), new Vector3(6.2f, 3f, 0.3f));

            // The four plates and a remote timed switch leave the live player free to cross.
            var pulseSwitch = CreatePuzzleObject("TimedSwitch", new Vector3(0f, 0f, -8.6f));
            ConfigureTimedSwitch(pulseSwitch, 2.2f);
            var exitDoor = CreatePartitionDoor(10f, 5.9f, 0f);
            WireDoor(exitDoor, DoorController.ActivationLogic.AND, southLeft.GetComponent<PressurePlate>(),
                southRight.GetComponent<PressurePlate>(), northLeft.GetComponent<PressurePlate>(),
                northRight.GetComponent<PressurePlate>(), pulseSwitch.GetComponent<TimedSwitch>());

            CreatePuzzleObject("ExitPortal", new Vector3(0f, 0.05f, 8.4f));
            FinishLevel(scene, 10, spawn, cameraSize, "Record four plate holders, then press the remote switch at about 10s remaining.");
        }

        private static UnityEngine.SceneManagement.Scene BeginLevel(float cameraSize, float width, float depth)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateLightingAndCamera(cameraSize);
            CreateSolidFloorGrid(-width / 2f, width / 2f, -depth / 2f, depth / 2f);
            CreatePerimeterCutawayWalls(width, depth);
            return scene;
        }

        private static void FinishLevel(UnityEngine.SceneManagement.Scene scene, int level, Vector3 spawn,
            float cameraSize, string objective)
        {
            CreateSpawnPoint(spawn);
            var config = CreateOrUpdateLevelConfig(level, objective, spawn, 15f, cameraSize);
            CreateSystemsAndUI(spawn, config);
            SaveLevel(scene, level);
        }

        private static void CreatePartition(float halfWidth, float z, float gapCenter)
        {
            const float halfGap = 1f;
            float leftEnd = gapCenter - halfGap;
            float rightStart = gapCenter + halfGap;
            CreateWall(new Vector3((leftEnd - halfWidth) / 2f, 1.5f, z), new Vector3(leftEnd + halfWidth, 3f, 0.3f));
            CreateWall(new Vector3((rightStart + halfWidth) / 2f, 1.5f, z), new Vector3(halfWidth - rightStart, 3f, 0.3f));
        }

        private static GameObject CreatePartitionDoor(float halfWidth, float z, float gapCenter)
        {
            CreatePartition(halfWidth, z, gapCenter);
            return CreatePuzzleObject("Door", new Vector3(gapCenter, 1.5f, z), Quaternion.identity);
        }

        private static GameObject CreatePartitionLaser(float halfWidth, float z, float gapCenter)
        {
            CreatePartition(halfWidth, z, gapCenter);
            return CreateLaserBarrierInScene(new Vector3(gapCenter - 1f, 0.5f, z), new Vector3(gapCenter + 1f, 0.5f, z));
        }

        // ================================================================== //
        //  Main Menu Scene
        // ================================================================== //

        [MenuItem("Tools/Echo Protocol/Levels/Generate Main Menu", priority = 160)]
        public static void GenerateMainMenu()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            CameraSetup.SetupIsometricCamera(forceOverwriteProfile: false);
            RenderSettings.ambientLight = new Color(0.08f, 0.10f, 0.14f);

            var lightObj = new GameObject("Directional Light");
            var light = lightObj.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(0.282f, 0.851f, 1f, 1f);
            light.intensity = 0.7f;
            lightObj.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            // Persistent managers on own root GameObjects so DontDestroyOnLoad works cleanly
            var gmObj = new GameObject("GameManager");
            var gm = gmObj.AddComponent<GameManager>();
            SerializedObject gmSo = new SerializedObject(gm);
            gmSo.FindProperty("_initialState").enumValueIndex = (int)GameState.MainMenu;
            gmSo.ApplyModifiedPropertiesWithoutUndo();

            var amObj = new GameObject("AudioManager");
            var am = amObj.AddComponent<AudioManager>();
            WireAudioManager(am);

            var lmObj = new GameObject("LevelManager");
            lmObj.AddComponent<LevelManager>();

            // Decorative dark floor & hologram props in background
            CreateSolidFloorGrid(-6f, 6f, -4f, 4f);
            CreatePuzzleObject("PressurePlate", new Vector3(-2f, 0.02f, 0f));
            CreatePuzzleObject("ExitPortal", new Vector3(2f, 0.05f, 0f));

            InstantiateUICanvas("MainMenuCanvas");
            CreateEventSystem();

            string path = $"{MenuFolder}/MainMenu.unity";
            EditorSceneManager.SaveScene(scene, path);
            Debug.Log($"[LevelBuilder] Saved: {path}");
        }

        // ================================================================== //
        //  Shared Helpers
        // ================================================================== //

        private static void RegisterBuildSettings()
        {
            string[] scenePaths = GetCampaignScenePaths();
            var scenes = new EditorBuildSettingsScene[scenePaths.Length];
            for (int i = 0; i < scenePaths.Length; i++)
                scenes[i] = new EditorBuildSettingsScene(scenePaths[i], true);

            EditorBuildSettings.scenes = scenes;
        }

        private static string[] GetCampaignScenePaths()
        {
            var scenes = new string[LevelManager.CampaignLevelCount + 1];
            scenes[0] = $"{MenuFolder}/MainMenu.unity";
            for (int level = 1; level < scenes.Length; level++)
                scenes[level] = $"{LevelsFolder}/{LevelManager.GetCampaignSceneName(level - 1)}.unity";

            return scenes;
        }

        private static void CreateLightingAndCamera(float orthoSize)
        {
            Camera cam = CameraSetup.SetupIsometricCamera(forceOverwriteProfile: false);
            if (cam != null)
                cam.orthographicSize = orthoSize;

            RenderSettings.ambientLight = new Color(0.14f, 0.17f, 0.22f);

            var lightObj = new GameObject("Directional Light");
            var light = lightObj.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(1f, 0.97f, 0.92f, 1f);
            light.intensity = 1.25f;
            lightObj.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            light.shadows = LightShadows.Soft;

            var fillObj = new GameObject("Fill Light");
            var fill = fillObj.AddComponent<Light>();
            fill.type = LightType.Directional;
            fill.color = new Color(0.282f, 0.851f, 1f, 0.5f);
            fill.intensity = 0.35f;
            fillObj.transform.rotation = Quaternion.Euler(30f, 150f, 0f);
            fill.shadows = LightShadows.None;
        }

        private static void CreateSolidFloorGrid(float minX, float maxX, float minZ, float maxZ)
        {
            GameObject floorParent = GameObject.Find("Floor") ?? new GameObject("Floor");
            Material floorMat = LoadMaterial("Mat_Floor_Lab");

            for (float x = minX + 1f; x <= maxX - 0.99f; x += 2f)
            {
                for (float z = minZ + 1f; z <= maxZ - 0.99f; z += 2f)
                {
                    var tile = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    tile.name = "FloorTile";
                    tile.transform.SetParent(floorParent.transform);
                    tile.transform.localScale = new Vector3(1.98f, 0.1f, 1.98f);
                    // Top surface lies exactly at y = 0.00
                    tile.transform.localPosition = new Vector3(x, -0.05f, z);
                    if (floorMat != null)
                        tile.GetComponent<Renderer>().sharedMaterial = floorMat;
                }
            }
        }

        private static void CreatePerimeterCutawayWalls(float width, float depth, float zOffset = 0f)
        {
            float halfW = width / 2f;
            float halfD = depth / 2f;
            var wallParent = GameObject.Find("Walls") ?? new GameObject("Walls");

            // North & East (back walls relative to (-X,-Z)->(+X,+Z) camera): full height 3.0m
            CreateWallObject(wallParent.transform, new Vector3(0f, 1.5f, zOffset + halfD + 0.1f), new Vector3(width + 0.4f, 3f, 0.2f));
            CreateWallObject(wallParent.transform, new Vector3(halfW + 0.1f, 1.5f, zOffset), new Vector3(0.2f, 3f, depth + 0.4f));

            // South & West (camera-side walls): sleek 0.9m cutaway height so player is never occluded
            CreateWallObject(wallParent.transform, new Vector3(0f, 0.45f, zOffset - (halfD + 0.1f)), new Vector3(width + 0.4f, 0.9f, 0.2f), "Mat_Metal_Panel");
            CreateWallObject(wallParent.transform, new Vector3(-(halfW + 0.1f), 0.45f, zOffset), new Vector3(0.2f, 0.9f, depth + 0.4f), "Mat_Metal_Panel");
        }

        private static void CreateChasmHazardPit(Vector3 triggerCenter, Vector3 triggerSize, Vector3 baseCenter, Vector3 baseSize)
        {
            var floorBase = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floorBase.name = "ChasmBase";
            floorBase.transform.position = baseCenter;
            floorBase.transform.localScale = baseSize;
            Material darkMat = LoadMaterial("Mat_ExitPortal_Inactive");
            if (darkMat != null) floorBase.GetComponent<Renderer>().sharedMaterial = darkMat;

            var hazard = new GameObject("ChasmHazard");
            hazard.transform.position = triggerCenter;
            var col = hazard.AddComponent<BoxCollider>();
            col.isTrigger = true;
            col.size = triggerSize;
            hazard.AddComponent<HazardZone>();
        }

        private static void CreateWallObject(Transform parent, Vector3 pos, Vector3 scale, string materialName = "Mat_Wall_Lab")
        {
            var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.name = "Wall";
            wall.transform.SetParent(parent);
            wall.transform.localPosition = pos;
            wall.transform.localScale = scale;
            Material mat = LoadMaterial(materialName);
            if (mat != null) wall.GetComponent<Renderer>().sharedMaterial = mat;
        }

        private static void CreateWall(Vector3 pos, Vector3 scale, string materialName = "Mat_Wall_Lab")
        {
            var wallParent = GameObject.Find("Walls") ?? new GameObject("Walls");
            CreateWallObject(wallParent.transform, pos, scale, materialName);
        }

        private static void CreateSpawnPoint(Vector3 position)
        {
            var spawn = new GameObject("PlayerSpawn");
            spawn.transform.position = position;
        }

        private static GameObject CreatePuzzleObject(string prefabType, Vector3 position, Quaternion? rotation = null, Vector3? scale = null)
        {
            string prefabPath = $"{PrefabsFolder}/PuzzleObjects/{prefabType}.prefab";
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);

            GameObject obj = prefab != null
                ? (GameObject)PrefabUtility.InstantiatePrefab(prefab)
                : new GameObject(prefabType);

            obj.transform.position = position;
            if (rotation.HasValue)
                obj.transform.rotation = rotation.Value;
            if (scale.HasValue)
                obj.transform.localScale = scale.Value;

            // Ensure every Placed Interactable receives a distinct serialized GUID
            var objId = obj.GetComponent<ObjectIdentifier>();
            if (objId != null)
            {
                objId.GenerateNewGuid();
                EditorUtility.SetDirty(objId);
            }

            return obj;
        }

        private static void WireDoor(GameObject doorObj, DoorController.ActivationLogic logic, params MonoBehaviour[] sources)
        {
            var door = doorObj.GetComponent<DoorController>();
            if (door == null) return;

            SerializedObject so = new SerializedObject(door);
            so.FindProperty("logic").enumValueIndex = (int)logic;
            SerializedProperty listProp = so.FindProperty("activationSources");
            listProp.arraySize = sources.Length;
            for (int i = 0; i < sources.Length; i++)
                listProp.GetArrayElementAtIndex(i).objectReferenceValue = sources[i];
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void WireLaser(GameObject laserObj, params MonoBehaviour[] sources)
        {
            var laser = laserObj.GetComponent<LaserBarrier>();
            if (laser == null) return;

            SerializedObject so = new SerializedObject(laser);
            SerializedProperty listProp = so.FindProperty("_activationSources");
            listProp.arraySize = sources.Length;
            for (int i = 0; i < sources.Length; i++)
                listProp.GetArrayElementAtIndex(i).objectReferenceValue = sources[i];
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void ConfigureTimedSwitch(GameObject switchObj, float duration)
        {
            var ts = switchObj.GetComponent<TimedSwitch>();
            if (ts == null) return;

            SerializedObject so = new SerializedObject(ts);
            so.FindProperty("_activeDuration").floatValue = duration;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void CreateMovingPlatformWithWaypoints(Vector3 start, Vector3 end, float speed, float dockDuration)
        {
            GameObject platform = CreatePuzzleObject("MovingPlatform", start);
            MovingPlatform mp = platform.GetComponent<MovingPlatform>() ?? platform.AddComponent<MovingPlatform>();

            var wp0 = new GameObject("Waypoint_0");
            wp0.transform.position = start;
            var wp1 = new GameObject("Waypoint_1");
            wp1.transform.position = end;

            SerializedObject so = new SerializedObject(mp);
            SerializedProperty wpProp = so.FindProperty("_waypoints");
            wpProp.arraySize = 2;
            wpProp.GetArrayElementAtIndex(0).objectReferenceValue = wp0.transform;
            wpProp.GetArrayElementAtIndex(1).objectReferenceValue = wp1.transform;
            so.FindProperty("_speed").floatValue = speed;
            so.FindProperty("_dockDuration").floatValue = dockDuration;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static GameObject CreateLaserBarrierInScene(Vector3 startPos, Vector3 endPos)
        {
            var laserObj = new GameObject("LaserBarrier");
            laserObj.transform.position = startPos;
            Vector3 diff = endPos - startPos;
            float length = Mathf.Max(0.1f, diff.magnitude);
            laserObj.transform.forward = diff.normalized;

            var lr = laserObj.AddComponent<LineRenderer>();
            lr.useWorldSpace = true;
            lr.positionCount = 2;
            lr.startWidth = 0.09f;
            lr.endWidth = 0.09f;
            lr.SetPosition(0, startPos);
            lr.SetPosition(1, endPos);
            Material laserMat = LoadMaterial("Mat_Laser");
            if (laserMat != null) lr.sharedMaterial = laserMat;

            var sp = new GameObject("StartPoint");
            sp.transform.SetParent(laserObj.transform, false);
            sp.transform.localPosition = Vector3.zero;

            var ep = new GameObject("EndPoint");
            ep.transform.SetParent(laserObj.transform, false);
            ep.transform.localPosition = new Vector3(0f, 0f, length);

            // Visual emitter posts at both endpoints
            CreateEmitterPost(laserObj.transform, "EmitterPost_A", Vector3.zero);
            CreateEmitterPost(laserObj.transform, "EmitterPost_B", new Vector3(0f, 0f, length));

            // Oriented beam trigger box aligned along local +Z from 0 to length
            var trigger = laserObj.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.center = new Vector3(0f, 0.25f, length * 0.5f);
            trigger.size = new Vector3(0.28f, 1.5f, length);

            var barrier = laserObj.AddComponent<LaserBarrier>();
            SerializedObject so = new SerializedObject(barrier);
            so.FindProperty("_startPoint").objectReferenceValue = sp.transform;
            so.FindProperty("_endPoint").objectReferenceValue = ep.transform;
            so.FindProperty("_lineRenderer").objectReferenceValue = lr;
            so.ApplyModifiedPropertiesWithoutUndo();

            return laserObj;
        }

        private static void CreateEmitterPost(Transform parent, string name, Vector3 localPos)
        {
            var post = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            post.name = name;
            post.transform.SetParent(parent, false);
            post.transform.localPosition = localPos + new Vector3(0f, -0.05f, 0f);
            post.transform.localScale = new Vector3(0.2f, 0.45f, 0.2f);
            Material mat = LoadMaterial("Mat_Metal_Panel");
            if (mat != null) post.GetComponent<Renderer>().sharedMaterial = mat;
        }

        private static void CreateSystemsAndUI(Vector3 spawnPos, LevelConfiguration cfg)
        {
            var systemsRoot = new GameObject("--- SYSTEMS ---");
            systemsRoot.AddComponent<LoopClock>();
            systemsRoot.AddComponent<TimeLoopManager>();
            systemsRoot.AddComponent<ActionRecorder>();
            var em = systemsRoot.AddComponent<EchoManager>();
            WireEchoManager(em);

            // Standalone-play support managers (auto-deduped if already carried over from MainMenu)
            var gmObj = new GameObject("GameManager");
            var gm = gmObj.AddComponent<GameManager>();
            SerializedObject gmSo = new SerializedObject(gm);
            gmSo.FindProperty("_initialState").enumValueIndex = (int)GameState.Gameplay;
            gmSo.ApplyModifiedPropertiesWithoutUndo();

            var amObj = new GameObject("AudioManager");
            var am = amObj.AddComponent<AudioManager>();
            WireAudioManager(am);

            // Player
            string playerPrefabPath = $"{PrefabsFolder}/Characters/Player.prefab";
            GameObject playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(playerPrefabPath);
            GameObject player = playerPrefab != null
                ? (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab)
                : new GameObject("Player");

            player.transform.position = spawnPos;
            var pih = player.GetComponent<PlayerInputHandler>() ?? player.AddComponent<PlayerInputHandler>();
            InputActionAsset inputActions = AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputActionsPath);
            if (inputActions != null)
            {
                SerializedObject pihSo = new SerializedObject(pih);
                pihSo.FindProperty("_inputActions").objectReferenceValue = inputActions;
                pihSo.ApplyModifiedPropertiesWithoutUndo();
            }

            // Level Initializer
            var initObj = new GameObject("LevelInitializer");
            var init = initObj.AddComponent<LevelInitializer>();
            SerializedObject initSo = new SerializedObject(init);
            initSo.FindProperty("_levelConfig").objectReferenceValue = cfg;
            initSo.FindProperty("_levelDisplayName").stringValue = cfg != null ? cfg.LevelName : "Level";
            initSo.FindProperty("_objectiveText").stringValue = cfg != null ? cfg.ObjectiveText : "";
            initSo.FindProperty("_loopDurationOverride").floatValue = 0f;
            initSo.FindProperty("_cameraSizeOverride").floatValue = 0f;
            initSo.ApplyModifiedPropertiesWithoutUndo();

            // UI Canvases + EventSystem
            InstantiateUICanvas("GameplayHUDCanvas");
            InstantiateUICanvas("PauseMenuCanvas");
            InstantiateUICanvas("LevelCompleteCanvas");
            CreateEventSystem();
        }

        private static LevelConfiguration CreateOrUpdateLevelConfig(
            int levelNum, string objective,
            Vector3 spawnPos, float loopDuration, float cameraSize)
        {
            string assetPath = $"{ConfigsFolder}/LevelConfig_{levelNum:00}.asset";
            var existing = AssetDatabase.LoadAssetAtPath<LevelConfiguration>(assetPath);
            var cfg = existing != null ? existing : ScriptableObject.CreateInstance<LevelConfiguration>();

            SerializedObject so = new SerializedObject(cfg);
            so.FindProperty("_levelName").stringValue = LevelManager.GetCampaignTitle(levelNum - 1);
            so.FindProperty("_levelNumber").intValue = levelNum;
            so.FindProperty("_loopDuration").floatValue = loopDuration;
            so.FindProperty("_cameraOrthoSize").floatValue = cameraSize;
            so.FindProperty("_playerSpawnPosition").vector3Value = spawnPos;
            so.FindProperty("_objectiveText").stringValue = objective;
            so.ApplyModifiedPropertiesWithoutUndo();

            if (existing == null)
                AssetDatabase.CreateAsset(cfg, assetPath);
            else
                EditorUtility.SetDirty(cfg);

            return cfg;
        }

        private static void WireEchoManager(EchoManager em)
        {
            GameObject echoPrefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabsFolder}/Echoes/Echo.prefab");
            if (echoPrefab == null) return;

            SerializedObject so = new SerializedObject(em);
            so.FindProperty("_echoPrefab").objectReferenceValue = echoPrefab;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void WireAudioManager(AudioManager am)
        {
            SerializedObject so = new SerializedObject(am);
            AssignClip(so, "_menuMusic", $"{AudioGenerator.MusicFolder}/mus_ambient_lab.wav");
            AssignClip(so, "_gameplayMusic", $"{AudioGenerator.MusicFolder}/mus_gameplay_loop.wav");
            AssignClip(so, "_ambientHum", $"{AudioGenerator.MusicFolder}/mus_ambient_lab.wav");
            AssignClip(so, "_plateActivateSFX", $"{AudioGenerator.SfxFolder}/sfx_plate_activate.wav");
            AssignClip(so, "_switchClickSFX", $"{AudioGenerator.SfxFolder}/sfx_switch_click.wav");
            AssignClip(so, "_doorOpenSFX", $"{AudioGenerator.SfxFolder}/sfx_door_open.wav");
            AssignClip(so, "_resetWhooshSFX", $"{AudioGenerator.SfxFolder}/sfx_reset_whoosh.wav");
            AssignClip(so, "_warningBeepSFX", $"{AudioGenerator.SfxFolder}/sfx_warning_beep.wav");
            AssignClip(so, "_levelCompleteSFX", $"{AudioGenerator.SfxFolder}/sfx_level_complete.wav");
            AssignClip(so, "_laserResetSFX", $"{AudioGenerator.SfxFolder}/sfx_laser_reset.wav");
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void AssignClip(SerializedObject so, string propName, string assetPath)
        {
            AudioClip clip = AssetDatabase.LoadAssetAtPath<AudioClip>(assetPath);
            if (clip != null)
                so.FindProperty(propName).objectReferenceValue = clip;
        }

        private static void InstantiateUICanvas(string prefabName)
        {
            string path = $"{PrefabsFolder}/UI/{prefabName}.prefab";
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab != null)
                PrefabUtility.InstantiatePrefab(prefab);
        }

        private static void CreateEventSystem()
        {
            if (Object.FindAnyObjectByType<EventSystem>() != null) return;
            var es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            // Leave InputSystemUIInputModule on Unity's DefaultInputActions so UI Point/Click/Navigate/Submit/Cancel all function cleanly
            es.AddComponent<InputSystemUIInputModule>();
        }

        private static void CreateDecorativeElement(string type, Vector3 position)
        {
            string prefabPath = $"{PrefabsFolder}/Environment/{type}.prefab";
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            GameObject obj = prefab != null
                ? (GameObject)PrefabUtility.InstantiatePrefab(prefab)
                : GameObject.CreatePrimitive(PrimitiveType.Cylinder);

            obj.name = type;
            obj.transform.position = position;
        }

        private static Material LoadMaterial(string materialName)
        {
            return AssetDatabase.LoadAssetAtPath<Material>($"{AssetGenerator.MaterialsFolder}/{materialName}.mat");
        }

        private static void SaveLevel(UnityEngine.SceneManagement.Scene scene, int levelNumber)
        {
            LevelPresentation.Apply(levelNumber, Camera.main);
            string sceneName = LevelManager.GetCampaignSceneName(levelNumber - 1);
            string path = $"{LevelsFolder}/{sceneName}.unity";
            EditorSceneManager.SaveScene(scene, path);
            Debug.Log($"[LevelBuilder] Saved: {path}");
        }
    }
}
#endif
