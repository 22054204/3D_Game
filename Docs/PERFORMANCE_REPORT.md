# Performance Report — Project Freedom

## 1. Verified Host Hardware
- **Machine:** Windows Lenovo Laptop
- **CPU:** 11th Gen Intel(R) Core(TM) i7-1165G7 @ 2.80 GHz (4 cores / 8 logical processors)
- **GPU:** Intel(R) Iris(R) Xe Graphics (Integrated)
- **RAM:** 15.56 GB
- **OS:** Microsoft Windows 11 Home Single Language (64-bit, `10.0.26300`)
- **Storage:** `C:` NVMe (~235.01 GB free)

## 2. Implemented Performance Optimizations (In Source)
- **Integrated GPU Auto-Preset:** `QualityRecommendation.RecommendPreset()` detects `iris` / `uhd` / `mali` / `< 6 GB RAM` and defaults first-run settings to **Low** (`renderScale = 0.70`, `targetFps = 30`, shadows disabled, MSAA 1x, `viewDistance = 200m`).
- **Lightweight Minimap:** Uses a 2D UI coordinate overlay (`MinimapController`) instead of a secondary live render-target camera, eliminating extra scene draw calls.
- **Low-Poly Procedural Geometry:** Shared URP/Lit materials across environment, vehicles, and characters maximize SRP Batcher compatibility and keep asset memory minimal.
- **No Dynamic Reflections / Costly Post-Processing on Low/Medium:** Bloom and motion blur disabled on Low and Medium presets.

## 3. Measured Runtime Benchmarks
> **Status: Not Yet Measured.**
> Unity 6 LTS is not yet installed on this host machine, so Windows/Android builds have not been profiled in Unity Profiler or executed on-device.
>
> *No FPS, frame time, draw call, memory, or build-size numbers are fabricated here. Populate the table below only after executing real builds on hardware.*

| Date | Platform / Device | Preset & Resolution | Scene / Mode | Avg FPS | Frame Time | Memory | Build Size | Notes |
|---|---|---|---|---|---|---|---|---|
| *Pending* | Windows 11 (i7-1165G7 / Iris Xe) | Low / 1280×720 | OpenWorld | — | — | — | — | Awaiting Unity 6 LTS install |
| *Pending* | Android ARM64 | Low | OpenWorld | — | — | — | — | Awaiting Android Build Support |
