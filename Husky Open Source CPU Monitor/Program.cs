using HidSharp;
using Husky_Open_Source_CPU_Monitor.Services;

namespace Husky_Open_Source_CPU_Monitor
{
    internal class Program
    {
        private const int VendorId = 0xAA88;
        private const int ProductId = 0x8666;

        static void Main(string[] args)
        {
            Console.WriteLine("Husky Open Source CPU Monitor");
            Console.WriteLine("Version 0.0.5");
            Console.WriteLine();

            var device = DeviceList.Local
                .GetHidDevices(VendorId, ProductId)
                .FirstOrDefault();

            if (device == null)
            {
                Console.WriteLine("Device not found.");
                return;
            }

            int reportLength = device.GetMaxOutputReportLength();

            if (reportLength != 11)
            {
                Console.WriteLine("Unexpected report length.");
                return;
            }

            if (!device.TryOpen(out HidStream stream))
            {
                Console.WriteLine("Failed to open device.");
                return;
            }

            using (stream)
            using (var temperatureService = new TemperatureService())
            {
                Console.WriteLine("Husky Glacier connected!");
                Console.WriteLine("Monitoring CPU temperature...");
                Console.WriteLine("Press Ctrl+C to stop.");
                Console.WriteLine();

                byte[] buffer = new byte[reportLength];

                buffer[0] = 0x00;

                try
                {
                    stream.WriteTimeout = 3000;

                    int cycle = 0;

                    while (true)
                    {
                        cycle++;

                        Console.WriteLine($"\n--- Cycle {cycle} ---");

                        Console.WriteLine("[1] Reading CPU temperature...");

                        float? temperature =
                            temperatureService.GetCpuTemperature();

                        Console.WriteLine("[2] Temperature reading completed.");

                        if (temperature.HasValue)
                        {
                            byte displayTemperature = (byte)Math.Clamp(
                                Math.Round(temperature.Value), 0, 99
                            );

                            buffer[1] = displayTemperature;

                            Console.WriteLine("[3] Writing HID report...");

                            stream.Write(buffer);

                            Console.WriteLine("[4] HID report sent successfully.");

                            Console.WriteLine(
                                $"CPU: {temperature.Value:F1} C | " +
                                $"Display: {displayTemperature} C"
                            );
                        }
                        else
                        {
                            Console.WriteLine("Temperature unavailable.");
                        }

                        Console.WriteLine("[5] Waiting for next cycle...");

                        Thread.Sleep(1000);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.ToString());
                }
            }
        }
    }
}