using DataModel;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.IO;
namespace Lot_decide.pages
{
    public partial class LotNoRange : Window
    {
        public string LotNoStart { get; private set; }
        public string TypeName { get; set; }
        public string LotNoEnd { get; private set; }
        private static readonly HttpClient client = new HttpClient();
        // ★ 引数付きコンストラクタを追加
        public LotNoRange(string defaultStart, string defaultEnd)
        {
            InitializeComponent();

            // TextBoxに初期値を設定
            txtStart.Text = defaultStart;
            txtEnd.Text = defaultEnd;
        }
        public async void SetTypeName(string typeName)
        {
            this.TypeName = typeName;

            try
            {
                await LoadOrderDataAsync(typeName);
            }
            catch (Exception ex)
            {
                MessageBox.Show("エラー: " + ex.Message);
            }
        }
        // 引数なしコンストラクタ（必要なら残す）
        public LotNoRange() : this(string.Empty, string.Empty)
        {
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            LotNoStart = txtStart.Text.Trim();
            LotNoEnd = txtEnd.Text.Trim();
            DialogResult = true; // キャンセルで閉じる


        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false; // キャンセルで閉じる
        }
        public async Task LoadOrderDataAsync(string search)
        {
            string url = "http://10.31.24.41/GTA/api/universal/getSeiden.php";
            var param = new { search = search };

            try
            {
                var orders = await PostAndDeserializeAsync<List<OrderData>>(url, param);
                dataGrid2.ItemsSource = orders;
            }
            catch (Exception ex)
            {
                MessageBox.Show("データ取得エラー: " + ex.Message);
            }
        }
        private async Task<T> PostAndDeserializeAsync<T>(string url, object param)
        {
            string jsonPost = JsonConvert.SerializeObject(param);
            var content = new StringContent(jsonPost, Encoding.UTF8, "application/json");

            var response = await client.PostAsync(url, content);
            response.EnsureSuccessStatusCode();
            string json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<T>(json);
        }
        private void dataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (dataGrid2.SelectedItem is OrderData selectedRow)
            {
                int snValue = selectedRow.Backlog;
                var frist_parts = txtStart.Text.Split('-');
                string ym = frist_parts[0];
                string numberPart = frist_parts[1];
                int frist_number = int.Parse(frist_parts[1]);
                var end_parts = txtEnd.Text.Split('-');
                int end_number = int.Parse(end_parts[1]);
                if (snValue+ frist_number - 1> end_number)
                {
                    MessageBox.Show("引き当て数が足りません");
                    return;
                }
                snValue = snValue + frist_number - 1;
                txtEnd.Text = $"{ym}-{snValue.ToString().PadLeft(numberPart.Length, '0')}";
      
            }
        }
    }
}


