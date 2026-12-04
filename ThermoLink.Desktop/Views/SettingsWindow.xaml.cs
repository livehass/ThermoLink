using System.Windows;
using ThermoLink.Desktop.ViewModels;

namespace ThermoLink.Desktop.Views
{
    public partial class SettingsWindow : Window
    {
        private readonly SettingsViewModel _viewModel;

        public SettingsWindow()
        {
            InitializeComponent();
            _viewModel = new SettingsViewModel();
            DataContext = _viewModel;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel.TrySave())
                DialogResult = true;
        }
    }
}
