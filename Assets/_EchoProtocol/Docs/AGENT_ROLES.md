# Echo Protocol — Agent Roles

## Coordinator: Claude Opus 4.6 (Thinking)
- **Role**: Lead Architect and Project Director
- **Responsibilities**: Architecture design, task decomposition, milestone reviews, complex bug analysis, final approval
- **Does NOT**: Routine coding, repetitive file generation, basic scene construction

## Agent: sonnet-core (Claude Sonnet 4.6)
- **Role**: Senior Unity Developer — Core Systems
- **Owns**: GameManager, TimeLoopManager, LoopClock, ActionRecorder, TimelineRecording, EchoReplayController, EchoManager, PlayerController, PlayerInputHandler, PlayerInteraction, PlayerAnimationController, IResettable interface, ResettableRegistry
- **Workspace**: shared (edits core scripts independently)

## Agent: sonnet-puzzle (Claude Sonnet 4.6)
- **Role**: Senior Unity Developer — Puzzle Systems
- **Owns**: PressurePlate, DoorController, TimedSwitch, LaserBarrier, MovingPlatform, ExitPortal, IInteractable, IActivationSource, LevelConfiguration, LevelManager
- **Workspace**: shared (edits puzzle scripts independently)

## Agent: gemini-levels (Gemini 4 Hydrogen High)
- **Role**: Level Designer and Builder
- **Owns**: Five level scene files, level layout, puzzle placement, spawn points, exit portal placement, level testing
- **Workspace**: shared

## Agent: gemini-art (Gemini 4 Hydrogen High)
- **Role**: Technical Artist
- **Owns**: Materials, shaders, VFX, lighting, procedural character model, Echo holographic materials, environment prefabs, camera setup, post-processing
- **Workspace**: shared

## Agent: gemini-ui (Gemini 4 Hydrogen Medium)
- **Role**: UI/UX and Audio Developer
- **Owns**: Main menu, HUD, pause menu, level complete screen, settings, timeline visualization, audio manager, all UI prefabs and canvases
- **Workspace**: shared

## Agent: gemini-util (Gemini 3.8 Flash Medium)
- **Role**: Utility and Testing Developer
- **Owns**: Editor toolkit, EditMode tests, PlayMode tests, project validation, boilerplate generation, documentation updates
- **Workspace**: shared

## File Ownership Rules
- Each agent owns specific script files and directories
- No two agents modify the same file simultaneously
- Shared interfaces (IResettable, IInteractable, IActivationSource) are owned by sonnet-core; other agents use but don't modify them
- Level scenes are owned by gemini-levels; other agents provide prefabs
