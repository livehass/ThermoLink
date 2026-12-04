using System.Security.Principal;
using System.Text;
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

            string? modelArgument = args.FirstOrDefault(arg =>
                arg.StartsWith(
                    "--model=",
                    StringComparison.OrdinalIgnoreCase));

            string? selectedModel =
                modelArgument?.Substring("--model=".Length);

            if (selectedModel != null &&
                DeviceRegistry.FindById(selectedModel) == null)
            {
                Console.WriteLine(
                    $"Unknown cooler profile: {selectedModel}");

                return 1;
            }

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
                    experimental,
                    selectedModel);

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