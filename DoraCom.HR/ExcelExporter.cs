using ClosedXML.Excel;
using System.Data;

namespace DoraCom.HR
{
    public static class ExcelExporter
    {
        // Xuất DataTable ra file .xlsx, có tiêu đề, cột STT, định dạng ngày và số
        public static void Export(DataTable table, string path, string title, string exportedBy)
        {
            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Báo cáo");

            int colCount = table.Columns.Count + 1;   // +1 cho cột STT
            const int headerRow = 4;

            // Tiêu đề báo cáo
            ws.Cell(1, 1).Value = title;
            ws.Range(1, 1, 1, colCount).Merge();
            ws.Cell(1, 1).Style.Font.Bold = true;
            ws.Cell(1, 1).Style.Font.FontSize = 16;
            ws.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            ws.Cell(2, 1).Value = $"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}    Người xuất: {exportedBy}";
            ws.Range(2, 1, 2, colCount).Merge();
            ws.Cell(2, 1).Style.Font.Italic = true;
            ws.Cell(2, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            // Dòng tiêu đề cột
            ws.Cell(headerRow, 1).Value = "STT";
            for (int c = 0; c < table.Columns.Count; c++)
                ws.Cell(headerRow, c + 2).Value = table.Columns[c].ColumnName;

            var header = ws.Range(headerRow, 1, headerRow, colCount);
            header.Style.Font.Bold = true;
            header.Style.Font.FontColor = XLColor.White;
            header.Style.Fill.BackgroundColor = XLColor.FromArgb(31, 58, 95);
            header.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            // Dữ liệu
            for (int r = 0; r < table.Rows.Count; r++)
            {
                int excelRow = headerRow + 1 + r;
                ws.Cell(excelRow, 1).Value = r + 1;
                ws.Cell(excelRow, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                for (int c = 0; c < table.Columns.Count; c++)
                {
                    object v = table.Rows[r][c];
                    var cell = ws.Cell(excelRow, c + 2);

                    if (v == DBNull.Value) continue;          // ô trống

                    switch (v)
                    {
                        case DateTime dt:
                            cell.Value = dt;
                            cell.Style.DateFormat.Format = "dd/MM/yyyy";
                            break;
                        case DateOnly d:
                            cell.Value = d.ToDateTime(TimeOnly.MinValue);
                            cell.Style.DateFormat.Format = "dd/MM/yyyy";
                            break;
                        case decimal m:
                            cell.Value = m;
                            cell.Style.NumberFormat.Format = "#,##0";
                            break;
                        case int i:
                            cell.Value = i;
                            break;
                        default:
                            // Ép về chuỗi để mã NV kiểu 20230109 không bị đổi dạng số
                            cell.Value = v.ToString();
                            break;
                    }
                }
            }

            // Kẻ khung, lọc, cố định dòng tiêu đề
            if (table.Rows.Count > 0)
            {
                var body = ws.Range(headerRow, 1, headerRow + table.Rows.Count, colCount);
                body.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                body.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                body.SetAutoFilter();
            }
            ws.SheetView.FreezeRows(headerRow);
            ws.Columns().AdjustToContents();

            wb.SaveAs(path);
        }
    }
}