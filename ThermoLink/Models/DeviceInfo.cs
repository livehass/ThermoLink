namespace ThermoLink.Models
{
    internal sealed record DeviceInfo(
        int VendorId,
        int ProductId,
        string ReleaseNumber,
        int OutputReportLength,
        string? Manufacturer,
        string? ProductName
    );
}