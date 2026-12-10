# Testing Guide — Project Freedom

## 1. Automated Pure-C# Domain Tests (Works Without Unity Installed)
```powershell
powershell -ExecutionPolicy Bypass -File .\BuildScripts\Run-DomainTests.ps1
```
Covers progression/XP/idempotent rewards, combat health/shield/reload, ordered checkpoint validation & standings, mission lifecycle, atomic save/backup corruption recovery, Iris Xe quality preset recommendation, and catalog integrity.

## 2. Automated Unity Test Framework (Requires Unity 6 LTS)
```powershell
.\BuildScripts\Test-Unity.ps1 -Mode All
```
Writes NUnit XML reports to `TestResults/EditMode-results.xml` and `TestResults/PlayMode-results.xml`.

## 3. Manual QA & Offline Verification Checklist
Once built (`Builds/ProjectFreedom-Windows-x64.zip` and `Builds/Android/ProjectFreedom.apk`):
1. **Clean Profile & Offline Boot:** Disable Wi-Fi/Ethernet, extract Windows ZIP to a fresh folder, launch `ProjectFreedom.exe`. Confirm Main Menu loads without network calls or `Continue` button.
2. **Free Roam & Respawn:** Start New Game -> move/sprint/crouch/jump -> fall off bounds to confirm safe respawn -> press `M` for World Map -> press `Esc` for Pause/Resume.
3. **Vehicles & Racing:** Enter/exit parked sedan (`E`), drive, boost (`Shift`), switch camera (`V`), reset (`R`). Launch Racing (`Circuit`, `Sprint`, `TimeTrial`, `OffRoad`), verify countdown lock, skip-checkpoint rejection, wrong-way warning, AI finishing, standings, and retry.
4. **Combat:** Launch Target Challenge, Free-for-All, Survival (3 waves), and Arena Challenge. Verify raycast hits, reload, bot line-of-sight (bots don't shoot through walls), defeat/respawn, and retry.
5. **Progression, Garage & Save/Load:** Purchase/upgrade vehicle, change paint & outfit, save, quit, relaunch, and click `Continue Game`. Verify corrupted primary save falls back to `.bak`.
6. **Quality Presets:** Switch `Low` / `Medium` / `High` and verify render scale, shadows, and FPS cap change.
7. **Mobile Touch & Lifecycle (Android):** Install APK via `adb install -r Builds/Android/ProjectFreedom.apk`, verify landscape safe-area layout, simultaneous virtual joystick + drag-look + fire, app background/resume save behavior.
8. **30-Minute Soak Test:** Play continuously for 30+ minutes on target hardware and log crashes, FPS stability, and memory growth in `Docs/PERFORMANCE_REPORT.md`.
