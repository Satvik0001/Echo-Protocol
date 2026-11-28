# Echo Protocol — Technical Architecture

## Project Configuration
- **Unity Version**: 6000.1.17f1
- **Render Pipeline**: URP (com.unity.render-pipelines.universal 17.1.0)
- **Input System**: com.unity.inputsystem 1.14.0
- **Test Framework**: com.unity.test-framework 1.5.1
- **Color Space**: Linear (m_ActiveColorSpace: 1)
- **Platform**: Windows PC (future: Android/iOS)

## System Architecture

### Game State Machine
```
MainMenu → Loading → Gameplay → Paused → LevelComplete → LevelSelect
                       ↕
                    Resetting (sub-state of Gameplay)
```

### Core Systems

#### 1. GameManager (Singleton)
- Owns the game state machine
- Coordinates level loading, pause, resume
- Entry point for all state transitions

#### 2. TimeLoopManager
- Owns the authoritative LoopClock (countdown from 15.0s)
- Triggers reset sequence on timer expiry or manual reset (R key)
- Coordinates: stop clock → finalize recording → play VFX → restore world → spawn echo → restart clock
- Prevents duplicate/overlapping resets via state flag

#### 3. ActionRecorder
- Records at ~30 Hz fixed rate (FixedUpdate, Time.fixedDeltaTime = 0.033333)
- Captures: position, rotation, movement state, animation state, interaction events
- Uses RecordedFrame struct (timestamp, pos, rot, moveState, animState)
- Interaction events stored separately with timestamps and target IDs
- Recording is finalized into an immutable TimelineRecording on loop end

#### 4. EchoManager / EchoReplayController
- Spawns Echo prefab per completed TimelineRecording
- Each Echo independently interpolates through its recording's frames
- All Echoes sync to the same LoopClock.ElapsedTime
- Echoes trigger interactions at recorded timestamps
- Echoes that ended early (manual reset) hold final position for remainder

#### 5. World Reset (IResettable pattern)
- All resettable objects implement IResettable { void CaptureInitialState(); void ResetToInitialState(); }
- ResettableRegistry tracks all registered objects
- Reset sequence: disable input → stop clock → finalize → VFX → reset all → reposition player → spawn echoes → start clock

### Puzzle Components (all implement IResettable + relevant interfaces)
- **PressurePlate**: IActivationSource, trigger-based occupancy counting
- **DoorController**: Listens to IActivationSource(s), AND/OR logic, smooth lerp open/close
- **TimedSwitch**: IInteractable + IActivationSource, configurable duration timer
- **LaserBarrier**: Listens to IActivationSource(s), blocks movement, triggers reset on contact
- **MovingPlatform**: Waypoint-based movement synced to LoopClock, parents player on contact
- **ExitPortal**: Listens to IActivationSource(s), player-only trigger, fires level complete

### Input Architecture
- Custom EchoProtocolActions.inputactions with actions: Move, Interact (E), ResetTime (R), RestartLevel (Backspace), Pause (Escape)
- PlayerInputHandler reads actions and delegates to PlayerController / TimeLoopManager
- Movement relative to isometric camera (45° rotated)

### Camera
- Orthographic, rotation (0, 45, 0), tilt ~40°
- Orthographic size per-level via LevelConfiguration ScriptableObject
- Smooth follow with configurable offset

### Recording Data Model
```csharp
struct RecordedFrame {
    float timestamp;      // seconds since loop start
    Vector3 position;
    Quaternion rotation;
    byte moveState;       // 0=idle, 1=walking
    byte animState;       // animation hash index
}

struct RecordedInteraction {
    float timestamp;
    string targetId;      // stable GameObject identifier
    InteractionType type; // enum: PressurePlateEnter, PressurePlateExit, SwitchActivate, etc.
}

class TimelineRecording {
    List<RecordedFrame> frames;        // immutable after finalization
    List<RecordedInteraction> interactions;
    float duration;                     // actual recording length
    bool wasManualReset;
}
```

### File Organization
```
Assets/_EchoProtocol/
  Scripts/
    Core/       — GameManager, GameState, LevelManager, TimeLoopManager, LoopClock, LevelConfiguration
    Player/     — PlayerController, PlayerInputHandler, PlayerInteraction, PlayerAnimationController
    Timeline/   — ActionRecorder, TimelineRecording, RecordedFrame, RecordedInteraction, EchoReplayController, EchoManager
    Puzzle/     — IResettable, IInteractable, IActivationSource, ResettableObject, PressurePlate, DoorController, TimedSwitch, LaserBarrier, MovingPlatform, ExitPortal
    UI/         — HUDController, MainMenuController, PauseMenuController, LevelCompleteController, TemporalEffectsController, TimelineVisualization
    Audio/      — AudioManager
    Persistence/ — SaveManager, SettingsManager
    Utilities/  — ResettableRegistry, ObjectIdentifier
    Editor/     — EchoProtocolToolkit (editor window)
```

### Color Palette (hex)
| Name | Hex |
|---|---|
| Porcelain White | #E8EDF2 |
| Graphite Grey | #26313D |
| Dark Navy | #111B2B |
| Temporal Cyan | #48D9FF |
| Echo Violet | #A879FF |
| Success Green | #4CE0A0 |
| Hazard Red | #FF5364 |

## Key Design Decisions
1. **No scene reload on reset** — explicit IResettable pattern for all objects
2. **Fixed-rate recording** — FixedUpdate at 30Hz, interpolated playback
3. **Immutable recordings** — TimelineRecording sealed after finalization
4. **Event-driven puzzles** — IActivationSource events, not polling
5. **CharacterController** — deterministic grounded movement, no rigidbody physics
6. **LoopClock as authority** — single time source for all Echoes and timed objects
