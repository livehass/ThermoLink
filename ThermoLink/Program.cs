using ThermoLink.Devices;
using ThermoLink.Interfaces;
using ThermoLink.Services;
using System.Security.Principal;

namespace ThermoLink
{
    internal class Program
    {
        static int Main(string[] args)

        {

            using var identity = WindowsIdentity.GetCurrent();

            var principal = new WindowsPrincipal(identity);

            bool isAdmin = principal.IsInRole(
                WindowsBuiltInRole.Administrator);

            Console.WriteLine($"Running as administrator: {isAdmin}");

            if (!isAdmin)
            {
                Console.WriteLine("Administrator privileges are required.");
                return 1;
            }


            Console.WriteLine("ThermoLink");
            Console.WriteLine("Version 0.0.6");
            Console.WriteLine();

            using var cancellation = new CancellationTokenSource();

            ConsoleCancelEventHandler cancelHandler = (_, e) =>
            {
                e.Cancel = true;
                cancellation.Cancel();
            };

            Console.CancelKeyPress += cancelHandler;

            try
            {
                using ICoolerDisplay cooler = new MingyanDisplay();

                if (!cooler.Connect())
                {
                    Console.WriteLine("Failed to connect to cooler.");
                    return 1;
                }

                Console.WriteLine($"{cooler.DeviceName} connected!");

                using var temperatureService = new TemperatureService();

                var monitorService = new MonitorService(
                    temperatureService,
                    cooler);

                monitorService.Run(cancellation.Token);

                Console.WriteLine("ThermoLink stopped successfully.");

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