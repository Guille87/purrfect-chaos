# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project overview

**Purrfect Chaos** is a 2D pixel-art Unity game (Spanish-language codebase/comments). The player controls Neko, a cat who runs through levels breaking fragile objects (vases/glasses) while avoiding dog enemies that patrol and climb ropes to chase the player. See [Docs/GDD_PurrfectChaos.md](Docs/GDD_PurrfectChaos.md) for the full game design document (mechanics, narrative, level design, scope).

- Engine: Unity 6000.4.0f1 (Unity 6), URP (Universal Render Pipeline), 2D.
- Input: new Unity Input System (`com.unity.inputsystem`), driven by `Assets/InputSystem_Actions.inputactions` with action maps including `Player` and `Menu`.
- Scenes (in build order): `Intro` → `MenuPrincipal` → `Level1` → `Level2` → `Level3` → `Level4` → `Level5` → `GameCompleted`, all under `Assets/Scenes/`. `Intro` only plays the controls demo the first time (`PlayerPrefs` key `ControlesMostrados`); F12 (`Tools/HerramientasDesarrollador.cs`) resets that flag for re-testing it.

## Working in this repo

This is a Unity project — there is no CLI build/test runner set up. Code changes are made to `.cs` files under `Assets/Scripts/`; scene/prefab data lives in `.unity`/`.prefab` YAML files which are normally edited through the Unity Editor, not by hand.

- Open the project in Unity Editor (6000.4.0f1) to play, edit scenes/prefabs, or run tests via the Test Runner window (Window > General > Test Runner).
- Tests live in `Assets/Tests/Editor/PlayMode/` (an EditMode/PlayMode NUnit assembly, `PlayModeTests.asmdef`). Currently the only test file (`GameManagerTests.cs`) is entirely commented out — there is no active automated test suite to run.
- There is no package.json/npm/gradle build here; don't look for one. Editing C# scripts and reasoning about Unity component wiring (Inspector-assigned references, tags, layers) is the primary mode of work.
- `Assets/*.cs.meta`, `.unity.meta`, prefab GUIDs etc. are Unity-managed; don't hand-edit `.meta` files.

## Architecture

### Singleton managers (`Assets/Scripts/Managers/`, `Assets/Scripts/Audio/`)

- **`GameManager`** — the central persistent (`DontDestroyOnLoad`) singleton (`GameManager.Instance`). Owns lives (`vidas`), score (`puntos`), extra-life thresholds, and PlayerPrefs persistence (`Vidas`, `Puntos`, `MusicVolume`, `SFXVolume` keys). Subscribes to `SceneManager.sceneLoaded` to re-acquire scene-local UI references (`GameObject.Find("TextVidas")`, `"TextPuntos"`, `"GameOverPanel"`, `"MenuManager")`) every time a playable scene loads, since those objects aren't persistent. Tracks all `VasoController` instances in the current level (`vasosEnNivel`) and advances to the next scene (via `SceneTransition`) once all are broken (`VasoRoto`). Only scenes listed in its Inspector-configured `escenasJugables` list get this treatment; `GameCompleted` is special-cased for credits music.
- **`AudioManager`** — persistent singleton with three `AudioSource`s (music/sfx/ui) exposed as static methods (`PlayMusic`, `PlaySound`, `PlayUISound`, `SetMusicVolume`, `SetSFXVolume`, `PauseMusic`/`ResumeMusic`). Volumes are read from `PlayerPrefs` (`"MusicVolume"`, `"SFXVolume"`, default 0.5).
- **`PauseManager`** — per-scene (not persistent), toggled via `GameManager.TogglePause()`. Switches the `PlayerInput` action map between `"Player"` and `"Menu"`, sets `Time.timeScale`/`AudioListener.pause`.
- **`SceneTransition`** — persistent singleton providing fade in/out between scenes (`TransitionToScene`); `GameManager` looks it up via `FindFirstObjectByType<SceneTransition>()` rather than holding a direct reference.

Because `GameManager`/`AudioManager`/`SceneTransition` are `DontDestroyOnLoad` singletons that re-bind scene-local objects on every scene load, when adding new UI or level objects that these managers need to reference, follow the existing pattern of naming objects consistently (e.g. `"TextVidas"`, `"GameOverPanel"`, `"MenuManager"`) and re-querying them in `OnSceneLoaded` rather than caching a serialized reference across scenes.

### Gameplay scripts (`Assets/Scripts/`)

- **`Player/PlayerController.cs`** — drives movement, rope climbing, attacking, and death via the new Input System (`PlayerInput.actions["Move"/"Attack"/"Pause"]`). Grounding is via short raycasts (`groundLayer`), not physics collisions. Rope interaction uses `Physics2D.OverlapCircle`/raycasts against the `"Rope"` layer and grid-snaps horizontal position (`ApplyGridSnap`, `AlignToNearestRope`) so climbing feels aligned to a 1-unit grid. Attacks (`PerformAttack`, called from an Animation Event) do an `OverlapBoxAll` against `pillarLayer`/`breakableLayer` and hit the closest `PilarController` or `VasoController`. On death (`OnDeath`, triggered by colliding with an `"Enemy"`-tagged object) it disables colliders/input, calls `GameManager.Instance.PerderVida()`, and after `DeathSequence` either calls `GameManager.ReiniciarJuego()` or `GameOver()` depending on remaining lives.
- **`Enemies/EnemyController.cs`** — dog AI: patrols horizontally, detects "stuck" state by comparing position deltas, and can climb ropes toward the player using layer-swapping (`defaultLayer` ↔ `"EnemyIgnorePlatform"`) to pass through platforms while climbing. Triggers `PlayerController.OnDeath()` on contact with the `"Player"` tag. Depends on layers `"Rope"`, `"Plataforma"`, `"Container"`, `"EnemyIgnorePlatform"` and requires exactly one `"Player"`-tagged GameObject in the scene (`GameObject.FindGameObjectWithTag`).
- **`Breakables/VasoController.cs`, `Breakables/PilarController.cs`** — breakable objects hit by `PlayerController.PerformAttack`; `VasoController` reports back to `GameManager.VasoRoto()` when destroyed, which is what drives level completion.
- **`Platforms/`** (`CuerdaManager`, `PlataformaManager`, `PlataformaPart`, `DetectorInferior`) — rope and platform behavior, including platforms the player/enemies can drop through.
- **`Obstacles/ContenedorController.cs`** — the `"Container"` obstacle that blocks enemy rope descent (see `EnemyController.CanClimbRope`) and horizontal movement.
- **`UI/`** — `UIController`, `MenuController`, `PauseMenuController`, `GameOverInput`, `GameCompletedInput`: menu/UI screens, generally driving `GameManager`/`SceneTransition` calls in response to button input.
- **`Tools/HerramientasDesarrollador.cs`** — developer/debug utility tooling, not part of shipped gameplay logic.

### Level design rules

When building or editing a level scene (`Level1`-`Level5` and any new ones), a level is a `PlataformaManager`/`CuerdaManager`/`Vaso*`/`Pilar`/`Contenedor`/`EnemigoPerro*` prefab arrangement on a 1-unit grid, under camera bounds `Main Camera` (orthographic, position `(0,0,-10)`, `orthographicSize = 5`). These rules came directly from the project owner and must be followed for every level, not just the ones they apply to below:

- **Floor row (Y=-4) must span the full width of the background brick `Tilemap`** (check the `Grid`/`Tilemap` object's `cellBounds` — currently X: -9..9) so the ground collider always matches the visible bricks, with no gaps.
- **The floor must also cover the `ScreenWrapper` wrap points** (where the player teleports from one screen edge to the other — computed from camera bounds ± the object's half-width in `ScreenWrapper.cs`, roughly X: ±9.1 at this camera setup) so the player never falls into the void when wrapping. Verify with a raycast at those exact X positions before calling a level done.
- **A rope's topmost segment must never coincide with a platform that has nothing further above it in that column** (i.e., the final/topmost platform in a rope chain). The rope must stop exactly one grid unit *below* that platform's height instead — it only reaches an intermediate platform's exact height when a further rope continues climbing from there.
- **One object per grid tile, always** — never place two of {vaso, contenedor, pilar, enemy, rope segment, player start} at the same rounded (X, Y). Verify by rounding every object's position and checking for duplicates before finishing a level.
- **Vasos and contenedores must never sit on a tile occupied by a rope segment.** Cross-check every vaso/contenedor position against every rope segment's position.
- **Vasos must stay in the safe zone: X between -8 and 8, Y between -4 and 3** — never at the extreme map edge (X = -9 or 9, where wrapping happens) and never above the camera's visible area.
- **Contenedores must never block the only path to something, nor trap the player or an enemy** — place them so there's always another way around (e.g. on a platform edge, not between an arrival point and the rest of the platform).
- **Pilares are optional and breakable** (`PilarController`, detects what's within 0.5 units above it at `Start()`). Two valid configurations only:
  - Nothing above the pillar — breaking it is harmless (just removes the pillar).
  - A platform directly above the pillar (1 unit up), which is destroyed when the pillar breaks. If a `Contenedor` should also fall when this happens, it must sit at the *same height as that platform* (pillar Y, platform Y+1, contenedor also at Y+1) — never a contenedor floating directly above a bare pillar with no platform in between (the sprites won't line up, even though the fall logic would still technically fire). This matches the existing pillar+contenedor pair in `Level3`.
- **Enemies**: 0 to 6 per level, freely mixing the two existing types (`EnemigoPerro1`, `EnemigoPerro2` prefabs under `Assets/Prefabs/Enemigos/`) — both use the same `EnemyController` script and just differ in sprite/animator.
- **Vasos**: at least 1 (though a single vaso rarely makes for a satisfying level), no upper limit — as long as every one is on-screen and reachable.
- **Pilares/contenedores**: 0 to as many as desired, as long as the level stays completable — every vaso must remain reachable and breakable regardless of whether any optional pillar has been broken.
- When editing `escenasJugables` (a `List<string>` on the `GameManager` component, present in every playable scene plus `MenuPrincipal`) to register a new level, prefer editing the scene's YAML directly (find the `escenasJugables:` block and add a `- LevelN` line) rather than opening the scene in the Unity Editor purely to tweak that field — `PlataformaManager`/`CuerdaManager` regenerate their children via `OnValidate` on scene load, which turns an unrelated one-line field edit into a huge, noisy diff (thousands of lines of re-instantiated children with new file IDs) for every level scene you merely open. Also add the new scene to Build Settings (`manage_build` scenes action, or `ProjectSettings/EditorBuildSettings.asset`) right before `GameCompleted`.

### Key cross-cutting conventions

- Code, variable names, comments, and log messages are in **Spanish** — keep new code consistent with this (e.g. `vidas`, `puntos`, `Romper`, `Golpear`, `Reiniciar`).
- Physics interactions rely heavily on named **Layers** (`Player`, `PlayerClimbing`, `Dead`, `Rope`, `Plataforma`, `Container`, `EnemyIgnorePlatform`) and **Tags** (`Player`, `Enemy`, `Plataforma`, `Rope`) rather than component references — when adding new interactive objects, check `ProjectSettings` layer/tag setup rather than assuming a layer exists.
- Persistent progress (lives, score, volume settings) goes through `PlayerPrefs`, not a save-file system.
- Scene flow/level completion is index-based off `SceneManager.sceneCountInBuildSettings`/`buildIndex`, so new levels must be added to Build Settings in the correct order to be picked up by `GameManager.PasarAlSiguienteNivel`.
