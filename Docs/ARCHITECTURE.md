# Architecture — Project Freedom

## 1. Assembly Structure
- `ProjectFreedom.Domain` (`Assets/Game/Scripts/Domain/`): Pure C# (`noEngineReferences: true`). Zero UnityEngine dependencies; testable via both Roslyn `csc.exe` and Unity EditMode Test Runner.
- `ProjectFreedom.Runtime` (`Assets/Game/Scripts/`): Unity runtime gameplay, UI, input, AI, audio, URP settings, and persistence glue.
- `ProjectFreedom.Editor` (`Assets/Game/Editor/`): Idempotent programmatic scene/prefab/material/URP generator (`ProjectFreedomProjectGenerator`) and CLI build methods (`ProjectFreedomBuildMethods`).
- `ProjectFreedom.Tests.EditMode` & `ProjectFreedom.Tests.PlayMode` (`Assets/Game/Tests/`).

## 2. Scene Flow
`Bootstrap` (`BootstrapEntry`) -> `MainMenu` (`MainMenuUI`) -> `OpenWorld` / `RacingArena` / `CombatArena` / `Garage`.
`GameManager` persists across scenes via `DontDestroyOnLoad` with a duplicate instance guard, owning `SaveService`, `SceneLoader`, and `GraphicsAndAudioManager`.

## 3. Input Architecture
`InputManager` reads Unity's new `InputSystem` devices (`Keyboard`, `Mouse`, `Gamepad`, `Touchscreen`, `Gyroscope`, `Accelerometer`) and exposes unified per-frame state. `SetActionMap(UI | OnFoot | Vehicle)` clears transient buffered inputs atomically to prevent stale inputs when entering/exiting vehicles or pausing.

## 4. Save Schema (`SaveData`, `schemaVersion = 1`)
Stored at `Application.persistentDataPath/project_freedom_save.json` via `AtomicSaveStorage`:
1. Writes `.tmp` UTF-8 JSON.
2. Copies existing valid save to `.bak`.
3. Replaces primary save file and removes `.tmp`.
4. On load failure/corruption, falls back to `.bak` and runs `SaveMigrationAndValidation.MigrateAndSanitize()`.

## 5. Extending Content
- **New Vehicle:** Add `VehicleSpec` entry in `GameCatalog.GetVehicles()`, add prefab variant in `ProjectFreedomProjectGenerator.CreateVehiclePrefab()`.
- **New Mission:** Add `MissionDefinition` in `MissionCatalog.CreateDefaultMissions()`, place matching `MissionBeacon` and `ObjectiveGate`s in `ProjectFreedomProjectGenerator.CreateOpenWorldScene()`.
- **New Race Track:** Add `TrackDefinition` via `BuildTrack()` in `CreateRacingArenaScene()`.
