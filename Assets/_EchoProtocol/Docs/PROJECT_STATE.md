# Echo Protocol — Project State

## Current Status: Milestone 3 Complete (Level Generation Ready)

**Last Updated:** 2026-11-26

## Milestone Progress

| Milestone | Status | Description |
|---|---|---|
| M0: Project Setup | ✅ Done | Directory structure, packages verified |
| M1: Architecture | ✅ Done | Technical design, documentation |
| M2: Core Systems | ✅ Done | 45 C# scripts, all gameplay systems |
| M3: Level Scenes | ✅ Done | LevelBuilder editor script for all 5 levels + MainMenu |
| M4: Art & Polish | 🔲 Pending | Run editor scripts in Unity, add decorations |
| M5: UI & Audio | 🔲 Pending | Wire UI prefabs, add placeholder audio |
| M6: Testing & QA | 🔲 Pending | Play-test, automated tests, final build |

## Script Count: 45 C# files

### Core (7)
- GameState.cs, GameManager.cs, LoopClock.cs, TimeLoopManager.cs
- LevelConfiguration.cs, LevelManager.cs, LevelInitializer.cs *(NEW)*

### Player (4)
- PlayerController.cs, PlayerInputHandler.cs, PlayerInteraction.cs, PlayerAnimationController.cs

### Timeline (6)
- RecordedFrame.cs, RecordedInteraction.cs, TimelineRecording.cs
- ActionRecorder.cs, EchoReplayController.cs, EchoManager.cs

### Puzzle (9)
- IResettable.cs, IInteractable.cs, IActivationSource.cs, ResettableObject.cs
- PressurePlate.cs, DoorController.cs, TimedSwitch.cs
- LaserBarrier.cs, MovingPlatform.cs, ExitPortal.cs

### UI (8)
- UITheme.cs, HUDController.cs, MainMenuController.cs, PauseMenuController.cs
- LevelCompleteController.cs, SettingsController.cs
- TemporalEffectsController.cs, TimelineVisualization.cs

### Audio/Persistence (3)
- AudioManager.cs, SaveManager.cs, SettingsManager.cs

### Utilities (2)
- ResettableRegistry.cs, ObjectIdentifier.cs

### Editor (6)
- AssetGenerator.cs, PrefabGenerator.cs, CameraSetup.cs
- UIGenerator.cs, EchoProtocolToolkit.cs, LevelBuilder.cs *(NEW)*

### Tests (3)
- TimelineRecordingTests.cs, ResettableRegistryTests.cs, GameStateTests.cs

## Known Issues
- Audio clips are placeholder (no actual .wav/.ogg files yet)
- Puzzle object connections (door→plate wiring) must be done in Unity Inspector after scene generation
- LevelConfiguration ScriptableObject assets must be created via Unity's Create menu

## Next Steps for User
1. Open Unity Editor with the project
2. Run **Tools > Echo Protocol > Generate Assets** (creates 16 URP materials)
3. Run **Tools > Echo Protocol > Generate Prefabs** (creates Player, Echo, environment, puzzle prefabs)
4. Run **Tools > Echo Protocol > Generate UI Prefabs** (creates 4 UI canvas prefabs)
5. Run **Tools > Echo Protocol > Generate All Level Scenes** (creates 5 levels + MainMenu)
6. Add all 6 scenes to Build Settings (MainMenu first, then Levels 1-5)
7. Wire puzzle connections in each level's Inspector
8. Play test!
