# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project

Pac-Man case study: a 2D, grid-based game in Unity **6000.3.29f1** with URP. All game code and assets live in `Assets/CMP/`. The build has two scenes in `Assets/Scenes/`: `MainMenuScene` (first) and `GameplayScene`. Play Mode always starts in `MainMenuScene`, whichever scene is open, because of `Editor/PlayModeStartScene`.

All steps of the case study brief are implemented: the map, Pacman's movement, the ghosts and their states, and losing. Extras on top of the brief: five levels won by eating every coin, a level select screen, saved progress, a main menu, a settings screen with volumes and difficulty, fades between levels, music and sound effects, restart, settings and main menu buttons during play, and a game over screen with restart, main menu and quit buttons. There is no score.

## Rule: never hand-edit `.meta`, `.unity` or `.prefab` files

Do not create or change these files with text tools (Edit, Write, `sed`, scripts, patches). They hold GUIDs and file IDs that Unity owns, and a bad edit silently breaks references. Reading and searching them is fine.

Make the change through the Editor instead, with the CLI described under Commands:

- **Scene:** `gameobject ...`, `component ...`, then `scene save`.
- **Prefab:** `component set_field` / `set_properties` on the prefab asset, or the `prefab ...` commands.
- **Move, rename, delete or copy an asset:** `asset move`, `asset delete`, `asset copy`. These keep the `.meta` in step and `asset move` preserves the GUID.
- **New file:** let Unity generate the `.meta`, and commit it with the asset.

If the Editor is not running or a command cannot make the change, tell the user what to do in the Editor; do not fall back to editing the file.

## Working rules

- Keep the code simple and clear while developing the project.
- Feel free to import and use any external packages.
- Beyond the required features, visual additions are welcome as long as they do not make the code difficult to read.

## Branches

Work the brief asks for goes to `main`. Extra features go on their own branch based on `extras`, and their pull requests target `extras`, not `main`.

## Commands

The project includes `com.unity.pipeline`, so an open Editor can be driven with the `unity` CLI from the project root. A second Unity process cannot open the project while the Editor has it open.

```bash
unity command editor status                       # is the Editor up and idle?
unity command script recompile                    # compile after editing C#
unity command script recompile_status             # repeat until "completed"; lists compile errors
unity command console get --level warn            # read console output
unity command editor.playmode start               # run the open scene (stop with: editor.playmode stop)

unity command test list
unity command test run --mode editor --filter MyFixture.MyTest
unity command test run --mode playmode --async-tests true   # then poll: test status

unity build --target StandaloneWindows64 -o Build/<name>.exe   # batch mode; close the Editor first
```

`unity command <group>` lists a group's commands and flags. More detail is in `Library/PackageCache/com.unity.pipeline@*/.claude/skills/unity-pipeline/SKILL.md`.

There are no tests and no lint setup yet. There are also no asmdefs: game code compiles into `Assembly-CSharp`, which a test asmdef cannot reference. Adding tests means first giving `Assets/CMP/Scripts` an asmdef (and `Assets/CMP/Editor` an Editor one). If game code uses DOTween's module extensions, `Assets/DOTween/Modules` needs an asmdef too.

## Architecture

**Bootstrap.** `GameManager` is the only game script placed in `GameplayScene`, and the `MainMenu` prefab the only one in `MainMenuScene`. In `Start` it instantiates everything else from prefabs obtained through `AssetDatabase.Instance`, a plain C# singleton that loads by name from `Assets/CMP/Resources/`. Renaming an asset there breaks its load silently (null). New shared prefabs or settings should be added as fields on that class. `GameManager` creates the level and applies the rules; `LevelView` creates the map, the background image and sets the camera; `Navigation` holds every scene change (`OpenLevel`, `RestartLevel`, `OpenMainMenu`, `Quit`), so screens never need a `GameManager`.

**Board.** `GridData` (ScriptableObject) is the source of truth for a level: a flat `CellType[]` indexed `y * Width + x`, with y = 0 at the bottom. It is edited by painting cells in the custom inspector, `GridDataEditor`. `CellType` is serialized by integer value, so only append new members; reordering corrupts the level.

- All levels are 11x11 and share the same house, in the same place. `ReadyText` is placed inside it, above the ghosts. The house is two rows high: the three `AiSpawnZone` cells and three `Empty` cells above them, below the gate. So `Empty` does not always mean "outside the house".
- `Pacman` marks Pacman's start cell, `AiSpawnZone` the ghost house, `AiGate` its exit, and `JoinGameCell` the cell outside the gate.
- Pacman's walkable cells are given by `CellType.GetIsMovable()`. `GridData.IsCellMovable` takes an explicit list of allowed cells instead, for movers with different rules, such as ghosts leaving through the gate.

**Levels and progress.** The grids are `Resources/Levels/Level1` to `Level5`, loaded one at a time with `AssetDatabase.LoadLevel(level)`, so only one background image is in memory. `LevelProgress` holds the current level (numbers start at 1) and saves the highest completed one in `PlayerPrefs`; a level is unlocked once the one before it is completed. Always enter a level with `Navigation.OpenLevel(level)`. To add one: a grid named `Level6` with a background image, its music in the `AudioManager` prefab, a button in the `LevelSelectScreen` prefab, and `GameSettings.LevelCount`. Avoid dead ends: a chased Pacman gets trapped in them.

**Backgrounds.** Each grid has its own `BackgroundImage`. The `LevelBackground` prefab shows it behind the map, filling the screen at any shape, dimmed by `backgroundImageBrightness` in the `MapVisualSettings` asset.

**Difficulty.** `DifficultySetting.Current` (Easy, Normal, Hard) is saved in `PlayerPrefs` and only changes the ghosts' speed, through `GameSettings.AiMovementDurations`. It applies at once, also during play. The value is kept in a field, because ghosts read it every frame and `PlayerPrefs` is slow.

**Fades.** `Navigation.OpenLevel` loads through `ScreenFader.Instance`, which fades to black and back and blocks clicks meanwhile. `RestartLevel()` and `OpenMainMenu()` load directly.

**Coins.** `GameManager` puts a `Coin` on every cell Pacman can reach (`GridData.GetReachableCells`) and removes it when he is on that cell. Eating the last one completes the level, which is saved at once, and shows `LevelCompletedScreen`. The `Confetti` prefab (two Particle Systems) plays in front of that screen. Particles are always drawn below overlay canvases, so this screen is a camera canvas, and `CompleteLevel` hides `GameHud` and `InputManager`.

**Coordinates.** One cell is one world unit, and cell `(x, y)` is centred at world `(x, y)`. The map sprite is offset by -0.5 to match. No colliders or physics are involved in the board; the map is a single texture generated at runtime by `MapTextureGenerator`, styled by the `MapVisualSettings` asset. Its background colour is see-through, so the level's image shows behind the map.

**Input.** The `InputManager` prefab is a UI canvas with four direction buttons; WASD and the arrow keys do the same, except while the game is paused. The last press is buffered and read with `ConsumeInput()`, which also clears it, so it should have a single consumer. `Direction` is declared in `InputManager.cs`; its conversions (`ToVector2Int`, `Reverse`, `ToQuaternion`, ...) are in `Extensions.cs`.

**Ghost AI.** `Ghost` moves cell by cell and asks its current state for a direction at every cell centre (`ChooseDirection`); `Update` on the state handles transitions. States live in `Scripts/AiStates/`, share a per-ghost `GhostBlackboard`, and each declares the cells it may enter (`AvailableCells`). The order is `InHouseState` -> `JoiningGameState` -> `ScatterState` <-> `ChaseState`. Ghosts in the maze share `GhostState.MazeCells`. `PathFinder` gives the first step of a shortest path; it reuses its collections, so it creates no garbage.

**Game mode.** `GameManager.GameMode` is global. A scattering ghost that sees Pacman calls `ReportPacmanSeen()`, and every joined ghost chases. Chasing ghosts keep reporting; once none has seen him for `ChaseGiveUpTime` seconds, `StopChase()` returns them all to scattering and the level music plays again. `GameManager` checks the catch distance each frame and ends the game. After `GameOverScreenDelay` it shows the `GameOverScreen` prefab, with restart, main menu and quit buttons. The `GameHud` prefab has the in-game restart, settings and main menu buttons. They all use `Navigation`; its `Quit()` stops Play Mode in the Editor. Tuning values are in `GameSettings`; `AiJoinDelays` needs one entry per ghost.

**Level start.** `GameManager.StartLevel` keeps Pacman and the ghosts disabled, with `ReadyText` showing, until the opening music ends. After `Navigation.RestartLevel()` this wait is skipped (`Navigation.IsRestart`). Ghost join delays count from that point.

**Audio and settings.** `AudioManager.Instance` creates itself from its prefab on first use and survives scene changes. It holds all clips, plays one music track at a time, and saves the Music and SFX volumes in `PlayerPrefs`. Add `ButtonClickSound` to a button for the click sound. `SettingsScreen` pauses the game with `Time.timeScale` while open. Long music clips use the Streaming load type. `LevelMusics` is in level order.

**Pacman's death.** `Pacman.Vanish()` fades him out while `VanishParticles`, a Particle System inside the `Pacman` prefab, emits from his sprite's shape. It shares `Particle.mat` with the confetti. The `FailAnimation` clip is still in the project but unused.

**Pacman movement.** `Pacman` moves at constant speed towards `_targetCell`, one cell at a time, and picks the next cell on arrival. A requested turn is kept until it becomes possible; only a reversal takes effect between cells.

## Requirements

From the Agave Games case study brief.

- **Pacman** starts on the `Pacman` cell and moves like Google's Pac-Man. It cannot enter walls, the ghost house or the gate.
- **Ghosts** start on `AiSpawnZone` cells and go through these states:
  - `InHouse`: initial state; move up and down inside the house.
  - `JoiningGame`: leave through `AiGate` to `JoinGameCell`, one ghost at a time on staggered delays. A ghost that has joined never goes back into the house.
  - `Scatter`: pick a random direction at every corner (a cell where the ghost can change direction). Reverse only when there is no other way to go.
  - `Chase`: starts for **all joined ghosts** when any one of them has Pacman in line of sight in its movement direction (no wall between) and within a set distance. They take the shortest path to Pacman, but change direction only at corners.
- **Losing:** when any ghost gets within the catch distance, the game stops and Pacman plays `FailAnimation`. On `extras`, the user replaced that animation with the vanish effect; `main` still has it.

The brief does not say when Chase ends (here, on `extras`: when no ghost has seen Pacman for `ChaseGiveUpTime` seconds; on `main`: never, until he is caught) or how far a ghost can see (here: `AiSightDistance`). It does not mention a win condition or coins, which the user asked for as extras, or a score. Ask the user before adding a score.

## Code conventions

Follow the existing code in `Assets/CMP/`:

- **Namespaces:** `CMP.Scripts` for game code, `CMP.Scripts.AiStates`, `CMP.Scripts.Helper`, and `CMP.Editor` for editor code. `BoardData/` has no namespace of its own; it uses `CMP.Scripts`. Block-scoped, never file-scoped.
- **Naming:** PascalCase for types, methods, properties, constants and public fields; `_camelCase` for private fields; camelCase for locals and parameters. `MapVisualSettings` (camelCase public fields) and `CELL_SIZE` in `GridDataEditor` are exceptions: don't copy them, and don't rename the serialized fields, which would lose their saved values.
- **Inspector references** are public PascalCase fields (`public Button LeftButton;`), not `[SerializeField] private`.
- **Style:** 4 spaces, Allman braces, `var` for locals, explicit `private`, target-typed `new()` for fields. Always use braces, except for a one-line guard such as `if (...) continue;`.
- **Placement:** one main type per file, named after it; a small related enum may sit above it. Tuning values go in `GameSettings`, and conversions on `Direction`, `CellType` or `Vector2Int` go in `Extensions`.
- **Grid positions** are `Vector2Int`. Use `Direction` rather than raw vectors for facing and input.
- Use `Debug.Assert` for states that should be impossible. Keep comments rare and only for what the code cannot show.
- Keep it simple: no new frameworks, dependency injection or abstractions without a present need.

## Gotchas

- `CMP.Scripts.AssetDatabase` shadows `UnityEditor.AssetDatabase` inside the `CMP` namespaces. Fully qualify the Unity one in editor code.
- Active input handling is set to the new Input System only, so `UnityEngine.Input` calls throw and the EventSystem must keep its `InputSystemUIInputModule` (not `StandaloneInputModule`).
- The camera is raised by `GameSettings.CameraVerticalOffset` so the `GameHud` buttons fit above the map. The map and the UI are only aligned by these numbers, so check both when changing either.
- The `InputManager` canvas scales with screen size: reference 1080x2160, Expand mode. The buttons are placed around the centre and reach about 1030 units below it, so a smaller reference height would push them off screen.
- `Assets/ProjectSettings/` and `Assets/Packages/` are leftovers from the original Unity 2022.3 project and have no effect. The real ones are at the repository root.
- DOTween is vendored as a DLL in `Assets/DOTween/`, not managed by the Package Manager.
