# Build Guide — Project Freedom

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

## 4. Android ARM64 Build
```powershell
powershell -ExecutionPolicy Bypass -File .\BuildScripts\Build-Android.ps1 -UnityPath "C:\Program Files\Unity\Hub\Editor\6000.3.30f1\Editor\Unity.exe"
# Optional Play Store AAB:
powershell -ExecutionPolicy Bypass -File .\BuildScripts\Build-Android.ps1 -UnityPath "C:\Program Files\Unity\Hub\Editor\6000.3.30f1\Editor\Unity.exe" -BuildAab
```
- **Target:** Native `arm64-v8a`, `minSdkVersion = 25` (Android 7.1+), `targetSdkVersion = 36`, Landscape.
- **Outputs:** `Builds\Android\ProjectFreedom.apk` (test-signed v2 APK, preserved in `Builds\Archive\v0.1-alpha\ProjectFreedom.apk`).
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
