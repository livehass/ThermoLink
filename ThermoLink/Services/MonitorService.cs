
using Serilog;
using ThermoLink.Interfaces;
using ThermoLink.Models;

namespace ThermoLink.Services
{
    internal class MonitorService
    {
        private readonly AppSettings _settings;
        private readonly TemperatureService _temperatureService;
        private readonly DeviceManager _deviceManager;
        private readonly bool _includeExperimental;
        private readonly IProgress<MonitoringSnapshot>? _progress;

        private ICoolerDisplay? _cooler;

        public ConnectionState State { get; private set; }
            = ConnectionState.Disconnected;

        public MonitorService(
            TemperatureService temperatureService,
            DeviceManager deviceManager,
            AppSettings settings,
            bool includeExperimental = false,
            IProgress<MonitoringSnapshot>? progress = null)
        {
            _temperatureService = temperatureService;
            _deviceManager = deviceManager;
            _settings = settings;
            _includeExperimental = includeExperimental;
            _progress = progress;
        }

        public void Run(CancellationToken cancellationToken)
        {
            Console.WriteLine("Starting hardware monitoring...");
            Console.WriteLine("Press Ctrl+C to stop.");
            Console.WriteLine();

            string? lastSensor = null;
            string? lastCpu = null;

            try
            {
                while (!cancellationToken.IsCancellationRequested)
                {
                    if (_cooler == null)
                    {
                        if (!TryConnect())
                        {
                            SetState(ConnectionState.Reconnecting);

                            if (cancellationToken.WaitHandle
                                .WaitOne(_settings.ReconnectIntervalMs))
                                break;

                            continue;
                        }
                    }

                    if (cancellationToken.IsCancellationRequested)
                        break;

                    float? temperature =
                        _temperatureService.GetCpuTemperature();

                    if (temperature.HasValue)
                    {
                        string? currentSensor =
                            _temperatureService.SelectedSensorName;

                        string? currentCpu =
                            _temperatureService.CpuName;

                        if (currentSensor != lastSensor ||
                            currentCpu != lastCpu)
                        {
                            Console.WriteLine(
                                $"Processor: {currentCpu}");

                            Console.WriteLine(
                                $"Selected sensor: {currentSensor}");

                            Log.Information(
                                "Processor: {Processor}; Sensor: {Sensor}",
                                currentCpu,
                                currentSensor);

                            lastSensor = currentSensor;
                            lastCpu = currentCpu;
                        }

                        try
                        {
                            _cooler!.SendTemperature(
                                temperature.Value);

                            Console.WriteLine(
                                $"CPU: {temperature.Value:F1} C");

                            PublishSnapshot(temperature);
                        }
                        catch (Exception ex) when (
                            ex is IOException or
                            TimeoutException or
                            ObjectDisposedException or
                            UnauthorizedAccessException)
                        {
                            Console.WriteLine(
                                $"USB communication failed: {ex.Message}");

                            Log.Warning(
                                ex,
                                "USB communication failed");

                            Disconnect();

                            SetState(ConnectionState.Reconnecting);

                            if (cancellationToken.WaitHandle
                                .WaitOne(_settings.ReconnectIntervalMs))
                                break;

                            continue;
                        }
                    }
                    else
                    {
                        Console.WriteLine(
                            "Temperature unavailable.");

                        PublishSnapshot();
                    }

                    if (cancellationToken.WaitHandle
                        .WaitOne(_settings.UpdateIntervalMs))
                        break;
                }
            }
            finally
            {
                Disconnect();

                SetState(ConnectionState.Stopped);
            }
        }

        private bool TryConnect()
        {
            if (State == ConnectionState.Disconnected)
            {
                SetState(ConnectionState.Connecting);
            }

            try
            {
                _cooler = _deviceManager.ConnectFirst(
                    _includeExperimental);

                if (_cooler == null)
                {
                    Console.WriteLine(
                        "No compatible cooler available.");

                    return false;
                }

                Console.WriteLine(
                    $"{_cooler.DeviceName} connected!");

                Log.Information(
                    "Device connected: {DeviceName}",
                    _cooler.DeviceName);

                PrintDeviceInformation();

                SetState(ConnectionState.Connected);

                return true;
            }
            catch (Exception ex) when (
                ex is IOException or
                TimeoutException or
                ObjectDisposedException or
                UnauthorizedAccessException)
            {
                Console.WriteLine(
                    $"Connection failed: {ex.Message}");

                Log.Warning(
                    ex,
                    "Device connection failed");

                Disconnect();

                return false;
            }
        }

        private void PublishSnapshot(float? temperature = null)
        {
            if (_progress == null)
                return;

            string coolerName = "Not connected";

            if (_cooler != null)
            {
                coolerName = "Unknown model";

                if (_cooler.Info is DeviceInfo info)
                {
                    var identification =
                        DeviceIdentifier.Identify(
                            info,
                            _settings.SelectedModel);

                    coolerName =
                        identification.Profile?.DisplayName
                        ?? "Unknown model";
                }
            }

            var snapshot = new MonitoringSnapshot(
                Temperature: temperature,
                Processor: temperature.HasValue
                    ? _temperatureService.CpuName
                    : null,
                Sensor: temperature.HasValue
                    ? _temperatureService.SelectedSensorName
                    : null,
                Cooler: coolerName,
                State: State
            );

            _progress.Report(snapshot);
        }

        private void PrintDeviceInformation()
        {
            if (_cooler?.Info is not DeviceInfo info)
                return;

            var identification = DeviceIdentifier.Identify(
                info,
                _settings.SelectedModel);

            var profile = identification.Profile;

            Console.WriteLine();
            Console.WriteLine("=== Device Information ===");

            Console.WriteLine(
                $"Cooler: {profile?.DisplayName ?? "Unknown model"}");

            Console.WriteLine(
                $"Identification: {identification.Source}");

            Console.WriteLine(
                $"Manufacturer: " +
                DeviceIdentifier.GetManufacturerName(info));

            Console.WriteLine(
                $"USB Product: " +
                DeviceIdentifier.GetProductName(info));

            Console.WriteLine(
                $"USB ID: {info.VendorId:X4}:{info.ProductId:X4}");

            Console.WriteLine(
                $"Revision: {info.ReleaseNumber}");

            Console.WriteLine(
                $"Report length: {info.OutputReportLength} bytes");

            if (profile != null)
            {
                Console.WriteLine(
                    $"Compatibility: " +
                    (profile.IsValidated
                        ? "Validated model"
                        : "Unverified model"));
            }
            else
            {
                Console.WriteLine("Compatible profile candidates:");

                foreach (var candidate in
                    DeviceRegistry.GetCompatibleProfiles(info))
                {
                    Console.WriteLine(
                        $"  - {candidate.DisplayName} " +
                        $"(--model={candidate.Id})");
                }
            }

            Log.Information(
                "Cooler profile: {Profile}; Identification: {Source}; USB ID: {UsbId}",
                profile?.DisplayName ?? "Unknown model",
                identification.Source,
                $"{info.VendorId:X4}:{info.ProductId:X4}");

            Console.WriteLine("==========================");
            Console.WriteLine();
        }

        private void Disconnect()
        {
            var cooler = _cooler;
            _cooler = null;

            try
            {
                cooler?.Dispose();
            }
            catch (Exception ex) when (
                ex is IOException or
                TimeoutException or
                ObjectDisposedException or
                UnauthorizedAccessException)
            {
                Console.WriteLine(
                    $"Device cleanup failed: {ex.Message}");

                Log.Warning(
                    ex,
                    "Device cleanup failed");
            }
        }

        private void SetState(ConnectionState state)
        {
            if (State == state)
                return;

            var previousState = State;

            State = state;

            Console.WriteLine(
                $"Connection state: {State}");

            Log.Information(
                "Connection state changed from {PreviousState} to {CurrentState}",
                previousState,
                State);

            PublishSnapshot();
        }
    }
}
