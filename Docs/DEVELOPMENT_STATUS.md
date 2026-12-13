# Development Status — Project Freedom (`3D_Game`)

**Last Updated:** 2026-12-13 (P0 input incident)
**Repository:** `https://github.com/22054204/3D_Game.git` (Private, branch `main`)
**Unity Version:** `6000.3.30f1` (Unity 6.3 LTS)

## Input release gate

The owner found that both 732d499 players rendered the menu and played audio but ignored every click or tap. Windows desktop automation reproduced this on Settings and Free Roam. The shared project selected legacy input only (activeInputHandler 0) through a3e2ff2. Both player compiler responses defined ENABLE_LEGACY_INPUT_MANAGER without ENABLE_INPUT_SYSTEM. The runtime reads Input System devices and uses InputSystemUIInputModule. The native device feed was missing upstream of uGUI. The baseline Settings raycast reached the intended button and its UI actions were enabled. The old smoke driver navigated directly, and earlier button tests invoked callbacks without a pointer.

0.9.1 selects Input System Package (New) only (activeInputHandler 1). A pre-build guard rejects the legacy and mixed configurations. The runtime keeps the package defaults for mouse, keyboard and touch. The generator never set the backend and creates no competing UI module. Changes also cover focus in menus and dialogs, cursor capture and release, blocked background controls, scroll selection, wide displays, touch state and input update order.

P0 release blocked. Verify 0.9.1 on a physical Android phone via Docs/TESTING_GUIDE.md. Keep nonessential roadmap work suspended until input passes.

9/9 interaction tests and 11/11 affected gameplay regressions passed. Evidence is in TestResults/P0-interaction and TestResults/P0-gameplay. The first backend-only editor rerun passed the native guard but missed Settings. The final harness routes input into the unfocused batch Game view, separates mouse movement from button down and checks the click action and pointer. Production focus settings remain unchanged.

The first Windows candidate (9a81151) accepted the same desktop Settings and Free Roam clicks that failed in 732d499. Audio status changed and the camera turned. Synthetic keys were inconclusive. A brief fire click could finish between frames. The follow-up consumes the fire press alongside held input and adds middle-click pause alongside Escape and gamepad Start. The combined regression run passed 21/21 including same-frame press and release (TestResults/P0-final/results.xml).

## 1. Milestone Summary

| Milestone | Scope | Status | Honest Evidence |
|---|---|---|---|
| **M0 — Environment & Repository** | Hardware/SDK audit, Unity 6.3 LTS migration, private Git repo, BuildScripts | **Completed** | Migrated to `6000.3.30f1`; resolved packages (`URP 17.3.0`, `InputSystem 1.20.1`, `AI.Navigation 2.0.17`, `Test Framework 1.6.0`, `uGUI 2.0.0`). |
| **M1 — First Playable Foundation** | Bootstrap, MainMenu, OpenWorld player movement, camera, pause, respawn, input | **Compiled, Packaged & Startup-Verified** | `Setup.ps1` succeeded; 6 scenes/6 prefabs/14 materials/3 URP assets generated; v0.1 Windows EXE launched cleanly (`0` player log errors). |
| **M2 — Racing** | Countdown lock, camera follow, steering and rivals | **PlayMode verified** | All four Medium rivals finished each track in accelerated physics tests with the player parked. Full human driving checks are pending. |
| **M3 — Arena activities** | All four modes | **Automated results verified** | Controlled events tested score, waves, respawn, defeat and progression. Human play and tuning pending. |
| **M4 — Open-world integration** | 14 missions and guidance | **Automated progression checks** | In source, the tutorial now follows the hub sedan through two gates under simulated inputs. Delivery pickup order, parking speed, ramp height and speed and the arena label received additional checks. |
| **M5 — Progression** | Garage, upgrades, unlocks, persistence | **PlayMode verified** | Tested Garage buttons, saved tier, paint, outfit, loadout and restored selection. |
| **M6 — Mobile** | Touch controls and ARM64 | **Package verified** | Gameplay build `732d499` (31.95 MiB) passed manifest and v2 signature checks. Physical testing pending. |
| **M7 — Performance** | Windows standalone smoke | **Gameplay build audited** | Each short sample averaged 30.0 FPS. See [performance report](PERFORMANCE_REPORT.md). |
| **M8 — Optional LAN Multiplayer** | Isolated local Wi-Fi arena | **Deferred (P2)** | Hidden from UI until offline gameplay QA & v0.2 release pass finish. |
| **M9 — Release QA** | Package checks and interactive gameplay | **In progress** | Full challenge, track, mode, Garage, input and 30-minute soak checks remain. |

## 2. Verified Artifacts & Tests

- **Source after packaging** — The later training route, map labeling and driving objectives are tested in PlayMode. Keep the archived players unchanged until the next grouped build.

- **Gameplay build `732d499`** — `Builds/Archive/gameplay-732d499/` contains the Windows ZIP (SHA256 `BD29C06FE3EBD1635B5E9DD0958FADC57F5FA88D7A9DD3E857E333B057678F4B`), Android APK (SHA256 `3C8D8784CFF1C9FE7F8D65F0B46B7870180923C7F28EF519E19498DE551BF82B`), source ZIP and both build logs. Smoke output is under `TestResults/Smoke-20261212-182209-BD29C06F/`.

- **v0.2 archive** — `Builds/Archive/v0.2/` contains the audited Windows ZIP (SHA256 `3031579C64E378AB632CF9C5236A0A4A8A97D4F1910266A8E93320B7707B3DA1`) and the corrected Android APK (SHA256 `0C75550A096E65A0D073002AEC5CCB99EFB8357D1FC34B27A485F4B11179F88F`). The original APK in `pre-fix-2919947/` failed the new offline permission check. Its replacement passed with one v2 debug signer, ARM64, SDK 25/36, landscape and no INTERNET permission.
- **Preserved v0.1-alpha Builds:** `Builds/Archive/v0.1-alpha/ProjectFreedom-Windows-x64.zip` (`35.51 MB`, SHA256 `1BD10059E2FD2EB456507AF49D99BFA377842095F8F1CF80F86A1F8DBB1E5281`) and `Builds/Archive/v0.1-alpha/ProjectFreedom.apk` (`31.88 MB`, SHA256 `66D4D6A5C784DA9CB5336F9E9B73AA2456CEA1A9BD141699D5F898EB5BDB4060`).
- **Test results** — Domain tests passed 7/7 via Roslyn. The EditMode XML is historical.
  - EditMode (`TestResults/EditMode-results.xml`): `7 passed, 0 failed` (`0.278s`).
  - PlayMode (`TestResults/PlayMode-results.xml`) passed 23/23 in 83.311s, with zero missing scripts.
- **Full Handover Guide:** See `PROJECT_HANDOVER.md` and `PROJECT_STATE.json`.
