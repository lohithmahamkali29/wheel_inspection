using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Wheel_inspection
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        // ===== Header menu =====
        private void ModelDataMenuItem_Click(object sender, RoutedEventArgs e)
        {
            // TODO: open model data
        }

        private void ModbusSettingsMenuItem_Click(object sender, RoutedEventArgs e)
        {
            // TODO: open modbus settings
        }

        // ===== Camera controls (to be wired later) =====
        private void ConnectButton_Click(object sender, RoutedEventArgs e)
        {
            // TODO: connect to selected camera device
        }

        private void DisconnectButton_Click(object sender, RoutedEventArgs e)
        {
            // TODO: disconnect camera
        }

        private void StartLiveButton_Click(object sender, RoutedEventArgs e)
        {
            // TODO: start live preview into CaptureImage
        }

        private void StopLiveButton_Click(object sender, RoutedEventArgs e)
        {
            // TODO: stop live preview
        }

        private void CaptureButton_Click(object sender, RoutedEventArgs e)
        {
            // TODO: grab a single frame into CaptureImage
        }

        private void InspectButton_Click(object sender, RoutedEventArgs e)
        {
            // TODO: run inspection, render output into ResultImage
        }
    }
}