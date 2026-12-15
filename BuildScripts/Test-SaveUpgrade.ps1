#requires -Version 7.2
# Use PowerShell 7.2 or newer. Exercise the shipped pure C# assemblies with synthetic
# profiles in memory. Unity's JsonUtility and on-device storage need separate tests.
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.IO.Compression.FileSystem
$archive = Join-Path (Split-Path -Parent $PSScriptRoot) 'Builds/Archive'
$versions = @{
    '0.11.0' = '49CA88AF8665CFE358BC0A58220C6E36DBEF3947E1E48361A86F96B1BB6CAAFC'
    '0.12.0' = '45842104A29AABEBDE46EE254BC06BF2F730AAA34A5EC139CC918497BD87E273'
    '0.13.1' = '45070F52DE0E75B08292F5BC784E6AC5777CD41EFE6EC16BA505489AAE89A0C3'
    '0.13.0' = '1C87684857B82E750214D18032F88EA8D484976E62691D051EA875B62105C11B'
}

function Read-FreedomDomain([string]$version) {
    $package = Join-Path $archive "v$version/ProjectFreedom-Windows-x64.zip"
    if ((Get-FileHash -LiteralPath $package).Hash -ne $versions[$version]) { throw "Unexpected ZIP for $version" }
    $zip = [IO.Compression.ZipFile]::OpenRead($package)
    try {
        $entry = $zip.Entries | Where-Object { $_.Name -eq 'ProjectFreedom.Domain.dll' }
        $bytes = New-Object IO.MemoryStream
        $stream = $entry.Open()
        try {
            $stream.CopyTo($bytes)
            return [Reflection.Assembly]::Load($bytes.ToArray())
        } finally {
            $stream.Dispose()
            $bytes.Dispose()
        }
    } finally { $zip.Dispose() }
}

$target = Read-FreedomDomain '0.13.1'
$saveType = $target.GetType('ProjectFreedom.Domain.SaveData', $true)
$migrate = $target.GetType('ProjectFreedom.Domain.SaveMigrationAndValidation', $true).GetMethod('MigrateAndSanitize')
$json = [System.Text.Json.JsonSerializerOptions]::new()
$json.IncludeFields = $true
function ConvertTo-FreedomJson($value) {
    return [System.Text.Json.JsonSerializer]::Serialize($value,$value.GetType(),$json)
}
foreach ($version in '0.11.0','0.12.0','0.13.0') {
    $source = Read-FreedomDomain $version
    $legacy = $source.GetType('ProjectFreedom.Domain.SaveData', $true).GetMethod('CreateDefault').Invoke($null,$null)
    $legacy.progression.credits = 1492
    $legacy.progression.level = 4
    $legacy.progression.xp = 91
    $legacy.progression.unlockedVehicles.Add('veh_mesa')
    $legacy.selectedVehicleId = 'veh_mesa'
    $legacy.selectedVehicleColorId = 'col_lime'
    $legacy.progression.completedMissions.Add('mis_02_city_circuit')
    $legacy.progression.claimedRewardEvents.Add('valley_token_city')
    $tier = [Activator]::CreateInstance($source.GetType('ProjectFreedom.Domain.StringIntRecord',$true))
    $tier.key = 'veh_mesa'
    $tier.value = 2
    $legacy.progression.vehicleUpgradeTiers.Add($tier)
    $legacy.settings.musicVolume = 0
    $legacy.settings.leftHandedTouch = $true
    $legacy.settings.fullscreenMode = 0
    $keys = 'WASD'
    if ($version -ne '0.11.0') {
        $keys = 'IKJO'
        $legacy.settings.drivingKeys = $keys
    }
    $hour = 0
    $weather = 0
    if ($version -eq '0.13.0') {
        $hour = $legacy.settings.cityTime = 3
        $weather = $legacy.settings.cityWeather = 2
    }
    $raw = ConvertTo-FreedomJson $legacy
    if ($version -ne '0.13.0' -and ($raw.Contains('cityWeather') -or $raw.Contains('cityTime'))) { throw "Invalid source schema for $version" }
    foreach ($pass in 1,2) {
        $data = [System.Text.Json.JsonSerializer]::Deserialize([string]$raw,[type]$saveType,$json)
        $next = $migrate.Invoke($null,@($data))
        $s = $next.settings
        if ((ConvertTo-FreedomJson $legacy.progression) -ne (ConvertTo-FreedomJson $next.progression) -or
            $next.selectedVehicleId -ne 'veh_mesa' -or $next.selectedVehicleColorId -ne 'col_lime' -or
            $s.cityWeather -ne $weather -or $s.cityTime -ne $hour -or $s.drivingKeys -ne $keys -or
            $s.fullscreenMode -ne 0 -or !$s.leftHandedTouch -or $s.musicVolume -ne 0) {
            throw "$version profile diverged on pass $pass"
        }
        $raw = ConvertTo-FreedomJson $next
    }
    Write-Output "$version -> 0.13.1 PASS. Progress, claims, garage, controls, audio and climate preferences survived both passes."
}
