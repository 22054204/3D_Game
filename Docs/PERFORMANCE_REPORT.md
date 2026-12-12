# Performance Report — Project Freedom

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
- **Compact Builds:** Windows x64 ZIP is **35.51 MB** (Mono); Android ARM64 APK is **31.88 MB** (IL2CPP, well below the 250 MB target).

## 3. Measured Runtime Benchmarks
> **Note:** The startup measurement below is from the standalone smoke test only (`MainMenu` idle). Live gameplay FPS/memory across `OpenWorld`, `RacingArena`, and `CombatArena` will be recorded in Section 4 after interactive gameplay testing.

| Date | Platform / Device | Preset & Resolution | Scene / Mode | Status / Observed Metrics | Build Size | Notes |
|---|---|---|---|---|---|---|
| 2026-12-11 | Windows 11 (i7-1165G7 / Iris Xe) | Low / 1280×720 Windowed | Bootstrap -> MainMenu (8s smoke) | `WorkingSet = 99.97 MB`, `PrivateMem = 169.82 MB`, `0` player log errors | `35.51 MB` ZIP | Startup smoke test only; not full OpenWorld FPS |
| 2026-12-12 | Android ARM64 (`arm64-v8a`) | Low (Default) | — | Compiled & v2-signed (`minSdk 25`, `targetSdk 36`) | `31.88 MB` APK | Not yet measured on physical device |
