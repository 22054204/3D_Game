# Project Freedom (`3D_Game`)

**Project Freedom** is an original, offline-first 3D stylized open-world action and racing sandbox built on **Unity 6.3 LTS (`6000.3.30f1`)** using **C#**, **Universal Render Pipeline (URP 17.3.0)**, **Unity Input System (1.20.1)**, **AI Navigation (2.0.17)**, **uGUI (2.0.0)**, and **Unity Test Framework (1.6.0)**.

> **Current Release Status (`v0.1-alpha` Verified):**
> - **Unity 6.3 LTS (`6000.3.30f1`)** compiled with **0 errors / 0 warnings**, generating 6 scenes, 6 prefabs, 14 materials, baked NavMeshes, and linked URP Low/Medium/High pipeline assets.
> - **Automated Tests:** **7/7 EditMode** and **11/11 PlayMode** tests passed (`0` missing scripts / `0` runtime exceptions).
> - **Windows x64 Alpha Build:** `Builds/Archive/v0.1-alpha/ProjectFreedom-Windows-x64.zip` (`35.51 MB`, SHA256 `1BD10059E2FD2EB456507AF49D99BFA377842095F8F1CF80F86A1F8DBB1E5281`) — extracted and smoke-tested at 1280×720 (`0` player log errors, local save written).
> - **Android ARM64 APK:** `Builds/Archive/v0.1-alpha/ProjectFreedom.apk` (`31.88 MB`, `arm64-v8a`, `apksigner` v2 verified, SHA256 `66D4D6A5C784DA9CB5336F9E9B73AA2456CEA1A9BD141699D5F898EB5BDB4060`) — packaged & verified; physical phone install pending (`adb devices` currently empty).

## Features (Source & Build-Verified)

- **100% Offline Single-Player:** Zero login, zero accounts, zero cloud servers, zero ads, and zero runtime network calls.
- **Open-World Sandbox (`OpenWorld.unity`):** 500 × 500 m stylized valley with 5 connected districts: Recreational Hub (safe spawn, shooting range, driving gates, in-world Garage portal), Urban District, Industrial District, Countryside, and Rocky Desert (stunt ramps & off-road routes).
- **Character & Camera:** Third-person movement (walk, run, sprint, crouch, jump, coyote time, procedural rig animation, out-of-bounds recovery) + orbit/aim/wall-avoiding camera + seamless vehicle camera views (chase, hood, first-person).
- **Arcade Vehicles & Racing (`RacingArena.unity`):** 3 vehicles (`Horizon GT-4`, `Vortex Apex`, `Dune Striker X`) with upgrade tiers, boost, brake lights, upright reset, safe exit checks, 4 race modes (Circuit, Sprint, Time Trial with Bronze/Silver/Gold medals, Off-Road), 3 isolated tracks, ordered checkpoint validation, and AI racing opponents.
- **Stylized Blaster Combat (`CombatArena.unity`):** 3 blasters (`Arc Carbine`, `Pulse Repeater`, `Vector Rail`), shield + health, reload/cooldown, stationary & moving target dummies, FSM combat bots with line-of-sight & team/FFA rules, and 4 modes (Target Challenge, Free-for-All, Survival waves, Arena Challenge).
- **14 Data-Driven Challenges:** Playable from both the Main Menu and in-world `MissionBeacon`s, with conditional `ObjectiveGate`s, timers, and idempotent rewards.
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
