using System;
using System.IO;
using System.Text.Json;
using BUMDA_QR_CODE.Models;

namespace BUMDA_QR_CODE.Services
{
    public class SettingsService
    {
        private const string AppName = "BUMDA QR CODE";
        private readonly string _settingsFilePath;

        public SettingsService()
        {
            var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            var appFolder = Path.Combine(appData, AppName);
            Directory.CreateDirectory(appFolder);
            _settingsFilePath = Path.Combine(appFolder, "settings.json");
        }

        public QrSettings Load()
        {
            if (!File.Exists(_settingsFilePath))
                return new QrSettings();

            try
            {
                var json = File.ReadAllText(_settingsFilePath);
                var settings = JsonSerializer.Deserialize<QrSettings>(json);
                return settings ?? new QrSettings();
            }
            catch
            {
                return new QrSettings();
            }
        }

        public void Save(QrSettings settings)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(settings, options);
            File.WriteAllText(_settingsFilePath, json);
        }

        public string GetOutputFolder(QrSettings settings)
        {
            var folder = settings.OutputFolder;
            if (string.IsNullOrWhiteSpace(folder))
            {
                folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "BUMDA QR CODE");
                settings.OutputFolder = folder;
            }
            Directory.CreateDirectory(folder);
            return folder;
        }
    }
}