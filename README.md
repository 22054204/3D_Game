# Project Freedom (`3D_Game`)

**Project Freedom** is an original, offline-first 3D stylized open-world action and racing sandbox built for **Unity 6 LTS** (`6000.0.40f1` pinned in `ProjectSettings/ProjectVersion.txt`) using **C#**, **Universal Render Pipeline (URP)**, **Unity Input System**, **AI Navigation**, and **Unity Test Framework**.

> **Current Project Status (Honest Verification State):**
> - Pure-C# game domain logic (`ProjectFreedom.Domain`) compiled and passed **7/7** automated unit tests via Roslyn `csc.exe` on Windows.
> - Full Unity Runtime, UI, Editor scene/prefab generator, PlayMode tests, and cross-platform BuildScripts are authored in source.
> - **Blocker on current host machine:** Unity Hub and Unity 6 LTS Editor (plus Windows/Android Build Support modules) are **not installed** on this PC, so Unity compilation, scene generation, PlayMode execution, and executable/APK builds have **not yet been executed**. See `Docs/DEVELOPMENT_STATUS.md` and `KNOWN_ISSUES.md`.

## Features (Source-Implemented)

- **100% Offline Single-Player:** Zero login, zero accounts, zero cloud servers, zero ads, and zero runtime network calls.
- **Open-World Sandbox (`OpenWorld.unity` generator):** 500 × 500 m stylized valley with 5 connected districts: Recreational Hub (safe spawn, shooting range, driving gates), Urban District, Industrial District, Countryside, and Rocky Desert (stunt ramps & off-road routes).
- **Character & Camera:** Third-person movement (walk, run, sprint, crouch, jump, coyote time, procedural rig animation, out-of-bounds recovery) + orbit/aim/wall-avoiding camera + seamless vehicle camera modes (chase, hood, first-person).
- **Arcade Vehicles & Racing (`RacingArena.unity`):** 3 vehicles (`Horizon GT-4` sedan, `Vortex Apex` sports coupe, `Dune Striker X` off-road buggy) with upgrade tiers, boost, brake lights, upright reset, safe exit checks, 4 race modes (Circuit, Sprint, Time Trial with Bronze/Silver/Gold medals, Off-Road), 3 tracks, ordered checkpoint validation, and AI racing opponents.
- **Stylized Blaster Combat (`CombatArena.unity`):** 3 blasters (`Arc Carbine`, `Pulse Repeater`, `Vector Rail`), shield + health, reload/cooldown, stationary & moving target dummies, FSM combat bots with line-of-sight checks, and 4 modes (Target Challenge, Free-for-All, Survival waves, Arena Challenge).
- **14 Data-Driven Challenges:** Playable from both the Main Menu and in-world `MissionBeacon`s, with `ObjectiveGate`s, timers, and idempotent rewards.
- **Garage & Progression (`Garage.unity`):** XP, levels, credits, achievements, personal bests, vehicle/paint/outfit/weapon unlocks, and atomic JSON save/load with `.bak` corruption recovery.
- **Desktop & Mobile Touch Controls:** Keyboard/mouse + gamepad + responsive safe-area virtual joystick, drag-look pad, touch buttons, and optional gyro/tilt sensors with touch fallback.
- **Functional Quality Presets:** Low (default for Intel Iris Xe), Medium, and High URP presets, plus synthesized offline procedural audio (`ProceduralAudioBank`).

## Verified Host Environment

- **OS:** Microsoft Windows 11 Home Single Language 64-bit (`10.0.26300`)
- **CPU:** 11th Gen Intel Core i7-1165G7 @ 2.80 GHz (4 cores / 8 threads)
- **GPU:** Intel Iris Xe Graphics
- **RAM:** 15.56 GB | **Free Storage:** ~235 GB on `C:`
- **Installed Tools:** Git `2.56.1`, GitHub CLI `2.106.1`, Visual Studio 18 BuildTools (`csc.exe`), Python `3.14`
- **Missing Tools (Required to Build & Run):** Unity Hub, Unity 6 LTS Editor (`6000.0.x`), Unity Windows Build Support, Unity Android Build Support (SDK/NDK/OpenJDK).

## Quick Start (Once Unity 6 LTS Is Installed)

1. Install **Unity Hub** (`winget install Unity.UnityHub`), sign in to activate a free Unity Personal license, and install **Unity 6 LTS** (`6000.0.40f1` or newer `6000.0.x` LTS) with **Windows Build Support** and **Android Build Support (SDK/NDK/OpenJDK)**.
2. Generate scenes, prefabs, materials, URP assets, and build settings automatically:
   ```powershell
   .\BuildScripts\Setup.ps1
   ```
   Or open the folder in Unity Hub and click **`Tools > Project Freedom > Validate & Generate All Content`**.
3. Run automated EditMode & PlayMode tests:
   ```powershell
   .\BuildScripts\Test-Unity.ps1
   ```
4. Build Windows x64 (`Builds/ProjectFreedom-Windows-x64.zip`) and Android (`Builds/Android/ProjectFreedom.apk`):
   ```powershell
   .\BuildScripts\Build-All.ps1 -IncludeAndroid
   ```

## Controls Summary

| Context | Inputs |
|---|---|
| **On Foot (Desktop)** | `WASD` Move, `Mouse` Look, `Shift` Sprint, `Space` Jump, `Ctrl`/`C` Crouch, `LMB` Shoot, `RMB` Aim, `R` Reload, `1`/`2`/`3` Switch Blaster, `E` Enter Vehicle, `M` World Map, `Esc` Pause |
| **Vehicle (Desktop)** | `W` Throttle, `S` Brake/Reverse, `A`/`D` Steer, `Space` Handbrake, `Shift` Boost, `V` Camera View, `R` Reset Upright, `E` Exit Vehicle |
| **Mobile Touch** | Left Virtual Joystick, Right Drag-Look Pad, Fire / Aim / Reload / Jump / Use buttons; Vehicle Gas / Brake / Steer / Drift / Boost / Exit buttons; Optional Gyro Aim & Tilt Steer in Settings |

## Documentation Index

- `Docs/DEVELOPMENT_STATUS.md` — Current milestone status, verification evidence, blockers, and continuation instructions
- `Docs/GAME_DESIGN.md` — Core loop, world districts, vehicles, racing, combat, and all 14 mission definitions
- `Docs/ARCHITECTURE.md` — Assemblies, scripts, scenes, save schema, and extension points
- `Docs/BUILD_GUIDE.md` — Prerequisites, CLI scripts, Windows/Android/macOS/iOS build & signing steps
- `Docs/TESTING_GUIDE.md` — Automated Domain/EditMode/PlayMode tests and manual QA checklists
- `Docs/PERFORMANCE_REPORT.md` — Hardware baseline and measurement log (populated only with genuine measurements)
- `KNOWN_ISSUES.md`, `CHANGELOG.md`, `THIRD_PARTY_NOTICES.md`, `AGENTS.md`
