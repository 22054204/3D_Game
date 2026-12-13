param(
    [string]$UnityPath = "",
    [switch]$ReuseScenes
)

$ErrorActionPreference = "Stop"
. (Join-Path $PSScriptRoot "Common.ps1")

$root = Get-ProjectRoot
$version = Get-PinnedUnityVersion -ProjectRoot $root
$unity = Resolve-UnityExecutable -UnityPath $UnityPath -PinnedVersion $version
$log = Join-Path $root "Logs\build-windows.log"

$buildArgs = @(
    "-buildTarget", "Win64",
    "-executeMethod", "ProjectFreedom.Editor.ProjectFreedomBuildMethods.BuildWindows64"
)
if ($ReuseScenes) { $buildArgs += "-pf-reuse-scenes" }
Invoke-UnityBatch -UnityExe $unity -ProjectRoot $root -Arguments $buildArgs -LogFile $log

$exePath = Join-Path $root "Builds\Windows\ProjectFreedom.exe"
$dataPath = Join-Path $root "Builds\Windows\ProjectFreedom_Data"
if (-not (Test-Path $exePath) -or -not (Test-Path $dataPath)) {
    throw "Windows build output incomplete. Expected $exePath and $dataPath"
}

$zipPath = Join-Path $root "Builds\ProjectFreedom-Windows-x64.zip"
if (Test-Path $zipPath) { Remove-Item $zipPath -Force }
Compress-Archive -Path (Join-Path $root "Builds\Windows\*") -DestinationPath $zipPath

$hash = (Get-FileHash $zipPath -Algorithm SHA256).Hash
$sizeMb = [math]::Round((Get-Item $zipPath).Length / 1MB, 2)
Write-Host "Windows build packaged: $zipPath ($sizeMb MB, SHA256: $hash)"
