# Build Guide — Project Freedom

## 0.13.1 / Traffic patch verified for Windows and Android

Builds/Archive/v0.13.1 contains ProjectFreedom-Windows-x64.zip, ProjectFreedom.apk, ProjectFreedom-Source.zip, SHA256SUMS.txt, TEST-RESULTS.md, Windows-evidence/index.html, metrics and logs. Player source 72bb7f1. Keep earlier archives including v0.13.0. The migration test runs with pwsh -NoProfile -File BuildScripts/Test-SaveUpgrade.ps1 and local release ZIPs from 0.11.0 through 0.13.1. Builds/ProjectFreedom-Source.zip follows the latest documentation commit.

## 0.13.1 / West Avenue evening parking

Release candidate for 0.13.1 with the two related street changes grouped. 0.13.0 archives remain untouched.

## 0.13.0 / Southbound lane fix after packaging

Keep the a4af7b8 matched source ZIP with the 0.13.0 players. Use the latest main source for the lane fix.

## 0.13.0 / Windows and Android city preview

Builds/Archive/v0.13.0 contains ProjectFreedom-Windows-x64.zip, ProjectFreedom.apk, ProjectFreedom-Source.zip, SHA256SUMS.txt, TEST-RESULTS.md, Windows-evidence/index.html, metrics and logs. Player source a4af7b8. Preserve earlier versions including Builds/Archive/v0.12.0. Use pwsh -NoProfile -File BuildScripts/Test-SaveUpgrade.ps1 with all three local release ZIPs for the field migration check.

## 0.13.0 / Packaged city verified on Windows

Source ZIP comment a4af7b8068fed37a2b4f1f8b123f7f08f0da26b0 matches the player. Android build started on the same source. Windows original test output is TestResults/Smoke-20261215-080306-1C876848.

## 0.13.0 / Waterfront, weather and lighting

0.13.0 code 6 ready for grouped packaging with existing scenes. Backups of previous source ZIP and unpacked Windows directory at Builds/Archive/before-city-65fb8a0.

## 0.13.0 / Valley Patrol and alerts

Use the next grouped build for city and lighting integration. No separate police package.

## 0.13.0 / Plaza signals and street routines

Source checkpoint only. Keep 0.12.0 available until the new integrated build passes.

## 0.13.0 / Traffic contact physics and adaptive lesson

Group the street and police features before packaging 0.13.0 code 6. Retain the 0.12.0 archives.

## 0.12.0 / Windows and Android preview verified

Builds/Archive/v0.12.0 contains ProjectFreedom-Windows-x64.zip, ProjectFreedom.apk, the exact ProjectFreedom-Source.zip from 8f95afc, SHA256SUMS.txt, diagnostics and the gallery. Both builds reused scenes. The top-level source ZIP also includes later documentation. Keep the existing installation for device update testing and retain the old package and saves if the upgrade is rejected.

## 0.12.0 / Windows player verified

Use Builds/Archive/v0.12.0/ProjectFreedom-Windows-x64.zip and ProjectFreedom-Source.zip at 8f95afc. Android packaging initiated from that same commit.

## 0.12.0 / Touch controls and display preferences

0.12.0 packaged tests require the new street audit and a separate output folder. Prior source ZIP and unpacked Windows files preserved at Builds/Archive/before-night-9a7c900.

## 0.12.0 / Street impacts and mission signs

0.12.0 source only. Retain 0.11.0 until both packages are ready. No scene regeneration needed.

## 0.11.0 / Offline test release / 14 December 2026

Unity 6000.3.30f1 built both 0.11.0 players using -ReuseScenes from 4d00e176f80c1cc4f0a4ce919a060494d11c8a8e. The source ZIP comment matches REVISION.txt. All three archives passed CRC and music credit checks. The release directory is Builds/Archive/v0.11.0/. Keep it intact along with the older builds. Extract the entire Windows ZIP and launch ProjectFreedom.exe. On Android 7.1+ ARM64 open ProjectFreedom.apk and choose Update. If the upgrade fails, keep the previous installation and save in place. See PLAYING_0.11.md.

| File | Bytes | SHA256 |
| --- | ---: | --- |
| ProjectFreedom-Windows-x64.zip | 53,508,922 | 49CA88AF8665CFE358BC0A58220C6E36DBEF3947E1E48361A86F96B1BB6CAAFC |
| ProjectFreedom.apk | 49,571,329 | 9D593F781B046A6ED7549AE7E1421440774F54E2562756FCFDFACDBBC1250747 |
| ProjectFreedom-Source.zip | 26,053,267 | DDC440B56523F1A0938456A46B404DD1ECB016BF561ADE0A442ABADFE667AFF0 |

APK inspection confirmed com.projectfreedom.game 0.11.0 (4), min API 25, target 36, landscape, IL2CPP arm64-v8a only, no INTERNET permission, v2 debug signature and the same certificate SHA256 as 0.10.0. See package-Android.txt, packages.json, SHA256SUMS.txt and the two build logs.

## 0.11.0 / Windows review and trim corrections

Preserved the complete initial 0.11.0 review at Builds/Archive/apex-review-f056369. Android has not been built for the review version.

## 0.11.0 / Club 17 and valley economy

Version 0.11.0, Android code 4. Runtime-generated original art, no new external assets. Build with -ReuseScenes and store the pair in Builds/Archive/v0.11.0. The packaged audit now checks 18 vehicles, a 180 CR purchase, plaza delivery and 75 CR from a city token in its isolated profile.

## 0.11.0 / Driving and street contact

Runtime additions preserve existing generated scenes. The current packaged pair remains 0.10.0. Use -ReuseScenes for the next batch.

## 0.10.0 / Source after release / combat movement

Play the archived 19cb87f release in Builds/Archive/v0.10.0. Its Windows ZIP, Android APK and matching source are frozen. Builds/ProjectFreedom-Source.zip tracks the newer development source. Its ZIP comment and adjacent .sha256 identify the checkpoint. Use git log -1 for current HEAD. No second package build for this follow-up.

## 0.10.0 / Source after release / beacon previews and race turns

The packaged pair stays at 19cb87f. Use the latest git source for beacon previews, separators and the shared lap rule. Bundle these with further gameplay changes before the next release.

## 0.10.0 / Archived offline test release, 14 December 2026

The local test release is in Builds/Archive/v0.10.0/ from Unity 6000.3.30f1 with -ReuseScenes. REVISION.txt and the source ZIP comment identify 19cb87fc2e0b8f8fa39198a872030520e3f0fe9a. Preserve this directory. Extract the entire Windows ZIP and open ProjectFreedom.exe. On Android 7.1+ ARM64, open the APK and choose Update over 0.9.1. Keep the installed copy if the phone rejects the update. See PLAYING_0.10.md.

| Artifact | Bytes | SHA256 |
| --- | ---: | --- |
| ProjectFreedom-Windows-x64.zip | 53,499,031 | DEF4DFEFE810F0A398B3432F03AC22020BE6399A90FC21408588691CFBF4FDAA |
| ProjectFreedom.apk | 49,544,557 | 7B5B1648AF01072D1BEF3A32F83BB6759231B196A071E4939F5C21F7A4152539 |
| ProjectFreedom-Source.zip | 26,019,670 | 86219AA199D7B1DCD879622DDECE52180132A34811F72D9CD90F1EACAE1A18AF |

All three archives passed ZIP integrity checks and include the music attribution. APK inspection verified com.projectfreedom.game 0.10.0 (3), minimum API 25, target 36, ARM64 IL2CPP, v2 debug signature matching 0.9.1 and no INTERNET permission. See package-Android.txt. ADB listed no hardware.

## 0.10.0 / Player review fixes

Keep Builds/Archive/horizon-0.10.0 as the 064320c Windows review candidate. Use Builds/Archive/v0.10.0 for the revised player pair. Preserve prior saves and builds.

## 0.10.0 / Integrated valley and driving lesson

Use BuildScripts/Build-Windows.ps1 and Build-Android.ps1 with -ReuseScenes and Hub running. Runtime generation preserves the existing six scenes. 0.9.1 ZIP and APK hashes matched their archive before rebuild.

## 0.10.0 / Character and vehicle checkpoint

Keep generated scenes and reuse Unity caches. Runtime visual components are attached to the existing controllers. Packages still at 0.9.1.

## 0.10.0 / Audio and grid checkpoint

0.10.0 (3) in development from 34e517c. Previous playable packages remain in Builds/Archive/ui-input-fix. Keep the generated scenes. Include Resources/Score and StreamingAssets/MusicCredits.txt in both players.

## 1. Prerequisites
- **Unity Hub** (`4.0.3` MSIX) — **must be running** before CLI `-batchmode` builds so `Unity.Licensing.Client` serves `UnityEntitlementLicense.xml`.
- **Unity 6.3 LTS Editor** (`6000.3.30f1` pinned in `ProjectSettings/ProjectVersion.txt`).
- **Installed Modules:**
  - **Windows Build Support** (`Mono2x` backend configured on `Standalone` so Windows builds succeed cleanly even without Windows 10/11 Kits SDK headers).
  - **Android Build Support** (Unity Hub Android SDK 36 / NDK / OpenJDK 17, `IL2CPP`, `arm64-v8a`, `minSdkVersion = 25`).
  - **macOS & iOS Build Support** (for Mac/Xcode builds on macOS hardware).

## 2. Generate Scenes, Prefabs & Settings
```powershell
powershell -ExecutionPolicy Bypass -File .\BuildScripts\Setup.ps1 -UnityPath "C:\Program Files\Unity\Hub\Editor\6000.3.30f1\Editor\Unity.exe"
```

## 3. Windows x64 Build
```powershell
powershell -ExecutionPolicy Bypass -File .\BuildScripts\Build-Windows.ps1 -UnityPath "C:\Program Files\Unity\Hub\Editor\6000.3.30f1\Editor\Unity.exe"
```
- **Output Directory:** `Builds\Windows\` (`ProjectFreedom.exe`, `ProjectFreedom_Data\`, `UnityPlayer.dll`, `MonoBleedingEdge\`, `D3D12\`).
- **Packaged Archive:** `Builds\ProjectFreedom-Windows-x64.zip` (preserved alpha in `Builds\Archive\v0.1-alpha\ProjectFreedom-Windows-x64.zip`).
- **Distribution:** Extract the entire ZIP folder before running `ProjectFreedom.exe`.

To test a local ZIP from gameplay snapshot `732d499` or later, use the command below. Keep the game window focused. The script extracts the ZIP under TestResults and checks five scene samples, nonblank captures, two challenge IDs, preset switching, an isolated save and player log errors.

```powershell
powershell -ExecutionPolicy Bypass -File .\BuildScripts\Test-WindowsPlayer.ps1 -ZipPath .\Builds\ProjectFreedom-Windows-x64.zip
```

## 4. Android ARM64 Build
```powershell
powershell -ExecutionPolicy Bypass -File .\BuildScripts\Build-Android.ps1 -UnityPath "C:\Program Files\Unity\Hub\Editor\6000.3.30f1\Editor\Unity.exe"
# Optional Play Store AAB:
powershell -ExecutionPolicy Bypass -File .\BuildScripts\Build-Android.ps1 -UnityPath "C:\Program Files\Unity\Hub\Editor\6000.3.30f1\Editor\Unity.exe" -BuildAab
```
- **Target:** Native `arm64-v8a`, `minSdkVersion = 25` (Android 7.1+), `targetSdkVersion = 36`, Landscape.
- **Output** — `Builds\Android\ProjectFreedom.apk` uses a debug certificate for local testing.
- **Offline packaging** — Keep the custom launcher manifest enabled in Player Settings. `Assets/Plugins/Android/LauncherManifest.xml` removes the INTERNET permission contributed by the generated library. Removing the UnityWebRequest module alone left it in the first v0.2 APK.
- **APK verification** — `Build-Android.ps1` runs the following check after APK builds. It uses the editor's bundled Build Tools 36.0.0 and OpenJDK to inspect the final permissions, package, SDK levels, ABI, launcher, orientation and v2 signature. AABs require separate validation.
  ```powershell
  powershell -ExecutionPolicy Bypass -File .\BuildScripts\Test-AndroidApk.ps1 -ApkPath .\Builds\Android\ProjectFreedom.apk
  ```
- **Install via ADB:**
  ```powershell
  & "C:\Program Files\Unity\Hub\Editor\6000.3.30f1\Editor\Data\PlaybackEngines\AndroidPlayer\SDK\platform-tools\adb.exe" install -r .\Builds\Android\ProjectFreedom.apk
  ```
- **Production Signing:** Configure a release `.keystore` locally in Unity Publishing Settings; never commit `.keystore` or passwords to Git.

## 5. macOS & iOS (Requires macOS + Xcode)
```bash
chmod +x BuildScripts/*.sh
./BuildScripts/setup.sh
./BuildScripts/build-macos.sh
./BuildScripts/build-ios.sh
```
- **macOS:** Generates `Builds/macOS/ProjectFreedom.app` and `Builds/ProjectFreedom-macOS.zip`. Public distribution requires Apple Developer ID signing + notarization.
- **iOS:** Exports `Builds/iOS/XcodeProject/`. Open `Unity-iPhone.xcodeproj` in Xcode on a Mac, configure Team/Provisioning Profile, and deploy to device.
