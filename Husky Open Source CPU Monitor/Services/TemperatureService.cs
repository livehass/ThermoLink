using LibreHardwareMonitor.Hardware;

namespace Husky_Open_Source_CPU_Monitor.Services
{
    internal class TemperatureService : IDisposable
    {
        private readonly Computer _computer;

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
            foreach (var hardware in _computer.Hardware)
            {
                if (hardware.HardwareType != HardwareType.Cpu)
                    continue;

                hardware.Update();

                foreach (var sensor in hardware.Sensors)
                {
                    if (sensor.SensorType == SensorType.Temperature &&
                        sensor.Name.Contains("Tctl/Tdie",
                            StringComparison.OrdinalIgnoreCase) &&
                        sensor.Value is float temperature &&
                        float.IsFinite(temperature) &&
                        temperature > 0)
                    {
                        return temperature;
                    }
                }
            }

            return null;
        }

        public void Dispose()
        {
            _computer.Close();
        }
    }
}