namespace ThermoLink.Models
{
    internal sealed record AppSettings
    {
        public AppSettings()
        {
        }

        public string? SelectedModel { get; init; }

        public int UpdateIntervalMs { get; init; } = 1000;

        public int ReconnectIntervalMs { get; init; } = 3000;
    }
}