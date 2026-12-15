using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace ProjectFreedom.Domain
{
    [Serializable]
    public class GameSettingsData
    {
        public int schemaVersion = 2;
        public QualityPresetLevel qualityPreset = QualityPresetLevel.Low;
        public float renderScale = 0.7f;
        public int targetFps = 30;
        public bool vSync = false;
        public int resolutionWidth = 1280;
        public int resolutionHeight = 720;
        public int fullscreenMode = 2;
        public string drivingKeys = "WASD";
        public bool shadowsEnabled = false;
        public bool antiAliasing = false;
        public bool bloomEnabled = false;
        public bool motionBlurEnabled = false;
        public bool reducedMotion = false;
        public float viewDistance = 200f;
        public float vegetationDensity = 0.35f;
        public float cameraSensitivity = 1.0f;
        public bool invertY = false;
        public float fov = 65f;
        public float cameraShakeStrength = 0.6f;
        public float masterVolume = 1f;
        public float musicVolume = .5f;
        public float sfxVolume = .5f;
        public float ambienceVolume = .5f;
        public float vehicleVolume = .5f;
        public float combatVolume = .5f;
        public bool learnedBasics;
        public int cityTime, cityWeather;
        public bool cornerAssist;

        public void ResetAudio()
        {
            masterVolume = 1;
            musicVolume = sfxVolume = ambienceVolume = vehicleVolume = combatVolume = .5f;
            muted = false;
        }
        public bool muted = false;
        public bool hapticsEnabled = true;
        public float touchControlScale = 1.0f;
        public float touchOpacity = 0.75f;
        public bool leftHandedTouch = false;
        public bool aimAssistEnabled = true;
        public bool gyroAimEnabled = false;
        public bool tiltSteerEnabled = false;
        public float sensorSensitivity = 1.0f;
        public float sensorDeadZone = 0.08f;

        public void ApplyPresetDefaults(QualityPresetLevel preset)
        {
            var p = QualityRecommendation.GetPresetParams(preset);
            qualityPreset = preset;
            renderScale = p.renderScale;
            targetFps = p.targetFps;
            shadowsEnabled = p.shadowsEnabled;
            antiAliasing = p.antiAliasing;
            bloomEnabled = p.bloomEnabled;
            viewDistance = p.viewDistance;
            vegetationDensity = p.vegetationDensity;
        }

        public void Sanitize()
        {
            renderScale = DomainMath.Clamp(renderScale, 0.5f, 1.0f);
            if (targetFps != 30 && targetFps != 60 && targetFps != 120) targetFps = 30;
            if (cityTime<0 || cityTime>3) cityTime=0;
            if (cityWeather<0 || cityWeather>3) cityWeather=0;
            if (fullscreenMode<0 || fullscreenMode>2) fullscreenMode=2;
            if (string.IsNullOrEmpty(drivingKeys) || drivingKeys.Length!=4) drivingKeys="WASD";
            for (int i=0;i<4;i++)
            {
                char c=drivingKeys[i];
                if (c<'A' || c>'Z' || "EFHLMRV".IndexOf(c)>=0 || drivingKeys.IndexOf(c)!=i)
                {
                    drivingKeys="WASD";
                    break;
                }
            }
            if (resolutionWidth < 640) resolutionWidth = 1280;
            if (resolutionHeight < 360) resolutionHeight = 720;
            viewDistance = DomainMath.Clamp(viewDistance, 100f, 600f);
            vegetationDensity = DomainMath.Clamp(vegetationDensity, 0.1f, 1.0f);
            cameraSensitivity = DomainMath.Clamp(cameraSensitivity, 0.2f, 3.0f);
            fov = DomainMath.Clamp(fov, 50f, 90f);
            cameraShakeStrength = reducedMotion ? 0f : DomainMath.Clamp(cameraShakeStrength, 0f, 1f);
            if (schemaVersion < 2)
            {
                schemaVersion = 2;
                vehicleVolume = combatVolume = .5f;
            }
            vehicleVolume = DomainMath.Clamp(vehicleVolume,0,1);
            combatVolume = DomainMath.Clamp(combatVolume,0,1);
            masterVolume = DomainMath.Clamp(masterVolume, 0f, 1f);
            musicVolume = DomainMath.Clamp(musicVolume, 0f, 1f);
            sfxVolume = DomainMath.Clamp(sfxVolume, 0f, 1f);
            ambienceVolume = DomainMath.Clamp(ambienceVolume, 0f, 1f);
            touchControlScale = DomainMath.Clamp(touchControlScale, 0.6f, 1.6f);
            touchOpacity = DomainMath.Clamp(touchOpacity, 0.25f, 1.0f);
            sensorSensitivity = DomainMath.Clamp(sensorSensitivity, 0.2f, 3.0f);
            sensorDeadZone = DomainMath.Clamp(sensorDeadZone, 0.01f, 0.35f);
        }
    }

    [Serializable]
    public class SaveData
    {
        public const int CurrentSchemaVersion = 1;

        public int schemaVersion = CurrentSchemaVersion;
        public string profileId = "default";
        public string savedAtUtcIso = "";
        public string selectedVehicleId = "veh_sedan";
        public string selectedVehicleColorId = "col_azure";
        public string selectedWeaponId = "wpn_standard";
        public string selectedOutfitId = "outfit_ranger";
        public float lastSafePosX = 0f;
        public float lastSafePosY = 1.2f;
        public float lastSafePosZ = 0f;
        public ProgressionState progression = new ProgressionState();
        public GameSettingsData settings = new GameSettingsData();

        public static SaveData CreateDefault()
        {
            var data = new SaveData
            {
                savedAtUtcIso = DateTime.UtcNow.ToString("O", CultureInfo.InvariantCulture)
            };
            data.settings.ApplyPresetDefaults(QualityPresetLevel.Low);
            return data;
        }
    }

    public static class SaveMigrationAndValidation
    {
        public static SaveData MigrateAndSanitize(SaveData data)
        {
            if (data == null) return SaveData.CreateDefault();

            if (data.schemaVersion < 1)
            {
                data.schemaVersion = 1;
            }
            if (data.progression == null) data.progression = new ProgressionState();
            if (data.progression.unlockedVehicles == null || data.progression.unlockedVehicles.Count == 0)
            {
                data.progression.unlockedVehicles = new System.Collections.Generic.List<string> { "veh_sedan" };
            }
            if (data.progression.unlockedWeapons == null || data.progression.unlockedWeapons.Count == 0)
            {
                data.progression.unlockedWeapons = new System.Collections.Generic.List<string> { "wpn_standard" };
            }
            if (data.progression.unlockedColors == null || data.progression.unlockedColors.Count == 0)
            {
                data.progression.unlockedColors = new System.Collections.Generic.List<string> { "col_azure" };
            }
            if (data.progression.unlockedOutfits == null || data.progression.unlockedOutfits.Count == 0)
            {
                data.progression.unlockedOutfits = new System.Collections.Generic.List<string> { "outfit_ranger" };
            }
            if (data.progression.completedMissions == null) data.progression.completedMissions = new System.Collections.Generic.List<string>();
            if (data.progression.claimedRewardEvents == null) data.progression.claimedRewardEvents = new System.Collections.Generic.List<string>();
            if (data.progression.achievements == null) data.progression.achievements = new System.Collections.Generic.List<string>();
            if (data.progression.personalBestTimes == null) data.progression.personalBestTimes = new System.Collections.Generic.List<StringFloatRecord>();
            if (data.progression.vehicleUpgradeTiers == null) data.progression.vehicleUpgradeTiers = new System.Collections.Generic.List<StringIntRecord>();

            if (data.progression.level < 1) data.progression.level = 1;
            if (data.progression.xp < 0) data.progression.xp = 0;
            if (data.progression.credits < 0) data.progression.credits = 0;

            if (GameCatalog.GetVehicleById(data.selectedVehicleId).id != data.selectedVehicleId)
                data.selectedVehicleId = "veh_sedan";
            if (!data.progression.unlockedVehicles.Contains("veh_sedan"))
                data.progression.unlockedVehicles.Add("veh_sedan");
            if (!data.progression.unlockedVehicles.Contains(data.selectedVehicleId))
            {
                data.selectedVehicleId = "veh_sedan";
            }
            if (!data.progression.unlockedWeapons.Contains(data.selectedWeaponId))
            {
                data.selectedWeaponId = data.progression.unlockedWeapons[0];
            }
            if (!data.progression.unlockedColors.Contains(data.selectedVehicleColorId))
            {
                data.selectedVehicleColorId = data.progression.unlockedColors[0];
            }
            if (!data.progression.unlockedOutfits.Contains(data.selectedOutfitId))
            {
                data.selectedOutfitId = data.progression.unlockedOutfits[0];
            }

            if (data.settings == null) data.settings = new GameSettingsData();
            data.settings.Sanitize();

            if (float.IsNaN(data.lastSafePosX) || float.IsInfinity(data.lastSafePosX)) data.lastSafePosX = 0f;
            if (float.IsNaN(data.lastSafePosY) || float.IsInfinity(data.lastSafePosY)) data.lastSafePosY = 1.2f;
            if (float.IsNaN(data.lastSafePosZ) || float.IsInfinity(data.lastSafePosZ)) data.lastSafePosZ = 0f;

            data.schemaVersion = SaveData.CurrentSchemaVersion;
            return data;
        }
    }

    public static class AtomicSaveStorage
    {
        public static bool SaveRawAtomic(string filePath, string content)
        {
            if (string.IsNullOrWhiteSpace(filePath) || string.IsNullOrWhiteSpace(content)) return false;

            string dir = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            string tmpPath = filePath + ".tmp";
            string bakPath = filePath + ".bak";

            File.WriteAllText(tmpPath, content, new UTF8Encoding(false));
            if (File.Exists(filePath))
            {
                File.Copy(filePath, bakPath, overwrite: true);
            }
            File.Copy(tmpPath, filePath, overwrite: true);
            if (File.Exists(tmpPath))
            {
                File.Delete(tmpPath);
            }
            return true;
        }

        public static bool TryLoadWithFallback<T>(string filePath, Func<string, T> deserialize, out T result, out bool recoveredFromBackup)
        {
            result = default;
            recoveredFromBackup = false;
            if (string.IsNullOrWhiteSpace(filePath) || deserialize == null) return false;

            if (TryReadAndParse(filePath, deserialize, out result))
            {
                return true;
            }

            string bakPath = filePath + ".bak";
            if (TryReadAndParse(bakPath, deserialize, out result))
            {
                recoveredFromBackup = true;
                return true;
            }

            return false;
        }

        private static bool TryReadAndParse<T>(string path, Func<string, T> deserialize, out T result)
        {
            result = default;
            try
            {
                if (!File.Exists(path)) return false;
                string raw = File.ReadAllText(path, Encoding.UTF8);
                if (string.IsNullOrWhiteSpace(raw)) return false;
                T parsed = deserialize(raw);
                if (parsed == null) return false;
                result = parsed;
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static void DeleteWithBackup(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath)) return;
            if (File.Exists(filePath)) File.Delete(filePath);
            string bak = filePath + ".bak";
            if (File.Exists(bak)) File.Delete(bak);
            string tmp = filePath + ".tmp";
            if (File.Exists(tmp)) File.Delete(tmp);
        }
    }
}
