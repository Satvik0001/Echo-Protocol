# Echo Protocol — Decision Log

| # | Date | Decision | Rationale |
|---|------|----------|-----------|
| 1 | 2026-11-26 | Use CharacterController, not Rigidbody | Deterministic grounded movement; no physics jitter; easier to record and replay exactly |
| 2 | 2026-11-26 | Record at 30Hz in FixedUpdate, interpolate playback | Frame-rate independent; smooth replay; manageable data size (~450 frames per 15s loop) |
| 3 | 2026-11-26 | Immutable TimelineRecording after finalization | Prevents accidental corruption; ensures Echo replay is always identical |
| 4 | 2026-11-26 | No scene reload on reset — IResettable pattern | Avoids expensive scene reload every 15s; maintains object references; smoother experience |
| 5 | 2026-11-26 | LoopClock as single time authority | All Echoes and timed objects sync to one clock; prevents drift |
| 6 | 2026-11-26 | Event-driven puzzle activation (IActivationSource) | Decoupled design; doors/lasers listen to sources; easy to compose complex conditions |
| 7 | 2026-11-26 | Shared workspace per agent (swarm share) | Each agent gets own working copy; prevents file conflicts; can build/test independently |
| 8 | 2026-11-26 | Custom inputactions, not modifying default | Keeps default InputSystem_Actions.inputactions intact; our game needs different actions |
