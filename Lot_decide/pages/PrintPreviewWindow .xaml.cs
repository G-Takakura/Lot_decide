using System.Windows;
using System.Windows.Documents;

namespace Lot_decide.pages
{
    /// <summary>
    /// PrintPreviewWindow.xaml の相互作用ロジック
    /// </summary>
    public partial class PrintPreviewWindow : Window
    {
        public PrintPreviewWindow(FixedDocument document)
        {
            InitializeComponent();
            docViewer.Document = document; // プレビュー表示
        }

    }
}
