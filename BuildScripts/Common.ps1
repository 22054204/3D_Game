$ErrorActionPreference = "Stop"

function Get-ProjectRoot {
    return (Resolve-Path (Join-Path $PSScriptRoot "..")).Path
}

function Get-PinnedUnityVersion {
    param([string]$ProjectRoot)
    $verFile = Join-Path $ProjectRoot "ProjectSettings\ProjectVersion.txt"
    if (-not (Test-Path $verFile)) {
        throw "Missing ProjectVersion.txt at $verFile"
    }
    $line = Get-Content $verFile | Where-Object { $_ -match "^m_EditorVersion:\s*(.+)$" } | Select-Object -First 1
    if ($line -match "^m_EditorVersion:\s*(.+)$") {
        return $Matches[1].Trim()
    }
    throw "Could not parse m_EditorVersion in $verFile"
}

function Resolve-UnityExecutable {
    param(
        [string]$UnityPath,
        [string]$PinnedVersion
    )
    if (-not [string]::IsNullOrWhiteSpace($UnityPath)) {
        if (Test-Path $UnityPath) { return (Resolve-Path $UnityPath).Path }
        throw "Provided -UnityPath does not exist: $UnityPath"
    }

    $candidates = @(
        "C:\Program Files\Unity\Hub\Editor\$PinnedVersion\Editor\Unity.exe",
        "C:\Program Files\Unity\Editor\Unity.exe"
    )
    foreach ($c in $candidates) {
        if (Test-Path $c) { return $c }
    }

    $hubRoot = "C:\Program Files\Unity\Hub\Editor"
    if (Test-Path $hubRoot) {
        $unity6 = Get-ChildItem $hubRoot -Directory | Where-Object { $_.Name -like "6000.*" } | Sort-Object Name -Descending | Select-Object -First 1
        if ($unity6) {
            $exe = Join-Path $unity6.FullName "Editor\Unity.exe"
            if (Test-Path $exe) {
                Write-Warning "Exact pinned version $PinnedVersion not found; using Unity 6 editor $($unity6.Name) at $exe"
                return $exe
            }
        }
    }

    throw "Unity 6 LTS Editor not found. Install Unity Hub and Unity $PinnedVersion (or pass -UnityPath <path-to-Unity.exe>)."
}

function Invoke-UnityBatch {
    param(
        [string]$UnityExe,
        [string]$ProjectRoot,
        [string[]]$Arguments,
        [string]$LogFile
    )
    $logDir = Split-Path -Parent $LogFile
    if (-not (Test-Path $logDir)) { New-Item -ItemType Directory -Force -Path $logDir | Out-Null }

    $allArgs = @("-batchmode", "-quit", "-projectPath", $ProjectRoot, "-logFile", $LogFile) + $Arguments
    Write-Host "Running: `"$UnityExe`" $($allArgs -join ' ')"
    $proc = Start-Process -FilePath $UnityExe -ArgumentList $allArgs -Wait -PassThru -NoNewWindow
    if ($proc.ExitCode -ne 0) {
        throw "Unity exited with code $($proc.ExitCode). Inspect log: $LogFile"
    }
}
