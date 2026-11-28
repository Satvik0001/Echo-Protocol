# Echo Protocol

**Echo Protocol** is a 3D isometric puzzle-adventure game with time-loop mechanics built in Unity, set in the 1970s municipal station **Lower Reach Flood Control**.

---

## Overview

In *Echo Protocol*, you solve environmental puzzles by recording your actions and replaying them as echoes alongside your future self:

- **Five Reusable Echo Slots**: Each level gives you up to five echo slots. On rewind, unexpired recordings replay from the start of the loop.
- **6-Second Echo Lifetime**: Live echoes share a 6-second `LoopClock` window before disappearing and returning their slots for reuse.
- **10-Level Campaign**: Progresses from foundational echo recording and combination puzzles (Levels 1–2) through switches, ferries, chasms, and lasers (Levels 3–4), up to gate relays, remote overrides, synchronized switch locks, and a five-recording finale (Levels 6–10).
- **World & Narrative**: Set in Lower Reach Flood Control, featuring an operator handbook, recovered shift records, and original 48-second scores.

---

## Tech Stack

- **Engine**: Unity `6000.1.17f1` (Unity 6)
- **Render Pipeline**: Universal Render Pipeline (URP `17.1.0`)
- **Input**: Unity Input System (`1.14.0`)
- **UI**: Unity uGUI (`2.0.0`) & TextMesh Pro
- **Navigation & Timeline**: AI Navigation (`2.0.8`), Timeline (`1.8.7`)

---

## Repository Structure

Only the essential Unity project directories are tracked in this repository (`Library/`, `Temp/`, `Logs/`, `Builds/`, and IDE files are excluded via `.gitignore`):

```text
Echo-Protocol/
├── Assets/
│   ├── _EchoProtocol/
│   │   ├── Art/
│   │   ├── Audio/
│   │   ├── Docs/
│   │   ├── Prefabs/
│   │   ├── Scenes/
│   │   ├── ScriptableObjects/   # LevelConfig_01 – LevelConfig_10
│   │   ├── Scripts/             # Core, Player, Puzzle, Timeline, Audio, Persistence, UI, Editor, Utilities
│   │   ├── Settings/            # Input actions & URP volume profiles
│   │   └── Tests/               # EditMode & PlayMode tests
│   ├── Scenes/
│   ├── Settings/                # URP assets & renderers
│   └── TextMesh Pro/
├── Packages/
│   ├── manifest.json
│   └── packages-lock.json
├── ProjectSettings/             # Unity project, build, input, graphics, and quality settings
├── .gitignore
└── README.md
```

---

## Getting Started

1. **Clone the repository**:
   ```bash
   git clone https://github.com/Satvik0001/Echo-Protocol.git
   ```
2. **Open in Unity**:
   - Launch **Unity Hub** and add the cloned `Echo-Protocol` folder.
   - Open the project with **Unity `6000.1.17f1`** (Unity will automatically regenerate `Library/`, `Temp/`, and `Logs/`).
3. **Play**:
   - Open the `MainMenu` scene in `Assets/_EchoProtocol/Scenes/` (all 10 campaign levels are registered in Build Settings) and press **Play** in the Editor.

---

## Controls

- **Advance Tutorial Cards / Interact**: `Space`, Left Click, or Gamepad `A`
- **Movement & Actions**: Configured via Unity Input System (`Assets/_EchoProtocol/Settings/EchoProtocolActions.inputactions`)
