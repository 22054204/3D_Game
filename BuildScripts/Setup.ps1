param(
    [string]$UnityPath = ""
)

$ErrorActionPreference = "Stop"
. (Join-Path $PSScriptRoot "Common.ps1")

$root = Get-ProjectRoot
$version = Get-PinnedUnityVersion -ProjectRoot $root
$unity = Resolve-UnityExecutable -UnityPath $UnityPath -PinnedVersion $version
$log = Join-Path $root "Logs\setup.log"

Invoke-UnityBatch -UnityExe $unity -ProjectRoot $root -Arguments @(
    "-executeMethod", "ProjectFreedom.Editor.ProjectFreedomProjectGenerator.GenerateAllFromBatchmode"
) -LogFile $log

Write-Host "Project setup & generation completed successfully."
