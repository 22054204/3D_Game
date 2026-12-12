# Project Freedom (`3D_Game`)

**Project Freedom** is an original, offline-first 3D stylized open-world action and racing sandbox built on **Unity 6.3 LTS (`6000.3.30f1`)** using **C#**, **Universal Render Pipeline (URP 17.3.0)**, **Unity Input System (1.20.1)**, **AI Navigation (2.0.17)**, **uGUI (2.0.0)**, and **Unity Test Framework (1.6.0)**.

## Playable offline alpha · v0.2

Local packages are in `Builds/Archive/v0.2/`. The earlier `v0.1-alpha` archive is preserved. Unity's internal version remains `0.9.0`.

| Package | SHA256 | Verification |
|---|---|---|
| Windows x64 ZIP (35.52 MiB) | `3031579C64E378AB632CF9C5236A0A4A8A97D4F1910266A8E93320B7707B3DA1` | Five scenes at 1280×720 Low, 27.6–30.0 FPS, zero log errors. [Performance report](Docs/PERFORMANCE_REPORT.md) |
| Android ARM64 APK (31.93 MiB) | `0C75550A096E65A0D073002AEC5CCB99EFB8357D1FC34B27A485F4B11179F88F` | Minimum SDK 25, target SDK 36, landscape, no INTERNET permission, v2 debug signature. Physical device testing pending. |

Use the APK at the root of the v0.2 archive. The original in `pre-fix-2919947/` still requests INTERNET. See the [build guide](Docs/BUILD_GUIDE.md) for the automated APK checks.

The latest source also fixes OpenWorld mission restarts and shard replay. These changes passed 15 PlayMode tests and await the next grouped player builds.

## Features

- **100% Offline Single-Player:** Zero login, zero accounts, zero cloud servers, zero ads, and zero runtime network calls.
- **Open-World Sandbox (`OpenWorld.unity`):** 500 × 500 m stylized valley with 5 connected districts: Recreational Hub (safe spawn, shooting range, driving gates, in-world Garage portal), Urban District, Industrial District, Countryside, and Rocky Desert (stunt ramps & off-road routes).
- **Character & Camera:** Third-person movement (walk, run, sprint, crouch, jump, coyote time, procedural rig animation, out-of-bounds recovery) + orbit/aim/wall-avoiding camera + seamless vehicle camera views (chase, hood, first-person).
- **Arcade Vehicles & Racing (`RacingArena.unity`):** 3 vehicles (`Horizon GT-4`, `Vortex Apex`, `Dune Striker X`) with upgrade tiers, boost, brake lights, upright reset, safe exit checks, 4 race modes (Circuit, Sprint, Time Trial with Bronze/Silver/Gold medals, Off-Road), 3 isolated tracks, ordered checkpoint validation, and AI racing opponents.
- **Stylized Blaster Combat (`CombatArena.unity`):** 3 blasters (`Arc Carbine`, `Pulse Repeater`, `Vector Rail`), shield + health, reload/cooldown, stationary & moving target dummies, FSM combat bots with line-of-sight & team/FFA rules, and 4 modes (Target Challenge, Free-for-All, Survival waves, Arena Challenge).
- **14 challenge definitions** include driving, exploration and arena activities. Five arena entries still need consistent routing and saved mission credit. See [known issues](KNOWN_ISSUES.md).
- **Garage & Progression (`Garage.unity`):** XP, levels, credits, achievements, personal bests, vehicle/paint/outfit/weapon unlocks, and atomic JSON save/load with `.bak` corruption recovery.
- **Desktop & Mobile Touch Controls:** Keyboard/mouse + gamepad + responsive safe-area virtual joystick, drag-look pad, touch buttons, and optional gyro/tilt sensors with touch fallback.
- **Functional Quality Presets:** Low (default for Intel Iris Xe), Medium, and High URP presets, plus synthesized offline procedural audio (`ProceduralAudioBank`).

## Quick Start for Players

- **Windows x64:** Extract `Builds/ProjectFreedom-Windows-x64.zip` (keep `ProjectFreedom_Data/`, `UnityPlayer.dll`, `MonoBleedingEdge/`, and `D3D12/` alongside `ProjectFreedom.exe`) and launch `ProjectFreedom.exe`.
- **Android ARM64 (Android 7.1+ / API 25+):** Transfer `Builds/Android/ProjectFreedom.apk` to your phone and install, or run:
  ```powershell
  & "C:\Program Files\Unity\Hub\Editor\6000.3.30f1\Editor\Data\PlaybackEngines\AndroidPlayer\SDK\platform-tools\adb.exe" install -r .\Builds\Android\ProjectFreedom.apk
  ```

## Quick Start for Developers

> Ensure **Unity Hub** is open (so the MSIX licensing client provides `UnityEntitlementLicense.xml`) before invoking `-batchmode` scripts.

```powershell
# 1. Regenerate scenes, prefabs, materials, and URP assets
powershell -ExecutionPolicy Bypass -File .\BuildScripts\Setup.ps1 -UnityPath "C:\Program Files\Unity\Hub\Editor\6000.3.30f1\Editor\Unity.exe"

# 2. Run all EditMode & PlayMode tests
powershell -ExecutionPolicy Bypass -File .\BuildScripts\Test-Unity.ps1 -UnityPath "C:\Program Files\Unity\Hub\Editor\6000.3.30f1\Editor\Unity.exe" -Mode All

# 3. Build Windows x64 & Android ARM64
powershell -ExecutionPolicy Bypass -File .\BuildScripts\Build-All.ps1 -UnityPath "C:\Program Files\Unity\Hub\Editor\6000.3.30f1\Editor\Unity.exe" -IncludeAndroid
```

## Controls Summary

| Context | Inputs |
|---|---|
| **On Foot (Desktop)** | `WASD` Move, `Mouse` Look, `Shift` Sprint, `Space` Jump, `Ctrl`/`C` Crouch, `LMB` Shoot, `RMB` Aim, `R` Reload, `1`/`2`/`3` Switch Blaster, `E` Enter Vehicle, `M` World Map, `Esc` Pause |
| **Vehicle (Desktop)** | `W` Throttle, `S` Brake/Reverse, `A`/`D` Steer, `Space` Handbrake, `Shift` Boost, `V` Camera View, `R` Reset Upright, `E` Exit Vehicle |
| **Mobile Touch** | Left Virtual Joystick, Right Drag-Look Pad, Fire / Aim / Reload / Jump / Use buttons; Vehicle Gas / Brake / Steer / Drift / Boost / Exit buttons; Optional Gyro Aim & Tilt Steer in Settings |

## Documentation Index

- `Docs/DEVELOPMENT_STATUS.md` — Verified milestone status, build hashes, and next steps
- `Docs/GAME_DESIGN.md` — Core loop, districts, vehicles, racing, combat, and 14 missions
- `Docs/ARCHITECTURE.md` — Assemblies, scenes, save schema, and extension points
- `Docs/BUILD_GUIDE.md` — Prerequisites, CLI scripts, Windows/Android/macOS/iOS build & signing steps
- `Docs/TESTING_GUIDE.md` — Automated Domain/EditMode/PlayMode tests and manual QA checklists
- `Docs/PERFORMANCE_REPORT.md` — Hardware baseline and real measurement log
- `KNOWN_ISSUES.md`, `CHANGELOG.md`, `THIRD_PARTY_NOTICES.md`, `AGENTS.md`
