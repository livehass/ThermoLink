namespace ThermoLink.Models
{
    internal sealed record DeviceProfile(
        string Id,
        string Brand,
        string Model,
        int VendorId,
        int ProductId,
        int OutputReportLength,
        bool IsValidated
    )
    {
        public string DisplayName => $"{Brand} {Model}";

        public bool Matches(DeviceInfo device)
        {
            return VendorId == device.VendorId &&
                   ProductId == device.ProductId &&
                   OutputReportLength == device.OutputReportLength;
        }
    }
}