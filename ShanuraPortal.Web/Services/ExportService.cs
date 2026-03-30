using ClosedXML.Excel;
using System.Reflection;

namespace ShanuraPortal.Web.Services
{
    public class ExportService
    {
        public byte[] GenerateExcel<T>(IEnumerable<T> data, string sheetName)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add(sheetName);
            var properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            
            // Exclude EF Core relationship/navigation properties heuristically
            var columns = properties.Where(p => 
                p.PropertyType.IsPrimitive || 
                p.PropertyType == typeof(string) || 
                p.PropertyType == typeof(decimal) || 
                p.PropertyType == typeof(DateTime) ||
                p.PropertyType == typeof(DateTime?) ||
                p.PropertyType == typeof(TimeSpan) ||
                p.PropertyType == typeof(TimeSpan?)
            ).ToList();

            // Headers
            for (int i = 0; i < columns.Count; i++)
            {
                var cell = worksheet.Cell(1, i + 1);
                cell.Value = columns[i].Name;
                cell.Style.Font.Bold = true;
                cell.Style.Fill.BackgroundColor = XLColor.AirForceBlue;
                cell.Style.Font.FontColor = XLColor.White;
            }

            // Data
            int row = 2;
            foreach (var item in data)
            {
                for (int col = 0; col < columns.Count; col++)
                {
                    var val = columns[col].GetValue(item);
                    var cell = worksheet.Cell(row, col + 1);
                    
                    if (val is DateTime dt) cell.Value = dt.ToString("yyyy-MM-dd HH:mm");
                    else if (val is TimeSpan ts) cell.Value = ts.ToString(@"hh\:mm");
                    else if (val is decimal dec) cell.Value = decimal.ToDouble(dec);
                    else if (val is int || val is long) cell.Value = Convert.ToDouble(val);
                    else cell.Value = val?.ToString() ?? "";
                }
                row++;
            }

            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }
    }
}
