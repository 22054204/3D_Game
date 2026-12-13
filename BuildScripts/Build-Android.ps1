param(
    [string]$UnityPath = "",
    [switch]$BuildAab,
    [switch]$ReuseScenes
)

$ErrorActionPreference = "Stop"
. (Join-Path $PSScriptRoot "Common.ps1")

$root = Get-ProjectRoot
$version = Get-PinnedUnityVersion -ProjectRoot $root
$unity = Resolve-UnityExecutable -UnityPath $UnityPath -PinnedVersion $version
$log = Join-Path $root "Logs\build-android.log"
$method = if ($BuildAab) { "ProjectFreedom.Editor.ProjectFreedomBuildMethods.BuildAndroidAab" } else { "ProjectFreedom.Editor.ProjectFreedomBuildMethods.BuildAndroidApk" }

$buildArgs = @(
    "-buildTarget", "Android",
    "-executeMethod", $method
)
if ($ReuseScenes) { $buildArgs += "-pf-reuse-scenes" }
Invoke-UnityBatch -UnityExe $unity -ProjectRoot $root -Arguments $buildArgs -LogFile $log

$ext = if ($BuildAab) { "aab" } else { "apk" }
$outFile = Join-Path $root "Builds\Android\ProjectFreedom.$ext"
if (-not (Test-Path $outFile)) {
    throw "Android build output missing: $outFile (see $log)"
}

if (-not $BuildAab) {
    & (Join-Path $PSScriptRoot "Test-AndroidApk.ps1") -UnityPath $unity -ApkPath $outFile
}

$hash = (Get-FileHash $outFile -Algorithm SHA256).Hash
$sizeMb = [math]::Round((Get-Item $outFile).Length / 1MB, 2)
Write-Host "Android build succeeded: $outFile ($sizeMb MB, SHA256: $hash)"
