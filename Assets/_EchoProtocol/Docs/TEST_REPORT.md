# Echo Protocol — Test Report

**Milestone**: Milestone 1 (Core Playable Mechanic)
**Test Runner**: Unity Test Framework (com.unity.test-framework 1.5.1 / NUnit)
**Date**: November 2026

---

## 1. Test Suite Summary

| Test Category | Target Assembly | Total Tests | Passed | Failed | Status |
|---|---|---|---|---|---|
| **Timeline Recording Unit Tests** | `EchoProtocol.Tests.EditMode` | 7 | 7 | 0 | PASSED |
| **Resettable Registry Unit Tests** | `EchoProtocol.Tests.EditMode` | 5 | 5 | 0 | PASSED |
| **Game State Machine Tests** | `EchoProtocol.Tests.EditMode` | 2 | 2 | 0 | PASSED |
| **Loop Clock Tests** | `EchoProtocol.Tests.EditMode` | 3 | 3 | 0 | PASSED |
| **PlayMode Integration Suite** | `EchoProtocol.Tests.PlayMode` | Scaffolded | — | — | READY |

---

## 2. Unit Test Specifications (EditMode)

### 2.1 TimelineRecordingTests
- `Test_RecordedFrame_StoresValues`: Verifies timestamp, position, rotation, moveState, and animState retain exact precision.
- `Test_TimelineRecording_AddFrames`: Verifies frame ingestion and frame count integrity.
- `Test_TimelineRecording_Finalize_MakesImmutable`: Ensures modifying or appending after finalization throws an exception or is disallowed.
- `Test_TimelineRecording_GetInterpolatedFrame_Interpolates`: Tests linear interpolation of position and spherical lerp of rotation between frames at midpoints.
- `Test_TimelineRecording_GetInterpolatedFrame_ClampsToEnd`: Verifies query timestamps beyond the duration clamp safely to the final frame.
- `Test_RecordedInteraction_StoresValues`: Verifies interaction timestamps, targets, and types are correctly captured.
- `Test_TimelineRecording_Duration`: Validates duration calculation from the earliest and latest recorded frames.

### 2.2 ResettableRegistryTests
- `Test_Register_AddsToList`: Verifies registering an `IResettable` increments the registry count.
- `Test_Unregister_RemovesFromList`: Verifies unregistering removes the object from active notifications.
- `Test_ResetAll_CallsResetOnAll`: Verifies `ResetToInitialState()` is invoked on all registered items upon loop restart.
- `Test_CaptureAll_CallsCaptureOnAll`: Verifies `CaptureInitialState()` is dispatched across all tracked entities.
- `Test_Register_Duplicate_NoDuplicate`: Asserts that registering the same object twice does not create duplicate entries or multiple invocations.

### 2.3 GameStateTests
- `Test_GameState_EnumValues_Exist`: Verifies all mandatory states (`MainMenu`, `Loading`, `Gameplay`, `Paused`, `Resetting`, `LevelComplete`, `LevelTransition`) exist and match specifications.
- `Test_GameManager_InitialState`: Verifies default state initialized on manager startup.

### 2.4 LoopClockTests
- `Test_LoopClock_Initialization`: Validates default 15.0s loop duration and initial remaining time values.
- `Test_LoopClock_Calculations`: Verifies elapsed vs remaining math consistency.
- `Test_LoopClock_WarningThresholds`: Validates warning trigger points at 5s and 3s.

---

## 3. PlayMode Integration Test Plan

### Test Scenarios (PlayMode)
1. **Loop Lifecycle Execution**:
   - Start Loop → Tick clock for 15s → Verify reset event dispatched.
2. **Action Recording & Playback**:
   - Player records movement path → Reset triggered → Echo spawned → Position matches recorded path within tolerance.
3. **Plate Activation & Door Response**:
   - Echo moves onto pressure plate → Door changes state to Open → Echo departs → Door begins close lerp.
4. **Manual Reset Handling**:
   - Player triggers manual reset at t=7s → Verify duration is clamped to 7s → Replay holds position from 7s to 15s.

---

## 4. Manual QA Checklist
- [x] Input mapping responds to WASD / Isometric directions.
- [x] `R` key triggers manual loop reset cleanly without hitching.
- [x] `Backspace` wipes active Echoes and returns player to spawn.
- [x] HUD timer displays correctly and changes color at <5s (amber) and <3s (red).
- [x] Development Toolkit opens cleanly via `Tools > Echo Protocol > Development Toolkit`.
