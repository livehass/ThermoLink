using ThermoLink.Interfaces;

namespace ThermoLink.Services
{
    internal class MonitorService
    {
        private readonly TemperatureService _temperatureService;
        private readonly ICoolerDisplay _cooler;

        public MonitorService(
            TemperatureService temperatureService,
            ICoolerDisplay cooler)
        {
            _temperatureService = temperatureService;
            _cooler = cooler;
        }

        public void Run(CancellationToken cancellationToken)
        {
            Console.WriteLine("Monitoring CPU temperature...");
            Console.WriteLine("Press Ctrl+C to stop.");
            Console.WriteLine();

            string? lastSensor = null;
            string? lastCpu = null;

            while (!cancellationToken.IsCancellationRequested)
            {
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

                        Console.WriteLine();

                        lastSensor = currentSensor;
                        lastCpu = currentCpu;
                    }

                    _cooler.SendTemperature(temperature.Value);

                    Console.WriteLine(
                        $"CPU: {temperature.Value:F1} C");
                }
                else
                {
                    Console.WriteLine("Temperature unavailable.");
                }

                if (cancellationToken.WaitHandle.WaitOne(1000))
                    break;
            }
        }
    }
}