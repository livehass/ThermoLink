using System.Security.Principal;
using ThermoLink.Interfaces;
using ThermoLink.Services;

namespace ThermoLink
{
    internal class Program
    {
        static int Main(string[] args)
        {
            Console.WriteLine("ThermoLink");
            Console.WriteLine("Version 0.0.8");
            Console.WriteLine();

            using var identity = WindowsIdentity.GetCurrent();

            var principal = new WindowsPrincipal(identity);

            bool isAdmin = principal.IsInRole(
                WindowsBuiltInRole.Administrator);

            if (!isAdmin)
            {
                Console.WriteLine(
                    "Administrator privileges are required.");

                return 1;
            }

            bool experimental = args.Contains(
                "--experimental",
                StringComparer.OrdinalIgnoreCase);

            using var cancellation = new CancellationTokenSource();

            ConsoleCancelEventHandler cancelHandler = (_, e) =>
            {
                e.Cancel = true;
                cancellation.Cancel();
            };

            Console.CancelKeyPress += cancelHandler;

            try
            {
                var deviceManager = new DeviceManager();

                using ICoolerDisplay? cooler =
                    deviceManager.ConnectFirst(experimental);

                if (cooler == null)
                {
                    Console.WriteLine(
                        "No compatible cooler found.");

                    return 1;
                }

                Console.WriteLine(
                    $"{cooler.DeviceName} connected!");

                using var temperatureService =
                    new TemperatureService();

                var monitorService = new MonitorService(
                    temperatureService,
                    cooler);

                monitorService.Run(cancellation.Token);

                Console.WriteLine(
                    "ThermoLink stopped successfully.");

                return 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());

                return 1;
            }
            finally
            {
                Console.CancelKeyPress -= cancelHandler;
            }
        }
    }
}