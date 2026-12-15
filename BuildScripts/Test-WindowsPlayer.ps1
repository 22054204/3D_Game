param(
    [string]$ZipPath = ""
)

$ErrorActionPreference = "Stop"
. (Join-Path $PSScriptRoot "Common.ps1")
$root = Get-ProjectRoot
if (-not $ZipPath) { $ZipPath = Join-Path $root "Builds\ProjectFreedom-Windows-x64.zip" }
$zip = (Resolve-Path -LiteralPath $ZipPath).Path
$hash = (Get-FileHash -LiteralPath $zip -Algorithm SHA256).Hash
$stamp = Get-Date -Format "yyyyMMdd-HHmmss"
$out = Join-Path $root "TestResults\Smoke-$stamp-$($hash.Substring(0,8))"
$player = Join-Path $out "Player"
$log = Join-Path $out "player.log"
$metrics = Join-Path $out "smoke_metrics.txt"

# Run the shipped files together in a fresh directory, preserving previous reports.
New-Item -ItemType Directory -Path $out | Out-Null
Write-Host "Testing Windows ZIP $hash in $out"
Set-Content -LiteralPath (Join-Path $out "source.sha256") -Value $hash -Encoding ASCII
Add-Type -AssemblyName System.IO.Compression.FileSystem
[System.IO.Compression.ZipFile]::ExtractToDirectory($zip, $player)
$exe = Join-Path $player "ProjectFreedom.exe"
# This is a foreground gameplay preview. Unity pauses when hidden and batch mode
# can write black screenshots even when the scene transitions succeed.
$arguments = @("-screen-fullscreen", "0", "-screen-width", "1280", "-screen-height", "720",
    "-force-d3d11", "-logFile", ('"{0}"' -f $log), "-pf-smoke-audit", ('"{0}"' -f $out))
Write-Host "Keep the game window in focus during the five-scene preview."
$proc = Start-Process -FilePath $exe -WorkingDirectory $player -ArgumentList $arguments -PassThru
if (-not $proc.WaitForExit(300000)) {
    $proc.Kill()
    throw "Smoke player timed out. See $log"
}
if ($proc.ExitCode -ne 0) { throw "Player exited with $($proc.ExitCode). See $log" }

$report = Get-Content -LiteralPath $metrics
$report
# A partial route can hide a blocked road or a missing reward.
$training = @($report -match "^TrainingGates=")
if ($training.Count -ne 1 -or $training[0] -ne "TrainingGates=4" -or $report -notcontains "Tutorial=Completed Saved=True") {
    throw "Tutorial driver missed the training route. See $metrics"
}
Add-Type -AssemblyName System.Drawing
foreach ($scene in @("MainMenu", "OpenWorld", "RacingArena", "CombatArena", "Garage")) {
    $row = @($report -match "^Scene=$scene \| AvgFPS=[1-9]")
    $png = Join-Path $out "$scene.png"
    if ($row.Count -ne 1 -or -not (Test-Path -LiteralPath $png) -or (Get-Item -LiteralPath $png).Length -eq 0) {
        throw "Expected one measured sample and screenshot for $scene in $out"
    }
    $bitmap = [System.Drawing.Bitmap]::FromFile($png)
    try {
        $colors = [System.Collections.Generic.HashSet[int]]::new()
        for ($y = 0; $y -lt $bitmap.Height; $y += 37) {
            for ($x = 0; $x -lt $bitmap.Width; $x += 37) {
                [void]$colors.Add($bitmap.GetPixel($x, $y).ToArgb())
            }
        }
        if ($colors.Count -lt 8) { throw "Blank or incomplete capture for $scene in $out" }
    } finally {
        $bitmap.Dispose()
    }
}
foreach ($entry in @("Circuit=mis_02_city_circuit Status=Active", "Survival=mis_11_robot_survival Status=Active",
    "PresetSwitch(Low) -> QualityLevel=0", "PresetSwitch(Medium) -> QualityLevel=1",
    "PresetSwitch(High) -> QualityLevel=2", "SaveExists=True",
    "Shop=18 Selected=veh_finch Spent=180", "Delivery=veh_finch", "RoadToken=75")) {
    if ($report -notcontains $entry) { throw "Smoke report missing '$entry' in $metrics" }
}
$street = @($report -match "^StreetCondition=[0-9]{1,2}[.,][0-9] Lights=True$")
if ($street.Count -ne 1) { throw "No damaging lamp impact with lights on. See $metrics" }
if ($report -notcontains "SouthboundClear=True ParkingBays=2") {
    throw "Southbound clearance or evening parking geometry missing. See $metrics"
}
if (-not ($report -match "^PatrolAlert=[1-3] Residents=11 Traffic=8$") -or $report -notcontains "Water=True WeatherCleared=True") {
    throw "City population, property alert or waterfront check failed. See $metrics"
}
foreach ($capture in @("Crests","TouchDrive","StreetImpact","AfterImpact","RainPatrol","NightCity","Shallows","Bridge","WestAvenue")) {
    $file = Join-Path $out "$capture.png"
    if (!(Test-Path -LiteralPath $file) -or (Get-Item -LiteralPath $file).Length -eq 0) {
        throw "Missing street capture $capture"
    }
}
$errorsFound = Select-String -LiteralPath $log -Pattern "Exception:|^Error\b|Assertion failed|The referenced script .* is missing|Shader .* is not supported"
if ($errorsFound) { throw "Player log contains errors. See $log" }
Write-Host "Windows player smoke checks passed. Review screenshots and frame times in $out"
