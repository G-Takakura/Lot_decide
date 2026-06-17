using DataModel;

using Lot_decide.pages;
using Lot_decide.Services;
using Microsoft.Win32;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Shapes;
namespace Lot_decide
{
    public partial class MainWindow : Window
    {
        //定数

        private readonly Encoding ShiftJis = EncodingHelper.ShiftJIS;

        private readonly string ApiUrl = "http://10.31.24.41/GTA/api/universal/getpro.php";
        private const int MaxCellLength = 40;
        private const int ProductCodeStartIndex = 24;
        private const int RmOhmStartIndex = 6;
        private const int RmOhmLength = 4;
        private const int SNStartIndex = 10;
        private const int SNLength = 4;
        private const int ApiLotNumberLength = 9;
        private const int ItemsPerPage = 40;

        //フィールド
        public ObservableCollection<DataGridModel> Datas { get; set; } = new ObservableCollection<DataGridModel>();
        public List<string> lines = new List<string>();
        private string? pendingValue = null;
        private DataGridRow? pendingRow = null;
        private string beforeValue = null;
        private string serialname = null;

        //共通関数
        private void InitializeDatas()
        {
            Datas.Clear();
            for (int i = 0; i < 100; i++)
                Datas.Add(new DataGridModel());
        }
        private string GetYearMonthCode()
        {
            int yearLastDigit = DateTime.Now.Year % 10;
            string monthCode = DateTime.Now.Month.ToString();

            switch (DateTime.Now.Month)
            {
                case 10:
                    monthCode = "X";
                    break;
                case 11:
                    monthCode = "Y";
                    break;
                case 12:
                    monthCode = "Z";
                    break;
            }
            return $"{yearLastDigit}{monthCode}";
        }
        //行数カウント
        private int GetValidRowCount()
        {
            if (dataGrid.ItemsSource is not IEnumerable<DataGridModel> lotList)
                return 0;

            return lotList.Count(x =>
                !(string.IsNullOrWhiteSpace(x.LotNo?.Value) &&
                  string.IsNullOrWhiteSpace(x.Rm_Ohm?.Value) &&
                  string.IsNullOrWhiteSpace(x.Etc?.Value) &&
                  string.IsNullOrWhiteSpace(x.SN?.Value) &&
                  string.IsNullOrWhiteSpace(x.BcData?.Value) &&
                  string.IsNullOrWhiteSpace(x.Data?.Value)));
        }
        private ApiResponse? DeserializeApiResponse(string json)
        {
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };

            return JsonSerializer.Deserialize<ApiResponse>(json, options);
        }
        private void SetTextFieldsFromLines()
        {
            Lot.Text = GetLineValue(17);
            Low_Volt.Text = GetLineValue(3);
            High_Volt.Text = GetLineValue(2);
            Customer.Text = GetLineValue(4);
            Kc_Type.Text = GetLineValue(5);
            Etc1.Text = GetLineValue(6);
            Etc2.Text = GetLineValue(19);
        }

        private string GetLineValue(int index)
        {
            return (index >= 0 && index < lines.Count) ? lines[index] : string.Empty;
        }

        private void UpdateLotIfNeeded()
        {
            if (Datas.Count == 0) return;

            string yM = GetYearMonthCode();

            if (string.IsNullOrEmpty(Lot.Text) || Lot.Text.Length < 2 || yM != Lot.Text.Substring(0, 2))
            {
                var parts = Lot.Text.Split('-');
                if (parts.Length != 2) return;
                string numberPart = parts[1];
                string nextNumber = "1".ToString().PadLeft(numberPart.Length, '0');

                string newLotNo = $"{yM}-{nextNumber}";
                Datas[0].LotNo.Value = newLotNo;
                
            }
            else
            {
                Datas[0].LotNo.Value = GetNextSerial(GetLineValue(17));
            }
        }
        //イベント
        //ウィンドウを表示させる際
        public MainWindow()
        {

            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

            InitializeComponent();
            SetWorkNamd();
            dataGrid.ItemsSource = Datas;
        }
        //ウィンドウがロードされたとき
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // Shift_JIS や EUC-JP などのコードページを使えるようにする
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            // 元々の初期化処理
            InitializeDatas();
            if (Lot_decide.@default.Default.CheakTypeStatus)
                option1Menu.IsChecked = true;
            else
                option1Menu.IsChecked = false;
        }

        private void cheakTypeStatus_Checked(object sender, RoutedEventArgs e)
        {
            Lot_decide.@default.Default.CheakTypeStatus = true;
            Lot_decide.@default.Default.Save();
        }

        private void cheakTypeStatus_Unchecked(object sender, RoutedEventArgs e)
        {
            Lot_decide.@default.Default.CheakTypeStatus = false;
            Lot_decide.@default.Default.Save();
        }

        private void Click_NewEdit(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "入力データを一括削除しますか？",
                "確認",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question
            );

            if (result != MessageBoxResult.Yes)
                return;

            InitializeDatas();
        }
        private void ShowError(string message, string? title = null)
        {
            MessageBox.Show(message, title ?? "エラー", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        private void Click_LotCheak(object sender, RoutedEventArgs e)
        {
            int rowCount = GetValidRowCount();
            var subWin = new NewEdit();
            if (subWin.ShowDialog() != true)
                return;
            var response = DeserializeApiResponse(subWin.ServerResponse);
            if (response == null)
            {
                ShowError("サーバーレスポンスの解析に失敗しました");
                return;
            }
            if (response.status == "OK")
            {
                MessageBox.Show(
                    $"OK\n入力数: {rowCount}\n合計仕掛数量: {response.total_shikake}"
                );
                if (rowCount == response.total_shikake) return;

                MessageBox.Show("個数が異なっています");

                return;
            }
            if (response.status == "old")
            {

                MessageBoxResult result = MessageBox.Show(
                    "これより古いロットが存在しますが実行しますか？",
                    "確認",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question
                );
                if (result != MessageBoxResult.Yes) return;

                if (rowCount != response.total_shikake)
                {
                    MessageBox.Show(
                    $"OK\n入力数: {rowCount}\n合計仕掛数量: {response.total_shikake}",
                    "個数が異なっています"
                    );
                    return;
                }
                MessageBox.Show(
                    $"OK\n入力数: {rowCount}\n合計仕掛数量: {response.total_shikake}\n問題ありません",
                    "問題ありません"
                    );

            }
            MessageBox.Show(
                        $"エラー: {response.error_text}\n品目コード: {response.hinmoku}"
                    );
            return;
        }
        private void Click_Stock(object sender, RoutedEventArgs e)
        {
            var subWin = new Stock();
            subWin.SetTypeName(typeBox.Text);
            subWin.ShowDialog();
        }
        private void Click_DebugCOM(object sender, RoutedEventArgs e)
        {
            var subWin = new debug_COM();
            subWin.ShowDialog();
        }
        private async void Click_OpenFile(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Title = "ファイルを選択してください",
                Filter = "idtファイル (*.idt)|*.idt|CSVファイル (*.csv)|*.csv"
            };
            if (dialog.ShowDialog() != true) return;
            var filePath = dialog.FileName;
            string fileName = System.IO.Path.GetFileName(filePath);
            int underscoreIndex = fileName.IndexOf('_');
            string result = "";
       
            if (underscoreIndex == -1) return;
            result = fileName.Substring(0, underscoreIndex);
            typeBox.Text = result;
            string initialFilePath = Lot_decide.@default.Default.ConfigFileRoute + "\\" + result + ".ldt";
            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
            lines.Clear();
            if (File.Exists(initialFilePath))
            {
                foreach (string line in File.ReadLines(initialFilePath, ShiftJis))
                {
                    lines.Add(line);
                }
                SetTextFieldsFromLines();
            }
            else
            {
                MessageBox.Show("設定ファイルがありません。");
                return;
            }
           
            var dataGridModels = await Task.Run(() => FileServices.LoadDataGridModelsFromFile(filePath, 1000));
            Datas.Clear();
            foreach (var p in dataGridModels)
            {
                Datas.Add(p);
            }
            set_Lists();
        }
        private void Click_Save_File(object sender, RoutedEventArgs e)
        {
            var items = dataGrid.ItemsSource?.Cast<DataGridModel>().ToList();
            if (items == null || items.Count == 0) { MessageBox.Show("データがないため保存できません。"); return; }
            var firstLotNo = items[0].LotNo?.Value ?? "";
            var dialog = new SaveFileDialog
            {
                Title = "ファイルを保存してください",
                Filter = "idtファイル (*.idt)|*.idt|CSVファイル (*.csv)|*.csv",
                FileName = $"{typeBox.Text}_{firstLotNo}",
                InitialDirectory = Lot_decide.@default.Default.OutFileRoute
            };
            if (dialog.ShowDialog() != true) return;
            var filePath = dialog.FileName;
            var isIdt = System.IO.Path.GetExtension(filePath).Equals(".idt", StringComparison.OrdinalIgnoreCase);
            try
            {
                using (var writer = new StreamWriter(filePath, false, ShiftJis))
                {
                    foreach (var item in items)
                    {
                        var fields = new[]
                        {
                    item.LotNo?.Value,
                    item.Rm_Ohm?.Value?.ToString(),
                    item.Etc?.Value,
                    item.BcData?.Value,
                    item.Data?.Value
                };

                        var line = string.Join("", fields.Select(f => WrapWithCommaAndQuote(f, isIdt))).Trim(',');
                        writer.WriteLine(line);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"ファイルの保存中にエラーが発生しました:\n{ex.Message}");
            }
        }
        private string WrapWithCommaAndQuote(string value, bool isIdt)
        {
            if (isIdt)
            {
                return $", \"{(value ?? "")}\" ";
            }
            else
            {
                return $",{value}";
            }
        }
        private void set_Lists()
        {
            var typeName = typeBox.Text;
            var apiFilePath = System.IO.Path.Combine(Lot_decide.@default.Default.ConfigFileRoute, $"{typeName}.ldt");
            lines.Clear();
            if (!File.Exists(apiFilePath)) { MessageBox.Show("APIで取得したファイルがありません。"); return; }
            foreach (string line in File.ReadLines(apiFilePath, Encoding.GetEncoding("shift_jis")))
            {
                lines.Add(line);
            }

            SetTextFieldsFromLines();
           
        }
        private void Clicr_SeriesNumber(object sender, RoutedEventArgs e)
        {
            var subWin = new SeriesNumber();
            subWin.SetRmOhm(Low_Volt.Text);
            bool? result = subWin.ShowDialog();
            if (result != true) return;
            List<string> inputValues = subWin.ResultList;
            Datas.Clear();
            int start = int.Parse(inputValues[0]);
            int end = int.Parse(inputValues[1]);
            for (int i = start; i <= end; i++)
            {
                string yM = GetYearMonthCode();
                string padded = i.ToString("D5");
                var model = new DataGridModel();
                model.LotNo.Value = yM + "-" + padded;
                model.Rm_Ohm.Value = inputValues[2];
                model.Etc.Value = inputValues[3];
                model.Data.Value = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
                Datas.Add(model);
            }
        }
        private void dataGrid_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
        {
            if (e.EditingElement is TextBox textBox)
            {
                string editedValue = textBox.Text;
                if (editedValue.Length >= MaxCellLength)
                {
                    pendingValue = editedValue;
                    pendingRow = e.Row;
                }
            }
        }
        private void dataGrid_CurrentCellChanged(object sender, EventArgs e)
        {
            if (pendingRow == null || pendingValue == null) return;

            var row = pendingRow.Item as DataGridModel;
            if (row == null) { ClearPending(); return; }

            if (!string.IsNullOrWhiteSpace(row.BcData?.Value))
            {
                ClearPending();
                return;
            }

            if (IsDuplicateEntry(row, pendingValue))
            {
                ShowErrorAndRemoveRow(row, "同じものが入力されています");
                return;
            }

            if (Lot_decide.@default.Default.CheakTypeStatus && !IsMatchingProductCode(pendingValue, typeBox.Text))
            {
                ShowErrorAndRemoveRow(row, "品名コードが違います");
                return;
            }

            if (!TryUpdateRowWithPendingValue(row, pendingValue, out string errorMessage))
            {
                ShowErrorAndRemoveRow(row, errorMessage);
                return;
            }

            UpdateLotNoIfNeeded(row);
            beforeValue = pendingValue;
            ClearPending();
        }

        private bool IsDuplicateEntry(DataGridModel row, string value)
        {
            return value == beforeValue || Datas.Any(x =>
                !ReferenceEquals(x, row) &&
                x.BcData?.Value != null &&
                x.BcData.Value.Contains(value));
        }

        private bool IsMatchingProductCode(string value, string expectedCode)
        {
            if (value.Length <= ProductCodeStartIndex) return false;

            string after24 = value.Substring(ProductCodeStartIndex);
            int spaceIndex = after24.IndexOf(' ');
            string result = (spaceIndex >= 0) ? after24.Substring(0, spaceIndex) : after24;

       

            return result == expectedCode;
        }

        private bool TryUpdateRowWithPendingValue(DataGridModel row, string value, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (value.Length < SNStartIndex + SNLength)
            {
                errorMessage = "入力データの形式が不正です";
                return false;
            }

            if (!int.TryParse(Low_Volt.Text, out int lowVolt) || !int.TryParse(High_Volt.Text, out int highVolt))
            {
                errorMessage = "電圧設定が不正です";
                return false;
            }

            string rmOhmStr = value.Substring(RmOhmStartIndex, RmOhmLength);
            if (!int.TryParse(rmOhmStr, out int rmOhm))
            {
                errorMessage = "抵抗値が不正です";
                return false;
            }

            row.Rm_Ohm.Value = rmOhmStr;
            row.SN.Value = value.Substring(SNStartIndex, SNLength);
            row.Etc.Value = string.Empty;
            row.BcData.Value = value + "[CEL]" + workName.Text; ;
            row.Data.Value = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");

            if (rmOhm < lowVolt || rmOhm > highVolt)
            {
                errorMessage = $"抵抗値が範囲外です: {lowVolt}Ω 〜 {highVolt}Ω";
                return false;
            }

            return true;
        }

        private void UpdateLotNoIfNeeded(DataGridModel row)
        {
            int index = Datas.IndexOf(row);
            if (index > 0)
            {
                string prevLotNo = Datas[index - 1].LotNo.Value;
                if (!string.IsNullOrEmpty(prevLotNo))
                {
                    row.LotNo.Value = GetNextSerial(prevLotNo);
                }
            }
        }

        private void ShowErrorAndRemoveRow(DataGridModel row, string message)
        {
            MessageBox.Show(message);
            int rowIndex = Datas.IndexOf(row);

            Datas.Remove(row);
            ClearSelection();
            ClearPending();
            FocusThirdColumn(rowIndex);
        }
        private void ClearSelection()
        {
            dataGrid.SelectedIndex = -1;
            dataGrid.UnselectAll();
            Keyboard.ClearFocus();
        }
        private void ClearPending()
        {
            pendingRow = null;
            pendingValue = null;
        }
        private void FocusThirdColumn(int rowIndex)
        {
            if (Datas.Count == 0)
                return;

            // 削除後に存在する行へ補正
            if (rowIndex >= Datas.Count)
                rowIndex = Datas.Count - 1;

            var item = Datas[rowIndex];

            dataGrid.SelectedItem = item;
            dataGrid.CurrentCell = new DataGridCellInfo(item, dataGrid.Columns[2]);
            dataGrid.ScrollIntoView(item, dataGrid.Columns[2]);

            // レイアウト更新後にフォーカス
            dataGrid.Dispatcher.InvokeAsync(() =>
            {
                if (dataGrid.CurrentCell.Column != null)
                {
                    dataGrid.BeginEdit();
                }
            }, System.Windows.Threading.DispatcherPriority.Background);
        }


        private string GetNextSerial(string prev)
        {
            if (string.IsNullOrEmpty(prev)) return "";
            var parts = prev.Split('-');
            if (parts.Length != 2) return "";
            string prefix = parts[0];
            string numberPart = parts[1];

            if (int.TryParse(numberPart, out int num))
            {
                num++;
                string nextNumber = num.ToString().PadLeft(numberPart.Length, '0');
                return $"{prefix}-{nextNumber}";
            }
            return "";
        }
        private async void KeyDown_typeBox(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.Enter) return;

            string typeText = typeBox.Text?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(typeText))
            {
                MessageBox.Show("入力が空です。");
                return;
            }
            typeText = typeText.ToUpperInvariant();
            typeBox.Text = typeText;
            if (typeText.Length == ApiLotNumberLength)
            {
                await HandleApiLotNumberAsync(typeText);
            }
            else
            {
                LoadLocalConfigFile(typeText);
            }
        }
        private async Task HandleApiLotNumberAsync(string lotNumber)
        {
            string response = await PostLotToApiAsync(lotNumber);

            if (response == "APIエラー.ロットNOが正しくありません")
            {
                MessageBox.Show("APIエラー.ロットNOが正しくありません");
                typeBox.Clear();
                return;
            }

            typeBox.Text = response;
            LoadLocalConfigFile(response, true);
        }
        private void LoadLocalConfigFile(string typeName, bool isFromApi = false)
        {
            string filePath = System.IO.Path.Combine(Lot_decide.@default.Default.ConfigFileRoute, $"{typeName}.ldt");
            lines.Clear();

            if (!File.Exists(filePath))
            {
                MessageBox.Show(isFromApi ? "APIで取得したファイルがありません。" : "設定ファイルがありません。");
                return;
            }

            foreach (string line in File.ReadLines(filePath, ShiftJis))
            {
                lines.Add(line);
            }
            SetTextFieldsFromLines();
            UpdateLotIfNeeded();
        }
        private async Task<string> PostLotToApiAsync(string lot)
        {
            using (HttpClient client = new HttpClient())
            {
                var values = new Dictionary<string, string> { { "lot", lot } };
                var content = new FormUrlEncodedContent(values);

                try
                {
                    var response = await client.PostAsync(ApiUrl, content);
                    return await response.Content.ReadAsStringAsync();
                }
                catch (Exception ex)
                {
                    return "通信エラー: " + ex.Message;
                }
            }
        }
        private void Click_ConfigRoute(object sender, RoutedEventArgs e)
        {
            var subWin = new Config();
            subWin.ShowDialog();
        }
        private void Click_Config_Button(object sender, RoutedEventArgs e)
        {
            if (lines.Count == 0)
            {
                MessageBox.Show("品名が読み込まれていません");
                return;
            }
            var subWin = new Config2();
            subWin.SetLines(lines);
            subWin.ShowDialog();
        }
        private void Click_Config_Button2(object sender, RoutedEventArgs e)
        {
           
            var subWin = new Config2();

            subWin.ShowDialog();
        }
        private void Click_Print(object sender, RoutedEventArgs e)
        {
            var allItems = GetAllDataGridItems();
            if (!allItems.Any()) return;

            int rowCount = CountValidRows(allItems);

            if (rowCount == 0) return;

            string defaultStart = allItems.First().LotNo.Value;
            string defaultEnd = (allItems.Count > 1)
                ? allItems[allItems.Count - 2].LotNo.Value
                : allItems.Last().LotNo.Value;

            var dlg = new LotNoRange(defaultStart, defaultEnd) { Owner = this };
            dlg.SetTypeName(typeBox.Text);

            if (!TryLoadConfigFile(typeBox.Text, out string model, out string customer, out string spec))
                return;
            while (dlg.ShowDialog() == true) {
                if (dlg.LotNoEnd == defaultEnd) return;
                var filtered = FilterByLotRange(allItems, dlg.LotNoStart, dlg.LotNoEnd);
                if (!filtered.Any())
                {
                    MessageBox.Show("該当データがありません。");
                    return;
                }

                var doc = CreateDocumentFromData(filtered, ItemsPerPage, model, customer, spec);
                ShowPrintPreview(doc);
                defaultStart= dlg.LotNoEnd;
                dlg = new LotNoRange(defaultStart, defaultEnd) { Owner = this };
                dlg.SetTypeName(typeBox.Text);

            }
        }

        private List<DataGridModel> GetAllDataGridItems()
        {
            return dataGrid.ItemsSource?.Cast<DataGridModel>().ToList() ?? new List<DataGridModel>();
        }

        private int CountValidRows(IEnumerable<DataGridModel> items)
        {
            return items.Count(x => !(string.IsNullOrWhiteSpace(x.LotNo?.Value)
                                   && string.IsNullOrWhiteSpace(x.Rm_Ohm?.Value)
                                   && string.IsNullOrWhiteSpace(x.Etc?.Value)
                                   && string.IsNullOrWhiteSpace(x.SN?.Value)
                                   && string.IsNullOrWhiteSpace(x.BcData?.Value)
                                   && string.IsNullOrWhiteSpace(x.Data?.Value)));
        }

        private bool TryLoadConfigFile(string typeName, out string model, out string customer, out string spec)
        {
            model = customer = spec = string.Empty;
            string filePath = System.IO.Path.Combine(Lot_decide.@default.Default.ConfigFileRoute, $"{typeName}.ldt");

            lines.Clear();
            if (!File.Exists(filePath))
            {
                MessageBox.Show("設定ファイルがありません。");
                return false;
            }

            foreach (string line in File.ReadLines(filePath, ShiftJis))
            {
                lines.Add(line);
            }

            model = (lines.Count > 1) ? lines[1] : string.Empty;
            customer = (lines.Count > 4) ? lines[4] : string.Empty;
            spec = (lines.Count > 5) ? lines[5] : string.Empty;

            return true;
        }

        private List<DataGridModel> FilterByLotRange(List<DataGridModel> allItems, string start, string end)
        {
            return allItems
                .Where(x => string.Compare(x.LotNo.Value, start, StringComparison.Ordinal) >= 0 &&
                            string.Compare(x.LotNo.Value, end, StringComparison.Ordinal) <= 0)
                .ToList();
        }

        private void ShowPrintPreview(FixedDocument doc)
        {
            var previewWin = new PrintPreviewWindow(doc);
            previewWin.ShowDialog();
        }
        private FixedDocument CreateDocumentFromData(List<DataGridModel> data, int pageSize, string model, string customer, string spec)
        {
            double pageWidth = 793.7;  // A4(96DPI)
            double pageHeight = 1122.5;
            FixedDocument doc = new FixedDocument();
            doc.DocumentPaginator.PageSize = new Size(pageWidth, pageHeight);
            int totalPages = (int)Math.Ceiling((double)data.Count / pageSize);

            for (int pageIndex = 0; pageIndex < totalPages; pageIndex++)
            {
                var pageData = data.Skip(pageIndex * pageSize).Take(pageSize).ToList();

                var uc = new test
                {
                    Width = pageWidth,
                    Height = pageHeight,
                    total = totalPages,
                    TabIndex = pageIndex +1
                };
                uc.GenerateFromList(pageData, model, customer, spec);

                FixedPage fixedPage = new FixedPage
                {
                    Width = pageWidth,
                    Height = pageHeight
                };
                fixedPage.Children.Add(uc);

                PageContent pageContent = new PageContent();
                ((IAddChild)pageContent).AddChild(fixedPage);
                doc.Pages.Add(pageContent);
            }

            return doc;
        }
        private void SetWorkNamd()
        {
            string filePath = Lot_decide.@default.Default.MemberFileRoute ;
            if (!File.Exists(filePath))
            {
                MessageBox.Show("メンバーファイルが見つかりませんでした");
                return;
            }
            var lines = File.ReadAllLines(filePath);
            foreach (var line in lines)
            
            {
                AddItemToComboBox(line);
            }
        }
        private void AddItemToComboBox(string content)
        {
            // 新しい ComboBoxItem を作成して Content を設定
            ComboBoxItem item = new ComboBoxItem();
            item.Content = content;

            // ComboBox に追加
            workName.Items.Add(item);
        }
    }

}
