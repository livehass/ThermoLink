namespace ThermoLink.Interfaces
{
    internal interface ICoolerDisplay : IDisposable
    {
        string DeviceName { get; }

        bool IsConnected { get; }

        bool Connect();

        void SendTemperature(float temperature);
    }
}