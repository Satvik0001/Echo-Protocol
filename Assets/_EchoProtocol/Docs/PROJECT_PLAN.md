# Echo Protocol — Project Plan

## Milestone 0: Project Inspection & Agent Config ✅
- [x] Inspect Unity project structure
- [x] Verify Unity 6000.1.17f1 with URP and Input System
- [x] Create directory structure
- [x] Write architecture documentation
- [x] Configure agent swarm

## Milestone 1: Core Playable Mechanic
- [ ] Create EchoProtocol input actions (Move, Interact, ResetTime, RestartLevel, Pause)
- [ ] Implement GameManager and GameState
- [ ] Implement LoopClock and TimeLoopManager
- [ ] Implement PlayerController with isometric movement
- [ ] Implement PlayerInputHandler
- [ ] Implement ActionRecorder (30Hz fixed-rate recording)
- [ ] Implement TimelineRecording (immutable data model)
- [ ] Implement EchoManager and EchoReplayController
- [ ] Implement IResettable and ResettableRegistry
- [ ] Implement PressurePlate and DoorController
- [ ] Create basic test room scene
- [ ] Create basic player and echo prefabs
- [ ] Set up isometric camera
- [ ] Verify: record → reset → echo replays → pressure plate works → door opens

## Milestone 2: Complete Puzzle Framework
- [ ] Implement TimedSwitch
- [ ] Implement LaserBarrier
- [ ] Implement MovingPlatform
- [ ] Implement ExitPortal
- [ ] Implement LevelManager and LevelConfiguration
- [ ] Support multiple Echoes
- [ ] Level restart (clear all echoes)
- [ ] Level completion flow
- [ ] Manual reset before timer expires
- [ ] Write EditMode tests for recording, reset, puzzle logic
- [ ] Write PlayMode tests for integration

## Milestone 3: Five Playable Levels
- [ ] Level 01 — First Echo (tutorial)
- [ ] Level 02 — Two of Me (dual plates)
- [ ] Level 03 — Perfect Timing (timed switch + bridge)
- [ ] Level 04 — Security Breach (lasers + multi-switches)
- [ ] Level 05 — The Paradox (all mechanics combined)
- [ ] Verify each level solvable
- [ ] Document walkthroughs

## Milestone 4: Art & Visual Polish
- [ ] Modular lab environment prefabs (walls, floors, panels, doors, etc.)
- [ ] Procedural player character model
- [ ] Holographic Echo materials and effects
- [ ] URP post-processing (bloom, AO, color grading)
- [ ] Temporal reset VFX
- [ ] Echo spawn VFX
- [ ] Lighting per level
- [ ] Camera improvements and wall fading

## Milestone 5: UI, Audio & Presentation
- [ ] Main menu with animated background
- [ ] Level selection screen
- [ ] Gameplay HUD (timer, loop count, echo count, objective)
- [ ] Timeline visualization
- [ ] Pause menu
- [ ] Level complete screen
- [ ] Settings menu
- [ ] Audio manager with mixer groups
- [ ] Synthesized sound effects
- [ ] Save/load system

## Milestone 6: Testing & Final Delivery
- [ ] All compilation errors resolved
- [ ] All tests pass
- [ ] All 5 levels played through
- [ ] Edge case testing (rapid reset, pause timing, etc.)
- [ ] Performance review
- [ ] Final documentation
- [ ] Windows build (if possible)
- [ ] Final QA report
