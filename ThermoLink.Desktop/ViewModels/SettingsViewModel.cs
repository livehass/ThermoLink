using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ThermoLink.Models;
using ThermoLink.Services;

namespace ThermoLink.Desktop.ViewModels
{
    public sealed record CoolerOption(string Id, string Label);

    public partial class SettingsViewModel : ObservableObject
    {
        private const string Automatic = "auto";
        private readonly SettingsService _settingsService = new();

        public IReadOnlyList<CoolerOption> CoolerOptions { get; } =
            new[] { new CoolerOption(Automatic, "Automatic identification") }
                .Concat(DeviceRegistry.GetProfiles().Select(profile =>
                    new CoolerOption(profile.Id, profile.DisplayName +
                        (profile.IsValidated ? "" : " (Unverified)"))))
                .ToArray();

        [ObservableProperty]
        private string selectedModelId = Automatic;

        [ObservableProperty]
        private string updateInterval = "1000";

        [ObservableProperty]
        private string reconnectInterval = "3000";

        [ObservableProperty]
        private string message = "";

        public SettingsViewModel()
        {
            try
            {
                Apply(_settingsService.Load());
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or InvalidDataException)
            {
                Apply(new AppSettings());
                Message = "Could not load settings. Defaults are shown; saving will replace the existing file. " + ex.Message;
            }
        }

        [RelayCommand]
        private void RestoreDefaults()
        {
            Apply(new AppSettings());
            Message = "Defaults restored in this form. Click Save to apply.";
        }

        private void Apply(AppSettings settings)
        {
            SelectedModelId = settings.SelectedModel is string id
                ? DeviceRegistry.FindById(id)?.Id ?? Automatic
                : Automatic;
            UpdateInterval = settings.UpdateIntervalMs.ToString(CultureInfo.InvariantCulture);
            ReconnectInterval = settings.ReconnectIntervalMs.ToString(CultureInfo.InvariantCulture);
        }

        public bool TrySave()
        {
            if (!int.TryParse(UpdateInterval, NumberStyles.Integer, CultureInfo.InvariantCulture, out int update) ||
                !int.TryParse(ReconnectInterval, NumberStyles.Integer, CultureInfo.InvariantCulture, out int reconnect))
            {
                Message = "Enter whole numbers for both intervals (milliseconds).";
                return false;
            }

            if (!CoolerOptions.Any(option => option.Id == SelectedModelId))
            {
                Message = "Select a cooler model.";
                return false;
            }

            var settings = new AppSettings
            {
                SelectedModel = SelectedModelId == Automatic ? null : SelectedModelId,
                UpdateIntervalMs = update,
                ReconnectIntervalMs = reconnect
            };

            try
            {
                _settingsService.Save(settings);
                Message = "";
                return true;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException)
            {
                Message = ex.Message;
                return false;
            }
        }
    }
}
