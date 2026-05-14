# Mahjong Tile Match — Unity Mobile Game

A mobile-first tile-matching game built in Unity (C#) as a recruitment task. Players tap tiles from a multi-layer board into a 7-slot tray, clearing them in groups of three matching icons.

---

## Gameplay

- Tap a free tile on the board to send it to the tray
- Match **3 tiles of the same icon** in the tray to clear them
- The tray holds a maximum of **7 tiles** — filling it without a match ends the game
- Clear the entire board to win

---

## Architecture

The project follows a clean **MVC + event-bus** pattern with no hard dependencies between systems.

```
GameInstaller          — MonoBehaviour root; wires all dependencies together
│
├── GameController     — Pure C# game logic (no Unity APIs)
├── BoardState         — Tile grid data (col / row / layer)
├── TrayState          — 7-slot holding area with match detection
│
├── BoardView          — Renders the tile grid; reacts to events
├── TrayView           — Renders tray slots; reacts to events
├── TileView           — Per-tile visuals & tap input
│
├── GameEventBus       — Decoupled event system (IGameEvents)
├── GameSettings       — ScriptableObject for all tunable values
│
├── SolvableLayoutGenerator — Generates random, solvable board layouts
└── MahjongSelectionRule    — Determines which tiles are free to pick
```

### Key interfaces

| Interface | Purpose |
|---|---|
| `IReadOnlyBoardState` | Safe read access to tile data |
| `IBoardState` | Adds mutation (add / match tiles) |
| `ITileSelectionRule` | Pluggable rule for which tiles are selectable |
| `ILayoutGenerator` | Pluggable board layout generator |
| `IGameEvents` | All game events (raise + subscribe) |

---

## Selection Rules

Two `ITileSelectionRule` implementations are included and are interchangeable:

- **`MahjongSelectionRule`** — Classic Mahjong: a tile is free if nothing covers it from above (accounts for the visual layer offset)
- **`LayerSelectionRule`** — Only the topmost layer is selectable at a time

---

## Board Generation

`SolvableLayoutGenerator` picks a random layout pattern (Classic, Diamond, Cross, Checkerboard, Castle, Wings, Pagoda, Zigzag) and assigns icons in groups of `MinMatch` (3) per layer so the board is always theoretically clearable. Up to 12 generation attempts are made before giving up.

---

## Configuration

All tunable values live in the `GameSettings` ScriptableObject (`Assets → Create → Mahjong → GameSettings`):

| Setting | Default | Description |
|---|---|---|
| Layer Count | 3 | Number of tile layers |
| Board Columns | 8 | Grid width |
| Board Rows | 6 | Grid height |
| Tile Icons | — | Sprite array (must be even count) |
| Match Delay | 0.3 s | Pause before matched tiles are removed |

---

## Setup

1. Clone the repo and open in **Unity 2022 LTS** or newer
2. Create a `GameSettings` asset and assign tile sprites
3. Place `GameInstaller` in the scene and wire up `BoardView`, `TrayView`, and the settings asset in the Inspector
4. Hit Play

---

## Tech

- **Unity** (2D, C#)
- Pure-C# game logic — fully testable without Unity runtime
- No third-party packages

---

## Assets

- https://kenney.nl/