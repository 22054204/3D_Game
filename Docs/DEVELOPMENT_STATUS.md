# Development Status — Project Freedom (`3D_Game`)

## 0.13.1 / Traffic patch verified for Windows and Android

The Windows ZIP and Android code 7 APK share player source 72bb7f1. A practice board blocked southbound traffic. Moving it to the practice pad restored the route. Two West Avenue commuters now park at night and wait for a gap before merging in the morning. The release includes dynamic collisions, repeat damage, adaptive driving lessons, protected crossings, Valley Patrol, weather and the canal loop.

**Next task**

Phase 2. Add a PlayMode case with a stationary van between junctions, opposing traffic and a queued commuter. In Assets/Game/Scripts/World/StreetCar.cs, let the commuter wait for a safe opening, pass and return to its lane without clipping, reversing endlessly or bypassing signals. Check protected crossings, the blocked morning merge and patrol return to route after pursuit. Group subsequent gameplay changes before packaging again.

**Verification**

- 20 distinct PlayMode cases passed on their most recent runs across the city changes. The 185-second traffic test now clears the southbound approach. The pickup made eight turns and travelled 1,481 m. Before the fix it made one turn and stopped after 207 m.
- The packaged Windows smoke test passed with 36 captures. See `Builds/Archive/v0.13.1/Windows-evidence/index.html`.
- Synthetic 0.11.0, 0.12.0 and 0.13.0 saves passed two migration passes each. No personal saves were used.
- Android ARM64 passed signature, identity, permission and archive checks. No device was attached for upgrade, touch or performance testing.

Use `Builds/Archive/v0.13.1/` for the matched players, source, checksums and test evidence. The latest source archive in `Builds/` also includes the expanded migration script and release notes. The last Windows evidence commit was ceec065. Use `git log -1` for the latest handover commit.

## Earlier checkpoints

## 0.13.1 / Windows traffic patch verified

Windows 0.13.1 from 72bb7f1 passed the packaged route with a clear southern approach and both West Avenue bays. Save migration tests now cover 0.13.0 night and rain settings.

Windows 0.13.1 from 72bb7f1 passed packaged scripted checks in TestResults/Smoke-20261215-083035-45070F52 with 36 captures. The southern lane was clear and both parking bays present. After hitting a lit streetlamp the car retained 82.6% condition with its headlights on. Wanted level reached 1 with 11 residents and 8 traffic vehicles. Water drag, weather clearing, four training gates, saved lesson, race and survival entry, 18 garage vehicles, a 180 CR Finch purchase and delivery, 75 CR token, quality changes and saving passed. No matching player log errors. BuildScripts/Test-SaveUpgrade.ps1 passed two migration passes per synthetic 0.11.0, 0.12.0 and 0.13.0 profile using the released Windows domain assemblies. Checked progression, reward claims, vehicle choice and upgrades, controls, muted music and climate defaults or saved night and rain. Real profiles were not used.

Complete Android code 7 verification and release report. Do not rebuild Windows.

## 0.13.1 / West Avenue evening parking

Two commuters now pull into marked bays after 20:00 and wait for traffic to clear after 06:00. They use actual steering throughout. Includes the 5f9fe14 southern lane fix and the two-bay packaged audit.

TestResults/City-parking passed 3/3 including an accelerated 185-second daytime route, protected crossing and evening parking. The hatch and sedan parked near (-126,-9.6) and (-162,-9.6), then returned after the morning lane cleared. All eight vehicle instances were retained.

Build and verify 0.13.1 code 7 together for Windows and Android. Preserve 0.13.0, then record the matched ZIPs, APK, gallery and backlogged Phase 2 work.

## 0.13.0 / Southbound lane fix after packaging

A practice board occupied the southbound lane near (-4,-22). Re-spaced the four stands on the adjacent pad for both generated and existing scenes. This source update follows packaged a4af7b8.

City-endurance reproduced the queue. City-flow passed 3/3 including the 185-second traffic run, crossing and range/relay mission credit.

Add time-dependent traffic density with off-screen changes only. Check both parked and active states through clock and quality transitions, then group remaining source changes before repackaging.

## 0.13.0 / Windows and Android city preview

Archived 0.13.0 code 6 for Windows and Android from a4af7b8. New street physics, commuters, patrol alerts, crossing pedestrians, adjustable day and weather, and the west canal are playable offline. See Docs/PLAYING_0.13.md and the 35-image gallery.

17 distinct PlayMode cases passed on their latest runs. City-climate 6/6 and City-integrated 5/5 include the automated license driver, four physical gates, road tokens, weather settings, rain and light changes, both bridges, water drag, chase stability and pursuit recovery. Earlier City-patrol failed one brittle pedestrian lookup. City-search then passed 3/3 with stable IDs. See TestResults/City-*/results.xml. PowerShell 7.7 ran BuildScripts/Test-SaveUpgrade.ps1 with the verified Windows ZIP assemblies for 0.11.0, 0.12.0 and 0.13.0. Two synthetic profiles each passed two migration passes with unchanged progression, keys, audio, garage and reward claims. System.Text.Json carries the fields into the production domain migrator in memory. This does not test Unity JsonUtility or an OS-level device upgrade. Version 0.13.0 code 6 passed v2 verification with one debug signer, Android ARM64 IL2CPP, min SDK 25, target 36 and no INTERNET permission. Package ID com.projectfreedom.game and certificate SHA256 857bd9dec3c9d781f2f7d9cb5479f46c50f1d898c9bbd2daf13a44a2b15a34bf matched 0.12.0. All three archives passed CRC and music credit checks and have recorded SHA256 digests. Source ZIP comment matches a4af7b8068fed37a2b4f1f8b123f7f08f0da26b0.

Continue Phase 2. Run an accelerated multi-lap traffic test around the plaza and both return corridors. Log stopped durations, signal compliance, blocked turns and patrol rejoining before implementing safe rerouting and off-screen time-based traffic density. Keep the two patrols and validate the first driving lesson after each route change. Follow with pedestrian routines, district and weather expansion, then the original story and mission UI in Phase 3. See Docs/ROADMAP.md for Phases 4 to 8.

## 0.13.0 / Packaged city verified on Windows

Windows 0.13.0 at a4af7b8 passed the packaged route. Inspect 35 captures in Builds/Archive/v0.13.0/Windows-evidence/index.html. Matching source and seven test XML files are in the same versioned archive.

Windows ZIP 1C87684857B82E750214D18032F88EA8D484976E62691D051EA875B62105C11B passed Test-WindowsPlayer.ps1 from a fresh extraction with a disposable profile. A staged lamp collision gave condition 82.6% and level one. Recorded 11 residents including the post officer, six commuter cars and two patrols. Water contact, clearing rain, four training gates with save, five race gates, survival activation, 18 garage choices, Finch purchase and delivery, and the 75 CR token passed. Reviewed TouchDrive, RainPatrol, NightCity, Shallows and Bridge captures. Scripted inputs only.

Verify the Android package identity and checksums, then finish the paired release report. Do not rebuild Windows.

## 0.13.0 / Waterfront, weather and lighting

Added the west canal loop with a market, minimap roads, two driveable bridges, flowing surface, shallows and spray. The valley now cycles through day and night with a local rain effect, wet-road grip, rain ambience, automatic lights and saved time and weather preferences. Extended packaged city captures.

17 distinct PlayMode cases passed on their latest runs. City-climate 6/6 and City-integrated 5/5 include the automated license driver, four physical gates, road tokens, weather settings, rain and light changes, both bridges, water drag, chase stability and pursuit recovery. Earlier City-patrol failed one brittle pedestrian lookup. City-search then passed 3/3 with stable IDs. See TestResults/City-*/results.xml.

Build both targets from this checkpoint after checking Windows gameplay, then archive the matching source and measurements.

## 0.13.0 / Valley Patrol and alerts

Added the Valley Patrol post, officer, two marked cars, original siren, three alert levels, staged dispatch, search and automatic release with a single wallet-capped fine. Traffic and scenery contacts and civilian hits report incidents. Residents have stable IDs.

TestResults/City-patrol had 4/5 passes. Exact X-coordinate lookup failed before the escape run. City-search passed 3/3 after switching to resident IDs, covering level three, search, pause, clean escape, impact recovery and early avoidance.

Add time-of-day, weather and automated lights with scalable effects. Capture the integrated city in the packaged player.

## 0.13.0 / Plaza signals and street routines

Six commuter cars now circulate across connected roads. Added traffic signals, a protected crossing phase, ten visitors, bench seating, fleeing, impact reactions and recovery.

TestResults/City-signals/results.xml passed 5/5 including stop, green release, protected crossing, fall and recovery, existing avoidance and street contacts.

Connect patrol units, incident reporting, pursuit and search to street traffic, then test escalation, safe cooldown, recovery and penalties.

## 0.13.0 / Traffic contact physics and adaptive lesson

Dynamic commuters follow closed road loops, slow for obstacles and coast briefly on impact. Repeated contacts have separate damage windows per collider. Vehicle impulse limits loss. Paired dipped beams replace the bright spot and lesson prompts follow selected keys, joystick side and pedal icons.

TestResults/City-baseline recorded the old behavior. TestResults/City-contact/results.xml passed 4/4 including six vehicle contacts, separate and repeated impacts, mirrored lesson, key remapping, lights, stationary repairs and held acceleration. These were scripted PlayMode trials.

Add plaza intersection signals, protected pedestrian crossing, seated and recovery poses and traffic reactions. Then implement the fictional patrol and wanted loop.

## 0.12.0 / Windows and Android preview verified

Packaged the Phase 1 changes from 8f95afc for Windows and Android. The previous stable build remains in Builds/Archive/v0.11.0. See Docs/ROADMAP.md for the active checklist, Docs/PLAYING_0.12.md for controls and Builds/Archive/v0.12.0/Windows-evidence/index.html for 31 local captures.

15 distinct PlayMode tests passed on their latest runs. The Windows ZIP passed scripted gameplay checks. Android 0.12.0 code 5 passed APK v2 verification with one debug signer, ARM64 IL2CPP only, min SDK 25, target 36 and no INTERNET permission. Package com.projectfreedom.game and certificate SHA256 857bd9dec3c9d781f2f7d9cb5479f46c50f1d898c9bbd2daf13a44a2b15a34bf matched the 0.11.0 report. APK, Windows and matching source passed ZIP CRC, bundled music credit and SHA256 checks. The source ZIP comment matches 8f95afc72a70665c76fb891db6492b2c5973f59a. See Builds/Archive/v0.12.0/TEST-RESULTS.md for the per-test ledger and device limitations.

Finish Phase 1 with vehicle contact regressions. Start in World/Valley.cs and Vehicles/VehicleController.cs. Reproduce rear, side and glancing contacts against a moving Commuter and a parked car. Measure penetration, speed transfer, repeated damage and camera displacement before tuning. Then reduce headlight washout and match lesson hints to the selected keys, chevrons and joystick side. Check real devices as available. Phase 2 begins with pedestrian routines and road crossings.

## 0.12.0 / Windows player verified

Windows build from 8f95afc passed its packaged audit. Browse the 31 screenshots in Builds/Archive/v0.12.0/Windows-evidence/index.html. TouchDrive, Crests, StreetImpact and AfterImpact were reviewed visually.

Windows ZIP SHA256 45842104A29AABEBDE46EE254BC06BF2F730AAA34A5EC139CC918497BD87E273 passed BuildScripts/Test-WindowsPlayer.ps1. TestResults/Smoke-20261214-233205-45842104 contains the original metrics and player log. The packaged audit used a disposable profile with scripted driving and a staged 29 m/s collision. The lamp fell, car condition read 82.6%, and Fix appeared. All four training gates and save passed, five race gates were traversed, survival activated, 18 garage choices were present, Finch cost 180 CR and was delivered, and the road token paid 75 CR. No player log exceptions. No human keyboard or touchscreen run.

Check the Android build log and APK signature, package ID and ABI. Finish matching source and release integrity records. Avoid rerunning the Windows build.

## 0.12.0 / Touch controls and display preferences

Added independent finger capture, touch cancellation on pause and lost focus, mirrored steering and walking, context-sensitive entry and repair, a vehicle condition readout, headlight and horn buttons, and directional icons. Windows restores a saved display mode at startup unless a command-line override is present. Driving keys can be changed with duplicate and reserved letter checks. Added Windows street captures and legacy settings coverage.

TestResults/Night-controls/results.xml passed 7/8. The remaining test checked InteractPressed after vehicle entry cleared it. Night-service verifies actual vehicle entry, HUD and exit instead. TestResults/Night-service/results.xml passed 2/2, including bin, sign, work barrier and fence impacts plus touch repair paused and resumed. Across both runs and Night-streets, 15 distinct tests passed on their latest run. Simulated input only. Preferences and a legacy settings sample round-tripped without touching a personal save.

Package Windows from this checkpoint and verify the street audit, then build and verify Android and matching source. Use Docs/ROADMAP.md for the complete scope.

## 0.12.0 / Street impacts and mission signs

Replaced the 14 visible start cylinders with floating category signs and landing rings, moving starts clear of the main lanes. Removed duplicate post and fence colliders. Lamps, benches, bins, signs, barriers, selected young trees and fence sections release under different loads. Normal impact speed and vehicle toughness govern damage. Added capped sparks, dust, smoke, lamp spill, headlights and a free 2.5 second stationary repair. See Docs/PLAYING_0.12.md and Docs/ROADMAP.md.

Unity PlayMode passed 6/6 in TestResults/Night-streets/results.xml including all five arena routes and rewards, 14 nonblocking starts, low-speed resistance, high-speed releases, breakdown, interrupted and completed repair, camera, walkers and tokens. Inputs were simulated.

Integrate touch and desktop controls, repair HUD and display persistence before grouped packaging.

## 0.11.0 / Offline test release / 14 December 2026

Released the grouped 0.11.0 offline test pair from 4d00e17. The change set covers the acceleration camera, collision responses, visitors, connected roads and minimap, exploration credits, Garage, all 18 cars and the Club 17 driver. The earlier source changes for beacon previews, race turns and bot sidesteps are included. See Docs/PLAYING_0.11.md. Archived the 27-image Windows review, metrics, grouped tests, source and APK inspection under Builds/Archive/v0.11.0.

The grouped source (f056369) passed 9/9 domain and 24/24 affected PlayMode checks with no skips. The final changes in 4d00e17 adjusted lettering and cab supports only. The packaged Windows ZIP was extracted and tested in TestResults/Smoke-20261214-130324-49CA88AF with a disposable profile. The audit exercised the real scenes and save service with scripted controls, scene entry, Garage button callbacks and selected starting positions.

* All four training gates credited once. The profile went from 250 to 400 CR. The circuit registered five gates during sampling and survival started with the right mission.
* All 18 vehicle previews matched. The Finch Club cost 180 CR, appeared in the plaza and collected a 75 CR urban token, leaving 295 CR. The two separate PlayMode pickups stayed claimed after loading. Button tests used simulated touch.
* Reviewed corrected suit front and back, pickup supports and token orientation in the packaged images. Windows-evidence/index.html browses the 27 original screenshots. The packaged log check found no runtime exceptions.
* The collision regression targeted actual trunk, post and bench shapes. The high-speed check released the bench. The pedestrian check covered a clear escape path and return. The road checks sampled the main outer and district lane corridors. No exhaustive test of every obstacle, vehicle combination or blocked pedestrian route was performed.

Test an in-place update over 0.10.0 on a physical ARM64 phone while offline. Verify balance and unlocked items before spending, then collect one token, buy a car, restart and confirm both persist. Hold acceleration through the plaza, approach a visitor and a bench, use two fingers to steer and look, and collect frame pacing and temperature over 15 minutes. Also check held W on a physical keyboard. Use Docs/PLAYING_0.11.md and keep the archived releases intact.

## 0.11.0 / Windows review and trim corrections

The f056369 Windows audit verified all 18 previews, a 180 CR purchase, plaza delivery, 75 CR token pickup, saved training credit and five race gates. Captured frames showed reversed suit and token inscriptions and a floating pickup bar. Corrected the geometry on both faces and tied the bar to the actual cab roof.

The initial Windows package audit passed from TestResults/Smoke-20261214-125814-7954666D. Verify the corrected geometry with a fresh package capture.

Package the corrected Windows and Android players and inspect the new screenshots.

## 0.11.0 / Club 17 and valley economy

18 original vehicles across nine classes. Preserved the original three ids, prices, upgrades and local credit ledger. The Garage now displays costs, ownership and the equipped car. Buy once and equip for the plaza and starting grid. A dozen gold tokens pay 1,200 CR in total. Loose ground changes grip and acceleration. Toughness affects recovery from impacts. The original Club 17 driver has a race suit, gloves, boots, swept hair, visor, movement-based stride and turn lean. See Docs/PLAYING_0.11.md.

TestResults/Apex-domain.txt passed 9/9. Apex-shop passed 3/4. A previous purchase left the shared test profile low on funds at Lime. Start the navigation test at Azure and separately check refusal of unaffordable paint. TestResults/Apex-group/results.xml passed all 24 affected PlayMode tests in 110.17 s, including 18 previews, purchase, save/load, driving and collision checks, all 12 rival finishes, mission payouts, walking, the new suit and both token entry paths.

Build both platforms together from the grouped source. Audit Windows camera, driver, fleet delivery and pickup credit, inspect Android and archive the matching source.

## 0.11.0 / Driving and street contact

Resumed 9bbeecc from manual feedback. Follow the interpolated vehicle pivot with a damped chase arm. Added physical trunks, lamps, fence, breakaway benches, traffic hulls, yielding pedestrians, continuous vehicle collision detection, perimeter lanes and district connectors shared with the minimap. Removed raised road collision seams.

Apex-baseline reproduced camera jitter. Apex-streets passed 4/5 including held W, avoidance, training and upright reset. The east road hit an outcrop. After moving it Apex-props passed 1/1 with clear connectors, 10 m/s tree, post and bench stops and a bench released at 25 m/s.

Expand the existing credits wallet, Garage, owned fleet and driver, then run grouped checks before rebuilding.

## 0.10.0 / Source after release / combat movement

Opponents now keep facing the player while stepping sideways. Patrol restores navigation steering. New opponents receive a difficulty-based reaction window even on the first frame. The fallback animation follows actual travel instead of a stationary pose. The separate source checkpoint 05eac41 added beacon terms, corrected menu separators, turn cues and finish-aware rival driving.

TestResults/Horizon-movement/results.xml passed 6/6 in 37.37 s. The new Survival check waits for a nearby opponent to sidestep, measures facing and displacement, checks Easy reaction time, and verifies that moving away restores patrol steering. Also covered combat initialization, standalone mode isolation, both mission entry paths, failure, restart, abandonment and simultaneous touch.

Continue the next gameplay batch by timing untouched Easy and Hard opponents on all three routes, checking how often they recover or stall and balancing acceleration and corner entry against player times. Test the new cues and sidesteps together in the next package audit. Physical Android update, simultaneous touch, audio, heat and a held hardware keyboard check remain open. Preserve Builds/Archive/v0.10.0 and keep grouping changes before the next version bump.

## 0.10.0 / Source after release / beacon previews and race turns

Free Roam now previews the nearest challenge, distance, first or replay reward and entry action before contact, up to 12 m on foot and 28 m in a vehicle. Fixed the two corrupted separators. A shared route rule tells rivals and the HUD when another lap follows. Drivers see upcoming turns and a finish cue. Rivals no longer brake for a fictitious turn back to gate one at the finish.

TestResults/Horizon-beacons/results.xml passed 13/13 in 54.59 s. The test held a virtual mouse drag through the actual joystick UI, verified walking, release and no firing and checked five replay previews. Horizon-turns-domain.txt passed 8/8. Horizon-turns/results.xml passed 6/6 in 64.17 s with 12/12 medium rivals finishing, a corner preview between laps, finish prompts on all routes and saved mission credit.

Check bot sidestep orientation and reaction timing. Keep 0.10.0 immutable and group source improvements for the next player builds.

## 0.10.0 / Archived offline test release, 14 December 2026

Archived the revised Windows and Android players and matching source from 19cb87f, plus 40 images, metrics, test logs, instructions and offline credits. Keep the earlier Windows review candidate, 0.9.1 players and player saves intact.

Integrated PlayMode 38/38, then 27/27 targeted PlayMode on the revised build including the physical training gates. Pure C# suite 7/7 at integration. These suites overlap. See PlayMode-integrated.xml, PlayMode-final.xml and Domain-results.txt. The packaged audit from TestResults/Smoke-20261214-074554-DEF4DFEF used isolated progress and scripted inputs. It recorded six startup samples, all districts, four training gates, completion saved (250 to 400 CR), a race, survival, Garage and Low / Medium / High / Low preset switching. District visits and car entry were scripted. See Windows-evidence/index.html.

Separate Windows launch without audit flags loaded the existing level 4 profile. Mouse navigation, slider persistence, camera, quality switch, Jump, Fire, Pause, lesson skip, return to menu and three Garage previews worked. The original save and backup were restored and matched their pre-test hashes. An injected brief W press and short mouse drags did not demonstrate sustained movement in the native player. Held W and simulated multitouch passed in PlayMode. No physical phone or keyboard verification in this run.

Fix the two menu separators, verify dragging the stick through the UI, and show challenge and replay terms before entering world beacons. Bundle these with the next gameplay batch.

## 0.10.0 / Player review fixes

Reframed the Garage and on-foot cameras, moved turns off the car, coloured sleeves to match outfits, fitted the menu artwork, detailed shop fronts and rear lights, added ramp markings and solid farm buildings. The smoke check now requires a complete, saved license run from the hub.

TestResults/Horizon-final/results.xml passed 27/27 targeted tests in 112.17 s. Horizon-license2 passed the isolated four-gate test in 10.72 s. The earlier license diagnostic used an unavailable contact method, replaced with a nonallocating overlap query. CLI test startup can log absent listeners before the first generated scene loads.

Package Windows and Android from this revision and check actual ZIP, APK, sound, saved progress, controls, screenshots and performance.

## 0.10.0 / Integrated valley and driving lesson

Dressed all five districts, tracks, combat arena and garage at runtime. Added procedural skies and paving, quality-scaled foliage, walkers, decorative traffic, race directions, a seven-step skippable lesson, audio and camera controls, cornering assistance and mobile HUD spacing. Expanded the packaged audit and wrote Docs/PLAYING_0.10.md.

TestResults/Horizon-integration2/results.xml passed all 38 PlayMode tests in 203.144 s with zero skips. The initial Horizon-integrated compile stopped on a missing import, corrected before this run. TestResults/Horizon-integrated/domain.txt records 7/7 pure C# tests. The lesson test simulates touch, checks skip persistence and verifies the Jump and ammo bounds.

Build Windows with -ReuseScenes and inspect the extended ZIP audit and native interactions. Fix visible problems before Android, then archive and verify both packages.

## 0.10.0 / Character and vehicle checkpoint

Added procedural articulated characters, three vehicle bodies with alloy wheels and lights, camera framing and steering response. Reused the existing prefab collision geometry.

TestResults/Horizon-models/results.xml passed 13/13 including UI, three-track rival finishes and idle car regression.

Finish district visuals, HUD and interactive coach, then run integrated regressions and package both players.

## 0.10.0 / Audio and grid checkpoint

The owner confirmed the 0.9.1 features they tried now work and resumed development. Earlier P0 holds below are historical. Added Sunset Valley startup, live scene progress, redesigned menu with icons, six mixer sliders, settings migration, district ambience, footsteps and vehicle cues. Electric Dreams and Twilight Echo stream locally with crossfades. See THIRD_PARTY_NOTICES.md for credits. Separated rival launch lanes.

TestResults/Horizon-grid-2 passed 2/2 including 12 rival finishes. TestResults/Horizon-score passed 14/14 including simulated touch slider persistence, mute and restore, startup progress, streaming imports and existing interactions. Check actual sound on speakers separately.

Build the vehicle, character, district and tutorial updates. Verify the integrated release and archive packages.

**Last Updated:** 2026-12-13 (P0 input incident)
**Repository:** `https://github.com/22054204/3D_Game.git` (Private, branch `main`)
**Unity Version:** `6000.3.30f1` (Unity 6.3 LTS)

## 0.9.1 packages · ac898b3

Use `Builds/Archive/ui-input-fix/` from Git `ac898b3fd265c8917739ccb79fcbc53b2ae88608`. Both players reuse the existing generated scenes. The package checks confirmed ARM64, Android 25/36, landscape, version 0.9.1 (2), no INTERNET permission and the same v2 debug signer as 732d499. The 21 targeted tests passed. Windows screenshots and logs are under `Windows-evidence/` in the release folder.

| File in Builds/Archive/ui-input-fix/ | Built (India) | Bytes | SHA256 |
|---|---|---:|---|
| `ProjectFreedom-Windows-x64.zip` | 2026-12-13 21:56 | 37,252,729 | `1C52DD1978180212C0F9F0B704C9E23E842B503CED0D092A9F4D88131EF895C3` |
| `ProjectFreedom.apk` | 2026-12-13 22:15 | 33,522,276 | `5517BD944B7D1AAD2E0920E12A5017D50F40234260F178B5760C26555D6CBCA6` |
| `ProjectFreedom-Source.zip` | 2026-12-13 21:53 | 382,567 | `FBC74669B37E4F86A7EA8294CD2D19889EF2367B150EAE8F401BCAD2540E1A00` |

Windows desktop automation launched the fresh ZIP extraction in TestResults/P0-Windows/Windows with no debug arguments. Clicks opened Settings, Racing, Combat, Challenges, Garage, Stats and Help. Next Vehicle changed the preview. New Game displayed the prompt and Cancel kept progress. Continue and Free Roam entered the world. A mouse action rotated the camera and changed ammo from 18 to 17. Middle click opened Pause, Resume returned to play, and the on-screen Jump, Pause and Map buttons responded with the touch overlay enabled. A waypoint appeared. Circuit selection, restart, combat deployment, Save & Return and Exit worked. The player log showed native devices and clean shutdown. Original Windows save and backup hashes matched after restoring the pre-test files.

The Windows player detected a keyboard. Injected W, Escape and Down did not produce an observable response. Unity PlayMode keyboard tests passed. Hold WASD, press Space and Esc, and test arrow keys and Enter with a physical keyboard. Middle click opens Pause without a keyboard. The on-screen Jump button worked but ammo text appeared behind it. On the circuit, the idle car advanced with rivals behind it. Check rival contact and vehicle input manually. Neither desktop overlay clicks nor simulated multi-touch establish Android hardware support. No phone or emulator was available. Verify offline launch, multi-touch, sensors, safe areas and saves on the phone before closing KI-011.

## Input release gate

The owner found that both 732d499 players rendered the menu and played audio but ignored every click or tap. Windows desktop automation reproduced this on Settings and Free Roam. The shared project selected legacy input only (activeInputHandler 0) through a3e2ff2. Both player compiler responses defined ENABLE_LEGACY_INPUT_MANAGER without ENABLE_INPUT_SYSTEM. The runtime reads Input System devices and uses InputSystemUIInputModule. The native device feed was missing upstream of uGUI. The baseline Settings raycast reached the intended button and its UI actions were enabled. The old smoke driver navigated directly, and earlier button tests invoked callbacks without a pointer.

0.9.1 selects Input System Package (New) only (activeInputHandler 1). A pre-build guard rejects the legacy and mixed configurations. The runtime keeps the package defaults for mouse, keyboard and touch. The generator never set the backend and creates no competing UI module. Changes also cover focus in menus and dialogs, cursor capture and release, blocked background controls, scroll selection, wide displays, touch state and input update order.

P0 remains open. Test 0.9.1 on a physical Windows keyboard and Android touchscreen using Docs/TESTING_GUIDE.md. Triage failures before resuming the roadmap.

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
| **M6 — Mobile** | Touch controls and ARM64 | **Package verified** | Simulated touches passed. Physical 0.9.1 retest pending. |
| **M7 — Performance** | Windows standalone smoke | **Gameplay build audited** | Each short sample averaged 30.0 FPS. See [performance report](PERFORMANCE_REPORT.md). |
| **M8 — Optional LAN Multiplayer** | Isolated local Wi-Fi arena | **Deferred (P2)** | Hidden from UI until offline gameplay QA & v0.2 release pass finish. |
| **M9 — Release QA** | Package checks and interactive gameplay | **In progress** | Full challenge, track, mode, Garage, input and 30-minute soak checks remain. |

## 2. Verified Artifacts & Tests

- **Prior evidence** — The following older reports are historical. The corrected players include the driving and tutorial changes.

- **Gameplay build `732d499`** — `Builds/Archive/gameplay-732d499/` contains the Windows ZIP (SHA256 `BD29C06FE3EBD1635B5E9DD0958FADC57F5FA88D7A9DD3E857E333B057678F4B`), Android APK (SHA256 `3C8D8784CFF1C9FE7F8D65F0B46B7870180923C7F28EF519E19498DE551BF82B`), source ZIP and both build logs. Smoke output is under `TestResults/Smoke-20261212-182209-BD29C06F/`.

- **v0.2 archive** — `Builds/Archive/v0.2/` contains the audited Windows ZIP (SHA256 `3031579C64E378AB632CF9C5236A0A4A8A97D4F1910266A8E93320B7707B3DA1`) and the corrected Android APK (SHA256 `0C75550A096E65A0D073002AEC5CCB99EFB8357D1FC34B27A485F4B11179F88F`). The original APK in `pre-fix-2919947/` failed the new offline permission check. Its replacement passed with one v2 debug signer, ARM64, SDK 25/36, landscape and no INTERNET permission.
- **Preserved v0.1-alpha Builds:** `Builds/Archive/v0.1-alpha/ProjectFreedom-Windows-x64.zip` (`35.51 MB`, SHA256 `1BD10059E2FD2EB456507AF49D99BFA377842095F8F1CF80F86A1F8DBB1E5281`) and `Builds/Archive/v0.1-alpha/ProjectFreedom.apk` (`31.88 MB`, SHA256 `66D4D6A5C784DA9CB5336F9E9B73AA2456CEA1A9BD141699D5F898EB5BDB4060`).
- **Test results** — Domain tests passed 7/7 via Roslyn. The EditMode XML is historical.
  - EditMode (`TestResults/EditMode-results.xml`): `7 passed, 0 failed` (`0.278s`).
  - PlayMode (`TestResults/PlayMode-results.xml`) passed 23/23 in 83.311s, with zero missing scripts.
- **Full Handover Guide:** See `PROJECT_HANDOVER.md` and `PROJECT_STATE.json`.
