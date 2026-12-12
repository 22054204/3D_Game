param(
    [string]$ApkPath = "",
    [string]$UnityPath = ""
)

$ErrorActionPreference = "Stop"
. (Join-Path $PSScriptRoot "Common.ps1")

$root = Get-ProjectRoot
if (-not $ApkPath) { $ApkPath = Join-Path $root "Builds\Android\ProjectFreedom.apk" }
$apk = (Resolve-Path -LiteralPath $ApkPath).Path
$unity = Resolve-UnityExecutable -UnityPath $UnityPath -PinnedVersion (Get-PinnedUnityVersion $root)
$android = Join-Path (Split-Path $unity) "Data\PlaybackEngines\AndroidPlayer"
$tools = Join-Path $android "SDK\build-tools\36.0.0"
$aapt = Join-Path $tools "aapt2.exe"

# Check the packaged result. Unity and Gradle can add permissions at merge time.
$permissions = & $aapt dump permissions $apk
if ($LASTEXITCODE -ne 0) { throw "Cannot read APK permissions: $apk" }
if ($permissions -match 'android\.permission\.INTERNET\b') {
    throw "Offline APK requests android.permission.INTERNET: $apk"
}

$badging = & $aapt dump badging $apk
if ($LASTEXITCODE -ne 0) { throw "Cannot read APK badging: $apk" }
foreach ($expected in @(
    "^package: name='com\.projectfreedom\.game'",
    "^minSdkVersion:'25'$",
    "^targetSdkVersion:'36'$",
    "^native-code: 'arm64-v8a'$",
    "uses-feature: name='android\.hardware\.screen\.landscape'",
    "^launchable-activity:"
)) {
    if (-not ($badging -match $expected)) { throw "APK badging missing expected pattern: $expected" }
}

$previousJavaHome = $env:JAVA_HOME
try {
    $env:JAVA_HOME = Join-Path $android "OpenJDK"
    $signature = & (Join-Path $tools "apksigner.bat") verify --verbose --print-certs $apk
    if ($LASTEXITCODE -ne 0 -or -not ($signature -match '^Verified using v2 scheme .*: true$')) {
        throw "APK v2 signature verification failed: $apk"
    }
} finally {
    $env:JAVA_HOME = $previousJavaHome
}

$permissions
$badging | Where-Object { $_ -match '^(package:|minSdkVersion:|targetSdkVersion:|native-code:|launchable-activity:)' }
$signature | Where-Object { $_ -match '^Verified using v2 |^Number of signers:|certificate (DN|SHA-256 digest):' }
Write-Host "Offline ARM64 APK verified. SHA256: $((Get-FileHash -LiteralPath $apk).Hash)"
