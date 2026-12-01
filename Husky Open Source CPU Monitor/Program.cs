namespace Husky_Open_Source_CPU_Monitor
{
    using HidSharp;

    namespace Husky_Open_Source_CPU_Monitor
    {
        internal class Program
        {
            private const int VendorId = 0xAA88;
            private const int ProductId = 0x8666;

            static void Main(string[] args)
            {
                Console.WriteLine("Husky Open Source CPU Monitor");
                Console.WriteLine("Version 0.0.3");
                Console.WriteLine();

                var device = DeviceList.Local
                    .GetHidDevices(VendorId, ProductId)
                    .FirstOrDefault();

                if (device == null)
                {
                    Console.WriteLine("Device not found.");
                    return;
                }

                Console.WriteLine("Device found!");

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
                {
                    try
                    {
                        Console.WriteLine("Device connected!");

                        byte[] buffer = new byte[reportLength];

                        buffer[0] = 0x00;
                        buffer[1] = 55;

                        for (int i = 0; i < 10; i++)
                        {
                            stream.Write(buffer);

                            Console.WriteLine(
                                $"[{i + 1}/10] Test value sent: 55 C"
                            );

                            Thread.Sleep(1000);
                        }

                        Console.WriteLine("Display test completed.");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error: {ex.Message}");
                    }
                }
            }
        }
    }
}