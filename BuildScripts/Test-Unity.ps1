param(
    [string]$UnityPath = "",
    [ValidateSet("All", "EditMode", "PlayMode")]
    [string]$Mode = "All"
)

$ErrorActionPreference = "Stop"
. (Join-Path $PSScriptRoot "Common.ps1")

$root = Get-ProjectRoot
$version = Get-PinnedUnityVersion -ProjectRoot $root
$unity = Resolve-UnityExecutable -UnityPath $UnityPath -PinnedVersion $version
$resultsDir = Join-Path $root "TestResults"
if (-not (Test-Path $resultsDir)) { New-Item -ItemType Directory -Force -Path $resultsDir | Out-Null }

function Run-Suite([string]$Platform) {
    $xml = Join-Path $resultsDir "$Platform-results.xml"
    $log = Join-Path $root "Logs\test-$Platform.log"
    $allArgs = @("-batchmode", "-projectPath", $root, "-runTests", "-testPlatform", $Platform, "-testResults", $xml, "-logFile", $log)
    Write-Host "Running Unity $Platform tests..."
    $proc = Start-Process -FilePath $unity -ArgumentList $allArgs -Wait -PassThru -NoNewWindow
    if (-not (Test-Path $xml)) {
        throw "Test results XML missing: $xml (check $log)"
    }
    if ($proc.ExitCode -ne 0) {
        throw "Unity $Platform tests failed with exit code $($proc.ExitCode). See $xml and $log"
    }
    Write-Host "$Platform tests passed. Results: $xml"
}

if ($Mode -eq "All" -or $Mode -eq "EditMode") { Run-Suite "EditMode" }
if ($Mode -eq "All" -or $Mode -eq "PlayMode") { Run-Suite "PlayMode" }
