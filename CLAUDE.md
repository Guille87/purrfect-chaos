# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project overview

**Purrfect Chaos** is a 2D pixel-art Unity game (Spanish-language codebase/comments). The player controls Neko, a cat who runs through levels breaking fragile objects (vases/glasses) while avoiding dog enemies that patrol and climb ropes to chase the player. See [Docs/GDD_PurrfectChaos.md](Docs/GDD_PurrfectChaos.md) for the full game design document (mechanics, narrative, level design, scope).

- Engine: Unity 6000.4.0f1 (Unity 6), URP (Universal Render Pipeline), 2D.
- Input: new Unity Input System (`com.unity.inputsystem`), driven by `Assets/InputSystem_Actions.inputactions` with action maps including `Player` and `Menu`.
- Scenes (in build order): `MenuPrincipal` → `Intro` → `Level1` → `Level2` → `Level3` → `GameCompleted`, all under `Assets/Scenes/`.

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

### Key cross-cutting conventions

- Code, variable names, comments, and log messages are in **Spanish** — keep new code consistent with this (e.g. `vidas`, `puntos`, `Romper`, `Golpear`, `Reiniciar`).
- Physics interactions rely heavily on named **Layers** (`Player`, `PlayerClimbing`, `Dead`, `Rope`, `Plataforma`, `Container`, `EnemyIgnorePlatform`) and **Tags** (`Player`, `Enemy`, `Plataforma`, `Rope`) rather than component references — when adding new interactive objects, check `ProjectSettings` layer/tag setup rather than assuming a layer exists.
- Persistent progress (lives, score, volume settings) goes through `PlayerPrefs`, not a save-file system.
- Scene flow/level completion is index-based off `SceneManager.sceneCountInBuildSettings`/`buildIndex`, so new levels must be added to Build Settings in the correct order to be picked up by `GameManager.PasarAlSiguienteNivel`.
