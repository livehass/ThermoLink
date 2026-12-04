using LibreHardwareMonitor.Hardware;

namespace ThermoLink.Services
{
    internal class TemperatureService : IDisposable
    {
        private readonly Computer _computer;

        public string? CpuName { get; private set; }

        public string? SelectedSensorName { get; private set; }

        public TemperatureService()
        {
            _computer = new Computer
            {
                IsCpuEnabled = true
            };

            _computer.Open();
        }

        public float? GetCpuTemperature()
        {
            float? bestTemperature = null;
            int bestPriority = 0;

            CpuName = null;
            SelectedSensorName = null;

            foreach (var hardware in _computer.Hardware)
            {
                if (hardware.HardwareType != HardwareType.Cpu)
                    continue;

                hardware.Update();

                foreach (var sensor in hardware.Sensors)
                {
                    if (sensor.SensorType != SensorType.Temperature)
                        continue;

                    if (sensor.Value is not float temperature)
                        continue;

                    if (!float.IsFinite(temperature) ||
                        temperature <= 0)
                        continue;

                    int priority =
                        CpuTemperatureSelector.GetPriority(
                            sensor.Name);

                    if (priority == 0)
                        continue;

                    bool isBetterSensor =
                        priority > bestPriority;

                    bool isHigherTemperature =
                        priority == bestPriority &&
                        temperature > bestTemperature
                            .GetValueOrDefault();

                    if (isBetterSensor || isHigherTemperature)
                    {
                        bestTemperature = temperature;
                        bestPriority = priority;

                        CpuName = hardware.Name;
                        SelectedSensorName = sensor.Name;
                    }
                }
            }

            return bestTemperature;
        }

        public void Dispose()
        {
            _computer.Close();
        }
    }
}