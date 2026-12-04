using HidSharp;
using ThermoLink.Interfaces;

namespace ThermoLink.Devices
{
    internal class MingyanDisplay : ICoolerDisplay
    {
        private const int VendorId = 0xAA88;
        private const int ReportLength = 11;

        private readonly int _productId;

        private HidStream? _stream;

        private readonly byte[] _buffer = new byte[ReportLength];

        public MingyanDisplay(int productId = 0x8666)
        {
            _productId = productId;
        }

        public string DeviceName =>
            $"Mingyan Digital Display (AA88:{_productId:X4})";

        public bool IsConnected => _stream != null;

        public bool Connect()
        {
            if (IsConnected)
                return true;

            var devices = DeviceList.Local
                .GetHidDevices(VendorId, _productId);

            foreach (var device in devices)
            {
                if (device.GetMaxOutputReportLength() != ReportLength)
                    continue;

                if (!device.TryOpen(out HidStream stream))
                    continue;

                _stream = stream;

                _stream.WriteTimeout = 3000;

                return true;
            }

            return false;
        }

        public void SendTemperature(float temperature)
        {
            if (_stream == null)
            {
                throw new InvalidOperationException(
                    "Device is not connected.");
            }

            if (!float.IsFinite(temperature) || temperature <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(temperature));
            }

            byte displayValue = (byte)Math.Clamp(
                Math.Round(temperature), 0, 99);

            _buffer[0] = 0x00;
            _buffer[1] = displayValue;

            _stream.Write(_buffer);
        }

        public void Dispose()
        {
            var stream = _stream;

            _stream = null;

            stream?.Dispose();
        }
    }
}