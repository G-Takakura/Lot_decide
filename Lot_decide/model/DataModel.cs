using Reactive.Bindings;

namespace DataModel
{
    /// ロールプレイングゲーム♪
    /// やったことない人も（OK！）
    /// マリオと旅にでよう ドラマをつくろう
    /// ロールプレイングゲーム♪
    /// やりつくした人も（カモーン！）
    /// まんぞくさせますマリオです♪
    /// （オーイエー！）
    /// 「スーパーファミコンソフト」
    /// スーパーマリオRPG
    /// 「スーパーファミコンが 4000円安くなるクーポン券つき！」

    public class DataGridModel
    {
        public ReactiveProperty<string> LotNo { get; } = new ReactiveProperty<string>();
        public ReactiveProperty<string> Rm_Ohm { get; } = new ReactiveProperty<string>();
        public ReactiveProperty<string> Etc { get; } = new ReactiveProperty<string>();
        public ReactiveProperty<string> SN { get; } = new ReactiveProperty<string>();
        public ReactiveProperty<string> BcData { get; } = new ReactiveProperty<string>();
        public ReactiveProperty<string> Data { get; } = new ReactiveProperty<string>();
    }
    public class ApiResponse
    {
        public string status { get; set; }
        public string hinmoku { get; set; }
        public int total_shikake { get; set; }
        public string error_text { get; set; } // エラー時のみ値が入る
    }
    public class ProductOrder
    {
        public int id { get; set; }
        public string product { get; set; }
        public string customer { get; set; }
        public string label { get; set; }
        public string flatness { get; set; }
        public string printing { get; set; }
        public string remarks { get; set; }




    }

    public class ApiResponse2
    {
        public string status { get; set; }
        public string message { get; set; }
        public ProductOrder data { get; set; }
    }

    public class OrderData
    {
        public string SeidenNo { get; set; }
        public string Limit { get; set; }
        public int Order { get; set; }
        public int Backlog { get; set; }
        public int Reserved { get; set; }
        public string Etc { get; set; }
    }
    public class inspectionData
    {
        public string Lot1 { get; }
        public string Lot2 { get; }
        public string Lot3 { get; }
        public string Lot4 { get; }
        public string Lot5 { get; }
        public string Lot6 { get; }
        public string Lot7 { get; }

    }
}