namespace ThermoLink.Models
{
    internal sealed record MonitoringSnapshot(
        float? Temperature,
        string? Processor,
        string? Sensor,
        string Cooler,
        ConnectionState State
    );
}