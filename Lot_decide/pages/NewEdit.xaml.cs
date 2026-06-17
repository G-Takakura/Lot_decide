using System.Collections.ObjectModel;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Input;

namespace Lot_decide.pages
{
    /// <summary>
    /// NewEdit.xaml の相互作用ロジック
    /// </summary>

    public partial class NewEdit : Window
    {
        public string ServerResponse { get; private set; }
        public ObservableCollection<string> Items { get; set; } = new ObservableCollection<string>();
        public NewEdit()
        {
            InitializeComponent();
            this.DataContext = this;
        }
        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            // クリックされたボタンに紐づくデータを取得
            var item = ((FrameworkElement)sender).DataContext as string;
            if (item != null)
            {
                Items.Remove(item);
            }
        }
        private void Lot_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                Items.Add(Lot.Text);
                Lot.Clear();
            }
        }
        private async void Button_Click(object sender, RoutedEventArgs e)
        {
            // 'await' を使用して非同期メソッドの完了を待つ
            if (Items.Count == 0)
            {
                this.DialogResult = false; // 親に「キャンセル扱い」として返すこともできる
                this.Close();
                return;
            }
            await SendItemsToPhpAsync();
            this.DialogResult = true; // ダイアログを閉じる
            this.Close();              // ウィンドウを閉じる
        }
        public async Task SendItemsToPhpAsync()
        {
            string json = JsonSerializer.Serialize(Items);

            using (var client = new HttpClient())
            {
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                // 送信先のPHPスクリプトURLを指定
                var response = await client.PostAsync("http://10.31.24.41/GTA/api/SK/checkLot/", content);
                string responseBody = await response.Content.ReadAsStringAsync(); // ← レスポンス本文を取得
                ServerResponse = responseBody;
                if (response.IsSuccessStatusCode)
                {
                    await SendItemsToPhpAsync2();

                }
                else
                {
                    MessageBox.Show("送信失敗: " + response.StatusCode + "\nサーバーからの返答: " + responseBody);
                }
            }
        }
        public async Task SendItemsToPhpAsync2()
        {
            string json = JsonSerializer.Serialize(Items);

            using (var client = new HttpClient())
            {
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                // 送信先のPHPスクリプトURLを指定
                var response = await client.PostAsync("http://10.31.24.41/GTA/api/SK/checkOldLot/", content);
                string responseBody = await response.Content.ReadAsStringAsync(); // ← レスポンス本文を取得
                ServerResponse = responseBody;

            }
        }
    }

}
