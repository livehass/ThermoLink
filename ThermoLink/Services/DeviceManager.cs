using ThermoLink.Devices;
using ThermoLink.Interfaces;

namespace ThermoLink.Services
{
    internal class DeviceManager
    {
        public ICoolerDisplay? ConnectFirst(
            bool includeExperimental = false)
        {
            var factories = new List<Func<ICoolerDisplay>>
            {
                () => new MingyanDisplay(0x8666)
            };

            if (includeExperimental)
            {
                factories.Add(
                    () => new MingyanDisplay(0x8667));

                factories.Add(
                    () => new MingyanDisplay(0x8668));
            }

            foreach (var factory in factories)
            {
                var device = factory();

                bool connected = false;

                try
                {
                    Console.WriteLine(
                        $"Searching for {device.DeviceName}...");

                    connected = device.Connect();

                    if (connected)
                        return device;
                }
                finally
                {
                    if (!connected)
                        device.Dispose();
                }
            }

            return null;
        }
    }
}