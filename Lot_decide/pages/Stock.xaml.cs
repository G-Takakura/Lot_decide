using DataModel;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text;
using System.Windows;
namespace Lot_decide.pages
{
    /// <summary>
    /// Stock.xaml の相互作用ロジック
    /// </summary>


    public partial class Stock : Window
    {
        public string TypeName { get; set; }
        private static readonly HttpClient client = new HttpClient();
        public Stock()
        {
            InitializeComponent();
        }
        public async void SetTypeName(string typeName)
        {
            this.TypeName = typeName;
            typeTitle.Text = typeName;

            try
            {
                await LoadOrderDataAsync(typeName);
                await SearchProductOrdersAsync(typeName);
            }
            catch (Exception ex)
            {
                MessageBox.Show("エラー: " + ex.Message);
            }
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
        public async Task SearchProductOrdersAsync(string search)
        {
            string url = "http://10.31.24.41/GTA/form/sk/decideLot/php/search/";
            var param = new { search = search };

            try
            {
                var apiResponse = await PostAndDeserializeAsync<ApiResponse2>(url, param);
                var order = apiResponse?.data;

                if (order != null)
                {
                    Customer.Text = order.customer;
                    Label.Text = order.label;
                    Flatness.Text = order.flatness;
                    Printing.Text = order.printing;
                    Remarks.Text = order.remarks;
                }
                else
                {
                    MessageBox.Show("データがありません。");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("検索通信エラー: " + ex.Message);
            }
        }
    }
}
