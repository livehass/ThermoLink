using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows;
using ThermoLink.Desktop.ViewModels;

namespace ThermoLink.Desktop
{
    public partial class MainWindow : Window
    {
        private readonly MainViewModel _viewModel;

        private bool _isClosing;
        private bool _allowClose;

        public MainWindow()
        {
            InitializeComponent();

            _viewModel = new MainViewModel();

            DataContext = _viewModel;
        }

        protected override async void OnClosing(
            CancelEventArgs e)
        {
            base.OnClosing(e);

            if (_allowClose || !_viewModel.IsMonitoring)
                return;

            e.Cancel = true;

            if (_isClosing)
                return;

            _isClosing = true;
            IsEnabled = false;

            await _viewModel.StopAndWaitAsync();

            _allowClose = true;

            Close();
        }
    }
}