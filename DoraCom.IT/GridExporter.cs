using ClosedXML.Excel;

namespace DoraCom.IT;

public static class GridExporter
{
    // Xuất đúng các cột đang hiện và các dòng đang lọc
    public static void Export(DataGridView grid, string title)
    {
        if (grid.Rows.Count == 0) { MessageBox.Show("Không có dữ liệu để xuất."); return; }
        using var dlg = new SaveFileDialog
        {
            Filter = "Excel (*.xlsx)|*.xlsx",
            FileName = $"{title}_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"
        };
        if (dlg.ShowDialog() != DialogResult.OK) return;

        var cols = grid.Columns.Cast<DataGridViewColumn>()
            .Where(c => c.Visible).OrderBy(c => c.DisplayIndex).ToList();
        using var book = new XLWorkbook();
        var sheet = book.Worksheets.Add("Danh sách");
        for (int c = 0; c < cols.Count; c++) sheet.Cell(1, c + 1).Value = cols[c].HeaderText;
        for (int r = 0; r < grid.Rows.Count; r++)
            for (int c = 0; c < cols.Count; c++)
            {
                var source = grid.Rows[r].Cells[cols[c].Index];
                var cell = sheet.Cell(r + 2, c + 1);
                switch (source.Value)
                {
                    case DateTime d: cell.Value = d; cell.Style.DateFormat.Format = "dd/MM/yyyy"; break;
                    case DateOnly o: cell.Value = o.ToDateTime(TimeOnly.MinValue); cell.Style.DateFormat.Format = "dd/MM/yyyy"; break;
                    case decimal m: cell.Value = m; cell.Style.NumberFormat.Format = "#,##0"; break;
                    case int n: cell.Value = n; break;
                    case long l: cell.Value = l; break;
                    default: cell.Value = source.FormattedValue?.ToString() ?? ""; break;
                }
            }
        sheet.Row(1).Style.Font.Bold = true;
        sheet.Columns().AdjustToContents();
        book.SaveAs(dlg.FileName);
        MessageBox.Show("Đã xuất file Excel.", "Thông báo");
    }
}
