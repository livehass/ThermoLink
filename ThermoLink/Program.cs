using System.Security.Principal;
using ThermoLink.Services;

namespace ThermoLink
{
    internal class Program
    {
        static int Main(string[] args)
        {
            Console.WriteLine("ThermoLink");
            Console.WriteLine("Version 0.0.9");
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

            using var cancellation =
                new CancellationTokenSource();

            ConsoleCancelEventHandler cancelHandler = (_, e) =>
            {
                e.Cancel = true;
                cancellation.Cancel();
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
                    experimental);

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