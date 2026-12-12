# PROJECT HANDOVER — Project Freedom (`3D_Game`)

> **READ THIS FIRST.** This document is a complete, self-contained technical handover for any AI coding agent (Codex, Antigravity, etc.) resuming **Project Freedom (`3D_Game`)**. You do not need any prior conversation history.

---

## 1. Project Identity & Ownership

- **Project / Game Name:** Project Freedom (`com.projectfreedom.game`)
- **Repository Name:** `3D_Game`
- **Dedicated Private GitHub Repository:** `https://github.com/22054204/3D_Game.git` (keep **PRIVATE**; never change visibility or force-push)
- **Local Workspace Root:** `C:\Users\KIIT\Downloads\3D_Game` (Unity project lives directly in repo root)
- **Current Git Branch:** `main`
- **Latest Committed & Pushed Revision (`origin/main` before this handover update):** `e9f3ab4` (`Handover checkpoint: v0.2 polish (7/7 EditMode, 12/12 PlayMode), PROJECT_HANDOVER.md, and PROJECT_STATE.json`)
- **Work Since `e9f3ab4`:** Fixed `VerticalLayoutGroup.childControlHeight = true` in `Assets/Game/Scripts/UI/UIBuilderHelper.cs`, regenerated scenes/prefabs, rebuilt & packaged Windows x64 `v0.2` (`35.52 MB`), completed 5-scene standalone smoke audit (`0` log errors, ~27.6–30.0 FPS at 1280×720 Low on Intel Iris Xe), visually verified fixed UI screenshots, and launched `BuildScripts\Build-Android.ps1` (currently linking `libil2cpp.so`).
- **Current Version:** `0.9.0` in `PlayerSettings.bundleVersion` / `0.1.0-alpha` (archived builds) / `0.2.0-alpha` (Windows ZIP built & audited; Android APK building)
- **Current Release Classification:** **Playable Offline Alpha (`v0.1-alpha` preserved; `v0.2` Windows x64 built & 5-scene audited; `v0.2` Android APK linking)**
- **Engine & Pipeline:** Unity 6.3 LTS (`6000.3.30f1`), C#, Universal Render Pipeline (`URP 17.3.0`), Unity Input System (`1.20.1`), AI Navigation (`2.0.17`), uGUI (`2.0.0`), Unity Test Framework (`1.6.0`)
- **Target Platforms:** Windows x64 (priority 1, built & smoke-tested), Android ARM64 (priority 2, APK built & v2-signed), macOS & iOS (source/scripts ready; unbuilt/unverified — requires Mac + Xcode)

---

## 2. Complete Original Project Vision (Consolidated Specification)

Project Freedom is an original, family-friendly, **100% offline-first** stylized 3D open-world action & racing sandbox inspired broadly by open-world sandboxes, arcade racers, and Mini Militia's optional local multiplayer concept — using **100% original procedural geometry, materials, UI, and synthesized audio** (zero proprietary assets, zero paid services, zero ads, zero telemetry, zero accounts/logins, zero mandatory internet).

### Core Requirements & Targets from Original Master Specification
1. **Offline Single-Player First:** Launches directly to Main Menu (`Continue` only if valid save exists, `New Game` with overwrite confirmation, `Free Roam`, `Racing`, `Combat`, `Challenges`, `Garage`, `Settings`, `How to Play`, `Stats/Achievements`, `Credits`, `Exit`). Never show non-functional buttons.
2. **Open-World Map & Minimap:** ~500×500 m connected stylized valley with 5 distinct districts — **Recreational Hub** (safe spawn, shooting range, tutorial gates, garage portal), **Urban District** (roads, buildings, streetlights, delivery), **Industrial District** (warehouses, containers, combat arena, dockyard parking), **Countryside** (meadow, rural road, bridge, trees), **Rocky Desert** (stunt ramps, canyon rocks, off-road rally). Lightweight icon-overlay minimap + interactive full map (`M`) with waypoints.
3. **Third-Person Character & Camera:** Walk, run, sprint, crouch, jump, coyote time, fall/out-of-bounds recovery, procedural animations (idle, walk, sprint lean, jump, landing squash, aim), third-person orbit + aim shoulder zoom + wall collision avoidance + seamless vehicle chase/hood/first-person camera switching (`V`).
4. **Vehicles & Racing:** At least **3 distinct vehicles** (Sedan `Horizon GT-4`, Sports Coupe `Vortex Apex`, Off-Road Buggy `Dune Striker X`) with forgiving arcade physics, wheel spin/steering, brake lights, boost, upright reset (`R`), safe exit checks (`E`), and input map switching. At least **3 tracks** and **4 race modes** (Circuit, Sprint, Time Trial with Bronze/Silver/Gold medals, Off-Road) with ordered checkpoint validation, countdown lock, wrong-direction warning, and **AI racing opponents** (Easy/Medium/Hard, corner braking, recovery).
5. **Stylized Blaster Combat & Bot AI:** **3 blasters** (Standard `Arc Carbine`, Rapid `Pulse Repeater`, Precision `Vector Rail`), health + recharging shield, reload/cooldown, raycast tracers, target dummies (stationary & moving), **FSM combat bots** (`Patrol`, `Chase`, `Attack`, `Reload`, `Retreat`, `Defeated`) with NavMesh + raycast line-of-sight (cannot see through walls), and at least **3–4 combat modes** (Target Challenge, Free-for-All, Survival waves, Arena Challenge).
6. **Challenges, Progression & Persistence:** Target **12+ genuinely playable challenges** (14 defined & wired in `OpenWorld`), XP, levels, credits, unlocks, upgrades, Garage & character customization, achievements, personal bests, and atomic `.tmp`/`.bak` JSON persistence in `Application.persistentDataPath` with corrupt-save recovery.
7. **Controls & Accessibility:** Desktop keyboard/mouse + gamepad; genuine mobile touch controls (safe-area aware, virtual thumbstick, right drag-look, multi-touch buttons) + optional gyroscope aiming & tilt steering with calibration, dead zone, and touch fallback; audio volume sliders, mute, reduced motion.
8. **Functional Quality Presets & Performance:** Real URP **Low** (default for Intel Iris Xe & budget mobile), **Medium**, and **High** presets (`renderScale`, shadows, MSAA, view distance, fog, target FPS). Target ~30 FPS on Intel Iris Xe at 1280×720 Low; Android APK under ~250 MB.
9. **Optional Local Wi-Fi Multiplayer (P2):** Strictly secondary; deferred until offline single-player is fully verified and polished; hidden from menu while deferred.

---

## 3. Verified Hardware & Development Environment

- **Host Machine:** Windows 11 Home Single Language 64-bit (`10.0.26300`)
- **CPU:** 11th Gen Intel(R) Core(TM) i7-1165G7 @ 2.80 GHz (4 cores / 8 logical processors)
- **GPU:** Intel(R) Iris(R) Xe Graphics (Driver `30.0.101.1960`, Direct3D 11.0 [11.1], 7965 MB reported shared VRAM)
- **RAM & Storage:** 15.56 GB DDR4 RAM | `C:` NVMe SSD (~235 GB free originally; plenty of space remaining)
- **Installed & Verified Tools (DO NOT REINSTALL):**
  - **Unity Hub:** `4.0.3.65535` MSIX (`UnityTechnologies.UnityHub_4.0.3.65535_x64__2vrhnee42bhxm`)
  - **Unity Editor:** **Unity 6.3 LTS (`6000.3.30f1`)** at `C:\Program Files\Unity\Hub\Editor\6000.3.30f1\Editor\Unity.exe`
  - **Unity License:** Personal license activated Dec 10, 2026 (`UnityEntitlementLicense.xml` inside MSIX `LocalCache\Local\Unity\licenses\`). **CRITICAL:** Ensure **Unity Hub is running** before calling `Unity.exe -batchmode`; otherwise `Unity.Licensing.Client` returns exit code `198`.
  - **Unity Modules Installed:** `windowsstandalonesupport`, `AndroidPlayer` (SDK Platform 36, Build-Tools, NDK, OpenJDK `Temurin-17.0.21+9`, `adb` `1.0.41`).
  - **Visual Studio:** Visual Studio Community 2026 + Visual Studio Build Tools 2026 (`cl.exe` MSVC `14.52.37025`, Roslyn `csc.exe`). **Note:** `C:\Program Files (x86)\Windows Kits\10` headers are NOT installed, which is why **Windows Standalone uses `Mono2x`** (builds cleanly with zero Windows Kits dependency) and **Android uses `IL2CPP`** (uses Unity's bundled NDK).
  - **Git & GitHub CLI:** `git 2.56.1.windows.1`, `gh 2.106.1` (authenticated as `22054204`).
- **Missing Hardware/Modules (Genuine Platform Blockers):**
  - **macOS Build Support & iOS Build Support** modules + Apple Mac hardware + **Xcode** + Apple Developer signing/provisioning are absent on this Windows laptop.
- **CRITICAL RESTRICTIONS:**
  - **DO NOT** install or revert to `6000.0.40f1` (Unity Hub flagged it with a security alert).
  - **DO NOT** use or delete `C:\UnityEditorBackup\6000.3.30f1_backup`.

### Pinned Unity Package Versions (`Packages/manifest.json`)
- `com.unity.ai.navigation`: `2.0.17`
- `com.unity.inputsystem`: `1.20.1`
- `com.unity.render-pipelines.universal`: `17.3.0`
- `com.unity.test-framework`: `1.6.0`
- `com.unity.ugui`: `2.0.0`
- Built-in modules (`ai`, `androidjni`, `animation`, `audio`, `imageconversion`, `imgui`, `jsonserialize`, `particlesystem`, `physics`, `screencapture`, `terrain`, `terrainphysics`, `ui`, `uielements`, `umbra`). *Note: `com.unity.modules.unitywebrequest` was intentionally removed in v0.2 so Android APK no longer requests `INTERNET` permission.*

---

## 4. Complete Development History & Git Checkpoints

| Commit | Summary |
|---|---|
| `b5a8123` | Milestone 0 checkpoint: Initialized private Git repo on `main`, `.gitignore`, Unity 6 baseline, pure-C# `ProjectFreedom.Domain`, and core runtime scripts. |
| `9e68c7c` | Completed Milestone 0–6 source: UI (`MainMenuUI`, `GameplayHUD`, `GarageUI`, touch controls), `ProjectFreedomProjectGenerator`, `ProjectFreedomBuildMethods`, `BuildScripts/*`, docs, `7/7` Roslyn Domain tests, packaged `ProjectFreedom-Source.zip`, pushed to `origin/main`. |
| `6557b8c` | Migrated to Unity `6000.3.30f1`, updated `manifest.json` + `packages-lock.json`, relocated `ProjectFreedom.Runtime.asmdef` to `Assets/Game/Scripts/`, fixed `UnityEngine.ShadowQuality` ambiguity. |
| `5fad33a` | Fixed `ProjectFreedomProjectGenerator` (`using ProjectFreedom.AI`, `AndroidApiLevel25`, `URP_Renderer.asset` persistence, `ReadOnlySpan.Length`), split `MissionBeacon`/`CollectibleShard`/`ObjectiveGate` out of `WorldDistrictDirector.cs`, synced `GameManager` state on direct scene loads, added `GaragePortalTrigger.cs`, fixed PlayMode `Physics.SyncTransforms()`, passed `7/7` EditMode + `8/8` PlayMode, expanded to `11` PlayMode tests. |
| `42317b6` | Regenerated all 6 scenes/6 prefabs/14 materials/URP assets cleanly, passed `7/7` EditMode + `11/11` PlayMode (`0` missing scripts), built & smoke-tested Windows x64 `v0.1-alpha` ZIP (`35.51 MB`, `0` errors), archived to `Builds/Archive/v0.1-alpha/`. |
| `7ad2bcd` | Built & verified Android ARM64 `v0.1-alpha` APK (`31.88 MB`, `arm64-v8a`, `apksigner` v2 verified, `0` errors), archived to `Builds/Archive/v0.1-alpha/`, updated all docs, pushed `main` to `origin/main`. |
| `e9f3ab4` | Handover checkpoint: committed v0.2 polish (`unitywebrequest` removed, URP fog, `PlayerController` procedural animations, `VehicleController` collision SFX, `RacingAIController` corner braking, `RuntimeSmokeAuditor.cs`, 12th PlayMode test), `7/7` EditMode + `12/12` PlayMode, initial `PROJECT_HANDOVER.md` + `PROJECT_STATE.json`; pushed to `origin/main`. |
| *(Current Handover)* | Fixed `UIBuilderHelper.cs` (`vlg.childControlHeight = true;` resolving MainMenu & Garage header/stats/button overlap), rebuilt Windows x64 `v0.2` ZIP (`35.52 MB`, SHA256 `3031579C64E378AB632CF9C5236A0A4A8A97D4F1910266A8E93320B7707B3DA1`), passed 5-scene standalone `-pf-smoke-audit` (`27.6–30.0 FPS` at 1280×720 Low on Intel Iris Xe, `0` log errors, 5 clean screenshots inspected), started `Build-Android.ps1` (`Unity.exe` PID `27100`, linking `libil2cpp.so`). |

---

## 5. Current Project Architecture & Key Components

### Directory Layout
- `Assets/Game/Scripts/Domain/` (`ProjectFreedom.Domain.asmdef`, `noEngineReferences: true`): Pure C# logic testable without Unity via `BuildScripts/Run-DomainTests.ps1`.
- `Assets/Game/Scripts/` (`ProjectFreedom.Runtime.asmdef`): All runtime MonoBehaviours.
- `Assets/Game/Editor/` (`ProjectFreedom.Editor.asmdef`): Programmatic generator & CLI build entrypoints.
- `Assets/Game/Tests/EditMode/` & `PlayMode/`: Unity Test Framework suites.
- `Assets/Game/Scenes/`: Generated `Bootstrap.unity`, `MainMenu.unity`, `OpenWorld.unity`, `RacingArena.unity`, `CombatArena.unity`, `Garage.unity`.
- `Assets/Game/Prefabs/`: Generated `Characters/Player.prefab`, `AI/CombatBot.prefab`, `Missions/TargetDummy.prefab`, `Vehicles/{HorizonSedan,VortexSports,DuneBuggy}.prefab`.
- `Assets/Game/Data/`: Generated `URP_Renderer.asset`, `URP_Low.asset`, `URP_Medium.asset`, `URP_High.asset`.
- `Assets/Game/Art/Materials/`: 14 generated URP/Lit materials.
- `BuildScripts/`: `Common.ps1`, `Setup.ps1`, `Test-Unity.ps1`, `Build-Windows.ps1`, `Build-Android.ps1`, `Build-All.ps1`, `Run-DomainTests.ps1`, plus `.sh` scripts for Mac.
- `Builds/` (gitignored): `Archive/v0.1-alpha/` (preserved working releases), `Windows/`, `Android/`, `ProjectFreedom-Source.zip`.
- `Logs/` & `TestResults/` (gitignored): Unity batchmode logs & NUnit XML reports.

### Component Inventory & Responsibilities
| Component | Path | Responsibility & Status |
|---|---|---|
| Domain Models & Logic | `Assets/Game/Scripts/Domain/*.cs` | `GameTypes`, `DomainMath`, `GameCatalog` (3 vehicles, 8 colors, 3 outfits), `ProgressionLogic` (XP/level/idempotent rewards/upgrades), `CombatRules` (`HealthModel`, `WeaponStats`, `WeaponState`), `RaceRules` (`RaceProgressTracker`, `TimeTrialEvaluator`), `MissionFramework` (14 missions in `MissionCatalog`), `QualityRecommendation` (defaults Intel Iris Xe to `Low`), `SaveDataModels` (`SaveData` v1, `GameSettingsData`, `AtomicSaveStorage`). **Verified via Roslyn & EditMode.** |
| `GameManager`, `BootstrapEntry`, `SceneLoader` | `Assets/Game/Scripts/Core/` | Persistent `DontDestroyOnLoad` app coordinator (`AutoBootstrapIfNeeded`), async scene loads, pause/resume (`Time.timeScale`), autosave on pause/quit, optional `-pf-smoke-audit` trigger. |
| `RuntimeSmokeAuditor` | `Assets/Game/Scripts/Core/RuntimeSmokeAuditor.cs` | **New (v0.2 WIP):** Only activates when `-pf-smoke-audit <dir>` CLI flag is passed; steps through all 5 scenes, drives/moves/shoots, switches Low/Med/High, captures PNG screenshots, records real FPS & `Profiler` memory. |
| `SaveService` | `Assets/Game/Scripts/Persistence/SaveService.cs` | Atomic `.tmp`/`.bak` JSON persistence to `Application.persistentDataPath/project_freedom_save.json`. |
| `GraphicsAndAudioManager`, `ProceduralAudioBank` | `Settings/`, `Audio/` | Applies quality presets, URP renderScale, shadows, MSAA, FPS cap, VSync, resolution, URP linear fog, and runtime synthesized `AudioClip`s (no external audio assets). |
| `InputManager` | `Assets/Game/Scripts/Input/InputManager.cs` | Unified Unity Input System (`Keyboard`, `Mouse`, `Gamepad`, `Touchscreen`, `Gyroscope`, `Accelerometer`) with atomic `UI`/`OnFoot`/`Vehicle` map switching and tilt calibration. |
| `PlayerController`, `CameraController` | `Player/`, `Camera/` | Camera-relative movement, sprint, crouch, jump/coyote time, fall recovery, procedural animations; third-person orbit/aim/wall-avoiding & 3 vehicle camera modes. |
| `VehicleController`, `VehicleInteraction` | `Vehicles/` | Arcade physics, boost, handbrake, wheel spin/steer, brake lights, collision SFX, upright reset (`R`), safe exit sphere-checks (`E`). |
| `RaceManager`, `TrackDefinition`, `CheckpointTrigger`, `RacingAIController` | `Racing/`, `AI/` | 3 isolated tracks, 4 race modes, false-start lock, ordered checkpoints, wrong-way alert, AI waypoint racing with corner lookahead & stuck recovery. |
| `CombatActor`, `CombatArenaManager`, `TargetDummy`, `EnemyAIController` | `Combat/`, `AI/` | 3 blasters, raycast + tracer, Team/FFA hostility, 4 combat modes (Target/FFA/Survival/Arena), NavMesh + raycast LoS FSM bots. |
| `MissionManager`, `MissionBeacon`, `CollectibleShard`, `ObjectiveGate`, `GaragePortalTrigger`, `WorldDistrictDirector`, `MinimapController` | `Missions/`, `World/`, `Map/` | 14 missions playable from menu & world beacons, conditional `ObjectiveGate`s, shards, in-world garage trigger, lightweight 2D UI minimap (no 2nd camera). |
| `MainMenuUI`, `GameplayHUD`, `GarageUI`, `UIBuilderHelper`, `SafeAreaFitter`, `VirtualJoystick`, `TouchLookPad` | `Assets/Game/Scripts/UI/` | Programmatic uGUI (`LegacyRuntime.ttf`, zero TMP dialogs), safe-area layout, pause/results/map/settings/garage UI, mobile touch controls + desktop toggle. |
| `ProjectFreedomProjectGenerator`, `ProjectFreedomBuildMethods` | `Assets/Game/Editor/` | Idempotent generator for materials, prefabs, URP assets, NavMeshes, 6 scenes, `EditorBuildSettings`, and batchmode Windows/Android/macOS/iOS builds. |

> **Generated vs Manual:** Everything in `Scenes/`, `Prefabs/`, `Data/`, and `Art/Materials/` is generated programmatically by `ProjectFreedomProjectGenerator.cs` (`Tools > Project Freedom > Validate & Generate All Content` or `BuildScripts/Setup.ps1`). Always edit C# scripts (or extend the generator) rather than hand-editing generated `.unity`/`.prefab` files that `Setup.ps1` regenerates. **Never overwrite `Builds/Archive/v0.1-alpha/`**.

---

## 6. Complete Feature Status Matrix

| Category | Feature | Priority | Status | Evidence / Notes |
|---|---|---|---|---|
| **Core** | Bootstrap, Main Menu, Scene Transitions, Pause/Resume, Restart | P0 | **IMPLEMENTED BUT NOT FULLY VERIFIED** | Compiled, PlayMode `Scenes_LoadAllGeneratedScenesCleanly` passed, v0.1 Windows EXE reached MainMenu cleanly; full interactive button-by-button click audit pending. |
| **Core** | Local Atomic JSON Save/Load + `.bak` Recovery | P0 | **COMPLETED AND VERIFIED** | Verified in `DomainUnitTests`, `SaveService_UnityJsonRoundTripAndBackupRecovery` PlayMode test, AND real Windows EXE save output. |
| **Core** | Settings Persistence & Hardware Auto-Preset (Iris Xe -> Low) | P0 | **COMPLETED AND VERIFIED** | Unit + PlayMode `GraphicsPresets_SwitchLowMediumHigh` passed. |
| **World** | 500×500m 5-District Map, Roads, Landmarks, Colliders, NavMesh | P0 | **IMPLEMENTED BUT NOT FULLY VERIFIED** | Generated in `OpenWorld.unity` (`NavMeshSurface` baked, `0` missing scripts); live visual & collision walkthrough pending. |
| **World** | Minimap & Full Map (`M`) + Waypoints | P0 | **IMPLEMENTED BUT NOT FULLY VERIFIED** | `MinimapController` & `GameplayHUD` full map implemented; live runtime navigation check pending. |
| **Player** | Walk/Sprint/Crouch/Jump/Respawn & Procedural Animations | P0 | **IMPLEMENTED BUT NOT FULLY VERIFIED** | `Player_MovesWithTouchInput` & `Player_OutOfBoundsFallRecoversToSafeSpawn` passed; v0.2 idle/lean/landing-squash animations compiled & awaiting visual runtime check. |
| **Player** | Third-Person Orbit, Aim Zoom, Wall Collision, Vehicle Cam | P0 | **IMPLEMENTED BUT NOT FULLY VERIFIED** | Implemented in `CameraController.cs`; live mouse/gamepad orbit inspection pending. |
| **Vehicles** | 3 Vehicles, Arcade Driving, Safe Exit, Reset, Wheel/Light FX | P0 | **IMPLEMENTED BUT NOT FULLY VERIFIED** | `Vehicle_AcceleratesAndResetsUpright` & `Vehicle_SafeExit...` passed; full driving feel across ramps/districts pending. |
| **Vehicles** | Garage Scene, Upgrades (Tier 0–3), Paint, Outfits, Weapons | P0/P1 | **IMPLEMENTED BUT NOT FULLY VERIFIED** | `GarageUI` + `GaragePortalTrigger` + `OpenWorld_MissionLifecycleAndGarageSceneLoad` PlayMode test passed; manual UI click-through pending. |
| **Racing** | 3 Tracks, 4 Modes (Circuit/Sprint/TimeTrial/OffRoad), AI Racers | P0 | **IMPLEMENTED BUT NOT FULLY VERIFIED** | `RaceProgressTracker` unit-tested, `RacingArena_ActivatesSelectedTrackAndSpawnsRacers` passed; full AI race-to-finish interactive run pending. |
| **Combat** | 3 Blasters, Health/Shield, Target Dummies, FSM Bots, 4 Modes | P0 | **IMPLEMENTED BUT NOT FULLY VERIFIED** | `Combat_ActorAndDummyRespondToRaycastFire` & `CombatArena_StartsMatchCleanly` passed; extended Survival wave / Arena interactive play pending. |
| **Missions** | 14 Challenges (Menu + World Beacons + Gates + Shards + Rewards) | P0 | **IMPLEMENTED BUT NOT FULLY VERIFIED** | `MissionCatalog` (14) + `OpenWorld_MissionLifecycleAndGarageSceneLoad` passed; manual end-to-end completion of all 14 missions pending. |
| **Graphics/Audio** | Low/Med/High URP Presets, Fog, Procedural Audio | P0 | **COMPLETED AND VERIFIED** (presets) / **IMPLEMENTED BUT NOT FULLY VERIFIED** (audio) | `URP_Renderer.asset` + 3 URP assets verified; `ProceduralAudioBank` compiled; speaker audio check pending. |
| **Platforms** | Windows x64 Standalone Build | P0 | **COMPLETED AND VERIFIED** (`v0.1-alpha` & `v0.2`) | `v0.2` built (`Builds/ProjectFreedom-Windows-x64.zip`, `35.52 MB`, SHA256 `3031579C64E378AB632CF9C5236A0A4A8A97D4F1910266A8E93320B7707B3DA1`) & 5-scene `-pf-smoke-audit` passed (`27.6–30.0 FPS`, `66.4–68.2 MB` allocated, `0` log errors, all 5 PNGs visually verified). |
| **Platforms** | Android ARM64 APK Build | P0 | **CURRENTLY IN DEVELOPMENT** (`v0.2` linking) / **IMPLEMENTED BUT NOT FULLY VERIFIED** (`v0.1-alpha`) | `v0.1-alpha` APK (`31.88 MB`, v2 signed) preserved; `v0.2` `Build-Android.ps1` actively linking `libil2cpp.so` (`Unity.exe` PID `27100`, `Logs/build-android.log`). Physical device testing unverified (`adb devices` empty). |
| **Input** | Desktop KB/Mouse/Gamepad + Mobile Touch Overlay | P0 | **IMPLEMENTED BUT NOT FULLY VERIFIED** | `Player_MovesWithTouchInput` passed; manual touch/gamepad testing pending. |
| **Input** | Optional Gyro Aim & Tilt Steering (w/ Touch Fallback) | P1 | **IMPLEMENTED BUT NOT FULLY VERIFIED** | Coded in `InputManager.cs` with calibration & deadzone; untested on physical phone sensors. |
| **Platforms** | macOS `.app` & iOS Xcode Export | P1 | **BLOCKED** | Build scripts & `PlayerSettings` ready; blocked on lack of Mac + Xcode + Apple Developer signing. |
| **Networking** | Optional Local Wi-Fi Multiplayer | P2 | **DEFERRED** | Intentionally deferred until offline single-player gameplay & QA are finalized; hidden from UI. |

---

## 7. CURRENTLY IN PROGRESS — EXACT STOPPING POINT

- **Current Milestone:** `v0.2` Windows x64 verification **COMPLETE**; `v0.2` Android ARM64 APK build **CURRENTLY RUNNING** in background.
- **Completed Since `e9f3ab4`:**
  1. Visual screenshot audit of the first `v0.2` Windows ZIP (`SHA256 3D5F17A5055CAF4DDB64D2D8850CAD8F4FD875D6A64281EC475E2F2663306FE1`) spotted header/stats text overlap in `MainMenu.png` and `Garage.png`.
  2. **UI Fix (`Assets/Game/Scripts/UI/UIBuilderHelper.cs`):** Changed `vlg.childControlHeight = false;` -> `vlg.childControlHeight = true;` in `AddVerticalLayout()`, fixing all `MainMenu`, `Garage`, and `GameplayHUD` vertical layout sizing. *(Note: UI layout fix was validated via clean Windows rebuild + 5-scene standalone smoke audit & visual PNG inspection; `Test-Unity.ps1` EditMode/PlayMode has not been re-run after that 1-line UI change per user instruction.)*
  3. **Verified Windows `v0.2` Build:** `Builds\ProjectFreedom-Windows-x64.zip` (`35.52 MB`, SHA256 `3031579C64E378AB632CF9C5236A0A4A8A97D4F1910266A8E93320B7707B3DA1`, `Logs\build-windows.log`, `0` errors).
  4. **Verified 5-Scene Standalone Smoke Audit (`1280×720`, `Low` preset on `Intel(R) Iris(R) Xe Graphics`, Direct3D 11):**
     - `MainMenu`: `AvgFPS=29.9 | AvgFrameMs=33.39 | WorstFrameMs=35.64 | AllocatedMemMB=66.4`
     - `OpenWorld`: `AvgFPS=30.0 | AvgFrameMs=33.35 | WorstFrameMs=33.86 | AllocatedMemMB=68.2`
     - `RacingArena`: `AvgFPS=27.6 | AvgFrameMs=36.22 | WorstFrameMs=125.09 | AllocatedMemMB=68.2`
     - `CombatArena`: `AvgFPS=28.7 | AvgFrameMs=34.88 | WorstFrameMs=123.27 | AllocatedMemMB=68.0`
     - `Garage`: `AvgFPS=29.9 | AvgFrameMs=33.40 | WorstFrameMs=34.35 | AllocatedMemMB=68.1`
     - `PresetSwitch`: `Low(0) -> Medium(1) -> High(2) -> Low(0)`, `SaveExists=True`, `PlayerLogErrorHits=0`.
     - **Outputs:** `TestResults\SmokeAudit\smoke_metrics.txt`, `Logs\player-v0.2-smoke.log`, and verified screenshots `TestResults\SmokeAudit\{MainMenu,OpenWorld,RacingArena,CombatArena,Garage}.png`.
- **Exact Active Background Process at Handover (DO NOT KILL OR DUPLICATE):**
  - `BuildScripts\Build-Android.ps1` -> `Unity.exe` (`PID 27100`) with `bee_backend.exe` (`PID 28876`), `clang++.exe` (`PID 5452`), `Unity.ILPP.Runner.exe` (`PID 25900`), and `Unity Hub` (`PID 10408`).
  - **Last Observed Stage (`Logs\build-android.log`):** `[1110/1120]` ARM64 C++ object compilation completed; actively running `Link_Android_arm64 Library/Bee/artifacts/Android/d8kzr/libil2cpp.so` (`[BUSY 36s]`) prior to Gradle `assembleRelease`.
  - **Important Note:** `Builds\Android\ProjectFreedom.apk` currently on disk (`33,431,920` bytes, `12/12/2026 14:18:10`) is still the **old `v0.1-alpha` file** until Gradle finishes packaging and overwrites it.
- **Modified Files Since `e9f3ab4`:** `Assets/Game/Scripts/UI/UIBuilderHelper.cs`, regenerated `Assets/Game/Scenes/*.unity` & `Assets/Game/Prefabs/**/*.prefab`, `Docs/DEVELOPMENT_STATUS.md`, `PROJECT_HANDOVER.md`, `PROJECT_STATE.json`.
- **Remaining Unverified Functionality:**
  1. `v0.2` Android APK completion + `aapt2`/`apksigner` inspection (verifying `android.permission.INTERNET` removal) + physical Android phone install/touch/gyro/tilt runtime testing.
  2. Interactive human playthrough across all 14 missions, 3 racing tracks × 4 race modes, 4 combat modes, Garage upgrades/customization, audio balance, gamepad controls, and extended soak test.
  3. macOS/iOS builds (blocked without Mac + Xcode + Apple signing); optional local Wi-Fi multiplayer (`P2`, deferred).
- **Exact Next Unfinished Development Task:**
  1. Check `Get-Process Unity -ErrorAction SilentlyContinue` and `Logs\build-android.log` to see if `Unity.exe` (`PID 27100`) finished producing `v0.2` `Builds\Android\ProjectFreedom.apk` (if still running, wait for it cleanly once rather than polling).
  2. Verify the finished `v0.2` `Builds\Android\ProjectFreedom.apk` with `aapt2 dump permissions/badging` and `apksigner verify --print-certs`.
  3. Archive verified `v0.2` builds into `Builds\Archive\v0.2\`, update `Docs\PERFORMANCE_REPORT.md` & `Builds\ProjectFreedom-Source.zip`, and **group future gameplay/visual improvements together before rebuilding Windows and Android** (avoid rebuilding both platforms after minor single fixes).

---

## 8. COMPLETED WORK — DO NOT REPEAT

- **Environment & Unity 6.3 Migration:** Unity Hub 4.0.3, Unity `6000.3.30f1`, Personal license, VS 2026, Android SDK/NDK/OpenJDK, Windows Mono2x, Android IL2CPP ARM64 are ALL installed and verified. **Do not reinstall or migrate.**
- **Pure-C# Domain Logic & Unit Tests:** `BuildScripts/Run-DomainTests.ps1` passed `7/7` (`DomainUnitTests.cs`).
- **Unity EditMode & PlayMode Tests (Latest Workspace Revision):**
  - `TestResults/EditMode-results.xml`: **7/7 Passed** (`0.278s`).
  - `TestResults/PlayMode-results.xml`: **12/12 Passed** (`23.093s`), `0` missing scripts, `0` NullReferenceExceptions (`Logs/test-PlayMode.log`).
  - **Do not re-run these unless you modify C# scripts or scenes.**
- **Preserved `v0.1-alpha` Release Artifacts (`Builds/Archive/v0.1-alpha/`):**
  - `Builds/Archive/v0.1-alpha/ProjectFreedom-Windows-x64.zip` — `37,232,429` bytes (`35.51 MB`), SHA256 `1BD10059E2FD2EB456507AF49D99BFA377842095F8F1CF80F86A1F8DBB1E5281`, `182` entries, standalone smoke-tested (`1280×720`, `99.97 MB` WorkingSet, `0` player log errors, local save written).
  - `Builds/Archive/v0.1-alpha/ProjectFreedom.apk` — `33,431,920` bytes (`31.88 MB`), SHA256 `66D4D6A5C784DA9CB5336F9E9B73AA2456CEA1A9BD141699D5F898EB5BDB4060`, `aapt2` verified (`com.projectfreedom.game`, `arm64-v8a`, `minSdk 25`, `targetSdk 36`, landscape), `apksigner` v2 verified (`1` signer).
  - `Builds/ProjectFreedom-Source.zip` — `107,646` bytes (`0.1.0-source`), SHA256 `B5BDB83C287C870EB9A61878187910C32E122588456991BBC8C1C6B1B2A8FA8A` (update after v0.2).

---

## 9. Build & Execution Instructions

**Prerequisite:** Ensure **Unity Hub** is running (`Start-Process "shell:AppsFolder\UnityTechnologies.UnityHub_2vrhnee42bhxm!UnityHub"`) before any batchmode Unity command. Never run two `Unity.exe` processes on `C:\Users\KIIT\Downloads\3D_Game` concurrently.

- **Pure-C# Domain Tests (seconds, no Unity):** `powershell -ExecutionPolicy Bypass -File .\BuildScripts\Run-DomainTests.ps1`
- **Generate/Validate Assets & Scenes (only when generator/scenes/prefabs changed):** `powershell -ExecutionPolicy Bypass -File .\BuildScripts\Setup.ps1 -UnityPath "C:\Program Files\Unity\Hub\Editor\6000.3.30f1\Editor\Unity.exe"`
- **Run Unity Tests:** `powershell -ExecutionPolicy Bypass -File .\BuildScripts\Test-Unity.ps1 -UnityPath "C:\Program Files\Unity\Hub\Editor\6000.3.30f1\Editor\Unity.exe" -Mode All` (or `-Mode EditMode` / `-Mode PlayMode`)
- **Build Windows x64 ZIP:** `powershell -ExecutionPolicy Bypass -File .\BuildScripts\Build-Windows.ps1 -UnityPath "C:\Program Files\Unity\Hub\Editor\6000.3.30f1\Editor\Unity.exe"`
- **Build Android ARM64 APK:** `powershell -ExecutionPolicy Bypass -File .\BuildScripts\Build-Android.ps1 -UnityPath "C:\Program Files\Unity\Hub\Editor\6000.3.30f1\Editor\Unity.exe"` (add `-BuildAab` for `.aab`)
- **macOS/iOS (on a Mac only):** `BuildScripts/setup.sh`, `test-unity.sh`, `build-macos.sh`, `build-ios.sh`
- **Install Android APK on phone:** `& "C:\Program Files\Unity\Hub\Editor\6000.3.30f1\Editor\Data\PlaybackEngines\AndroidPlayer\SDK\platform-tools\adb.exe" install -r .\Builds\Android\ProjectFreedom.apk`
- **Logs:** `Logs\setup.log`, `Logs\test-EditMode.log`, `Logs\test-PlayMode.log`, `Logs\build-windows.log`, `Logs\build-android.log`.

---

## 10. Troubleshooting Knowledge Base (Previously Resolved)

1. **Unity Exit Code `198` (`No valid Unity Editor license found`):** Caused by Unity Hub 4.0.3 MSIX not running after a Windows reboot (`UnityEntitlementLicense.xml` lives inside `%LOCALAPPDATA%\Packages\UnityTechnologies.UnityHub_2vrhnee42bhxm\LocalCache\Local\Unity\licenses\`). **Fix:** Launch Unity Hub via `shell:AppsFolder\UnityTechnologies.UnityHub_2vrhnee42bhxm!UnityHub` and wait ~8s before running Unity batchmode.
2. **`ProjectFreedom.Runtime.asmdef` placement error:** Was originally in `Assets/Game/Scripts/Core/`, isolating sibling scripts. **Fixed:** Moved to `Assets/Game/Scripts/ProjectFreedom.Runtime.asmdef`.
3. **`ShadowQuality` ambiguous reference:** Qualified `UnityEngine.ShadowQuality` in `GraphicsAndAudioManager.cs`.
4. **Missing `EnemyAIController` & `AndroidApiLevel24` obsolete warning:** Added `using ProjectFreedom.AI;` and updated to `AndroidApiLevel25` in `ProjectFreedomProjectGenerator.cs`.
5. **`Default Renderer is missing` on `URP_Low`:** `UniversalRenderPipelineAsset.Create()` created a memory-only renderer lost on save. **Fixed:** `EnsureRendererData()` creates and persists `Assets/Game/Data/URP_Renderer.asset` via `LoadBuiltinRendererData()` + `AssetDatabase.MoveAsset()` and shares it across `URP_Low/Medium/High`.
6. **`ReadOnlySpan<ScriptableRendererData>` `.Count` error:** Changed `.Count` -> `.Length`.
7. **24x `The referenced script (Unknown) on this Behaviour is missing!` in `OpenWorld.unity`:** Multiple `MonoBehaviour` classes lived inside `WorldDistrictDirector.cs`. **Fixed:** Split into `MissionBeacon.cs`, `CollectibleShard.cs`, `ObjectiveGate.cs`, and `GaragePortalTrigger.cs`, plus set `EditorSettings.serializationMode = SerializationMode.ForceText`.
8. **PlayMode fall-recovery & physics raycast failures:** Scene controllers now sync `GameManager.SetState(...)` on `Start()`, PlayMode tests call `Physics.SyncTransforms()`, and reuse existing `InputManager.Instance`.
9. **`adb devices` exiting code 1 in PowerShell:** `adb` writes `* daemon started successfully` to stderr when starting the daemon; this is not a build failure.
10. **Windows IL2CPP missing Windows 10/11 SDK headers:** Configured `Standalone` to `Mono2x` (fast, zero Windows Kits dependency) while keeping `Android` on `IL2CPP` ARM64.

---

## 11. Known Issues & Remaining Roadmap

### Known Unresolved Issues
- **Medium (`KI-003`):** Physical Android device runtime (`ProjectFreedom.apk`) unverified (`adb devices` had 0 phones connected).
- **Medium (`KI-006`):** Live in-game FPS/memory across `OpenWorld`, `RacingArena`, and `CombatArena` + full interactive playthrough of all 14 missions / 3 races / 4 combat modes still pending (`RuntimeSmokeAuditor` ready for v0.2 EXE).
- **Low (`KI-004`):** `v0.1-alpha` APK had `android.permission.INTERNET` due to `unitywebrequest` module; removed in `manifest.json` (`e9f3ab4`), awaiting completion of running `v0.2` Android build (`PID 27100`) to verify via `aapt2`.
- **Info (`KI-005`):** Gyro aim & tilt steering untested on physical mobile sensors (kept off by default; touch fallback works).
- **Info (`KI-002`):** macOS `.app` & iOS `.ipa` blocked on Windows host (no Mac/Xcode).

### Remaining Roadmap
- **P0:** Inspect running `v0.2` Android build (`PID 27100` / `Logs/build-android.log`), verify `Builds/Android/ProjectFreedom.apk` (`aapt2` + `apksigner`), archive `v0.2` Windows ZIP + Android APK to `Builds/Archive/v0.2/`, verify all 14 missions / 3 tracks / 4 combat modes / save-load interactively, update `Docs/PERFORMANCE_REPORT.md` & `ProjectFreedom-Source.zip`.
- **P1:** Group remaining visual, audio balance, gamepad, and gameplay polish improvements together before generating future Windows + Android builds; physical Android APK test (if phone attached), 30-min soak test.
- **P2:** Optional isolated LAN multiplayer (only if offline game is 100% solid).

---

## 12. AI Quota Conservation & Design Decisions

- **Architecture Rationale:** Pure C# `Domain` enables 1-second unit tests via `csc.exe` without booting Unity; programmatic `ProjectFreedomProjectGenerator` keeps scenes/prefabs reproducible in Git; 2D UI `MinimapController` avoids secondary render cameras on Intel Iris Xe; `UnityEngine.UI.Text` avoids TMP Essential Resources modal dialogs in headless CLI runs.
- **Quota Conservation Rules:** Group related gameplay/UI/visual improvements together before running Windows + Android builds (avoid rebuilding both platforms after every minor change), do NOT re-scan unchanged files, do NOT re-run `Setup.ps1` or `Test-Unity.ps1` unless code/assets changed, keep `Library/Bee` and IL2CPP caches intact (never delete `Library/`), monitor long Unity/Gradle builds cleanly instead of polling frequently, and commit/push after every milestone.

---

## NEXT AGENT — START HERE

1. **DO NOT start from scratch, reinstall tools, kill running `Unity.exe` (`PID 27100`), or discard local files.**
2. Check if the background Android build (`Unity.exe` PID `27100` / `Build-Android.ps1`) has finished:
   - Inspect `Get-Process Unity -ErrorAction SilentlyContinue`, `Logs\build-android.log`, and `Builds\Android\ProjectFreedom.apk` (confirm size/timestamp updated beyond `v0.1-alpha`'s `33,431,920` bytes from `14:18:10`).
3. Verify the finished `v0.2` APK with `aapt2` (confirming `android.permission.INTERNET` is absent) and `apksigner`, then archive verified `v0.2` artifacts (`ProjectFreedom-Windows-x64.zip` + `ProjectFreedom.apk`) into `Builds\Archive\v0.2\`.
4. Update `Docs\PERFORMANCE_REPORT.md` (with the `TestResults\SmokeAudit\smoke_metrics.txt` numbers), `Docs\DEVELOPMENT_STATUS.md`, `KNOWN_ISSUES.md`, `README.md`, and refresh `Builds\ProjectFreedom-Source.zip`.
5. For future iterations, **batch related gameplay/visual fixes together** before invoking `Build-Windows.ps1` and `Build-Android.ps1`, and commit/push verified checkpoints to `https://github.com/22054204/3D_Game.git` (`main`).
