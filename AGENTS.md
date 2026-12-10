# AGENTS.md — Coding Agent Instructions for `3D_Game` (Project Freedom)

## Approved Repository & Scope
- **Dedicated Private Repository:** `https://github.com/22054204/3D_Game.git` (branch `main`).
- **Workspace Root:** `C:\Users\KIIT\Downloads\3D_Game` (Unity project lives directly in the repository root).
- **Privacy & Safety Constraints:** Keep the repository private. Never change visibility, never force-push, never commit signing keys/tokens/passwords, never modify unrelated projects, and never add online accounts, ads, telemetry, or internet-dependent gameplay.

## Architecture & Conventions
- **Engine:** Unity 6 LTS (`6000.0.40f1` pinned in `ProjectSettings/ProjectVersion.txt`), URP (`17.0.4`), Input System (`1.11.2`), AI Navigation (`2.0.5`), uGUI (`2.0.0`), Test Framework (`1.4.5`).
- **Assemblies:**
  - `ProjectFreedom.Domain` (`Assets/Game/Scripts/Domain/`) — Pure C# (`noEngineReferences: true`), compatible with C# 9.0 / .NET Framework 4.x / .NET Standard 2.1. Contains `GameTypes`, `DomainMath`, `GameCatalog`, `ProgressionLogic`, `CombatRules`, `RaceRules`, `MissionFramework`, `QualityRecommendation`, and `SaveDataModels`.
  - `ProjectFreedom.Runtime` (`Assets/Game/Scripts/Core/` + runtime subfolders) — MonoBehaviours and scene managers referencing `ProjectFreedom.Domain`, `Unity.InputSystem`, `Unity.RenderPipelines.Universal.Runtime`, `Unity.AI.Navigation`, and `UnityEngine.UI`.
  - `ProjectFreedom.Editor` (`Assets/Game/Editor/`) — Programmatic generator (`ProjectFreedomProjectGenerator`) and CLI build entrypoints (`ProjectFreedomBuildMethods`).
  - `ProjectFreedom.Tests.EditMode` and `ProjectFreedom.Tests.PlayMode` (`Assets/Game/Tests/`).
- **UI Note:** Uses `UnityEngine.UI.Text` with `LegacyRuntime.ttf` (via `UIBuilderHelper`) to avoid TextMeshPro Essential Resources import dialogs in headless `-batchmode` builds.
- **No Manual Scene Setup Needed:** Always keep `ProjectFreedomProjectGenerator.GenerateAllMenu()` idempotent so all materials, prefabs, URP assets, scenes, and `EditorBuildSettings` regenerate cleanly from CLI or Editor menu.

## Verification Commands
- Pure-C# Domain unit tests (runs without Unity):
  `powershell -ExecutionPolicy Bypass -File .\BuildScripts\Run-DomainTests.ps1`
- Full Unity scene/prefab generation:
  `powershell -ExecutionPolicy Bypass -File .\BuildScripts\Setup.ps1`
- Unity EditMode & PlayMode tests:
  `powershell -ExecutionPolicy Bypass -File .\BuildScripts\Test-Unity.ps1`
- Windows & Android builds:
  `powershell -ExecutionPolicy Bypass -File .\BuildScripts\Build-All.ps1 -IncludeAndroid`

## Reporting Integrity
- Never fabricate compilation, test results, FPS metrics, or build artifacts.
- Always update `Docs/DEVELOPMENT_STATUS.md`, `CHANGELOG.md`, and `KNOWN_ISSUES.md` at each milestone and commit stable checkpoints locally before pushing to `origin/main`.
