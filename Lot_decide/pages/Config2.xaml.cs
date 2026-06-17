using System.IO;
using System.Text;
using System.Windows;

namespace Lot_decide.pages
{
    /// <summary>
    /// Config2.xaml の相互作用ロジック
    /// </summary>
    public partial class Config2 : Window
    {
        public Config2()
        {
            InitializeComponent();
        }
        public List<string> lines = new List<string>();
        public void SetLines(List<string> lines)
        {
            this.lines = lines;
            MessageBox.Show("設定を読み込みました。");
            Type.Text = lines[0];
            TypeNo.Text = lines[1];
            High.Text = lines[2];
            Low.Text = lines[3];
            Customer.Text = lines[4];
            TypeName.Text = lines[5];
            Flat.Text = lines[18];
            Etc1.Text = lines[19];
            Etc2.Text = lines[6];
            Print.Text = lines[7];
            LotNo.Text = lines[17];
            Type.IsReadOnly = true;
            TypeName.IsReadOnly = true;
            High.IsReadOnly = true;
            Low.IsReadOnly = true;
        }
        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false; // キャンセルで閉じる
        }
        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(Name.Text))
            {
                MessageBox.Show("変更者が入力されていません");
                return;
            }
            string filePath = Lot_decide.@default.Default.ConfigFileRoute + "\\" + Type.Text + ".ldt";
            string chageLogPath = Lot_decide.@default.Default.ConfigFileRoute + "\\" + "変更記録" + ".txt";
            MessageBox.Show(filePath);
            // Shift_JIS対応
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            Encoding enc = Encoding.GetEncoding("shift_jis");

            List<string> lines;

            if (File.Exists(filePath))
            {
                // 既存ファイルを読み込み
                lines = new List<string>(File.ReadAllLines(filePath, enc));
            }
            else
            {
                // 新規作成用の空行リスト（最低限必要な行数を確保）
                // 例: 20行分の空文字を用意
                lines = new List<string>(new string[20]);
            }

            // 必要なら不足行を追加して安全にアクセスできるようにする
            while (lines.Count < 20)
            {
                lines.Add(string.Empty);
            }

            // 値をセット
            lines[0] = Type.Text;
            lines[1] = TypeNo.Text;
            lines[2] = High.Text;
            lines[3] = Low.Text;
            lines[4] = Customer.Text;
            lines[5] = TypeName.Text;
            lines[6] = Etc2.Text;
            lines[7] = Print.Text;
            lines[17] = LotNo.Text;
            lines[18] = Flat.Text;
            lines[19] = Etc1.Text;

            String changeLogEntry = $"{DateTime.Now}: {Type.Text} の設定が変更されました。:変更者{Name.Text}";
            File.AppendAllText(chageLogPath, changeLogEntry + Environment.NewLine, enc);
            // 保存
            File.WriteAllLines(filePath, lines, enc);

            DialogResult = true; // OKで閉じる
        }
    }
}
