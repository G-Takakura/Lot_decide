using System.Windows;

namespace Lot_decide.pages
{
    /// <summary>
    /// SeriesNumber.xaml の相互作用ロジック
    /// </summary>
    /// 
    public partial class SeriesNumber : Window
    {
        public List<string> ResultList { get; private set; }
        public string RmOhm { get; set; }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            FirstNumber.Text = "1";
            EndNumber.Text = "1000";
            Rm_Ohm.Text = RmOhm;
            Etc.Text = "0000";
        }
        public async void SetRmOhm(string rmOhm)
        {
            this.RmOhm = rmOhm;
        }
        public SeriesNumber()
        {
            InitializeComponent();
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false; // 親ウィンドウのShowDialog()にfalseを返す
            this.Close();              // ウィンドウを閉じる
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            ResultList = new List<string>
            {
                FirstNumber.Text,
                EndNumber.Text,
                Rm_Ohm.Text,
                Etc.Text
            };

            this.DialogResult = true; // モーダルウィンドウを閉じる
            this.Close();
        }

    }
}
