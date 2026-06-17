using System.Windows;

namespace Lot_decide.pages
{
    /// <summary>
    /// Config.xaml の相互作用ロジック
    /// </summary>
    public partial class Config : Window
    {
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            configRoute.Text = Lot_decide.@default.Default.ConfigFileRoute;
            outRoute.Text = Lot_decide.@default.Default.OutFileRoute;
            memberRoute.Text = Lot_decide.@default.Default.MemberFileRoute;
        }
        public Config()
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
            Lot_decide.@default.Default.ConfigFileRoute = configRoute.Text;
            Lot_decide.@default.Default.OutFileRoute = outRoute.Text;
            Lot_decide.@default.Default.MemberFileRoute= memberRoute.Text;
            Lot_decide.@default.Default.Save(); // 設定を保存
            this.DialogResult = true; // 親ウィンドウのShowDialog()にtrueを返す
            this.Close();             // ウィンドウを閉じる
        }
    }
}
