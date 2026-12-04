using ThermoLink.Models;

namespace ThermoLink.Interfaces
{
    internal interface ICoolerDisplay : IDisposable
    {
        string DeviceName { get; }

        DeviceInfo? Info { get; }

        bool IsConnected { get; }

        bool Connect();

        void SendTemperature(float temperature);
    }
}