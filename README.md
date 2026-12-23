# Pac-Man: Agave Games Case Study

**English** | [Türkçe](README.tr.md)

A Pac-Man style game made by Emir Mut in Unity, built on top of the project provided by Agave Games.

The work is split into two branches:

| Branch | What it is |
|---|---|
| [`main`](../../tree/main) | **The case study.** Everything the case study document asks for, with only a few small additions. Start here to check the requirements. |
| [`extras`](../../tree/extras) | **The case study plus extra features.** Levels, coins, winning, menus, music, effects and more, added to make the game feel better to play. |

They are kept apart so that the required work can be read and reviewed on its own. `extras` started from `main`, and its features were added step by step through pull requests.

**Contents**

- [Download and play](#download-and-play)
- [Running the project](#running-the-project)
- [Controls](#controls)
- [The `main` branch](#the-main-branch)
- [The `extras` branch](#the-extras-branch)
- [Differences at a glance](#differences-at-a-glance)
- [Testing](#testing)

## Download and play

Both versions are ready to play on 64-bit Windows, without Unity:

| Version | Download | Start |
|---|---|---|
| `main` | [EmirMut-Pacman-Main.zip](../../releases/download/v1.0/EmirMut-Pacman-Main.zip) (51 MB) | `AgaveGamesPacman.exe` |
| `extras` | [EmirMut-Pacman-Extras.zip](../../releases/download/v1.0/EmirMut-Pacman-Extras.zip) (66 MB) | `AgaveGamesPacmanExtras.exe` |

1. Extract the whole zip. The game does not run without the files next to it.
2. Open the `.exe` file. Windows may show a warning because the game is not signed; choose **More info**, then **Run anyway**.
3. To close the game, press Alt+F4 on `main`, or use Quit in the main menu on `extras`.

## Running the project

1. Install [Git LFS](https://git-lfs.com) before cloning. Images, sounds and libraries are stored with it, and would be missing without it.
2. Clone the repository and check out `main` or `extras`.
3. Open it with Unity **6000.3.29f1**.
4. On `main`, open `Assets/Scenes/GameplayScene` and press Play. On `extras`, press Play in any scene: the game always starts from the main menu.

All game code and assets are in `Assets/CMP/`. The game uses URP, the new Input System, uGUI and TextMeshPro. DOTween is included in the project and is used on `extras`.

## Controls

| Input | Action |
|---|---|
| On-screen arrow buttons | Move Pacman |
| WASD or the arrow keys | The same, for testing on a PC |

A turn can be pressed early. It is remembered until Pacman reaches a cell where he can take it.

---

## The `main` branch

![The game and the game over screen on main](Docs/Images/main.png)

### Requirements

Every requirement in the case study document, and where it is implemented:

| Requirement | How it works | Code |
|---|---|---|
| Pacman starts on the start cell in `GridData` | He is placed on the `Pacman` cell | `Pacman` |
| Pacman moves like Google's Pac-Man | He keeps moving until a wall stops him, remembers early turns, and can turn back at any moment | `Pacman` |
| Pacman cannot enter walls, the ghost house or the gate | He can only enter `Empty`, `Pacman` and `JoinGameCell` cells | `Extensions.GetIsMovable` |
| Ghosts start on `AiSpawnZone` cells | Each of the three ghosts gets its own spawn cell | `GameManager` |
| **InHouse:** move up and down inside the house | The first state of every ghost | `InHouseState` |
| **JoiningGame:** go to `JoinGameCell` through the gate | The only state that can pass through `AiGate` | `JoiningGameState` |
| Ghosts do not all join at the same time | They start leaving after 3, 6 and 9 seconds | `GameSettings.AiJoinDelays` |
| Ghosts never return to the house after joining | The gate is not one of the cells they can enter after joining | `GhostState.MazeCells` |
| **Scatter:** choose a random direction at every corner | One of the open directions is picked at random | `ScatterState` |
| Do not turn back unless it is the only way | The direction they came from is used only when nothing else is open | `ScatterState` |
| **Chase:** starts when a ghost sees Pacman nearby | Pacman must be in the ghost's movement direction, within 5 cells, with no wall between them | `ScatterState` |
| All joined ghosts chase together | The game mode is shared, so one sighting changes every joined ghost | `GameManager.StartChase` |
| Take the shortest path to Pacman | Breadth-first search on the grid | `PathFinder` |
| Change direction only at corners | Between corners, a chasing ghost keeps going straight | `ChaseState` |
| Losing: a ghost gets too close, the game stops and the "fail" animation plays | Checked every frame, with a distance of 1 cell | `GameManager`, `Pacman.Fail` |
| Keep the code simple and easy to read | See [Architecture](#architecture) | |

### Decisions where the document leaves room

- **What is a corner?** A cell where the ghost can turn left or right, or where it has to turn because the way ahead is closed.
- **When does a chase end?** The document does not say, so on `main` it lasts until Pacman is caught. A ghost that joins during a chase starts chasing too.
- **Distances and times.** The document gives no exact values for the sight distance or the catch distance, and gives its join times only as an example. All of these values are in `GameSettings`.
- **Speed.** Pacman and the ghosts move at the same speed, 4 cells per second. `AiMovementDuration` makes the ghosts slower if the game feels too hard.

### Small additions

- **Game over screen** with a Restart button. It appears 1 second after Pacman is caught, so the fail animation can be seen first.
- **Keyboard controls**, for testing on a PC. The keys are read directly to keep the code simple. Input Actions would be the better choice if the controls had to be rebindable or support gamepads.
- **Button layout.** The direction buttons scale with the screen, so they stay visible at different screen shapes. The default "Button" labels on them were removed.

### Architecture

| Part | Job |
|---|---|
| `GameManager` | Creates the level and applies the rules: starting the chase, being caught and losing |
| `LevelView` | Creates the map and positions the camera |
| `Pacman` | Player movement and the fail animation |
| `Ghost` | Moves cell by cell and asks its current state where to go next |
| `AiStates/` | One class for each ghost state |
| `GhostBlackboard` | What a ghost's states need to share: the ghost, Pacman, the grid and the game manager |
| `PathFinder` | The first step of a shortest path between two cells |
| `InputManager` | Turns buttons and keys into a direction, and keeps the last one pressed |
| `GridData` | The level: its size and the type of every cell |
| `AssetDatabase` | Loads prefabs and settings from `Resources` |
| `GameSettings` | Every value that changes how the game plays |

**Ghost states.** The ghosts are a state machine:

```mermaid
stateDiagram-v2
    direction LR
    [*] --> InHouse
    InHouse --> JoiningGame: join delay is over
    JoiningGame --> Scatter: reached JoinGameCell
    Scatter --> Chase: any ghost sees Pacman
```

Each state answers two questions: which cells can the ghost enter, and which direction should it take from this cell. Moving is the same for every state, so it stays in `Ghost`. A new behaviour only needs a new state class.

**Movement on a grid.** One cell is one Unity unit, and characters move from the centre of one cell to the next at a constant speed. If a frame takes them past a centre, the remaining distance is used for the next cell, so speed does not depend on the frame rate. No physics or colliders are needed.

**Path search.** Every step costs the same on this grid, so breadth-first search already finds a shortest path, without the extra code of A*. It searches from Pacman back to the ghost. The first link that reaches the ghost is the step it should take, so the whole path never has to be stored.

**Performance.** The path search and the scatter state reuse their collections, so choosing a direction creates no garbage. Measured in the Editor:

| | Before | After |
|---|---|---|
| Allocations per path search | 14 | 0 |
| One frame of 3 scattering ghosts | 6.0 µs | 4.7 µs |

### Changes to the provided code

The provided structure was kept and filled in: `GameManager`, `Ghost`, `GhostState`, `GhostBlackboard`, `Pacman`, `GridData` and `AssetDatabase`. On `main`, `GridData`, its editor and `MapTextureGenerator` are the same as when the project was added to this repository. The other changes:

- `GhostState.OnEnter` was removed. Only `InHouseState` needed it, and its constructor does the same job.
- The `GhostState` enum was replaced by the state classes.
- The unused helpers `ToDirection` and `GetNeighbours` were removed. `extras` still uses `GetNeighbours`.
- The map and camera setup moved from `GameManager` to `LevelView`.

---

## The `extras` branch

![Main menu, level select, a level, level completed and settings on extras](Docs/Images/extras.png)

`extras` keeps the rules from the document and builds a complete game around them. Two behaviours differ from `main` on purpose: [how Pacman dies](#effects) and [when a chase ends](#ghosts-can-lose-pacman).

### Coins and winning

- Every cell Pacman can reach has a coin, and eating all of them completes the level. The document has no way to win, so this gives the game a goal.
- There is no score.

### Five levels

- Level 1 is the map provided by Agave. The other four are new.
- Completing a level unlocks the next one. Progress is saved, so it is kept after closing the game.
- Each level has its own music and background image. The images are darkened so the map stays easy to read, and they fill the screen at any shape.

### Menus and screens

- **Main menu:** Play, Select Level, Settings and Quit. Play opens the latest unlocked level.
- **Level select:** locked levels are shown but cannot be opened.
- **During play:** Restart, Settings and Main Menu buttons at the top left, and the level number at the top right.
- **Level completed:** Next Level, Level Select, Return to Main Menu and Exit Game. After level 5 it says that all levels are completed.
- **Game over:** Restart, Main Menu and Quit.
- **Fades:** the screen fades to black and back when a level is opened. Buttons are blocked meanwhile, so a double click cannot open a level twice.

### Settings and difficulty

- Music and sound effects have separate volumes.
- The difficulty changes only the speed of the ghosts, and applies at once, also in the middle of a level:

| | Cells per second |
|---|---|
| Pacman | 4.0 |
| Ghosts on Easy | 2.9 |
| Ghosts on Normal (default) | 3.3 |
| Ghosts on Hard | 3.8 |

- Opening the settings pauses the game. The keyboard is ignored meanwhile, so a key pressed there does not turn Pacman afterwards.
- Volumes and difficulty are saved.

### Sound and the start of a level

- There is music for the main menu, the start of a level, each level and the chase, and sounds for button clicks, death and completing a level.
- At the start of a level, "READY!" is shown and everyone waits until the opening music ends. Restarting skips this wait, so trying again is quick.

### Ghosts can lose Pacman

On `main` a chase never ends. On `extras`, the ghosts give up when **none of them has seen Pacman for 2 seconds in a row**. They return to `Scatter`, and the level music comes back.

- Any ghost that sees him restarts the 2 seconds for all of them.
- Seeing him follows the same rule that starts a chase.
- The time does not run while the settings screen is open.

This makes escaping possible and rewards using corners. The time is `ChaseGiveUpTime` in `GameSettings`.

### Effects

![Pacman vanishing into particles](Docs/Images/extras-vanish.png)

- **Death:** Pacman breaks into particles that take his exact shape, drift up and disappear. This replaces the fail animation from the document, which is still used on `main`. The game over screen waits 1.5 seconds instead of 1, so the effect can be seen.
- **Level completed:** confetti falls in front of the level completed screen.

Both are made with Unity's Particle System.

### Additional architecture

| Part | Job |
|---|---|
| `Navigation` | Every change of scene: open a level, restart, main menu and quit |
| `LevelProgress` | The current level, and which levels are unlocked |
| `DifficultySetting` | The chosen difficulty and the ghost speed that goes with it |
| `AudioManager` | Music, sound effects and their volumes; kept between scenes |
| `ScreenFader` | Fades between scenes; kept between scenes |
| `LevelBackground` | The image behind the map |
| `MainMenu`, `LevelSelectScreen`, `SettingsScreen`, `GameHud`, `GameOverScreen`, `LevelCompletedScreen` | One class for each screen |

`extras` had its own performance pass. Measured in the Editor:

| | Before | After | Why |
|---|---|---|---|
| One frame of 3 scattering ghosts | 25.4 µs | 4.7 µs | The difficulty is kept in memory instead of being read from the saved settings every frame |
| Allocations per path search | 14 | 0 | Collections are reused, as on `main` |
| Background images in memory during a level | 5 (19.4 MB) | 1 (14.1 MB) | Each level is loaded only when it is opened |

---

## Differences at a glance

| | `main` | `extras` |
|---|---|---|
| Purpose | The requirements in the document | A more complete game |
| Levels | 1 | 5, unlocked in order |
| Goal | Survive | Eat every coin |
| End of a chase | When Pacman is caught | Also when no ghost sees him for 2 seconds |
| Death | Fail animation | Vanishes into particles |
| Ghost speed | Same as Pacman | Slower than Pacman, set by the difficulty |
| Start of a level | At once | After the opening music |
| Menus, settings, sound and saved progress | No | Yes |
| Starts from | `GameplayScene` | `MainMenuScene` |

## Testing

There is no automated test suite in the repository. Both branches were checked in Play Mode with scripts that played the game and compared the result with the rules above. They covered:

- **Movement:** speed, early turns, turning back, and never entering a wall or the house.
- **Ghosts:** join times, no unnecessary turning back, chasing only after seeing Pacman, and turning only at corners.
- **The rest of the game:** losing and restarting on both branches, and on `extras` also all five levels, saving, menus, difficulty, fades and the end of a chase.

Both branches have also been built for Windows; see [Download and play](#download-and-play).
