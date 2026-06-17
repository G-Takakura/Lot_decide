using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.IO.Ports;

namespace Lot_decide.pages
{
    /// <summary>
    /// debug_COM.xaml の相互作用ロジック
    /// </summary>
    public partial class debug_COM : Window
    {
        private SerialPort _serialPort;
        public debug_COM()
        {
            InitializeComponent();
            RefreshComPortList();
        }
        private void RefreshComPortList()
        {
            ComPortList.ItemsSource = SerialPort.GetPortNames();
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            RefreshComPortList();
        }

        private void ConnectButton_Click(object sender, RoutedEventArgs e)
        {
            var selectedPort = ComPortList.SelectedItem as string;
            if (string.IsNullOrEmpty(selectedPort))
            {
                MessageBox.Show("COMポートを選択してください。");
                return;
            }

            try
            {
                if (_serialPort != null && _serialPort.IsOpen)
                {
                    _serialPort.Close();
                }

                _serialPort = new SerialPort(selectedPort, 9600, Parity.None, 8, StopBits.One);
                _serialPort.DataReceived += SerialPort_DataReceived; // ★受信イベント登録
                _serialPort.Open();
                StatusText.Text = $"{selectedPort} に接続しました。";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"接続エラー: {ex.Message}");
            }
        }


        private void DisconnectButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_serialPort != null && _serialPort.IsOpen)
                {
                    _serialPort.Close();
                    StatusText.Text = "切断しました。";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"切断エラー: {ex.Message}");
            }
        }
        private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                if (_serialPort != null && _serialPort.IsOpen)
                {
                    string data = _serialPort.ReadExisting();
                    Dispatcher.Invoke(() =>
                    {
                        // 必要に応じてUIスレッドでデータを処理
                        MessageBox.Show($"受信データ: {data}");
                    });
                }
            }
            catch (Exception ex)
            {
                Dispatcher.Invoke(() =>
                {
                    MessageBox.Show($"データ受信エラー: {ex.Message}");
                });
            }
        }
    }
}
