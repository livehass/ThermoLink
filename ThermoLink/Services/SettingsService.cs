using System.Text.Json;
using ThermoLink.Models;

namespace ThermoLink.Services
{
    internal class SettingsService
    {
        private static readonly JsonSerializerOptions JsonOptions =
            new()
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                PropertyNameCaseInsensitive = true
            };

        public string AppDirectory { get; }

        public SettingsService(string? appDirectory = null)
        {
            AppDirectory = appDirectory ?? Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "ThermoLink");
        }

        public string SettingsPath =>
            Path.Combine(AppDirectory, "appsettings.json");

        public string LogsDirectory =>
            Path.Combine(AppDirectory, "logs");

        public AppSettings Load()
        {
            if (!File.Exists(SettingsPath))
                return new AppSettings();

            string json = File.ReadAllText(SettingsPath);

            var settings = JsonSerializer.Deserialize<AppSettings>(
                json,
                JsonOptions);

            if (settings == null)
            {
                throw new InvalidDataException(
                    "Settings file is invalid.");
            }

            Validate(settings);

            return settings;
        }

        public void Save(AppSettings settings)
        {
            Validate(settings);

            Directory.CreateDirectory(AppDirectory);

            string json = JsonSerializer.Serialize(
                settings,
                JsonOptions);

            string temporaryPath =
                SettingsPath + "." + Guid.NewGuid() + ".tmp";

            try
            {
                File.WriteAllText(temporaryPath, json);

                File.Move(
                    temporaryPath,
                    SettingsPath,
                    overwrite: true);
            }
            finally
            {
                if (File.Exists(temporaryPath))
                    File.Delete(temporaryPath);
            }
        }

        public static void Validate(AppSettings settings)
        {
            if (settings.UpdateIntervalMs is < 500 or > 1000)
            {
                throw new InvalidDataException(
                    "Update interval must be between 500 and 1000 ms.");
            }

            if (settings.ReconnectIntervalMs is < 1000 or > 60000)
            {
                throw new InvalidDataException(
                    "Reconnect interval must be between 1000 and 60000 ms.");
            }

            if (settings.SelectedModel != null &&
                DeviceRegistry.FindById(settings.SelectedModel) == null)
            {
                throw new InvalidDataException(
                    $"Unknown cooler profile: {settings.SelectedModel}");
            }
        }
    }
}