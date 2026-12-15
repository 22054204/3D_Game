# Known Issues & Blockers

## 0.13.1 / Traffic patch verified for Windows and Android

Phase 2 traffic can queue behind a prolonged obstruction. Test alternate paths and patrol return after off-road pursuits. Two evening parking schedules are active. Pedestrian incident reactions, district variety, greenery, advanced weather, reflections and swimming remain incomplete. Night visibility on dim displays needs review. Sustained physical keyboard driving and on-device Android upgrade, touch, cutouts, heat and frame pacing are unverified. Unity editor shutdown has logged temporary allocator warnings. No matching errors were found in the packaged Windows log.

## 0.13.1 / West Avenue evening parking

No general overtaking or traffic rerouting yet. Two fixed routes use scheduled parking. See earlier device limitations.

## 0.13.0 / Southbound lane fix after packaging

The 0.13.0 ZIP and APK can still exhibit a southbound queue. The lane fix is committed after packaging. The canal is shallow and uses a sky tint for reflection. No swimming or dynamic reflection camera. Time and weather are local to the valley. The cycle includes clear and rain, with selectable fog. Snowfall, thunderstorms, seasons, adaptive traffic density, advanced overtaking and multi-district routing remain open. No phone attached via ADB.

## 0.13.0 / Windows and Android city preview

The canal is shallow and uses a sky tint for reflection. No swimming or dynamic reflection camera. Time and weather are local to the valley. The cycle includes clear and rain, with selectable fog. Snowfall, thunderstorms, seasons, adaptive traffic density, advanced overtaking and multi-district routing remain open. No phone attached via ADB. Real keyboard, touch, device upgrade, temperature and sustained performance remain unverified. Patrol units use local steering and can be delayed by off-road obstacles. The officer stays on foot near the post. Smoke tests used scripted placement and brief sampling. Unity logged ALLOC_TEMP_MAIN on editor shutdown during packaging, absent from the Windows player log.

## 0.13.0 / Packaged city verified on Windows

The canal is shallow and uses a sky tint for reflection. No swimming or dynamic reflection camera. Time and weather are local to the valley. The cycle includes clear and rain, with selectable fog. Snowfall, thunderstorms, seasons, adaptive traffic density, advanced overtaking and multi-district routing remain open. No phone attached via ADB. Real keyboard, touch, device upgrade, temperature and sustained performance remain unverified. Patrol units use local steering and can be delayed by off-road obstacles. The officer stays on foot near the post. Smoke tests used scripted placement and brief sampling. Unity logged ALLOC_TEMP_MAIN on editor shutdown during packaging, absent from the Windows player log.

## 0.13.0 / Waterfront, weather and lighting

The canal is shallow and uses a sky tint for reflection. No swimming or dynamic reflection camera. Time and weather are local to the valley. The cycle includes clear and rain, with selectable fog. Snowfall, thunderstorms, seasons, adaptive traffic density, advanced overtaking and multi-district routing remain open. No phone attached via ADB.

## 0.13.0 / Valley Patrol and alerts

The patrol uses local steering. Complex off-road obstacles can still slow pursuit. The post officer walks a beat. There is no on-foot pursuit. Wanted state lasts only for the open-world scene.

## 0.13.0 / Plaza signals and street routines

No automatic overtaking or traffic density by time of day yet. Crowded intersections and prolonged traffic jams need further trials.

## 0.13.0 / Traffic contact physics and adaptive lesson

Automatic steering and short scripted impacts need longer road tests. Physical device acceptance stays open. 0.12.0 is the latest packaged version.

## 0.12.0 / Windows and Android preview verified

No device was listed by ADB. Android install-over, controls, immersive mode, safe areas, thermal performance and a full 0.11.0 save upgrade remain unverified. Windows ran in a scripted window. Physical held keys, Alt+Enter, monitor modes and sustained touch driving still need hands-on testing. Unity reported ALLOC_TEMP_MAIN on editor shutdown for both builds, absent in the Windows player log. Headlight spill on pale pavement, context hints for mirrored and remapped controls and multi-car collision handling need another pass. Damage and fallen scenery reset on scene reload. Only four movement keys can be rebound.

## 0.12.0 / Windows player verified

Windows editor shutdown logged an ALLOC_TEMP_MAIN stack allocator warning. No such message was present in the Windows player log. Headlight spill is bright on pale pavements and the lesson still names Gas where the HUD shows chevrons. Physical keyboard and device checks remain open.

## 0.12.0 / Touch controls and display preferences

Only the four driving movement keys are rebindable. No mounted actions are defined for the current cars. Physical sustained input, Alt+Enter, display changes, notch and system bar behavior need device testing. ADB listed no devices.

## 0.12.0 / Street impacts and mission signs

Wear and scenery reset with each scene. Spill is an inexpensive ground effect. Physical input and vehicle pileups still need testing. Use L for lights and hold F while stopped for repair.

## 0.11.0 / Offline test release / 14 December 2026

ADB listed no attached devices. Actual Android update, touch, sustained performance and heat are unverified. A held W was simulated in PlayMode. Verify on a physical keyboard. Both build logs reported a temporary allocator warning at Unity editor exit after successful builds. No corresponding exception appeared in the Windows player log. Visitors wait if blocked. Commuters may stop near obstructions and use short routes. Cars and people use stylized meshes and simplified collisions. The 0.11.0 test package uses a debug signature.

## 0.11.0 / Windows review and trim corrections

Use the revised build after review. The earlier Windows-only candidate has mirrored lettering and a pickup brace gap.

## 0.11.0 / Club 17 and valley economy

Art and animations are procedural. District cars are loaners. Paint, outfit and equipment buttons spend the displayed price immediately. Hardware touch and sustained physical keyboard testing remain pending.

## 0.11.0 / Driving and street contact

The kinematic visitors step clear when space permits and stop the car as a fallback. Commuters yield and may wait for their loop to clear. Scene props reset on re-entry.

## 0.10.0 / Source after release / combat movement

The latest source contains unshipped bot, beacon, menu and race fixes. One measured sidestep is covered. Crowded patrol routes, difficulty balance and sustained physical Android play need assessment. See the release entry for the immutable 0.10.0 limitations.

## 0.10.0 / Source after release / beacon previews and race turns

The separator fix, beacon previews and revised turns are source changes after 19cb87f. The archived pair is unchanged. Physical input coverage remains open.

## 0.10.0 / Archived offline test release, 14 December 2026

The packaged Challenges and Credits menus contain two misencoded separators. A short Windows input injection could not verify sustained walking. Test a held W and the mobile overlay stick on hardware. Verify Android update, save migration, audio, simultaneous gestures, safe area, heat and frame times on a physical phone. Both Unity build logs reported a temporary allocator warning at editor shutdown after successful builds. No corresponding runtime exception was observed in Windows. The scenery, traffic and character motion are stylized and procedural. Ambient vehicles follow decorative paths.

## 0.10.0 / Player review fixes

The 064320c audit started the training mission in place after the desert walk and only cleared 2/4. A normal hub launch passed all four. The audit now returns through the menu. The first Windows build log ended with a temporary allocator warning at Editor shutdown. Check separately for runtime errors.

## 0.10.0 / Integrated valley and driving lesson

Additional scenery and traffic are decorative. Original mission triggers, navigation and physics are retained. Physical Android testing still requires a device.

## 0.10.0 / Character and vehicle checkpoint

Models are stylized. Inspect lighting, contacts, sightlines, garage and HUD on actual players.

## 0.10.0 / Audio and grid checkpoint

Input guard retained. Idle-car regression moved from 99.03 m with three contacts to 0.00 m with zero in six seconds. Touch ammo overlap, integrated play and hardware checks still pending.

| ID | Severity | Component | Description | Status / Workaround |
|---|---|---|---|---|
| KI-011 | Hardware QA | Native input | 0.9.1 restored native input. Windows 0.10.0 mouse and overlay buttons responded. | Confirm sustained hardware keyboard input and Android gestures. |
| KI-012 | Fixed in 0.10.0 | Touch overlay | Moved stats clear of Jump. PlayMode checks their bounds. | Check phone safe areas. |
| KI-013 | Fixed in 0.10.0 | Circuit | Separated grid lanes. The stationary car held position with no rival contact in the measured start. | Keep the grid regression. |
| KI-001 | **Resolved** | Environment / Toolchain | Unity `6000.3.30f1`, Windows Build Support, Android Build Support (SDK/NDK/OpenJDK), and Visual Studio 2026 are installed and verified. | Keep Unity Hub running before invoking CLI `-batchmode` commands so the MSIX licensing client serves `UnityEntitlementLicense.xml` (`exit code 198` occurs if Hub is closed). |
| KI-002 | **Blocker** | macOS / iOS Builds | Current host is Windows 11 x64. Compiling/signing macOS `.app` notarization or iOS `.ipa` requires a Mac with Xcode and Apple Developer provisioning. | `BuildScripts/build-macos.sh`, `BuildScripts/build-ios.sh`, and compatible `PlayerSettings` are provided for Mac execution; macOS/iOS runtime remains unverified. |
| KI-003 | Hardware QA | Android runtime | Legacy input failure in 732d499. New native input selected in 0.9.1 and 0.10.0. | Verify the 0.10.0 update on a phone. See KI-011. |
| KI-004 | Resolved | Android permissions | The custom launcher manifest removes INTERNET. | Always check the final APK. Earlier builds predate the input fix. |
| KI-005 | Unverified | Sensors | Optional gyro and tilt default to off. | Check separately on a supported device. |
| KI-006 | Medium | Performance and playthrough | The 14 challenge progression paths have automated coverage. Scripted events cannot assess difficulty or sustained performance. | Profile full races and a 30-minute soak. See [performance report](Docs/PERFORMANCE_REPORT.md). |
| KI-007 | **Deferred (P2)** | Local Wi-Fi LAN Multiplayer | Secondary LAN multiplayer is deferred until offline single-player QA & v0.2 release pass complete. | Intentionally hidden from Main Menu UI. |
| KI-008 | Resolved | Mission retries | v0.2 left gates and shards disabled on restart. | Fixed in `732d499`. PlayMode covered free-roam pickups and replay. |
| KI-009 | Resolved | Arena missions | The two entry paths disagreed and completion credit was missing. | Fixed in `1e943dd`, packaged with `732d499`. Tested 10 entry paths, payout, replay, failure and isolation. |
| KI-010 | Fixed in source | Smoke route and map | In the 732d499 build, the OpenWorld audit can stop against a wall and the arena map says Recreational Hub. | PlayMode now drives the hub sedan through two training gates and checks the arena label. Recheck the next grouped standalone capture. |
