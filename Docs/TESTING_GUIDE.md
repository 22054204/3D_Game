# Testing Guide — Project Freedom

## 1. Automated Pure-C# Domain Tests (No Unity Required)
```powershell
powershell -ExecutionPolicy Bypass -File .\BuildScripts\Run-DomainTests.ps1
```
**Latest Verified Result:** `7 passed, 0 failed`.

## 2. Automated Unity EditMode & PlayMode Tests (`6000.3.30f1`)
```powershell
powershell -ExecutionPolicy Bypass -File .\BuildScripts\Test-Unity.ps1 -UnityPath "C:\Program Files\Unity\Hub\Editor\6000.3.30f1\Editor\Unity.exe" -Mode All
```
**Latest Verified Results:**
- `TestResults\EditMode-results.xml`: `7 passed, 0 failed, 0 skipped` (`0.278s`).
- `TestResults\PlayMode-results.xml` passed 23/23 with no skips in 83.311s. EditMode XML remains from the earlier run.
- CLI PlayMode runs use a new temporary save directory under `Application.temporaryCachePath`. The new physics tests exercise the training gates, all driving and agility gates, saved completion, duplicate entry, restart from pause, timeout, replay, and collecting all six shards after a free-roam pickup. For manual checks, use the actual pause menu and verify the same rewards after relaunch.

The rival simulation leaves the player parked and requires all four opponents to finish through real checkpoint triggers on each track. The remaining mission tests use scripted triggers and match events. Manually check route readability, handling and difficulty. The smoke runner uses an isolated profile, enters Circuit and Survival through their challenge routes, and reports both mission IDs.

The current tutorial smoke driver steers with simulated touch input and should record `TrainingGates=2` or greater. The 732d499 standalone predates this metric. On the next build, manually confirm that the first delivery marker is in Industrial Yard, parking only credits a slow centered stop, and desert ramps reject slow ground passes.

## 3. Standalone Windows Smoke & Offline Checklist
1. **Clean Profile & Offline Boot:** Disable Wi-Fi/Ethernet, extract `Builds\ProjectFreedom-Windows-x64.zip` to a fresh folder, launch `ProjectFreedom.exe`. Confirm Main Menu loads without network calls.
2. **Free Roam & Respawn:** Start New Game -> move/sprint/crouch/jump -> fall off bounds -> press `M` for World Map -> press `Esc` for Pause/Resume.
3. **Vehicles & Racing:** Enter/exit parked vehicles (`E`), drive, boost (`Shift`), switch camera (`V`), reset (`R`). Launch Racing (`Circuit`, `Sprint`, `TimeTrial`, `OffRoad`), verify countdown lock, checkpoint validation, wrong-way warning, AI finishing, standings, and retry.
4. **Combat:** Launch Target Challenge, Free-for-All, Survival (3 waves), and Arena Challenge. Verify shooting, reload, bot line-of-sight, defeat/respawn, and retry.
5. **Missions, Garage & Save/Load:** Walk into in-world `MissionBeacon`s and `GaragePortalTrigger`, complete objectives, upgrade/customize vehicle, save, quit, relaunch, and `Continue Game`.
6. **Quality Presets:** Switch `Low` / `Medium` / `High` and observe FPS readout & rendering changes.
7. **Android Physical Device Test:** Install `Builds\Android\ProjectFreedom.apk` on an ARM64 Android 7.1+ phone (`adb install -r` or file transfer), verify landscape safe-area layout, touch joystick + drag-look + fire, and app pause/resume save behavior.
8. **30-Minute Soak Test:** Play continuously for 30+ minutes on target hardware and log real FPS/memory in `Docs/PERFORMANCE_REPORT.md`.
