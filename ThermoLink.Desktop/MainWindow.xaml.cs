using System.Windows;
using ThermoLink.Desktop.ViewModels;

namespace ThermoLink.Desktop
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            DataContext = new MainViewModel();
        }
    }
}