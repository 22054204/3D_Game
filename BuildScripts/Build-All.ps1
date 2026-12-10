param(
    [string]$UnityPath = "",
    [switch]$IncludeAndroid,
    [switch]$SkipTests
)

$ErrorActionPreference = "Stop"
& (Join-Path $PSScriptRoot "Setup.ps1") -UnityPath $UnityPath
if (-not $SkipTests) {
    & (Join-Path $PSScriptRoot "Test-Unity.ps1") -UnityPath $UnityPath -Mode All
}
& (Join-Path $PSScriptRoot "Build-Windows.ps1") -UnityPath $UnityPath
if ($IncludeAndroid) {
    & (Join-Path $PSScriptRoot "Build-Android.ps1") -UnityPath $UnityPath
}
Write-Host "Build-All pipeline finished."
