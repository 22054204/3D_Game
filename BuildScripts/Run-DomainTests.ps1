$ErrorActionPreference = "Stop"

$root = (Resolve-Path (Join-Path $PSScriptRoot "..")).Path
$cscCandidates = @(
    "C:\Program Files (x86)\Microsoft Visual Studio\18\BuildTools\MSBuild\Current\Bin\Roslyn\csc.exe",
    "C:\Program Files (x86)\Microsoft Visual Studio\2022\BuildTools\MSBuild\Current\Bin\Roslyn\csc.exe",
    "C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\Roslyn\csc.exe",
    "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
)
$csc = $cscCandidates | Where-Object { Test-Path $_ } | Select-Object -First 1
if (-not $csc) { throw "No csc.exe found for Domain unit tests." }

$resultsDir = Join-Path $root "TestResults"
if (-not (Test-Path $resultsDir)) { New-Item -ItemType Directory -Force -Path $resultsDir | Out-Null }

$domainFiles = Get-ChildItem (Join-Path $root "Assets\Game\Scripts\Domain\*.cs") | Select-Object -ExpandProperty FullName
$dllOut = Join-Path $resultsDir "ProjectFreedom.Domain.dll"
& $csc -nologo -target:library -out:$dllOut -langversion:9.0 $domainFiles
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

$runnerPath = Join-Path $resultsDir "DomainTestRunner.cs"
$runnerExe = Join-Path $resultsDir "DomainTestRunner.exe"
$testFile = Join-Path $root "Assets\Game\Tests\EditMode\DomainUnitTests.cs"

& $csc -nologo -target:exe -out:$runnerExe -reference:$dllOut -langversion:9.0 $testFile $runnerPath
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

& $runnerExe
exit $LASTEXITCODE
