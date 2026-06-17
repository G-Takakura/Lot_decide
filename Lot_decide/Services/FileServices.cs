using DataModel;
using System.IO;
using System.Text;

namespace Lot_decide.Services
{
    internal class FileServices
    {
        public static List<DataGridModel> LoadDataGridModelsFromFile(string filePath, int totalRows = 1000)
        {
            var dataGridModel = new List<DataGridModel>();
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

            foreach (var line in File.ReadLines(filePath, Encoding.GetEncoding("shift_jis")))
            {
                var fields = line.Split(',');
                for (int i = 0; i < fields.Length; i++)
                {
                    fields[i] = fields[i].Replace("\"", "").Trim();
                }
                var Load_BcData = fields.Length > 3 ? fields[3] : "";

                var model = new DataGridModel();
                model.LotNo.Value = fields.Length > 0 ? fields[0] : "";
                model.Rm_Ohm.Value = fields.Length > 1 ? fields[1] : "";
                model.Etc.Value = fields.Length > 2 ? fields[2] : "";
                model.SN.Value = (!string.IsNullOrEmpty(Load_BcData) && Load_BcData.Length >= 14) ? Load_BcData.Substring(10, 4) : "";
                model.BcData.Value = Load_BcData;
                model.Data.Value = fields.Length > 4 ? fields[4] : "";

                dataGridModel.Add(model);
            }

            return dataGridModel;
        }
    }
}
