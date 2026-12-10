using System;
using System.Globalization;
using System.IO;
using ProjectFreedom.Domain;
using UnityEngine;

namespace ProjectFreedom.Persistence
{
    public class SaveService
    {
        private readonly string _savePath;
        public bool LastLoadRecoveredFromBackup { get; private set; }

        public SaveService(string customDirectory = null)
        {
            string dir = string.IsNullOrWhiteSpace(customDirectory) ? Application.persistentDataPath : customDirectory;
            _savePath = Path.Combine(dir, "project_freedom_save.json");
        }

        public string SaveFilePath => _savePath;

        public bool HasValidSaveFile()
        {
            if (!File.Exists(_savePath) && !File.Exists(_savePath + ".bak")) return false;
            return AtomicSaveStorage.TryLoadWithFallback(
                _savePath,
                raw => JsonUtility.FromJson<SaveData>(raw),
                out _,
                out _);
        }

        public SaveData LoadOrCreate()
        {
            LastLoadRecoveredFromBackup = false;
            if (AtomicSaveStorage.TryLoadWithFallback(
                _savePath,
                raw => JsonUtility.FromJson<SaveData>(raw),
                out SaveData loaded,
                out bool fromBackup))
            {
                LastLoadRecoveredFromBackup = fromBackup;
                if (fromBackup)
                {
                    Debug.LogWarning("[SaveService] Primary save file was corrupted or missing; recovered from backup.");
                }
                return SaveMigrationAndValidation.MigrateAndSanitize(loaded);
            }

            return SaveData.CreateDefault();
        }

        public bool Save(SaveData data)
        {
            if (data == null) return false;
            try
            {
                SaveMigrationAndValidation.MigrateAndSanitize(data);
                data.savedAtUtcIso = DateTime.UtcNow.ToString("O", CultureInfo.InvariantCulture);
                string json = JsonUtility.ToJson(data, true);
                return AtomicSaveStorage.SaveRawAtomic(_savePath, json);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[SaveService] Save failed: {ex.Message}");
                return false;
            }
        }

        public void DeleteSave()
        {
            AtomicSaveStorage.DeleteWithBackup(_savePath);
        }
    }
}
