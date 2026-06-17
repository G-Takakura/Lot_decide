using DataModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows.Controls;
using static System.Net.Mime.MediaTypeNames;
namespace Lot_decide
{
    public partial class test : UserControl
    {
        internal int total;
        internal int TabIndex;
        public test()
        {
            InitializeComponent();

        }

        private double CmToPx(double cm)
        {
            return cm * 96.0 / 2.54;
        }

        /// <summary>
        /// Canvasに番号を描画
        /// </summary>
        public void GenerateFromList(List<DataGridModel> data, string model, string customer, string spec)
        {
            DateTime today = DateTime.Today;

            var todayText = new TextBlock
            {
                Text = today.ToString("yyyy/MM/dd"),
                FontSize = 18
            };
            Canvas.SetLeft(todayText, CmToPx(15.2));
            Canvas.SetTop(todayText, CmToPx(1.8));
            myCanvas.Children.Add(todayText);
            // 数字専用のCanvasをクリア（罫線や固定文字は消さない）
            // 例: numberCanvas.Children.Clear();
            var indexText = new TextBlock
            {
                Text = TabIndex.ToString(),
                FontSize = 13

            };
            Canvas.SetLeft(indexText, CmToPx(17.75));
            Canvas.SetTop(indexText, CmToPx(0.4));
            myCanvas.Children.Add(indexText);
            var totalText = new TextBlock
            {
                Text = total.ToString(),
                FontSize = 13

            };
            Canvas.SetLeft(totalText, CmToPx(18.45));
            Canvas.SetTop(totalText, CmToPx(0.4));
            myCanvas.Children.Add(totalText);
            var customerText = new TextBlock
            {
                Text = customer,
                FontSize = 18
            };
            Canvas.SetLeft(customerText, CmToPx(5));
            Canvas.SetTop(customerText, CmToPx(1.9));
            myCanvas.Children.Add(customerText);

            var IndexNumber = new TextBlock
            {
                Text = data[0].LotNo.Value + "～" + data[data.Count - 1].LotNo.Value,
                FontSize = 13
            };
            Canvas.SetLeft(IndexNumber, CmToPx(16));
            Canvas.SetTop(IndexNumber, CmToPx(0.7));
            myCanvas.Children.Add(IndexNumber);
            var specText = new TextBlock
            {
                Text = spec,
                FontSize = 18
            };
            Canvas.SetLeft(specText, CmToPx(5));
            Canvas.SetTop(specText, CmToPx(2.9));
            myCanvas.Children.Add(specText);
            var modelText = new TextBlock
            {
                Text = model,
                FontSize = 18
            };
            Canvas.SetLeft(modelText, CmToPx(5));
            Canvas.SetTop(modelText, CmToPx(3.8));
            myCanvas.Children.Add(modelText);


            for (int i = 0; i < data.Count; i++)
            {
                // No列
                var tbNo = new TextBlock
                {
                    Text = (i + 1).ToString(),
                    FontSize = 13
                };
                Canvas.SetLeft(tbNo, CmToPx(2.2));
                Canvas.SetTop(tbNo, CmToPx(5.3 + i * 0.5));
                myCanvas.Children.Add(tbNo);

                // Lot列（例）
                var tbLot = new TextBlock
                {
                    Text = data[i].LotNo.Value, // ReactiveProperty<string> の Value プロパティを使用
                    FontSize = 13
                };
                Canvas.SetLeft(tbLot, CmToPx(3.1));
                Canvas.SetTop(tbLot, CmToPx(5.3 + i * 0.5));
                myCanvas.Children.Add(tbLot);
                var tbRm = new TextBlock
                {
                    Text = FormatLotNo(data[i].Rm_Ohm.Value) + "Ω", // ReactiveProperty<string> の Value プロパティを使用
                    FontSize = 13
                };

                Canvas.SetLeft(tbRm, CmToPx(5.1));
                Canvas.SetTop(tbRm, CmToPx(5.3 + i * 0.5));
                myCanvas.Children.Add(tbRm);
                var tbEtc = new TextBlock
                {
                    Text = FormatLotNo(data[i].Etc.Value), // ReactiveProperty<string> の Value プロパティを使用
                    FontSize = 13
                };

                Canvas.SetLeft(tbEtc, CmToPx(10.6));
                Canvas.SetTop(tbEtc, CmToPx(5.3 + i * 0.5));
                myCanvas.Children.Add(tbEtc);

            }
        }
        /// <summary>
        /// 印刷処理
        /// </summary>
        public void PrintFromList(List<DataGridModel> data, string model, string customer, string spec)
        {
            // まず指定行数でCanvasを作る
            GenerateFromList(data, model, customer, spec);
            // 印刷ダイアログ
            PrintDialog pd = new PrintDialog();
            if (pd.ShowDialog() == true)
            {
                // Canvasを印刷
                pd.PrintVisual(myCanvas, "検査表");
            }
        }
        public string FormatLotNo(string lotNo)
        {
            if (string.IsNullOrEmpty(lotNo)) return lotNo;

            // 先頭の '0' をすべて削除
            var result = lotNo.TrimStart('0');

            // 全部0だった場合は "0" にする
            return string.IsNullOrEmpty(result) ? "0" : result;
        }
    }
}