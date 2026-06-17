using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lot_decide
{
    public static class EncodingHelper
    {
        private static bool _isRegistered = false;

        /// <summary>
        /// CodePagesEncodingProvider を一度だけ登録する
        /// </summary>
        private static void EnsureRegistered()
        {
            if (_isRegistered) return;
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            _isRegistered = true;
        }

        /// <summary>
        /// Shift_JIS の Encoding を取得
        /// </summary>
        public static Encoding ShiftJIS
        {
            get
            {
                EnsureRegistered();
                return Encoding.GetEncoding("shift_jis");
            }
        }

        /// <summary>
        /// 任意のエンコーディングを安全に取得
        /// </summary>
        public static Encoding GetEncoding(string name)
        {
            EnsureRegistered();
            return Encoding.GetEncoding(name);
        }

        /// <summary>
        /// 任意のコードページ番号でエンコーディングを安全に取得
        /// </summary>
        public static Encoding GetEncoding(int codePage)
        {
            EnsureRegistered();
            return Encoding.GetEncoding(codePage);
        }
    }
}
