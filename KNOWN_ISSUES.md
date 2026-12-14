# Known Issues & Blockers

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
| KI-011 | **P0 release blocker** | Native input | 732d499 ignored clicks and taps. 0.9.1 accepted Windows clicks. Desktop key injection did not verify movement or Escape. | Manually verify physical keyboard and Android taps. Use middle click for Pause. See Docs/TESTING_GUIDE.md. |
| KI-012 | Minor | Touch overlay | Stats text appeared behind Jump in Windows preview. Jump responded. | Recheck readability at phone resolution. |
| KI-013 | QA | Circuit | An idle car moved down the track with rivals behind it. | Check launch contact and throttle on hardware. |
| KI-001 | **Resolved** | Environment / Toolchain | Unity `6000.3.30f1`, Windows Build Support, Android Build Support (SDK/NDK/OpenJDK), and Visual Studio 2026 are installed and verified. | Keep Unity Hub running before invoking CLI `-batchmode` commands so the MSIX licensing client serves `UnityEntitlementLicense.xml` (`exit code 198` occurs if Hub is closed). |
| KI-002 | **Blocker** | macOS / iOS Builds | Current host is Windows 11 x64. Compiling/signing macOS `.app` notarization or iOS `.ipa` requires a Mac with Xcode and Apple Developer provisioning. | `BuildScripts/build-macos.sh`, `BuildScripts/build-ios.sh`, and compatible `PlayerSettings` are provided for Mac execution; macOS/iOS runtime remains unverified. |
| KI-003 | P0 | Android runtime | The owner confirmed 732d499 ignores taps. | Retest the corrected build on hardware. See KI-011. |
| KI-004 | Resolved | Android permissions | The custom launcher manifest removes INTERNET. | Always check the final APK. Earlier builds predate the input fix. |
| KI-005 | Unverified | Sensors | Optional gyro and tilt default to off. | Check separately on a supported device. |
| KI-006 | Medium | Performance and playthrough | The 14 challenge progression paths have automated coverage. Scripted events cannot assess difficulty or sustained performance. | Profile full races and a 30-minute soak. See [performance report](Docs/PERFORMANCE_REPORT.md). |
| KI-007 | **Deferred (P2)** | Local Wi-Fi LAN Multiplayer | Secondary LAN multiplayer is deferred until offline single-player QA & v0.2 release pass complete. | Intentionally hidden from Main Menu UI. |
| KI-008 | Resolved | Mission retries | v0.2 left gates and shards disabled on restart. | Fixed in `732d499`. PlayMode covered free-roam pickups and replay. |
| KI-009 | Resolved | Arena missions | The two entry paths disagreed and completion credit was missing. | Fixed in `1e943dd`, packaged with `732d499`. Tested 10 entry paths, payout, replay, failure and isolation. |
| KI-010 | Fixed in source | Smoke route and map | In the 732d499 build, the OpenWorld audit can stop against a wall and the arena map says Recreational Hub. | PlayMode now drives the hub sedan through two training gates and checks the arena label. Recheck the next grouped standalone capture. |
