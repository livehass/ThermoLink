using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Data;

namespace ThermoLink.Desktop.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private string temperature = "-- °C";

        [ObservableProperty]
        private string processor = "Not detected";

        [ObservableProperty]
        private string cooler = "Not connected";

        [ObservableProperty]
        private string sensor = "Unavailable";

        [ObservableProperty]
        private string connectionStatus = "Stopped";

        [RelayCommand]
        private void StartMonitoring()
        {
            ConnectionStatus = "Not yet implemented";
        }

        [RelayCommand]
        private void StopMonitoring()
        {
            ConnectionStatus = "Stopped";
        }
    }
}