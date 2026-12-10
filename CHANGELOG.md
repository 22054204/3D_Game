# Changelog

All notable changes to **Project Freedom (`3D_Game`)** are documented in this file.

## [0.1.0-source] — 2026-12-10
### Added
- Initialized private Git repository on `main` connected to `https://github.com/22054204/3D_Game.git` with Unity `.gitignore`.
- Added Unity 6 LTS configuration (`ProjectSettings/ProjectVersion.txt`, `Packages/manifest.json`) and modular `.asmdef` definitions.
- Implemented `ProjectFreedom.Domain` pure-C# systems: progression/XP/idempotent rewards, health/shield/blaster combat rules, ordered race checkpoint tracker, 14-mission data catalog, hardware-aware quality presets, and atomic save/backup migration models.
- Verified `ProjectFreedom.Domain` compilation via Roslyn `csc.exe` and executed 7 automated unit tests (`7 passed, 0 failed`).
- Implemented `ProjectFreedom.Runtime` systems: `GameManager`, `SceneLoader`, `SaveService`, `ProceduralAudioBank`, `GraphicsAndAudioManager`, `InputManager` (desktop + mobile touch + optional sensor fallback), `CameraController`, `PlayerController`, `VehicleController`, `VehicleInteraction`, `RaceManager`, `RacingAIController`, `CombatActor`, `TargetDummy`, `EnemyAIController`, `CombatArenaManager`, `MissionManager`, `WorldDistrictDirector`, `MinimapController`, `MainMenuUI`, `GarageUI`, `GameplayHUD`, `VirtualJoystick`, `TouchLookPad`, and `SafeAreaFitter`.
- Implemented `ProjectFreedom.Editor` programmatic asset/prefab/scene generator (`ProjectFreedomProjectGenerator`) and CLI platform build methods (`ProjectFreedomBuildMethods`).
- Added PlayMode tests (`GameplayPlayModeTests.cs`), PowerShell and shell `BuildScripts/*`, and full project documentation (`Docs/*`, `README.md`, `AGENTS.md`, `KNOWN_ISSUES.md`).
