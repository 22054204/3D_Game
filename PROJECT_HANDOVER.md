# PROJECT HANDOVER — Project Freedom (`3D_Game`)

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

Current work from 72bb7f1. Windows 0.13.1 from 72bb7f1 passed the packaged route with a clear southern approach and both West Avenue bays. Save migration tests now cover 0.13.0 night and rain settings.

Windows 0.13.1 from 72bb7f1 passed packaged scripted checks in TestResults/Smoke-20261215-083035-45070F52 with 36 captures. The southern lane was clear and both parking bays present. After hitting a lit streetlamp the car retained 82.6% condition with its headlights on. Wanted level reached 1 with 11 residents and 8 traffic vehicles. Water drag, weather clearing, four training gates, saved lesson, race and survival entry, 18 garage vehicles, a 180 CR Finch purchase and delivery, 75 CR token, quality changes and saving passed. No matching player log errors. BuildScripts/Test-SaveUpgrade.ps1 passed two migration passes per synthetic 0.11.0, 0.12.0 and 0.13.0 profile using the released Windows domain assemblies. Checked progression, reward claims, vehicle choice and upgrades, controls, muted music and climate defaults or saved night and rain. Real profiles were not used.

Builds/Archive/v0.13.1 contains the verified Windows ZIP, gallery, migration log and matching 72bb7f1 source. The 0.13.0 pair is preserved.

Next work. Complete Android code 7 verification and release report. Do not rebuild Windows.

## 0.13.1 / West Avenue evening parking

Current work from 5f9fe14. Two commuters now pull into marked bays after 20:00 and wait for traffic to clear after 06:00. They use actual steering throughout. Includes the 5f9fe14 southern lane fix and the two-bay packaged audit.

TestResults/City-parking passed 3/3 including an accelerated 185-second daytime route, protected crossing and evening parking. The hatch and sedan parked near (-126,-9.6) and (-162,-9.6), then returned after the morning lane cleared. All eight vehicle instances were retained.

Release candidate for 0.13.1 with the two related street changes grouped. 0.13.0 archives remain untouched.

Next work. Build and verify 0.13.1 code 7 together for Windows and Android. Preserve 0.13.0, then record the matched ZIPs, APK, gallery and backlogged Phase 2 work.

## 0.13.0 / Southbound lane fix after packaging

Current work from ee90356. A practice board occupied the southbound lane near (-4,-22). Re-spaced the four stands on the adjacent pad for both generated and existing scenes. This source update follows packaged a4af7b8.

City-endurance reproduced the queue. City-flow passed 3/3 including the 185-second traffic run, crossing and range/relay mission credit.

Keep the a4af7b8 matched source ZIP with the 0.13.0 players. Use the latest main source for the lane fix.

Next work. Add time-dependent traffic density with off-screen changes only. Check both parked and active states through clock and quality transitions, then group remaining source changes before repackaging.

## 0.13.0 / Windows and Android city preview

Current work from fc2dacb. Archived 0.13.0 code 6 for Windows and Android from a4af7b8. New street physics, commuters, patrol alerts, crossing pedestrians, adjustable day and weather, and the west canal are playable offline. See Docs/PLAYING_0.13.md and the 35-image gallery.

17 distinct PlayMode cases passed on their latest runs. City-climate 6/6 and City-integrated 5/5 include the automated license driver, four physical gates, road tokens, weather settings, rain and light changes, both bridges, water drag, chase stability and pursuit recovery. Earlier City-patrol failed one brittle pedestrian lookup. City-search then passed 3/3 with stable IDs. See TestResults/City-*/results.xml. PowerShell 7.7 ran BuildScripts/Test-SaveUpgrade.ps1 with the verified Windows ZIP assemblies for 0.11.0, 0.12.0 and 0.13.0. Two synthetic profiles each passed two migration passes with unchanged progression, keys, audio, garage and reward claims. System.Text.Json carries the fields into the production domain migrator in memory. This does not test Unity JsonUtility or an OS-level device upgrade. Version 0.13.0 code 6 passed v2 verification with one debug signer, Android ARM64 IL2CPP, min SDK 25, target 36 and no INTERNET permission. Package ID com.projectfreedom.game and certificate SHA256 857bd9dec3c9d781f2f7d9cb5479f46c50f1d898c9bbd2daf13a44a2b15a34bf matched 0.12.0. All three archives passed CRC and music credit checks and have recorded SHA256 digests. Source ZIP comment matches a4af7b8068fed37a2b4f1f8b123f7f08f0da26b0.

Builds/Archive/v0.13.0 contains ProjectFreedom-Windows-x64.zip, ProjectFreedom.apk, ProjectFreedom-Source.zip, SHA256SUMS.txt, TEST-RESULTS.md, Windows-evidence/index.html, metrics and logs. Player source a4af7b8. Preserve earlier versions including Builds/Archive/v0.12.0. Use pwsh -NoProfile -File BuildScripts/Test-SaveUpgrade.ps1 with all three local release ZIPs for the field migration check.

Next work. Continue Phase 2. Run an accelerated multi-lap traffic test around the plaza and both return corridors. Log stopped durations, signal compliance, blocked turns and patrol rejoining before implementing safe rerouting and off-screen time-based traffic density. Keep the two patrols and validate the first driving lesson after each route change. Follow with pedestrian routines, district and weather expansion, then the original story and mission UI in Phase 3. See Docs/ROADMAP.md for Phases 4 to 8.

## 0.13.0 / Packaged city verified on Windows

Current work from a4af7b8. Windows 0.13.0 at a4af7b8 passed the packaged route. Inspect 35 captures in Builds/Archive/v0.13.0/Windows-evidence/index.html. Matching source and seven test XML files are in the same versioned archive.

Windows ZIP 1C87684857B82E750214D18032F88EA8D484976E62691D051EA875B62105C11B passed Test-WindowsPlayer.ps1 from a fresh extraction with a disposable profile. A staged lamp collision gave condition 82.6% and level one. Recorded 11 residents including the post officer, six commuter cars and two patrols. Water contact, clearing rain, four training gates with save, five race gates, survival activation, 18 garage choices, Finch purchase and delivery, and the 75 CR token passed. Reviewed TouchDrive, RainPatrol, NightCity, Shallows and Bridge captures. Scripted inputs only.

Source ZIP comment a4af7b8068fed37a2b4f1f8b123f7f08f0da26b0 matches the player. Android build started on the same source. Windows original test output is TestResults/Smoke-20261215-080306-1C876848.

Next work. Verify the Android package identity and checksums, then finish the paired release report. Do not rebuild Windows.

## 0.13.0 / Waterfront, weather and lighting

Current work from 0f312fb. Added the west canal loop with a market, minimap roads, two driveable bridges, flowing surface, shallows and spray. The valley now cycles through day and night with a local rain effect, wet-road grip, rain ambience, automatic lights and saved time and weather preferences. Extended packaged city captures.

17 distinct PlayMode cases passed on their latest runs. City-climate 6/6 and City-integrated 5/5 include the automated license driver, four physical gates, road tokens, weather settings, rain and light changes, both bridges, water drag, chase stability and pursuit recovery. Earlier City-patrol failed one brittle pedestrian lookup. City-search then passed 3/3 with stable IDs. See TestResults/City-*/results.xml.

0.13.0 code 6 ready for grouped packaging with existing scenes. Backups of previous source ZIP and unpacked Windows directory at Builds/Archive/before-city-65fb8a0.

Next work. Build both targets from this checkpoint after checking Windows gameplay, then archive the matching source and measurements.

## 0.13.0 / Valley Patrol and alerts

Current work from 9b12c80. Added the Valley Patrol post, officer, two marked cars, original siren, three alert levels, staged dispatch, search and automatic release with a single wallet-capped fine. Traffic and scenery contacts and civilian hits report incidents. Residents have stable IDs.

TestResults/City-patrol had 4/5 passes. Exact X-coordinate lookup failed before the escape run. City-search passed 3/3 after switching to resident IDs, covering level three, search, pause, clean escape, impact recovery and early avoidance.

Use the next grouped build for city and lighting integration. No separate police package.

Next work. Add time-of-day, weather and automated lights with scalable effects. Capture the integrated city in the packaged player.

## 0.13.0 / Plaza signals and street routines

Current work from 7a8b0d9. Six commuter cars now circulate across connected roads. Added traffic signals, a protected crossing phase, ten visitors, bench seating, fleeing, impact reactions and recovery.

TestResults/City-signals/results.xml passed 5/5 including stop, green release, protected crossing, fall and recovery, existing avoidance and street contacts.

Source checkpoint only. Keep 0.12.0 available until the new integrated build passes.

Next work. Connect patrol units, incident reporting, pursuit and search to street traffic, then test escalation, safe cooldown, recovery and penalties.

## 0.13.0 / Traffic contact physics and adaptive lesson

Current work from 65fb8a0. Dynamic commuters follow closed road loops, slow for obstacles and coast briefly on impact. Repeated contacts have separate damage windows per collider. Vehicle impulse limits loss. Paired dipped beams replace the bright spot and lesson prompts follow selected keys, joystick side and pedal icons.

TestResults/City-baseline recorded the old behavior. TestResults/City-contact/results.xml passed 4/4 including six vehicle contacts, separate and repeated impacts, mirrored lesson, key remapping, lights, stationary repairs and held acceleration. These were scripted PlayMode trials.

Group the street and police features before packaging 0.13.0 code 6. Retain the 0.12.0 archives.

Next work. Add plaza intersection signals, protected pedestrian crossing, seated and recovery poses and traffic reactions. Then implement the fictional patrol and wanted loop.

## 0.12.0 / Windows and Android preview verified

Current work from 05e48e7. Packaged the Phase 1 changes from 8f95afc for Windows and Android. The previous stable build remains in Builds/Archive/v0.11.0. See Docs/ROADMAP.md for the active checklist, Docs/PLAYING_0.12.md for controls and Builds/Archive/v0.12.0/Windows-evidence/index.html for 31 local captures.

15 distinct PlayMode tests passed on their latest runs. The Windows ZIP passed scripted gameplay checks. Android 0.12.0 code 5 passed APK v2 verification with one debug signer, ARM64 IL2CPP only, min SDK 25, target 36 and no INTERNET permission. Package com.projectfreedom.game and certificate SHA256 857bd9dec3c9d781f2f7d9cb5479f46c50f1d898c9bbd2daf13a44a2b15a34bf matched the 0.11.0 report. APK, Windows and matching source passed ZIP CRC, bundled music credit and SHA256 checks. The source ZIP comment matches 8f95afc72a70665c76fb891db6492b2c5973f59a. See Builds/Archive/v0.12.0/TEST-RESULTS.md for the per-test ledger and device limitations.

Builds/Archive/v0.12.0 contains ProjectFreedom-Windows-x64.zip, ProjectFreedom.apk, the exact ProjectFreedom-Source.zip from 8f95afc, SHA256SUMS.txt, diagnostics and the gallery. Both builds reused scenes. The top-level source ZIP also includes later documentation. Keep the existing installation for device update testing and retain the old package and saves if the upgrade is rejected.

Next work. Finish Phase 1 with vehicle contact regressions. Start in World/Valley.cs and Vehicles/VehicleController.cs. Reproduce rear, side and glancing contacts against a moving Commuter and a parked car. Measure penetration, speed transfer, repeated damage and camera displacement before tuning. Then reduce headlight washout and match lesson hints to the selected keys, chevrons and joystick side. Check real devices as available. Phase 2 begins with pedestrian routines and road crossings.

## 0.12.0 / Windows player verified

Current work from 8f95afc. Windows build from 8f95afc passed its packaged audit. Browse the 31 screenshots in Builds/Archive/v0.12.0/Windows-evidence/index.html. TouchDrive, Crests, StreetImpact and AfterImpact were reviewed visually.

Windows ZIP SHA256 45842104A29AABEBDE46EE254BC06BF2F730AAA34A5EC139CC918497BD87E273 passed BuildScripts/Test-WindowsPlayer.ps1. TestResults/Smoke-20261214-233205-45842104 contains the original metrics and player log. The packaged audit used a disposable profile with scripted driving and a staged 29 m/s collision. The lamp fell, car condition read 82.6%, and Fix appeared. All four training gates and save passed, five race gates were traversed, survival activated, 18 garage choices were present, Finch cost 180 CR and was delivered, and the road token paid 75 CR. No player log exceptions. No human keyboard or touchscreen run.

Use Builds/Archive/v0.12.0/ProjectFreedom-Windows-x64.zip and ProjectFreedom-Source.zip at 8f95afc. Android packaging initiated from that same commit.

Next work. Check the Android build log and APK signature, package ID and ABI. Finish matching source and release integrity records. Avoid rerunning the Windows build.

## 0.12.0 / Touch controls and display preferences

Current work from 4b388e9. Added independent finger capture, touch cancellation on pause and lost focus, mirrored steering and walking, context-sensitive entry and repair, a vehicle condition readout, headlight and horn buttons, and directional icons. Windows restores a saved display mode at startup unless a command-line override is present. Driving keys can be changed with duplicate and reserved letter checks. Added Windows street captures and legacy settings coverage.

TestResults/Night-controls/results.xml passed 7/8. The remaining test checked InteractPressed after vehicle entry cleared it. Night-service verifies actual vehicle entry, HUD and exit instead. TestResults/Night-service/results.xml passed 2/2, including bin, sign, work barrier and fence impacts plus touch repair paused and resumed. Across both runs and Night-streets, 15 distinct tests passed on their latest run. Simulated input only. Preferences and a legacy settings sample round-tripped without touching a personal save.

0.12.0 packaged tests require the new street audit and a separate output folder. Prior source ZIP and unpacked Windows files preserved at Builds/Archive/before-night-9a7c900.

Next work. Package Windows from this checkpoint and verify the street audit, then build and verify Android and matching source. Use Docs/ROADMAP.md for the complete scope.

## 0.12.0 / Street impacts and mission signs

Current work from 9a7c900. Replaced the 14 visible start cylinders with floating category signs and landing rings, moving starts clear of the main lanes. Removed duplicate post and fence colliders. Lamps, benches, bins, signs, barriers, selected young trees and fence sections release under different loads. Normal impact speed and vehicle toughness govern damage. Added capped sparks, dust, smoke, lamp spill, headlights and a free 2.5 second stationary repair. See Docs/PLAYING_0.12.md and Docs/ROADMAP.md.

Unity PlayMode passed 6/6 in TestResults/Night-streets/results.xml including all five arena routes and rewards, 14 nonblocking starts, low-speed resistance, high-speed releases, breakdown, interrupted and completed repair, camera, walkers and tokens. Inputs were simulated.

0.12.0 source only. Retain 0.11.0 until both packages are ready. No scene regeneration needed.

Next work. Integrate touch and desktop controls, repair HUD and display persistence before grouped packaging.

## 0.11.0 / Offline test release / 14 December 2026

Current work from 4d00e17. Released the grouped 0.11.0 offline test pair from 4d00e17. The change set covers the acceleration camera, collision responses, visitors, connected roads and minimap, exploration credits, Garage, all 18 cars and the Club 17 driver. The earlier source changes for beacon previews, race turns and bot sidesteps are included. See Docs/PLAYING_0.11.md. Archived the 27-image Windows review, metrics, grouped tests, source and APK inspection under Builds/Archive/v0.11.0.

The grouped source (f056369) passed 9/9 domain and 24/24 affected PlayMode checks with no skips. The final changes in 4d00e17 adjusted lettering and cab supports only. The packaged Windows ZIP was extracted and tested in TestResults/Smoke-20261214-130324-49CA88AF with a disposable profile. The audit exercised the real scenes and save service with scripted controls, scene entry, Garage button callbacks and selected starting positions.

* All four training gates credited once. The profile went from 250 to 400 CR. The circuit registered five gates during sampling and survival started with the right mission.
* All 18 vehicle previews matched. The Finch Club cost 180 CR, appeared in the plaza and collected a 75 CR urban token, leaving 295 CR. The two separate PlayMode pickups stayed claimed after loading. Button tests used simulated touch.
* Reviewed corrected suit front and back, pickup supports and token orientation in the packaged images. Windows-evidence/index.html browses the 27 original screenshots. The packaged log check found no runtime exceptions.
* The collision regression targeted actual trunk, post and bench shapes. The high-speed check released the bench. The pedestrian check covered a clear escape path and return. The road checks sampled the main outer and district lane corridors. No exhaustive test of every obstacle, vehicle combination or blocked pedestrian route was performed.

Unity 6000.3.30f1 built both 0.11.0 players using -ReuseScenes from 4d00e176f80c1cc4f0a4ce919a060494d11c8a8e. The source ZIP comment matches REVISION.txt. All three archives passed CRC and music credit checks. The release directory is Builds/Archive/v0.11.0/. Keep it intact along with the older builds. Extract the entire Windows ZIP and launch ProjectFreedom.exe. On Android 7.1+ ARM64 open ProjectFreedom.apk and choose Update. If the upgrade fails, keep the previous installation and save in place. See PLAYING_0.11.md.

| File | Bytes | SHA256 |
| --- | ---: | --- |
| ProjectFreedom-Windows-x64.zip | 53,508,922 | 49CA88AF8665CFE358BC0A58220C6E36DBEF3947E1E48361A86F96B1BB6CAAFC |
| ProjectFreedom.apk | 49,571,329 | 9D593F781B046A6ED7549AE7E1421440774F54E2562756FCFDFACDBBC1250747 |
| ProjectFreedom-Source.zip | 26,053,267 | DDC440B56523F1A0938456A46B404DD1ECB016BF561ADE0A442ABADFE667AFF0 |

APK inspection confirmed com.projectfreedom.game 0.11.0 (4), min API 25, target 36, landscape, IL2CPP arm64-v8a only, no INTERNET permission, v2 debug signature and the same certificate SHA256 as 0.10.0. See package-Android.txt, packages.json, SHA256SUMS.txt and the two build logs.

Next work. Test an in-place update over 0.10.0 on a physical ARM64 phone while offline. Verify balance and unlocked items before spending, then collect one token, buy a car, restart and confirm both persist. Hold acceleration through the plaza, approach a visitor and a bench, use two fingers to steer and look, and collect frame pacing and temperature over 15 minutes. Also check held W on a physical keyboard. Use Docs/PLAYING_0.11.md and keep the archived releases intact.

## 0.11.0 / Windows review and trim corrections

Current work from f056369. The f056369 Windows audit verified all 18 previews, a 180 CR purchase, plaza delivery, 75 CR token pickup, saved training credit and five race gates. Captured frames showed reversed suit and token inscriptions and a floating pickup bar. Corrected the geometry on both faces and tied the bar to the actual cab roof.

The initial Windows package audit passed from TestResults/Smoke-20261214-125814-7954666D. Verify the corrected geometry with a fresh package capture.

Preserved the complete initial 0.11.0 review at Builds/Archive/apex-review-f056369. Android has not been built for the review version.

Next work. Package the corrected Windows and Android players and inspect the new screenshots.

## 0.11.0 / Club 17 and valley economy

Current work from 4aeec4a. 18 original vehicles across nine classes. Preserved the original three ids, prices, upgrades and local credit ledger. The Garage now displays costs, ownership and the equipped car. Buy once and equip for the plaza and starting grid. A dozen gold tokens pay 1,200 CR in total. Loose ground changes grip and acceleration. Toughness affects recovery from impacts. The original Club 17 driver has a race suit, gloves, boots, swept hair, visor, movement-based stride and turn lean. See Docs/PLAYING_0.11.md.

TestResults/Apex-domain.txt passed 9/9. Apex-shop passed 3/4. A previous purchase left the shared test profile low on funds at Lime. Start the navigation test at Azure and separately check refusal of unaffordable paint. TestResults/Apex-group/results.xml passed all 24 affected PlayMode tests in 110.17 s, including 18 previews, purchase, save/load, driving and collision checks, all 12 rival finishes, mission payouts, walking, the new suit and both token entry paths.

Version 0.11.0, Android code 4. Runtime-generated original art, no new external assets. Build with -ReuseScenes and store the pair in Builds/Archive/v0.11.0. The packaged audit now checks 18 vehicles, a 180 CR purchase, plaza delivery and 75 CR from a city token in its isolated profile.

Next work. Build both platforms together from the grouped source. Audit Windows camera, driver, fleet delivery and pickup credit, inspect Android and archive the matching source.

## 0.11.0 / Driving and street contact

Current work from 9bbeecc. Resumed 9bbeecc from manual feedback. Follow the interpolated vehicle pivot with a damped chase arm. Added physical trunks, lamps, fence, breakaway benches, traffic hulls, yielding pedestrians, continuous vehicle collision detection, perimeter lanes and district connectors shared with the minimap. Removed raised road collision seams.

Apex-baseline reproduced camera jitter. Apex-streets passed 4/5 including held W, avoidance, training and upright reset. The east road hit an outcrop. After moving it Apex-props passed 1/1 with clear connectors, 10 m/s tree, post and bench stops and a bench released at 25 m/s.

Runtime additions preserve existing generated scenes. The current packaged pair remains 0.10.0. Use -ReuseScenes for the next batch.

Next work. Expand the existing credits wallet, Garage, owned fleet and driver, then run grouped checks before rebuilding.

## 0.10.0 / Source after release / combat movement

Current work from 05eac41. Opponents now keep facing the player while stepping sideways. Patrol restores navigation steering. New opponents receive a difficulty-based reaction window even on the first frame. The fallback animation follows actual travel instead of a stationary pose. The separate source checkpoint 05eac41 added beacon terms, corrected menu separators, turn cues and finish-aware rival driving.

TestResults/Horizon-movement/results.xml passed 6/6 in 37.37 s. The new Survival check waits for a nearby opponent to sidestep, measures facing and displacement, checks Easy reaction time, and verifies that moving away restores patrol steering. Also covered combat initialization, standalone mode isolation, both mission entry paths, failure, restart, abandonment and simultaneous touch.

Play the archived 19cb87f release in Builds/Archive/v0.10.0. Its Windows ZIP, Android APK and matching source are frozen. Builds/ProjectFreedom-Source.zip tracks the newer development source. Its ZIP comment and adjacent .sha256 identify the checkpoint. Use git log -1 for current HEAD. No second package build for this follow-up.

Next work. Continue the next gameplay batch by timing untouched Easy and Hard opponents on all three routes, checking how often they recover or stall and balancing acceleration and corner entry against player times. Test the new cues and sidesteps together in the next package audit. Physical Android update, simultaneous touch, audio, heat and a held hardware keyboard check remain open. Preserve Builds/Archive/v0.10.0 and keep grouping changes before the next version bump.

## 0.10.0 / Source after release / beacon previews and race turns

Current work from 40e30e2. Free Roam now previews the nearest challenge, distance, first or replay reward and entry action before contact, up to 12 m on foot and 28 m in a vehicle. Fixed the two corrupted separators. A shared route rule tells rivals and the HUD when another lap follows. Drivers see upcoming turns and a finish cue. Rivals no longer brake for a fictitious turn back to gate one at the finish.

TestResults/Horizon-beacons/results.xml passed 13/13 in 54.59 s. The test held a virtual mouse drag through the actual joystick UI, verified walking, release and no firing and checked five replay previews. Horizon-turns-domain.txt passed 8/8. Horizon-turns/results.xml passed 6/6 in 64.17 s with 12/12 medium rivals finishing, a corner preview between laps, finish prompts on all routes and saved mission credit.

The packaged pair stays at 19cb87f. Use the latest git source for beacon previews, separators and the shared lap rule. Bundle these with further gameplay changes before the next release.

Next work. Check bot sidestep orientation and reaction timing. Keep 0.10.0 immutable and group source improvements for the next player builds.

## 0.10.0 / Archived offline test release, 14 December 2026

Current work from 19cb87f. Archived the revised Windows and Android players and matching source from 19cb87f, plus 40 images, metrics, test logs, instructions and offline credits. Keep the earlier Windows review candidate, 0.9.1 players and player saves intact.

Integrated PlayMode 38/38, then 27/27 targeted PlayMode on the revised build including the physical training gates. Pure C# suite 7/7 at integration. These suites overlap. See PlayMode-integrated.xml, PlayMode-final.xml and Domain-results.txt. The packaged audit from TestResults/Smoke-20261214-074554-DEF4DFEF used isolated progress and scripted inputs. It recorded six startup samples, all districts, four training gates, completion saved (250 to 400 CR), a race, survival, Garage and Low / Medium / High / Low preset switching. District visits and car entry were scripted. See Windows-evidence/index.html.

Separate Windows launch without audit flags loaded the existing level 4 profile. Mouse navigation, slider persistence, camera, quality switch, Jump, Fire, Pause, lesson skip, return to menu and three Garage previews worked. The original save and backup were restored and matched their pre-test hashes. An injected brief W press and short mouse drags did not demonstrate sustained movement in the native player. Held W and simulated multitouch passed in PlayMode. No physical phone or keyboard verification in this run.

The local test release is in Builds/Archive/v0.10.0/ from Unity 6000.3.30f1 with -ReuseScenes. REVISION.txt and the source ZIP comment identify 19cb87fc2e0b8f8fa39198a872030520e3f0fe9a. Preserve this directory. Extract the entire Windows ZIP and open ProjectFreedom.exe. On Android 7.1+ ARM64, open the APK and choose Update over 0.9.1. Keep the installed copy if the phone rejects the update. See PLAYING_0.10.md.

| Artifact | Bytes | SHA256 |
| --- | ---: | --- |
| ProjectFreedom-Windows-x64.zip | 53,499,031 | DEF4DFEFE810F0A398B3432F03AC22020BE6399A90FC21408588691CFBF4FDAA |
| ProjectFreedom.apk | 49,544,557 | 7B5B1648AF01072D1BEF3A32F83BB6759231B196A071E4939F5C21F7A4152539 |
| ProjectFreedom-Source.zip | 26,019,670 | 86219AA199D7B1DCD879622DDECE52180132A34811F72D9CD90F1EACAE1A18AF |

All three archives passed ZIP integrity checks and include the music attribution. APK inspection verified com.projectfreedom.game 0.10.0 (3), minimum API 25, target 36, ARM64 IL2CPP, v2 debug signature matching 0.9.1 and no INTERNET permission. See package-Android.txt. ADB listed no hardware.

Next work. Fix the two menu separators, verify dragging the stick through the UI, and show challenge and replay terms before entering world beacons. Bundle these with the next gameplay batch.

## 0.10.0 / Player review fixes

Current work from 064320c. Reframed the Garage and on-foot cameras, moved turns off the car, coloured sleeves to match outfits, fitted the menu artwork, detailed shop fronts and rear lights, added ramp markings and solid farm buildings. The smoke check now requires a complete, saved license run from the hub.

TestResults/Horizon-final/results.xml passed 27/27 targeted tests in 112.17 s. Horizon-license2 passed the isolated four-gate test in 10.72 s. The earlier license diagnostic used an unavailable contact method, replaced with a nonallocating overlap query. CLI test startup can log absent listeners before the first generated scene loads.

Keep Builds/Archive/horizon-0.10.0 as the 064320c Windows review candidate. Use Builds/Archive/v0.10.0 for the revised player pair. Preserve prior saves and builds.

Next work. Package Windows and Android from this revision and check actual ZIP, APK, sound, saved progress, controls, screenshots and performance.

## 0.10.0 / Integrated valley and driving lesson

Current work from 5d175fd. Dressed all five districts, tracks, combat arena and garage at runtime. Added procedural skies and paving, quality-scaled foliage, walkers, decorative traffic, race directions, a seven-step skippable lesson, audio and camera controls, cornering assistance and mobile HUD spacing. Expanded the packaged audit and wrote Docs/PLAYING_0.10.md.

TestResults/Horizon-integration2/results.xml passed all 38 PlayMode tests in 203.144 s with zero skips. The initial Horizon-integrated compile stopped on a missing import, corrected before this run. TestResults/Horizon-integrated/domain.txt records 7/7 pure C# tests. The lesson test simulates touch, checks skip persistence and verifies the Jump and ammo bounds.

Use BuildScripts/Build-Windows.ps1 and Build-Android.ps1 with -ReuseScenes and Hub running. Runtime generation preserves the existing six scenes. 0.9.1 ZIP and APK hashes matched their archive before rebuild.

Next work. Build Windows with -ReuseScenes and inspect the extended ZIP audit and native interactions. Fix visible problems before Android, then archive and verify both packages.

## 0.10.0 / Character and vehicle checkpoint

Current work from e21fb41. Added procedural articulated characters, three vehicle bodies with alloy wheels and lights, camera framing and steering response. Reused the existing prefab collision geometry.

TestResults/Horizon-models/results.xml passed 13/13 including UI, three-track rival finishes and idle car regression.

Keep generated scenes and reuse Unity caches. Runtime visual components are attached to the existing controllers. Packages still at 0.9.1.

Next work. Finish district visuals, HUD and interactive coach, then run integrated regressions and package both players.

## 0.10.0 / Audio and grid checkpoint

The owner confirmed the 0.9.1 features they tried now work and resumed development. Earlier P0 holds below are historical. Added Sunset Valley startup, live scene progress, redesigned menu with icons, six mixer sliders, settings migration, district ambience, footsteps and vehicle cues. Electric Dreams and Twilight Echo stream locally with crossfades. See THIRD_PARTY_NOTICES.md for credits. Separated rival launch lanes.

TestResults/Horizon-grid-2 passed 2/2 including 12 rival finishes. TestResults/Horizon-score passed 14/14 including simulated touch slider persistence, mute and restore, startup progress, streaming imports and existing interactions. Check actual sound on speakers separately.

0.10.0 (3) in development from 34e517c. Previous playable packages remain in Builds/Archive/ui-input-fix. Keep the generated scenes. Include Resources/Score and StreamingAssets/MusicCredits.txt in both players.

Next work. Build the vehicle, character, district and tutorial updates. Verify the integrated release and archive packages.

> **READ THIS FIRST.** This document is a complete, self-contained technical handover for any AI coding agent (Codex, Antigravity, etc.) resuming **Project Freedom (`3D_Game`)**. You do not need any prior conversation history.

---

## 0.9.1 packages · ac898b3

Use `Builds/Archive/ui-input-fix/` from Git `ac898b3fd265c8917739ccb79fcbc53b2ae88608`. Both players reuse the existing generated scenes. The package checks confirmed ARM64, Android 25/36, landscape, version 0.9.1 (2), no INTERNET permission and the same v2 debug signer as 732d499. The 21 targeted tests passed. Windows screenshots and logs are under `Windows-evidence/` in the release folder.

| File in Builds/Archive/ui-input-fix/ | Built (India) | Bytes | SHA256 |
|---|---|---:|---|
| `ProjectFreedom-Windows-x64.zip` | 2026-12-13 21:56 | 37,252,729 | `1C52DD1978180212C0F9F0B704C9E23E842B503CED0D092A9F4D88131EF895C3` |
| `ProjectFreedom.apk` | 2026-12-13 22:15 | 33,522,276 | `5517BD944B7D1AAD2E0920E12A5017D50F40234260F178B5760C26555D6CBCA6` |
| `ProjectFreedom-Source.zip` | 2026-12-13 21:53 | 382,567 | `FBC74669B37E4F86A7EA8294CD2D19889EF2367B150EAE8F401BCAD2540E1A00` |

Windows desktop automation launched the fresh ZIP extraction in TestResults/P0-Windows/Windows with no debug arguments. Clicks opened Settings, Racing, Combat, Challenges, Garage, Stats and Help. Next Vehicle changed the preview. New Game displayed the prompt and Cancel kept progress. Continue and Free Roam entered the world. A mouse action rotated the camera and changed ammo from 18 to 17. Middle click opened Pause, Resume returned to play, and the on-screen Jump, Pause and Map buttons responded with the touch overlay enabled. A waypoint appeared. Circuit selection, restart, combat deployment, Save & Return and Exit worked. The player log showed native devices and clean shutdown. Original Windows save and backup hashes matched after restoring the pre-test files.

The Windows player detected a keyboard. Injected W, Escape and Down did not produce an observable response. Unity PlayMode keyboard tests passed. Hold WASD, press Space and Esc, and test arrow keys and Enter with a physical keyboard. Middle click opens Pause without a keyboard. The on-screen Jump button worked but ammo text appeared behind it. On the circuit, the idle car advanced with rivals behind it. Check rival contact and vehicle input manually. Neither desktop overlay clicks nor simulated multi-touch establish Android hardware support. No phone or emulator was available. Verify offline launch, multi-touch, sensors, safe areas and saves on the phone before closing KI-011.

## P0 input incident, 2026-12-13

The owner found that both 732d499 players rendered the menu and played audio but ignored every click or tap. Windows desktop automation reproduced this on Settings and Free Roam. The shared project selected legacy input only (activeInputHandler 0) through a3e2ff2. Both player compiler responses defined ENABLE_LEGACY_INPUT_MANAGER without ENABLE_INPUT_SYSTEM. The runtime reads Input System devices and uses InputSystemUIInputModule. The native device feed was missing upstream of uGUI. The baseline Settings raycast reached the intended button and its UI actions were enabled. The old smoke driver navigated directly, and earlier button tests invoked callbacks without a pointer.

0.9.1 selects Input System Package (New) only (activeInputHandler 1). A pre-build guard rejects the legacy and mixed configurations. The runtime keeps the package defaults for mouse, keyboard and touch. The generator never set the backend and creates no competing UI module. Changes also cover focus in menus and dialogs, cursor capture and release, blocked background controls, scroll selection, wide displays, touch state and input update order.

P0 remains open. Test 0.9.1 on a physical Windows keyboard and Android touchscreen using Docs/TESTING_GUIDE.md. Triage failures before resuming the roadmap.

9/9 interaction tests and 11/11 affected gameplay regressions passed. Evidence is in TestResults/P0-interaction and TestResults/P0-gameplay. The first backend-only editor rerun passed the native guard but missed Settings. The final harness routes input into the unfocused batch Game view, separates mouse movement from button down and checks the click action and pointer. Production focus settings remain unchanged.

The first Windows candidate (9a81151) accepted the same desktop Settings and Free Roam clicks that failed in 732d499. Audio status changed and the camera turned. Synthetic keys were inconclusive. A brief fire click could finish between frames. The follow-up consumes the fire press alongside held input and adds middle-click pause alongside Escape and gamepad Start. The combined regression run passed 21/21 including same-frame press and release (TestResults/P0-final/results.xml).

## 1. Project Identity & Ownership

- **Project / Game Name:** Project Freedom (`com.projectfreedom.game`)
- **Repository Name:** `3D_Game`
- **Dedicated Private GitHub Repository:** `https://github.com/22054204/3D_Game.git` (keep **PRIVATE**; never change visibility or force-push)
- **Local Workspace Root:** `C:\Users\KIIT\Downloads\3D_Game` (Unity project lives directly in repo root)
- **Current Git Branch:** `main`
- **Release baseline** — `2919947` was the incoming Android build checkpoint. Use `git log -1` for the latest revision.
- **Current version** — 0.9.1, Android version code 2. Preserve prior builds and caches.
- **Blocked players** — 732d499 and earlier archives are historical only. Do not distribute.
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
- Built-in modules (`ai`, `androidjni`, `animation`, `audio`, `imageconversion`, `imgui`, `jsonserialize`, `particlesystem`, `physics`, `screencapture`, `terrain`, `terrainphysics`, `ui`, `uielements`, `umbra`). The direct UnityWebRequest entry was removed in v0.2. The generated unityLibrary still requested INTERNET, so the launcher manifest removes it during merging.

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
| `87fbb2c` + `2919947` | Fixed `UIBuilderHelper.cs` (`vlg.childControlHeight = true;` resolving MainMenu & Garage overlap), rebuilt Windows x64 `v0.2` ZIP (`35.52 MB`, SHA256 `3031579C64E378AB632CF9C5236A0A4A8A97D4F1910266A8E93320B7707B3DA1`), passed 5-scene `-pf-smoke-audit` (`27.6–30.0 FPS`, `0` log errors, 5 PNGs verified), and finished `Build-Android.ps1` `v0.2` APK (`31.93 MB`, SHA256 `73E5C7C8BC4B36C268A2B5221A8071750F6EBAA0C32AE4E52E0233AD5CECC9F5`, `ExitCode=0`). |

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
| `RuntimeSmokeAuditor` | `Assets/Game/Scripts/Core/RuntimeSmokeAuditor.cs` | **v0.2:** Only activates when `-pf-smoke-audit <dir>` CLI flag is passed; steps through all 5 scenes, drives/moves/shoots, switches Low/Med/High, captures PNG screenshots, records real FPS & `Profiler` memory. |
| `SaveService` | `Assets/Game/Scripts/Persistence/SaveService.cs` | Atomic `.tmp`/`.bak` JSON persistence to `Application.persistentDataPath/project_freedom_save.json`. |
| `GraphicsAndAudioManager`, `ProceduralAudioBank` | `Settings/`, `Audio/` | Applies quality presets, URP renderScale, shadows, MSAA, FPS cap, VSync, resolution, URP linear fog, and runtime synthesized `AudioClip`s (no external audio assets). |
| `InputManager` | `Assets/Game/Scripts/Input/InputManager.cs` | Unified Unity Input System (`Keyboard`, `Mouse`, `Gamepad`, `Touchscreen`, `Gyroscope`, `Accelerometer`) with atomic `UI`/`OnFoot`/`Vehicle` map switching and tilt calibration. |
| `PlayerController`, `CameraController` | `Player/`, `Camera/` | Camera-relative movement, sprint, crouch, jump/coyote time, fall recovery, procedural animations; third-person orbit/aim/wall-avoiding & 3 vehicle camera modes. |
| `VehicleController`, `VehicleInteraction` | `Vehicles/` | Arcade physics, boost, handbrake, wheel spin/steer, brake lights, collision SFX, upright reset (`R`), safe exit sphere-checks (`E`). |
| `RaceManager`, `TrackDefinition`, `CheckpointTrigger`, `RacingAIController` | `Racing/`, `AI/` | 3 isolated tracks, 4 race modes, false-start lock, ordered checkpoints, wrong-way alert, AI waypoint racing with corner lookahead & stuck recovery. |
| `CombatActor`, `CombatArenaManager`, `TargetDummy`, `EnemyAIController` | `Combat/`, `AI/` | 3 blasters, raycast + tracer, Team/FFA hostility, 4 combat modes (Target/FFA/Survival/Arena), NavMesh + raycast LoS FSM bots. |
| `MissionManager`, `MissionBeacon`, `CollectibleShard`, `ObjectiveGate`, `GaragePortalTrigger`, `WorldDistrictDirector`, `MinimapController` | `Missions/`, `World/`, `Map/` | 14 catalog entries with menu and world beacons (see KI-009), conditional `ObjectiveGate`s, shards, in-world garage trigger, lightweight 2D UI minimap (no 2nd camera). |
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
| **Missions** | 14 challenges | P0 | **Automated progression checked** | Manual traversal, game balance and device tests pending. |
| **Graphics/Audio** | Low/Med/High URP Presets, Fog, Procedural Audio | P0 | **COMPLETED AND VERIFIED** (presets) / **IMPLEMENTED BUT NOT FULLY VERIFIED** (audio) | `URP_Renderer.asset` + 3 URP assets verified; `ProceduralAudioBank` compiled; speaker audio check pending. |
| **Platforms** | Windows x64 | P0 | **Desktop clicks verified** | ac898b3. Keyboard verification pending. |
| **Platforms** | Android ARM64 | P0 | **Package verified** | ac898b3. Retest physical taps on 0.9.1. |
| **Input** | Keyboard, mouse, gamepad and touch | P0 | **Device gate open** | See the input incident and Docs/TESTING_GUIDE.md. |
| **Input** | Keyboard, mouse, gamepad and touch | P0 | **Device gate open** | See the input incident and Docs/TESTING_GUIDE.md. |
| **Platforms** | macOS `.app` & iOS Xcode Export | P1 | **BLOCKED** | Build scripts & `PlayerSettings` ready; blocked on lack of Mac + Xcode + Apple Developer signing. |
| **Networking** | Optional Local Wi-Fi Multiplayer | P2 | **DEFERRED** | Intentionally deferred until offline single-player gameplay & QA are finalized; hidden from UI. |

---

## 7. Historical checkpoints through 2026-12-12

### Newer source after the 732d499 players

The foreground visual audit exposed a wall-facing smoke capture and the wrong combat district label. Source now chooses the nearest parked car, guides the player to it before driving objectives and tracks the next gate after entry. The audit uses real vehicle input until it crosses two training gates. The combat minimap uses arena bounds and the Industrial Arena label.

Express Cargo Drop now requires pickup at the Industrial Yard and delivery to the Urban Hub in order. Precision Park requires the vehicle center within 1.5 m of each bay center at up to 1 m/s. Stunt gates require 1.8 m of elevation and at least 7 m/s northward. These rules passed PlayMode checks. The packaged gameplay build predates this follow-up. Retain its smoke artifacts and the 22-test report in `TestResults/gameplay-732d499/` for comparison.

### Grouped player builds from `732d499`

- The Windows ZIP and Android APK in `Builds/Archive/gameplay-732d499/` include both gameplay checkpoints. The source ZIP there is the exact Git snapshot. See `latestPlayerBuild` in PROJECT_STATE.json for SHA256 and sizes.
- The packaged Windows ZIP passed `BuildScripts/Test-WindowsPlayer.ps1` with both mission IDs active, five scene captures, preset changes and a separate smoke profile. Review `TestResults/Smoke-20261212-182209-BD29C06F/` for the measurements, PNGs and log.
- Android passed the automatic APK checks. No physical phone test. Prior players and logs are preserved in `Builds/Archive/`. No active builds remain. Test infrastructure and documentation may have later commits than the binaries.

### Gameplay verification after arena routing (`1e943dd`)

PlayMode now covers progression for all 14 mission IDs via controlled inputs and events. Operation Horizon Relay requires a vehicle at the yard, all four drones, core pickup on foot and a return to the hub. Mission guidance follows the vehicle and the next objective. Garage purchases and saved selections, touch state clearing, and the other two standalone arena modes have targeted tests.

The first physics simulation identified stalled rivals. With the recovery changes, all four Medium rivals crossed every required gate on all three tracks in the latest accelerated run. See `verifiedTests.rivalPlayMode` in PROJECT_STATE.json for simulated finish times. No performance inference should be drawn from accelerated tests. Complete manual route, balance and phone QA separately.

### Arena missions 02–04 and 10–11

`GameManager.EnterChallenge` handles menu and beacon entry. Catalog difficulty and time limits apply. Race missions require a valid finish before the deadline, regardless of placing. The timer starts at GO. Skirmish requires six player defeats of bots. Survival counts three cleared waves. Only the mission payout applies, with the existing 35% replay reward. Standalone activities retain separate payouts. Leaving clears the attempt, and Retry creates a new one.

PlayMode exercised all five menu buttons and five beacon triggers, saved credits, XP, unlocks, completion records, replay, timeout, defeat and exit paths. The tests drive ordered checkpoint callbacks and simulated match events. Full manual races, difficulty tuning and phone testing remain open.

### OpenWorld mission retries (source after v0.2)

Restarting from pause or after timeout now resets the mission timer, progress and gates. Driving objectives require the player to drive and the agility course requires travel on foot. All six shards are available each time Valley Data Shards starts, including those collected in free roam. A saved reward key prevents repeat shard credits, XP and collectible counts. CLI PlayMode tests use a temporary profile.

The three new PlayMode tests use physics triggers in OpenWorld. They cover training, all four driving challenges, the agility course and six shards, including saved completion checks for the driving and agility missions. Programmatic trigger visits do not assess routes, handling or difficulty. Full manual playthroughs and device QA remain open. The archived v0.2 players predate this change. Batch additional gameplay work before the next player builds.

### v0.2 release checkpoint (`7e382a3`)

The release source snapshot is `Builds/Archive/v0.2/ProjectFreedom-Source.zip`.

- **Windows** — `Builds/Archive/v0.2/ProjectFreedom-Windows-x64.zip` (37,241,165 bytes, SHA256 `3031579C64E378AB632CF9C5236A0A4A8A97D4F1910266A8E93320B7707B3DA1`). Reused the audited build. All 182 ZIP entries passed integrity checks. See [recorded timings and memory](Docs/PERFORMANCE_REPORT.md).
- **Android** — `Builds/Archive/v0.2/ProjectFreedom.apk` (33,483,828 bytes, SHA256 `0C75550A096E65A0D073002AEC5CCB99EFB8357D1FC34B27A485F4B11179F88F`). `aapt2` confirmed `com.projectfreedom.game`, ARM64, SDK 25/36, landscape, launcher activity and no INTERNET permission. `apksigner` verified one Android Debug signer using v2. No phone appeared in `adb devices`.
- **Why an Android-only rebuild was necessary** — The APK at `2919947` passed signature checks but still requested INTERNET. Preserved in `Builds/Archive/v0.2/pre-fix-2919947/` with its log and original source snapshot. Use the corrected APK in the parent directory. Keep `useCustomLauncherManifest` enabled and retain `Assets/Plugins/Android/LauncherManifest.xml`.
- **Verification** — `powershell -ExecutionPolicy Bypass -File .\BuildScripts\Test-AndroidApk.ps1` checks an existing APK. Use `-ApkPath` for an archive copy. The check rejected the first APK and accepted the replacement. Future APK builds invoke it automatically.
- **Source** — `Builds/ProjectFreedom-Source.zip` is a tracked-file snapshot. Its ZIP comment contains the commit, with a SHA256 sidecar next to it. No builds, caches or signing keys belong in Git.

---

## 8. COMPLETED WORK — DO NOT REPEAT

- **Environment & Unity 6.3 Migration:** Unity Hub 4.0.3, Unity `6000.3.30f1`, Personal license, VS 2026, Android SDK/NDK/OpenJDK, Windows Mono2x, Android IL2CPP ARM64 are ALL installed and verified. **Do not reinstall or migrate.**
- **Pure-C# Domain Logic & Unit Tests:** `BuildScripts/Run-DomainTests.ps1` passed `7/7` (`DomainUnitTests.cs`).
- **Unity tests** (EditMode XML historical, Domain suite rerun via Roslyn)
  - `TestResults/EditMode-results.xml`: **7/7 Passed** (`0.278s`).
  - `TestResults/PlayMode-results.xml` passed **23/23** in 83.311s with no missing scripts or NullReferenceExceptions in the test log.
  - **Do not re-run these unless you modify C# scripts or scenes.**
- **Preserved `v0.1-alpha` Release Artifacts (`Builds/Archive/v0.1-alpha/`):**
  - `Builds/Archive/v0.1-alpha/ProjectFreedom-Windows-x64.zip` — `37,232,429` bytes (`35.51 MB`), SHA256 `1BD10059E2FD2EB456507AF49D99BFA377842095F8F1CF80F86A1F8DBB1E5281`, `182` entries, standalone smoke-tested (`1280×720`, `99.97 MB` WorkingSet, `0` player log errors, local save written).
  - `Builds/Archive/v0.1-alpha/ProjectFreedom.apk` — `33,431,920` bytes (`31.88 MB`), SHA256 `66D4D6A5C784DA9CB5336F9E9B73AA2456CEA1A9BD141699D5F898EB5BDB4060`, `aapt2` verified (`com.projectfreedom.game`, `arm64-v8a`, `minSdk 25`, `targetSdk 36`, landscape), `apksigner` v2 verified (`1` signer).
  - `Builds/Archive/ProjectFreedom-Source-9e68c7c.zip` — `107,646` bytes (`0.1.0-source`), SHA256 `B5BDB83C287C870EB9A61878187910C32E122588456991BBC8C1C6B1B2A8FA8A`.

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
- **P0 (KI-003, KI-011)** — Android hardware and Windows physical keyboard verification pending on ac898b3.
- **Medium (`KI-006`)** — Windows smoke measurements are recorded. Full interactive play, profiling of racing and combat frame spikes, and a 30-minute soak remain.
- **Info (`KI-005`):** Gyro aim & tilt steering untested on physical mobile sensors (kept off by default; touch fallback works).
- **Info (`KI-002`):** macOS `.app` & iOS `.ipa` blocked on Windows host (no Mac/Xcode).

### Remaining Roadmap
- **P0** — Verify mission completion, retries, rewards and save persistence across all 14 challenges. Finish interactive checks of 3 tracks, 4 race modes, 4 combat modes and Garage.
- **P1:** Group remaining visual, audio balance, gamepad, and gameplay polish improvements together before generating future Windows + Android builds; physical Android APK test (if phone attached), 30-min soak test.
- **P2:** Optional isolated LAN multiplayer (only if offline game is 100% solid).

---

## 12. AI Quota Conservation & Design Decisions

- **Architecture Rationale:** Pure C# `Domain` enables 1-second unit tests via `csc.exe` without booting Unity; programmatic `ProjectFreedomProjectGenerator` keeps scenes/prefabs reproducible in Git; 2D UI `MinimapController` avoids secondary render cameras on Intel Iris Xe; `UnityEngine.UI.Text` avoids TMP Essential Resources modal dialogs in headless CLI runs.
- **Quota Conservation Rules:** Group related gameplay/UI/visual improvements together before running Windows + Android builds (avoid rebuilding both platforms after every minor change), do NOT re-scan unchanged files, do NOT re-run `Setup.ps1` or `Test-Unity.ps1` unless code/assets changed, keep `Library/Bee` and IL2CPP caches intact (never delete `Library/`), monitor long Unity/Gradle builds cleanly instead of polling frequently, and commit/push after every milestone.

---

## NEXT AGENT — START HERE

1. Preserve the alpha archives, gameplay-732d499 and the compilation caches. Do not rebuild unchanged source.
2. P0 remains open. Test 0.9.1 on a physical Windows keyboard and Android touchscreen using Docs/TESTING_GUIDE.md. Triage failures before resuming the roadmap.
3. Resume the driving playthrough, gamepad QA and soak only after input acceptance.
