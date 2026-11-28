# Echo Protocol — Game Design Document

## 1. Game Overview

**Title:** Echo Protocol  
**Genre:** Puzzle Adventure / Time Manipulation  
**Perspective:** Isometric Orthographic 3D  
**Platform:** Windows PC (future: Android, iOS)  
**Engine:** Unity 6000.1.17f1 (URP)  

## 2. Concept

Scientists developed a machine that manipulates time. An accident trapped their research facility in a repeating temporal cycle. The player must cooperate with holographic recordings of their past selves — called **Echoes** — to solve puzzles and escape.

**Core Philosophy:** *Your past is your greatest teammate.*

## 3. Core Loop

1. Player enters a puzzle room
2. 15-second countdown begins
3. Player moves, interacts with objects — all recorded
4. Timer expires → temporal reset
5. Environment resets to initial state
6. An Echo replays the previous timeline
7. Player performs new actions while Echoes replay
8. Repeat until the exit portal is reached

## 4. Controls

| Input | Action |
|---|---|
| WASD / Arrow Keys | Move (isometric-relative) |
| E | Interact |
| R | Manual time reset |
| Backspace | Restart entire level |
| Escape | Pause / Resume |

## 5. Puzzle Components

| Component | Behavior |
|---|---|
| **Pressure Plate** | Activates when Player or Echo stands on it. Multi-occupant counting. |
| **Door** | Opens when activation sources are active. Supports AND/OR logic. Anti-crush safety. |
| **Timed Switch** | Activates for configurable duration when interacted with (E key). LoopClock-synced. |
| **Laser Barrier** | Blocks passage and triggers loop reset on player contact. Deactivates when all sources active. |
| **Moving Platform** | Travels between waypoints on deterministic LoopClock schedule. Parents player/echo on contact. |
| **Exit Portal** | Triggers level completion when player enters while all conditions are met. |

## 6. Level Designs

### Level 1: First Echo (Tutorial)
- **Room:** 8×8 units
- **Mechanics:** 1 pressure plate, 1 door, 1 exit portal
- **Solution:** Loop 1 → stand on plate. Loop 2 → Echo holds plate, player walks through door to exit.
- **Teaching:** Movement, interaction, time loops, Echoes

### Level 2: Two of Me
- **Room:** 12×12 units
- **Mechanics:** 2 pressure plates (AND logic), 1 door, 1 exit portal
- **Solution:** Loop 1 → stand on plate A. Loop 2 → stand on plate B. Loop 3 → both Echoes hold plates, player exits.
- **Teaching:** Multiple Echoes, AND logic

### Level 3: Perfect Timing
- **Room:** 12×14 units
- **Mechanics:** 1 timed switch, 1 pressure plate, 1 moving platform, 1 exit portal
- **Solution:** Echo must activate the timed switch at the precise moment for the player to cross the moving platform.
- **Teaching:** Timing coordination, timed switches

### Level 4: Security Breach
- **Room:** 14×14 units
- **Mechanics:** 2 laser barriers, 2 timed switches, 2 pressure plates, 1 door, 1 exit portal
- **Solution:** Sequential Echo coordination through security zones (3-4 loops).
- **Teaching:** Lasers, multi-room coordination

### Level 5: The Paradox
- **Room:** 16×16 units
- **Mechanics:** All mechanics combined — plates, switches, lasers, moving platforms, doors
- **Solution:** 4+ Echoes needed. Complex multi-phase puzzle.
- **Teaching:** Mastery of all mechanics

## 7. Visual Style

- Clean futuristic laboratory aesthetic
- URP with Bloom, Color Adjustments, Vignette
- Color palette: Porcelain White, Graphite Grey, Dark Navy, Temporal Cyan, Echo Violet, Success Green, Hazard Red
- Echoes rendered as semi-transparent violet holograms
- Temporal reset flash effect (cyan → violet overlay)

## 8. Audio (Placeholder)

- Footsteps, plate activation, door open/close, switch click
- Laser hum, timer warning beeps, reset whoosh
- Level complete chime, ambient lab hum
- Background music (ambient electronic)
