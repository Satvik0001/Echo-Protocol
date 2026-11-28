# Changelog

All notable changes to the **Echo Protocol** project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

---

## [0.1.0] - 2026-11-26
### Milestone 1: Core Playable Mechanic

#### Added
- **Core Architecture**:
  - `GameManager` singleton state machine managing top-level game states (`MainMenu`, `Loading`, `Gameplay`, `Paused`, `Resetting`, `LevelComplete`, `LevelTransition`).
  - `LoopClock` authoritative countdown timer (15.0 seconds default) with warning events and time tracking.
  - `TimeLoopManager` coordinating loop lifecycles, action finalization, world resets, and Echo instantiation.
  - `LevelConfiguration` ScriptableObject and `LevelManager` scene loading infrastructure.

- **Timeline & Recording System**:
  - `ActionRecorder` recording at 30Hz in `FixedUpdate` for frame-accurate playback.
  - `RecordedFrame` struct storing timestamp, position, rotation, movement state, and animation state.
  - `RecordedInteraction` struct storing timestamps, target IDs, and interaction types.
  - `TimelineRecording` data container supporting interpolation and immutable finalization.
  - `EchoReplayController` driving playback and interaction execution from recorded frames.
  - `EchoManager` managing active Echo instances and pool resets.

- **Player Controller**:
  - `PlayerController` featuring CharacterController-based 45-degree isometric movement with smooth rotation and acceleration.
  - `PlayerInputHandler` integrating Unity's new Input System (`EchoProtocolActions.inputactions`).
  - `PlayerInteraction` spherical query system for `IInteractable` components.

- **Puzzle Mechanics**:
  - `IResettable`, `IInteractable`, and `IActivationSource` core puzzle interfaces.
  - `ResettableObject` abstract base class with automatic registration.
  - `PressurePlate` supporting multi-occupant detection for Player and Echoes.
  - `DoorController` with AND/OR logic and smooth lerped translation.
  - `TimedSwitch`, `LaserBarrier`, `MovingPlatform`, and `ExitPortal` puzzle components.

- **Utilities**:
  - `ResettableRegistry` static registry coordinating world state capture and reset without scene reloads.
  - `ObjectIdentifier` GUID component for reliable cross-timeline object tracking.

- **Editor Tools**:
  - `EchoProtocolToolkit` (`Tools > Echo Protocol > Development Toolkit`) with project validator, level switcher, resettable object tracker, puzzle connection checker, level template generator, and asset stats.

- **Automated Testing**:
  - Assembly definitions `EchoProtocol.Tests.EditMode` and `EchoProtocol.Tests.PlayMode`.
  - Comprehensive EditMode unit tests for `TimelineRecording`, `ResettableRegistry`, `GameState`, and `LoopClock`.

- **Documentation**:
  - `GAME_DESIGN_DOCUMENT.md` covering game concept, core loop, 5 level walkthroughs, controls, and Echo rules.
  - `PROJECT_STATE.md` documenting current milestone status and architectural mapping.
  - `BUG_TRACKER.md` tracking reported issues and triage workflows.
  - `TEST_REPORT.md` documenting automated test suites and QA procedures.
