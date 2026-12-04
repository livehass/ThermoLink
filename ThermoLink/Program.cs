using System.Security.Principal;
using System.Text;
using Serilog;
using ThermoLink.Models;
using ThermoLink.Services;

namespace ThermoLink
{
    internal class Program
    {
        static int Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            string version = typeof(Program)
                .Assembly
                .GetName()
                .Version?
                .ToString(3) ?? "Unknown";

            Console.WriteLine("ThermoLink");
            Console.WriteLine($"Version {version}");
            Console.WriteLine();

            using var identity = WindowsIdentity.GetCurrent();

            var principal = new WindowsPrincipal(identity);

            if (!principal.IsInRole(
                WindowsBuiltInRole.Administrator))
            {
                Console.WriteLine(
                    "Administrator privileges are required.");

                return 1;
            }

            try
            {
                var settingsService = new SettingsService();

                LoggingService.Initialize(
                    settingsService.LogsDirectory);

                bool experimental = args.Contains(
                    "--experimental",
                    StringComparer.OrdinalIgnoreCase);

                bool resetSettings = args.Contains(
                    "--reset-settings",
                    StringComparer.OrdinalIgnoreCase);

                AppSettings settings = resetSettings
                    ? new AppSettings()
                    : settingsService.Load();

                AppSettings originalSettings = settings;

                string? modelArgument = args.FirstOrDefault(arg =>
                    arg.StartsWith(
                        "--model=",
                        StringComparison.OrdinalIgnoreCase));

                if (modelArgument != null)
                {
                    string selectedModel = modelArgument
                        .Substring("--model=".Length)
                        .Trim();

                    settings = settings with
                    {
                        SelectedModel = selectedModel.Equals(
                            "auto",
                            StringComparison.OrdinalIgnoreCase)
                            ? null
                            : selectedModel
                    };
                }

                SettingsService.Validate(settings);

                if (resetSettings ||
                    !File.Exists(settingsService.SettingsPath) ||
                    settings != originalSettings)
                {
                    settingsService.Save(settings);
                }

                Log.Information(
                    "ThermoLink {Version} started with profile {Profile}",
                    version,
                    settings.SelectedModel ?? "auto");

                Console.WriteLine(
                    $"Settings: {settingsService.SettingsPath}");

                Console.WriteLine(
                    $"Selected model: {settings.SelectedModel ?? "auto"}");

                Console.WriteLine(
                    $"Update interval: {settings.UpdateIntervalMs} ms");

                Console.WriteLine(
                    $"Reconnect interval: {settings.ReconnectIntervalMs} ms");

                Console.WriteLine();

                Console.TreatControlCAsInput = false;

                using var cancellation =
                    new CancellationTokenSource();

                ConsoleCancelEventHandler cancelHandler = (_, e) =>
                {
                    e.Cancel = true;

                    if (!cancellation.IsCancellationRequested)
                    {
                        Console.WriteLine();
                        Console.WriteLine("Shutdown requested...");

                        cancellation.Cancel();
                    }
                };

                Console.CancelKeyPress += cancelHandler;

                try
                {
                    var deviceManager = new DeviceManager();

                    using var temperatureService =
                        new TemperatureService();

                    var monitorService = new MonitorService(
                        temperatureService,
                        deviceManager,
                        settings,
                        experimental);

                    monitorService.Run(cancellation.Token);

                    Console.WriteLine(
                        "ThermoLink stopped successfully.");

                    Log.Information(
                        "ThermoLink stopped successfully");

                    return 0;
                }
                finally
                {
                    Console.CancelKeyPress -= cancelHandler;
                }
            }
            catch (Exception ex)
            {
                Log.Error(
                    ex,
                    "ThermoLink execution failed");

                Console.Error.WriteLine(ex.Message);

                return 1;
            }
            finally
            {
                LoggingService.Shutdown();
            }
        }
    }
}