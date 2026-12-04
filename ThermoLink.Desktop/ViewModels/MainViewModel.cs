using System;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Serilog;
using ThermoLink.Models;
using ThermoLink.Services;

namespace ThermoLink.Desktop.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private CancellationTokenSource? _cancellation;

        [ObservableProperty]
        private string temperature = "-- °C";

        [ObservableProperty]
        private string processor = "Not detected";

        [ObservableProperty]
        private string cooler = "Not connected";

        [ObservableProperty]
        private string sensor = "Unavailable";

        [ObservableProperty]
        private string connectionStatus = "Stopped";

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(StartMonitoringCommand))]
        [NotifyCanExecuteChangedFor(nameof(StopMonitoringCommand))]
        private bool isMonitoring;

        private bool CanStartMonitoring() => !IsMonitoring;

        private bool CanStopMonitoring() => IsMonitoring;

        [RelayCommand(CanExecute = nameof(CanStartMonitoring))]
        private async Task StartMonitoringAsync()
        {
            if (IsMonitoring)
                return;

            using var cancellation =
                new CancellationTokenSource();

            _cancellation = cancellation;

            IsMonitoring = true;
            ConnectionStatus = "Starting...";

            var progress = new Progress<MonitoringSnapshot>(
                snapshot =>
                {
                    if (_cancellation == cancellation &&
                        !cancellation.IsCancellationRequested)
                    {
                        ApplySnapshot(snapshot);
                    }
                });

            try
            {
                await Task.Run(() =>
                {
                    var settingsService = new SettingsService();

                    try
                    {
                        LoggingService.Initialize(
                            settingsService.LogsDirectory);

                        var settings = settingsService.Load();

                        Log.Information(
                            "ThermoLink Desktop monitoring started");

                        using var temperatureService =
                            new TemperatureService();

                        var deviceManager = new DeviceManager();

                        var monitorService = new MonitorService(
                            temperatureService,
                            deviceManager,
                            settings,
                            includeExperimental: false,
                            progress: progress);

                        monitorService.Run(cancellation.Token);

                        Log.Information(
                            "ThermoLink Desktop monitoring stopped");
                    }
                    catch (Exception ex)
                    {
                        Log.Error(
                            ex,
                            "Desktop monitoring failed");

                        throw;
                    }
                    finally
                    {
                        LoggingService.Shutdown();
                    }
                });

                ConnectionStatus = "Stopped";
            }
            catch (Exception ex)
            {
                ConnectionStatus = $"Error: {ex.Message}";
            }
            finally
            {
                _cancellation = null;

                Temperature = "-- °C";
                Processor = "Not detected";
                Cooler = "Not connected";
                Sensor = "Unavailable";

                IsMonitoring = false;
            }
        }

        [RelayCommand(CanExecute = nameof(CanStopMonitoring))]
        private void StopMonitoring()
        {
            if (_cancellation == null)
                return;

            ConnectionStatus = "Stopping...";

            _cancellation.Cancel();
        }

        public async Task StopAndWaitAsync()
        {
            StopMonitoring();

            var task = StartMonitoringCommand.ExecutionTask;

            if (task != null)
                await task;
        }

        private void ApplySnapshot(MonitoringSnapshot snapshot)
        {
            Temperature = snapshot.Temperature.HasValue
                ? $"{snapshot.Temperature.Value:F1} °C"
                : "-- °C";

            Processor =
                snapshot.Processor ?? "Not detected";

            Sensor =
                snapshot.Sensor ?? "Unavailable";

            Cooler = snapshot.Cooler;

            ConnectionStatus = snapshot.State.ToString();
        }
    }
}
