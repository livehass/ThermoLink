namespace ThermoLink.Services
{
    internal static class CpuTemperatureSelector
    {
        public static int GetPriority(string sensorName)
        {
            string name = sensorName.Trim().ToUpperInvariant();

            if (name.Contains("TCTL/TDIE"))
                return 100;

            if (name.Contains("CCD"))
            {
                if (name.Contains("AVERAGE"))
                    return 50;

                return 70;
            }

            if (name.Contains("TDIE"))
                return 95;

            if (name == "CPU PACKAGE")
                return 90;

            if (name.Contains("TCTL"))
                return 85;

            if (name == "CORE MAX")
                return 80;

            if (name.StartsWith("CPU CORE #") ||
                name.StartsWith("CORE #") ||
                name == "CPU CORE" ||
                name == "CORE")
                return 60;

            if (name == "CORE AVERAGE")
                return 50;

            return 0;
        }
    }
}