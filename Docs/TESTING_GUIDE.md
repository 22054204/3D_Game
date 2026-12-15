# Testing Guide — Project Freedom

## 0.13.1 / Traffic patch verified for Windows and Android

- 20 distinct PlayMode cases passed on their most recent runs across the city changes. The 185-second traffic test now clears the southbound approach. The pickup made eight turns and travelled 1,481 m. Before the fix it made one turn and stopped after 207 m.
- The packaged Windows smoke test passed with 36 captures. See `Builds/Archive/v0.13.1/Windows-evidence/index.html`.
- Synthetic 0.11.0, 0.12.0 and 0.13.0 saves passed two migration passes each. No personal saves were used.
- Android ARM64 passed signature, identity, permission and archive checks. No device was attached for upgrade, touch or performance testing.

Use PowerShell 7.2 or newer for `BuildScripts/Test-SaveUpgrade.ps1`. Its input ZIPs are hash-checked. See `Builds/Archive/v0.13.1/TEST-RESULTS.md` for test history including the earlier failures.

## 0.13.1 / Windows traffic patch verified

Windows 0.13.1 from 72bb7f1 passed packaged scripted checks in TestResults/Smoke-20261215-083035-45070F52 with 36 captures. The southern lane was clear and both parking bays present. After hitting a lit streetlamp the car retained 82.6% condition with its headlights on. Wanted level reached 1 with 11 residents and 8 traffic vehicles. Water drag, weather clearing, four training gates, saved lesson, race and survival entry, 18 garage vehicles, a 180 CR Finch purchase and delivery, 75 CR token, quality changes and saving passed. No matching player log errors. BuildScripts/Test-SaveUpgrade.ps1 passed two migration passes per synthetic 0.11.0, 0.12.0 and 0.13.0 profile using the released Windows domain assemblies. Checked progression, reward claims, vehicle choice and upgrades, controls, muted music and climate defaults or saved night and rain. Real profiles were not used.

## 0.13.1 / West Avenue evening parking

TestResults/City-parking passed 3/3 including an accelerated 185-second daytime route, protected crossing and evening parking. The hatch and sedan parked near (-126,-9.6) and (-162,-9.6), then returned after the morning lane cleared. All eight vehicle instances were retained.

## 0.13.0 / Southbound lane fix after packaging

City-endurance reproduced the queue. City-flow passed 3/3 including the 185-second traffic run, crossing and range/relay mission credit.

## 0.13.0 / Windows and Android city preview

17 distinct PlayMode cases passed on their latest runs. City-climate 6/6 and City-integrated 5/5 include the automated license driver, four physical gates, road tokens, weather settings, rain and light changes, both bridges, water drag, chase stability and pursuit recovery. Earlier City-patrol failed one brittle pedestrian lookup. City-search then passed 3/3 with stable IDs. See TestResults/City-*/results.xml. PowerShell 7.7 ran BuildScripts/Test-SaveUpgrade.ps1 with the verified Windows ZIP assemblies for 0.11.0, 0.12.0 and 0.13.0. Two synthetic profiles each passed two migration passes with unchanged progression, keys, audio, garage and reward claims. System.Text.Json carries the fields into the production domain migrator in memory. This does not test Unity JsonUtility or an OS-level device upgrade. Version 0.13.0 code 6 passed v2 verification with one debug signer, Android ARM64 IL2CPP, min SDK 25, target 36 and no INTERNET permission. Package ID com.projectfreedom.game and certificate SHA256 857bd9dec3c9d781f2f7d9cb5479f46c50f1d898c9bbd2daf13a44a2b15a34bf matched 0.12.0. All three archives passed CRC and music credit checks and have recorded SHA256 digests. Source ZIP comment matches a4af7b8068fed37a2b4f1f8b123f7f08f0da26b0.

## 0.13.0 / Packaged city verified on Windows

Windows ZIP 1C87684857B82E750214D18032F88EA8D484976E62691D051EA875B62105C11B passed Test-WindowsPlayer.ps1 from a fresh extraction with a disposable profile. A staged lamp collision gave condition 82.6% and level one. Recorded 11 residents including the post officer, six commuter cars and two patrols. Water contact, clearing rain, four training gates with save, five race gates, survival activation, 18 garage choices, Finch purchase and delivery, and the 75 CR token passed. Reviewed TouchDrive, RainPatrol, NightCity, Shallows and Bridge captures. Scripted inputs only.

## 0.13.0 / Waterfront, weather and lighting

17 distinct PlayMode cases passed on their latest runs. City-climate 6/6 and City-integrated 5/5 include the automated license driver, four physical gates, road tokens, weather settings, rain and light changes, both bridges, water drag, chase stability and pursuit recovery. Earlier City-patrol failed one brittle pedestrian lookup. City-search then passed 3/3 with stable IDs. See TestResults/City-*/results.xml.

## 0.13.0 / Valley Patrol and alerts

TestResults/City-patrol had 4/5 passes. Exact X-coordinate lookup failed before the escape run. City-search passed 3/3 after switching to resident IDs, covering level three, search, pause, clean escape, impact recovery and early avoidance.

## 0.13.0 / Plaza signals and street routines

TestResults/City-signals/results.xml passed 5/5 including stop, green release, protected crossing, fall and recovery, existing avoidance and street contacts.

## 0.13.0 / Traffic contact physics and adaptive lesson

TestResults/City-baseline recorded the old behavior. TestResults/City-contact/results.xml passed 4/4 including six vehicle contacts, separate and repeated impacts, mirrored lesson, key remapping, lights, stationary repairs and held acceleration. These were scripted PlayMode trials.

## 0.12.0 / Windows and Android preview verified

15 distinct PlayMode tests passed on their latest runs. The Windows ZIP passed scripted gameplay checks. Android 0.12.0 code 5 passed APK v2 verification with one debug signer, ARM64 IL2CPP only, min SDK 25, target 36 and no INTERNET permission. Package com.projectfreedom.game and certificate SHA256 857bd9dec3c9d781f2f7d9cb5479f46c50f1d898c9bbd2daf13a44a2b15a34bf matched the 0.11.0 report. APK, Windows and matching source passed ZIP CRC, bundled music credit and SHA256 checks. The source ZIP comment matches 8f95afc72a70665c76fb891db6492b2c5973f59a. See Builds/Archive/v0.12.0/TEST-RESULTS.md for the per-test ledger and device limitations.

## 0.12.0 / Windows player verified

Windows ZIP SHA256 45842104A29AABEBDE46EE254BC06BF2F730AAA34A5EC139CC918497BD87E273 passed BuildScripts/Test-WindowsPlayer.ps1. TestResults/Smoke-20261214-233205-45842104 contains the original metrics and player log. The packaged audit used a disposable profile with scripted driving and a staged 29 m/s collision. The lamp fell, car condition read 82.6%, and Fix appeared. All four training gates and save passed, five race gates were traversed, survival activated, 18 garage choices were present, Finch cost 180 CR and was delivered, and the road token paid 75 CR. No player log exceptions. No human keyboard or touchscreen run.

## 0.12.0 / Touch controls and display preferences

TestResults/Night-controls/results.xml passed 7/8. The remaining test checked InteractPressed after vehicle entry cleared it. Night-service verifies actual vehicle entry, HUD and exit instead. TestResults/Night-service/results.xml passed 2/2, including bin, sign, work barrier and fence impacts plus touch repair paused and resumed. Across both runs and Night-streets, 15 distinct tests passed on their latest run. Simulated input only. Preferences and a legacy settings sample round-tripped without touching a personal save.

## 0.12.0 / Street impacts and mission signs

Unity PlayMode passed 6/6 in TestResults/Night-streets/results.xml including all five arena routes and rewards, 14 nonblocking starts, low-speed resistance, high-speed releases, breakdown, interrupted and completed repair, camera, walkers and tokens. Inputs were simulated.

## 0.11.0 / Offline test release / 14 December 2026

The grouped source (f056369) passed 9/9 domain and 24/24 affected PlayMode checks with no skips. The final changes in 4d00e17 adjusted lettering and cab supports only. The packaged Windows ZIP was extracted and tested in TestResults/Smoke-20261214-130324-49CA88AF with a disposable profile. The audit exercised the real scenes and save service with scripted controls, scene entry, Garage button callbacks and selected starting positions.

* All four training gates credited once. The profile went from 250 to 400 CR. The circuit registered five gates during sampling and survival started with the right mission.
* All 18 vehicle previews matched. The Finch Club cost 180 CR, appeared in the plaza and collected a 75 CR urban token, leaving 295 CR. The two separate PlayMode pickups stayed claimed after loading. Button tests used simulated touch.
* Reviewed corrected suit front and back, pickup supports and token orientation in the packaged images. Windows-evidence/index.html browses the 27 original screenshots. The packaged log check found no runtime exceptions.
* The collision regression targeted actual trunk, post and bench shapes. The high-speed check released the bench. The pedestrian check covered a clear escape path and return. The road checks sampled the main outer and district lane corridors. No exhaustive test of every obstacle, vehicle combination or blocked pedestrian route was performed.

## 0.11.0 / Windows review and trim corrections

The initial Windows package audit passed from TestResults/Smoke-20261214-125814-7954666D. Verify the corrected geometry with a fresh package capture.

## 0.11.0 / Club 17 and valley economy

TestResults/Apex-domain.txt passed 9/9. Apex-shop passed 3/4. A previous purchase left the shared test profile low on funds at Lime. Start the navigation test at Azure and separately check refusal of unaffordable paint. TestResults/Apex-group/results.xml passed all 24 affected PlayMode tests in 110.17 s, including 18 previews, purchase, save/load, driving and collision checks, all 12 rival finishes, mission payouts, walking, the new suit and both token entry paths.

## 0.11.0 / Driving and street contact

Apex-baseline reproduced camera jitter. Apex-streets passed 4/5 including held W, avoidance, training and upright reset. The east road hit an outcrop. After moving it Apex-props passed 1/1 with clear connectors, 10 m/s tree, post and bench stops and a bench released at 25 m/s.

## 0.10.0 / Source after release / combat movement

TestResults/Horizon-movement/results.xml passed 6/6 in 37.37 s. The new Survival check waits for a nearby opponent to sidestep, measures facing and displacement, checks Easy reaction time, and verifies that moving away restores patrol steering. Also covered combat initialization, standalone mode isolation, both mission entry paths, failure, restart, abandonment and simultaneous touch.

## 0.10.0 / Source after release / beacon previews and race turns

TestResults/Horizon-beacons/results.xml passed 13/13 in 54.59 s. The test held a virtual mouse drag through the actual joystick UI, verified walking, release and no firing and checked five replay previews. Horizon-turns-domain.txt passed 8/8. Horizon-turns/results.xml passed 6/6 in 64.17 s with 12/12 medium rivals finishing, a corner preview between laps, finish prompts on all routes and saved mission credit.

## 0.10.0 / Archived offline test release, 14 December 2026

Integrated PlayMode 38/38, then 27/27 targeted PlayMode on the revised build including the physical training gates. Pure C# suite 7/7 at integration. These suites overlap. See PlayMode-integrated.xml, PlayMode-final.xml and Domain-results.txt. The packaged audit from TestResults/Smoke-20261214-074554-DEF4DFEF used isolated progress and scripted inputs. It recorded six startup samples, all districts, four training gates, completion saved (250 to 400 CR), a race, survival, Garage and Low / Medium / High / Low preset switching. District visits and car entry were scripted. See Windows-evidence/index.html.

Separate Windows launch without audit flags loaded the existing level 4 profile. Mouse navigation, slider persistence, camera, quality switch, Jump, Fire, Pause, lesson skip, return to menu and three Garage previews worked. The original save and backup were restored and matched their pre-test hashes. An injected brief W press and short mouse drags did not demonstrate sustained movement in the native player. Held W and simulated multitouch passed in PlayMode. No physical phone or keyboard verification in this run.

## 0.10.0 / Player review fixes

TestResults/Horizon-final/results.xml passed 27/27 targeted tests in 112.17 s. Horizon-license2 passed the isolated four-gate test in 10.72 s. The earlier license diagnostic used an unavailable contact method, replaced with a nonallocating overlap query. CLI test startup can log absent listeners before the first generated scene loads.

## 0.10.0 / Integrated valley and driving lesson

TestResults/Horizon-integration2/results.xml passed all 38 PlayMode tests in 203.144 s with zero skips. The initial Horizon-integrated compile stopped on a missing import, corrected before this run. TestResults/Horizon-integrated/domain.txt records 7/7 pure C# tests. The lesson test simulates touch, checks skip persistence and verifies the Jump and ammo bounds.

## 0.10.0 / Character and vehicle checkpoint

TestResults/Horizon-models/results.xml passed 13/13 including UI, three-track rival finishes and idle car regression.

## 0.10.0 / Audio and grid checkpoint

TestResults/Horizon-grid-2 passed 2/2 including 12 rival finishes. TestResults/Horizon-score passed 14/14 including simulated touch slider persistence, mute and restore, startup progress, streaming imports and existing interactions. Check actual sound on speakers separately.

## 0.9.1 packages · ac898b3

Use `Builds/Archive/ui-input-fix/` from Git `ac898b3fd265c8917739ccb79fcbc53b2ae88608`. Both players reuse the existing generated scenes. The package checks confirmed ARM64, Android 25/36, landscape, version 0.9.1 (2), no INTERNET permission and the same v2 debug signer as 732d499. The 21 targeted tests passed. Windows screenshots and logs are under `Windows-evidence/` in the release folder.

The Windows player detected a keyboard. Injected W, Escape and Down did not produce an observable response. Unity PlayMode keyboard tests passed. Hold WASD, press Space and Esc, and test arrow keys and Enter with a physical keyboard. Middle click opens Pause without a keyboard. The on-screen Jump button worked but ammo text appeared behind it. On the circuit, the idle car advanced with rivals behind it. Check rival contact and vehicle input manually. Neither desktop overlay clicks nor simulated multi-touch establish Android hardware support. No phone or emulator was available. Verify offline launch, multi-touch, sensors, safe areas and saves on the phone before closing KI-011.

## Release gate for mouse and touch input

The owner reproduced a dead main menu on Windows and an Android phone with `732d499`. The old smoke audit loaded scenes directly. Earlier UI tests invoked listeners or set touch flags. Those tests still cover logic but cannot certify input.

1. Run the CLI PlayMode tests with Unity Hub open. `InteractionTests` loads Bootstrap only as setup. It checks the native backend, one active EventSystem, enabled UI actions and the first raycast hit at each visible control. It queues device state through Unity's Input System and waits for the expected scene or state. Use only disposable CLI profiles for overwrite tests.
2. Before packaging, check Active Input Handling is **Input System Package (New)** and restart Unity after any change. The pre-build guard rejects legacy or mixed backends. Use `-ReuseScenes` on Build-Windows.ps1 and Build-Android.ps1 for input-only changes when the six tracked scenes are current. Omit that switch after generator content changes.
3. Extract the new ZIP into an empty folder. Run ProjectFreedom.exe without the smoke runner. Click Settings, toggle mute twice, click through Racing, Combat, Challenges, Stats, Help and Garage. Enter Free Roam, move with WASD, turn using the mouse, try M and Esc, resume, and return through Save & Return. Check Continue after restarting. Avoid confirming New Game on a real profile.
4. On Android, install **0.9.1 (2)** as an update over the prior APK. Keep app data. If there is a signature conflict, stop and report it before uninstalling. With USB debugging already available, `adb install -r Builds/Archive/ui-input-fix/ProjectFreedom.apk` preserves app data. Otherwise transfer the APK locally and open it on the phone.
5. With networking off, launch in landscape. Tap Settings and toggle mute twice. Scroll Challenges to the last row. Enter Free Roam, move and pan simultaneously, jump and use a nearby car. Drive with simultaneous steer and gas, then brake. Pause, resume, return to menu. Start a race, restart it, leave, then deploy into combat and aim and fire while moving. Check notch clearance and relaunch to confirm saved progress.
6. Record model, Android version, build number, first failing action and screenshot. A package check or simulated touch pass alone does not close the device gate.

9/9 interaction tests and 11/11 affected gameplay regressions passed. Evidence is in TestResults/P0-interaction and TestResults/P0-gameplay. The first backend-only editor rerun passed the native guard but missed Settings. The final harness routes input into the unfocused batch Game view, separates mouse movement from button down and checks the click action and pointer. Production focus settings remain unchanged.

In desktop gameplay, use Escape or click the middle mouse button to open Pause. Verify one short click changes the ammo count and that aiming and holding fire still work. The latest targeted run passed 21/21 at TestResults/P0-final/results.xml.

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
- The earlier gameplay suite at a3e2ff2 passed 23/23. See the input section for the latest targeted results.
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
