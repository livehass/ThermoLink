
using System;
using System.ComponentModel;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using ThermoLink.Desktop.ViewModels;

using Forms = System.Windows.Forms;
using DrawingIcon = System.Drawing.Icon;

namespace ThermoLink.Desktop
{
    public partial class MainWindow : Window
    {
        private readonly MainViewModel _viewModel;

        private readonly Forms.NotifyIcon _trayIcon;
        private readonly Forms.ContextMenuStrip _trayMenu;
        private readonly DrawingIcon _applicationIcon;

        private bool _isExiting;
        private bool _allowClose;

        public MainWindow()
        {
            InitializeComponent();

            _viewModel = new MainViewModel();

            DataContext = _viewModel;

            _applicationIcon = LoadApplicationIcon();

            _trayMenu = new Forms.ContextMenuStrip();

            _trayMenu.Items.Add(
                "Open ThermoLink",
                null,
                (_, _) => ShowMainWindow());

            _trayMenu.Items.Add(
                new Forms.ToolStripSeparator());

            _trayMenu.Items.Add(
                "Exit ThermoLink",
                null,
                async (_, _) => await ExitAsync());

            _trayIcon = new Forms.NotifyIcon
            {
                Icon = _applicationIcon,
                Text = "ThermoLink",
                ContextMenuStrip = _trayMenu,
                Visible = true
            };

            _trayIcon.DoubleClick += (_, _) =>
            {
                ShowMainWindow();
            };
        }

        private static DrawingIcon LoadApplicationIcon()
        {
            var resource = Application.GetResourceStream(
                new Uri(
                    "pack://application:,,,/Assets/thermolink.ico"));

            if (resource == null)
            {
                throw new FileNotFoundException(
                    "ThermoLink icon resource was not found.");
            }

            using var stream = resource.Stream;
            using var icon = new DrawingIcon(stream);

            return (DrawingIcon)icon.Clone();
        }

        private void ShowMainWindow()
        {
            if (_isExiting)
                return;

            Show();

            WindowState = WindowState.Normal;

            Activate();
        }

        protected override void OnStateChanged(EventArgs e)
        {
            base.OnStateChanged(e);

            if (WindowState == WindowState.Minimized &&
                !_isExiting)
            {
                Hide();
            }
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            base.OnClosing(e);

            if (_allowClose)
                return;

            e.Cancel = true;

            if (_isExiting)
                return;

            Dispatcher.BeginInvoke(new Action(() =>
            {
                if (!_isExiting && !_allowClose)
                {
                    Hide();
                }
            }));
        }

        private async Task ExitAsync()
        {
            if (_isExiting)
                return;

            _isExiting = true;

            IsEnabled = false;
            _trayMenu.Enabled = false;

            try
            {
                await _viewModel.StopAndWaitAsync();

                _allowClose = true;

                Close();
            }
            catch (Exception ex)
            {
                _allowClose = false;
                _isExiting = false;

                IsEnabled = true;
                _trayMenu.Enabled = true;

                ShowMainWindow();

                MessageBox.Show(
                    ex.Message,
                    "ThermoLink shutdown error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            _trayIcon.Visible = false;

            _trayIcon.Dispose();
            _trayMenu.Dispose();
            _applicationIcon.Dispose();

            base.OnClosed(e);
        }
    }
}
