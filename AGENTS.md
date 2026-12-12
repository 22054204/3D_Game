# AGENTS.md — Coding Agent Instructions for `3D_Game` (Project Freedom)

## Approved Repository & Scope
- **Dedicated Private Repository:** `https://github.com/22054204/3D_Game.git` (branch `main`).
- **Workspace Root:** `C:\Users\KIIT\Downloads\3D_Game` (Unity project lives directly in the repository root).
- **Privacy & Safety Constraints:** Keep the repository private. Never change visibility, never force-push, never commit signing keys/tokens/passwords, never modify unrelated projects, and never add online accounts, ads, telemetry, or internet-dependent gameplay. Do not touch or delete `C:\UnityEditorBackup\6000.3.30f1_backup`.

## Architecture & Conventions
- **Engine:** Unity 6.3 LTS (`6000.3.30f1` pinned in `ProjectSettings/ProjectVersion.txt`), URP (`17.3.0`), Input System (`1.20.1`), AI Navigation (`2.0.17`), uGUI (`2.0.0`), Test Framework (`1.6.0`).
- **Backends:** Windows Standalone uses `Mono2x` (no Windows 10/11 Kits SDK headers required); Android uses `IL2CPP` (`arm64-v8a`, `minSdkVersion = AndroidApiLevel25`).
- **Licensing Note:** Unity Hub `4.0.3` is installed as an MSIX package (`UnityTechnologies.UnityHub`); ensure Unity Hub is running before running `Unity.exe -batchmode` so `Unity.Licensing.Client` serves `UnityEntitlementLicense.xml` cleanly.
- **Assemblies:**
  - `ProjectFreedom.Domain` (`Assets/Game/Scripts/Domain/`) — Pure C# (`noEngineReferences: true`), compatible with C# 9.0 / .NET Framework 4.x / .NET Standard 2.1.
  - `ProjectFreedom.Runtime` (`Assets/Game/Scripts/ProjectFreedom.Runtime.asmdef`) — All runtime MonoBehaviours (`Core`, `Input`, `Player`, `Camera`, `Vehicles`, `Racing`, `Combat`, `AI`, `Missions`, `World`, `Map`, `UI`, `Audio`, `Progression`, `Persistence`, `Settings`).
  - `ProjectFreedom.Editor` (`Assets/Game/Editor/`) — Programmatic generator (`ProjectFreedomProjectGenerator`) and CLI build entrypoints (`ProjectFreedomBuildMethods`).
  - `ProjectFreedom.Tests.EditMode` and `ProjectFreedom.Tests.PlayMode` (`Assets/Game/Tests/`).
- **UI Note:** Uses `UnityEngine.UI.Text` with `LegacyRuntime.ttf` (via `UIBuilderHelper`) to avoid TextMeshPro Essential Resources import dialogs in headless `-batchmode` builds.
- **Preservation Rule:** Preserve `Builds/Archive/v0.1-alpha/` working builds and keep `ProjectFreedomProjectGenerator.GenerateAllMenu()` idempotent.

## Verification Commands
- Pure-C# Domain unit tests (runs without Unity):
  `powershell -ExecutionPolicy Bypass -File .\BuildScripts\Run-DomainTests.ps1`
- Full Unity scene/prefab generation:
  `powershell -ExecutionPolicy Bypass -File .\BuildScripts\Setup.ps1 -UnityPath "C:\Program Files\Unity\Hub\Editor\6000.3.30f1\Editor\Unity.exe"`
- Unity EditMode & PlayMode tests:
  `powershell -ExecutionPolicy Bypass -File .\BuildScripts\Test-Unity.ps1 -UnityPath "C:\Program Files\Unity\Hub\Editor\6000.3.30f1\Editor\Unity.exe" -Mode All`
- Windows & Android builds:
  `powershell -ExecutionPolicy Bypass -File .\BuildScripts\Build-All.ps1 -UnityPath "C:\Program Files\Unity\Hub\Editor\6000.3.30f1\Editor\Unity.exe" -IncludeAndroid`

## Reporting Integrity
- Never fabricate compilation, test results, FPS metrics, or build artifacts.
- Always update `Docs/DEVELOPMENT_STATUS.md`, `CHANGELOG.md`, and `KNOWN_ISSUES.md` at each milestone and commit stable checkpoints locally before pushing to `origin/main`.
