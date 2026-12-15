# Performance Report — Project Freedom

## 0.13.1 / Traffic patch verified for Windows and Android

On Intel Iris Xe, D3D11, 1280x720 Low with a 30 FPS cap, 13 short Windows 0.13.1 scripted samples each averaged 30.0 FPS. Per-sample p95 frame time was 33.39 to 33.55 ms. Worst sampled frame was 34.08 ms. Peak reported Unity allocation was 75.1 MB. RainPatrol recorded 90 frames in 3 seconds with p95 of 33.43 ms. OpenWorld waits were 384.6, 240.7 and 162.1 ms. These are brief samples, not sustained device measurements. Android checks cover the package only.

## 0.13.1 / West Avenue evening parking

At noon all eight units covered 1,209 to 1,700 m in 185 simulated seconds, each completing five to eight turns. Longest sampled near-stop away from a signal approach was about 1.5 s. These simulated seconds are independent of real-time frame pacing.

## 0.13.0 / Southbound lane fix after packaging

185 simulated seconds with eight cars. Before moving the board, the pickup logged 207 m and one turn. Afterward it logged 1,481 m and eight turns. Every unit recorded five to eight turns and 1,211 to 1,705 m. Maximum consecutive near-stop outside a signal approach was about 1.5 s across cars.

## 0.13.0 / Windows and Android city preview

Windows 0.13.0 ZIP, Intel Iris Xe, D3D11, Low at 1280x720. All 13 short samples averaged 30.0 FPS at the cap. Window p95 values ranged from 33.34 to 33.47 ms and worst sampled frame was 34.07 ms. RainPatrol measured 33.40 ms p95 over 90 frames. Unity reported 66.7 to 75.1 MB allocated. First valley transition measured 432.1 ms. These are brief scripted samples, not sustained or Android results. Android package checks only.

## 0.13.0 / Packaged city verified on Windows

Windows 0.13.0 ZIP, Intel Iris Xe, D3D11, Low at 1280x720. All 13 short samples averaged 30.0 FPS at the cap. Window p95 values ranged from 33.34 to 33.47 ms and worst sampled frame was 34.07 ms. RainPatrol measured 33.40 ms p95 over 90 frames. Unity reported 66.7 to 75.1 MB allocated. First valley transition measured 432.1 ms. These are brief scripted samples, not sustained or Android results.

## 0.13.0 / Waterfront, weather and lighting

PlayMode held-W: 95 simulated frames, 116.8 km/h, peak camera change 0.053 m. 12 fence panels released, peak 8 active and 2 reused particle buffers. Rain cap is 135 on Low and 330 otherwise. Physical performance pending.

## 0.13.0 / Valley Patrol and alerts

Test pursuit started at 23.21 m and reached 5.05 m. The single fine took the available 13 CR at level two, with no negative balance or further deduction.

## 0.13.0 / Plaza signals and street routines

City-signals used an accelerated 30-second cycle. The test sedan turned at the northern junction and reached (-111.61, 208.95). No runtime FPS inference.

## 0.13.0 / Traffic contact physics and adaptive lesson

City-contact at simulated 50 Hz. Moving target speed transfer from rear, side and glancing impacts changed from 0/0/0 to 6.78/10.93/1.35 m/s. Parked target 11.31/11.20/1.45 m/s. Peak sampled overlap 0.169 m, camera delta 0.299 m during staged impacts, zero damage on glancing contacts. No FPS estimate from these tests.

## 0.12.0 / Windows and Android preview verified

No Android runtime measurements. The scripted Windows ZIP run used Intel Iris Xe, D3D11 at 1280 x 720, Low, capped at 30 FPS. All ten sampled windows averaged 30.0 FPS. Frame time p95 ranged from 33.35 to 33.56 ms. The worst sampled frame was 34.42 ms in Industrial. Reported Unity allocated memory ranged from 66.8 to 74.0 MB. First OpenWorld transition wait was 536 ms. Race and combat windows lasted 20.01 and 12.01 s. These short samples exclude load transitions and the staged lamp impact. They do not measure sustained device performance.

## 0.12.0 / Windows player verified

The scripted Windows ZIP run used Intel Iris Xe, D3D11 at 1280 x 720, Low, capped at 30 FPS. All ten sampled windows averaged 30.0 FPS. Frame time p95 ranged from 33.35 to 33.56 ms. The worst sampled frame was 34.42 ms in Industrial. Reported Unity allocated memory ranged from 66.8 to 74.0 MB. First OpenWorld transition wait was 536 ms. Race and combat windows lasted 20.01 and 12.01 s. These short samples exclude load transitions and the staged lamp impact. They do not measure sustained device performance.

## 0.12.0 / Touch controls and display preferences

No new frame-rate claims from PlayMode. Pilot the packaged Windows sample for 0.12.0. Touch plate geometry is static apart from press feedback.

## 0.12.0 / Street impacts and mission signs

Simulated W for 95 frames at fixed 30 Hz capture reached 116.8 km/h with 0.053 m peak frame change in camera arm length. This is a stability check. Low limits are 36 smoke and 40 spark particles plus eight fallen props per scene.

## 0.11.0 / Offline test release / 14 December 2026

Final Windows test release 4d00e17, 14 December 2026. The isolated scripted player ran at 1280 x 720, Low with a 30 fps cap on Intel Iris Xe, Direct3D 11, 15,931 MB system RAM. All steady samples averaged 30.0 fps. This records capped frame pacing. It does not measure headroom or a long session.

| Window | Frames | Seconds | p95 ms | Worst ms | Unity allocated MiB |
| --- | ---: | ---: | ---: | ---: | ---: |
| Plaza | 65 | 2.17 | 33.36 | 33.40 | 70.4 |
| Urban | 90 | 3.00 | 33.35 | 33.42 | 71.0 |
| Countryside | 90 | 3.00 | 33.52 | 33.91 | 71.6 |
| Open world | 45 | 1.50 | 33.35 | 33.45 | 72.7 |
| Circuit | 600 | 20.01 | 33.39 | 33.78 | 72.5 |
| Survival | 360 | 12.00 | 33.39 | 33.83 | 72.0 |
| Garage | 62 | 2.07 | 33.36 | 33.44 | 71.9 |

First Free Roam scene wait was 308.6 ms. Loads and screenshot calls are outside the sampling windows. See Windows-evidence/smoke_metrics.txt. Unity allocation counters exclude some process memory. No separate CPU or GPU timing, Android thermal data or continuous frame capture was taken.

Camera check in PlayMode at a simulated 30 Hz used the maximum absolute difference between successive camera-to-pivot distances. The stock sedan reached 116.8 km/h both times. The maximum fell from 0.859 m before the change to 0.053 m after. The final grouped test peaked at 0.058 m at 126.2 km/h with an upgraded sedan.

## 0.11.0 / Windows review and trim corrections

The f056369 Windows review sampled 30 fps on Low, 1280x720 on Intel Iris Xe. See the archived metrics for timings.

## 0.11.0 / Club 17 and valley economy

Apex-group measured a peak chase arm step of 0.058 m with a tier-one sedan at 126.2 km/h. Tree, pole and bench stops at 10 m/s left 2.37, 2.23 and 2.51 m from the chassis centre. PlayMode measurements do not establish device performance.

## 0.11.0 / Driving and street contact

Held W at simulated 30 Hz from the plaza reached 116.8 km/h in both runs. Largest frame change in chase distance fell from 0.859 m to 0.053 m. The previous world-space lag repeatedly tripped a 1.5 m snap threshold.

## 0.10.0 / Source after release / combat movement

The Easy sidestep test measured 1.40 m of movement with a 2.2 degree facing error on the arena NavMesh. This is a movement check. Use the 19cb87f entry for measured Windows frame timing.

## 0.10.0 / Source after release / beacon previews and race turns

The beacon search caches scene references and refreshes at 10 Hz in idle Free Roam. There are no new packaged frame measurements.

## 0.10.0 / Archived offline test release, 14 December 2026

Windows ZIP 19cb87f, Intel Iris Xe, Direct3D 11, 15,931 MB system RAM, Low at 1280 x 720 with 0.70 render scale and 30 fps cap. All sampled windows averaged 30.0 fps. These are steady samples, excluding loads and screenshots.

| Sample | Frames | Seconds | p95 ms | Worst ms |
| --- | ---: | ---: | ---: | ---: |
| Race, 5 gates | 600 | 20.02 | 33.53 | 33.92 |
| Survival | 360 | 12.01 | 33.44 | 34.06 |
| Desert | 90 | 3.00 | 33.42 | 33.45 |
| Urban | 90 | 3.00 | 33.46 | 33.52 |

Unity allocation readings were 66.6 to 72.4 MiB. Process memory, CPU/GPU costs, sustained mobile performance and thermal limits remain unmeasured. First OpenWorld scene wait was 356.5 ms. Startup samples rose from 1% at 3.694 s to 100% at 4.219 s on this run. The sampled audio output was nonzero in both menu and play. The inactive track paused after the fade. See Windows-evidence/smoke_metrics.txt for the full series.

## 0.10.0 / Player review fixes

064320c preliminary Iris Xe 720p Low sample reached 29.7 FPS over 600 circuit frames and 30 over 360 combat frames. Worst race frame 127.21 ms. Revised audit separates grid screenshot capture from timed driving and samples audio repeatedly.

## 0.10.0 / Integrated valley and driving lesson

The expanded -pf-smoke-audit measures 600 race frames, 360 combat frames, walking routes, p95, worst frame, Unity allocation and output samples. Measurements are pending.

## 0.10.0 / Character and vehicle checkpoint

Part meshes share a surface material and discard readable CPU geometry. Packaged frame times pending.

## 0.10.0 / Audio and grid checkpoint

Both music tracks use streaming Vorbis. Profile actual frame times and loading on the integrated players before drawing conclusions.

## 1. Verified Host Hardware
- **Machine:** Windows Lenovo Laptop
- **CPU:** 11th Gen Intel(R) Core(TM) i7-1165G7 @ 2.80 GHz (4 cores / 8 logical processors)
- **GPU:** Intel(R) Iris(R) Xe Graphics (Integrated, Driver `30.0.101.1960`, Direct3D 11.0 [11.1])
- **RAM:** 15.56 GB
- **OS:** Microsoft Windows 11 Home Single Language (64-bit, `10.0.26300`)
- **Storage:** `C:` NVMe SSD

## 2. Implemented Performance Optimizations
- **Integrated GPU Auto-Preset:** `QualityRecommendation.RecommendPreset()` detects `iris` / `uhd` / `mali` / `< 6 GB RAM` and defaults first-run settings to **Low** (`renderScale = 0.70`, `targetFps = 30`, shadows disabled, MSAA 1x, `viewDistance = 200m`).
- **Lightweight Minimap:** Uses a 2D UI coordinate overlay (`MinimapController`) instead of a secondary live render-target camera.
- **Track Isolation:** `RaceManager` deactivates non-selected tracks so only 1 race route renders/collides at a time.
- **Conditional Objective Gates:** `ObjectiveGate` disables its renderer and collider unless its mission is active.
- **Compact builds** — The v0.2 Windows x64 ZIP is 35.52 MiB (Mono). The Android ARM64 APK uses IL2CPP and remains below the 250 MB target.

## 3. Preserved v0.1-alpha baseline

| Date | Platform / Device | Preset & Resolution | Scene / Mode | Status / Observed Metrics | Build Size | Notes |
|---|---|---|---|---|---|---|
| 2026-12-11 | Windows 11 (i7-1165G7 / Iris Xe) | Low / 1280×720 Windowed | Bootstrap -> MainMenu (8s smoke) | `WorkingSet = 99.97 MB`, `PrivateMem = 169.82 MB`, `0` player log errors | `35.51 MB` ZIP | Startup smoke test only; not full OpenWorld FPS |
| 2026-12-12 | Android ARM64 (`arm64-v8a`) | Low (Default) | — | Compiled & v2-signed (`minSdk 25`, `targetSdk 36`) | `31.88 MB` APK | Not yet measured on physical device |

## 4. Windows v0.2 standalone smoke audit · 2026-12-12

The Windows ZIP with SHA256 `3031579C64E378AB632CF9C5236A0A4A8A97D4F1910266A8E93320B7707B3DA1` ran at 1280×720 on Intel Iris Xe with Direct3D 11 and the Low preset. These measurements come from the existing `TestResults/SmokeAudit/smoke_metrics.txt` run of `-pf-smoke-audit`.

| Scene | Frames | Average FPS | Mean frame (ms) | Worst frame (ms) | Unity allocated (MiB) |
|---|---:|---:|---:|---:|---:|
| MainMenu | 45 | 29.9 | 33.39 | 35.64 | 66.4 |
| OpenWorld | 45 | 30.0 | 33.35 | 33.86 | 68.2 |
| RacingArena | 45 | 27.6 | 36.22 | 125.09 | 68.2 |
| CombatArena | 45 | 28.7 | 34.88 | 123.27 | 68.0 |
| Garage | 30 | 29.9 | 33.40 | 34.35 | 68.1 |

OpenWorld met the 30 FPS target in this short sample. Racing and combat fell below it, with individual frames over 120 ms. Profile those scenes over complete runs and a 30-minute soak before drawing conclusions about sustained performance. Memory is a single Unity allocator reading per scene (`Profiler.GetTotalAllocatedMemoryLong`), separate from process working set.

The audit recorded Low → Medium → High → Low (0 → 1 → 2 → 0) and `SaveExists=True`. The prior check of `Logs/player-v0.2-smoke.log` reported zero errors. Android hardware measurements are still pending.

## 5. Gameplay snapshot 732d499 · 2026-12-12

The archived Windows ZIP ran in a foreground window on the same Intel Iris Xe, Direct3D 11, 1280×720 Low configuration. Source data and screenshots are under `TestResults/Smoke-20261212-182209-BD29C06F/`. An earlier hidden launch paused and batch mode produced five black PNGs. Both attempts are excluded.

| Scene | Frames | Average FPS | Mean frame (ms) | Worst frame (ms) | Unity allocated (MiB) |
|---|---:|---:|---:|---:|---:|
| MainMenu | 45 | 30.0 | 33.34 | 33.40 | 66.4 |
| OpenWorld | 45 | 30.0 | 33.34 | 33.43 | 68.3 |
| RacingArena | 45 | 30.0 | 33.35 | 33.63 | 68.2 |
| CombatArena | 45 | 30.0 | 33.34 | 33.51 | 68.0 |
| Garage | 30 | 30.0 | 33.34 | 33.47 | 68.0 |

Both Circuit and Survival reported the expected active challenge IDs. The audit switched Low → Medium → High → Low, wrote a separate save and passed the log check. All five screenshots contained rendered scenes. The automated OpenWorld drive stopped facing a building and the combat minimap used the hub label. The camera in RacingArena also had a rival close behind the player.

The samples reached the frame cap. The previous spikes did not appear in this short run. A full race, an extended match and a 30-minute soak are still needed to evaluate sustained performance. Android device results are pending.
