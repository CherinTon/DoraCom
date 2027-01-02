using System.Data;
using ClosedXML.Excel;
using DoraCom.Core;

namespace DoraCom.HR;

public class ucAttendance : UserControl
{
    private readonly DateTimePicker _from = DatePicker(new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1));
    private readonly DateTimePicker _to = DatePicker(DateTime.Today);
    private readonly ucStatusBar _status = new();

    private static DateTimePicker DatePicker(DateTime value) =>
        new() { Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Width = 130, Value = value };
    private static Label Caption(string text) =>
        new() { Text = text, AutoSize = true, Margin = new Padding(6, 6, 2, 0) };
    private string Period => $"{_from.Value:dd/MM/yyyy} - {_to.Value:dd/MM/yyyy}";

    private readonly ComboBox _dept = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 180 };
    private readonly TextBox _search = new() { PlaceholderText = "Tìm mã NV, họ tên...", Width = 220 };
    private readonly DataGridView _grid = NewGrid();

    private static DataGridView NewGrid() => new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, MultiSelect = false, AllowUserToAddRows = false,
        RowHeadersVisible = false, BackgroundColor = Color.White,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        ColumnHeadersHeight = 40, ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    };

    public ucAttendance()
    {
        Dock = DockStyle.Fill;
        var bar = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(14, 10, 14, 6) };
        var excel = new Button { Text = "Xuất Excel", AutoSize = true };

        // Margin(trái, trên, phải, dưới): số "trái" là khoảng cách với ô đứng trước
        _to.Margin = new Padding(3);
        _dept.Margin = new Padding(30, 3, 3, 3);
        excel.Margin = new Padding(30, 2, 3, 3);
        var toCaption = Caption("Đến:");
        toCaption.Margin = new Padding(30, 6, 2, 0);

        bar.Controls.AddRange(new Control[] { Caption("Từ:"), _from, toCaption, _to, _dept, excel });
        var holder = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(12),          // khoảng cách quanh bảng
            BackColor = Color.WhiteSmoke
        };
        _grid.BorderStyle = BorderStyle.None;
        holder.Controls.Add(_grid);
        Controls.Add(holder);
        Controls.Add(bar);
        Controls.Add(_status);


        _from.ValueChanged += (_, _) => Run(Reload);
        _to.ValueChanged += (_, _) => Run(Reload);
        _dept.SelectionChangeCommitted += (_, _) => Run(Reload);
        _search.TextChanged += (_, _) => Run(Reload);
        excel.Click += (_, _) => Run(Export);
        _grid.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) Run(Detail); };
        Load += (_, _) => Run(() =>
        {
            _dept.Items.Add("Tất cả phòng ban");
            _dept.Items.AddRange(StaffService.GetDepts().ToArray<object>());
            _dept.SelectedIndex = 0;
            Reload();
        });
    }

    public void Search(string keyword) { _search.Text = keyword; }

    private static void Headers(DataGridView g, params string[] cols)
    {
        foreach (var c in cols)
        {
            var p = c.Split(':');
            if (g.Columns[p[0]] is { } col) col.HeaderText = p[1];
        }
    }

    private void Reload()
    {
        var dept = _dept.SelectedIndex > 0 ? _dept.Text : "";
        if (_from.Value.Date > _to.Value.Date)
        {
            _grid.DataSource = null;
            _status.Message = "Từ ngày phải nhỏ hơn hoặc bằng Đến ngày";
            return;
        }
        var t = AttendanceService.Summary(_from.Value, _to.Value, dept, _search.Text);
        _grid.DataSource = t;
        //_status.Message = $"Tổng: {t.Rows.Count} nhân viên   |   Từ {Period}";
        int nghi = t.Rows.Cast<DataRow>().Count(r => r["end_date"] != DBNull.Value);
        _status.Message = $"Tổng: {t.Rows.Count} nhân viên" +
            (nghi > 0 ? $" ({nghi} đã nghỉ việc)" : "") + $"   |   Từ {Period}";
        Headers(_grid, "end_date:Ngày nghỉ việc");
        Headers(_grid, "staff_id:Mã NV", "ho_ten:Họ tên", "dept_name:Phòng ban", "total_days:Tổng công",
            "leave_days:Nghỉ phép", "absent_days:Nghỉ không phép", "late_times:Lần muộn", "late_minutes:Phút muộn",
            "early_times:Lần về sớm", "ot_hours:Giờ tăng ca");
    }

    // Bảng công từng ngày của một người; nhấp đúp để sửa
    private void Detail()
    {
        if (_grid.CurrentRow?.DataBoundItem is not DataRowView person) return;
        var id = (string)person["staff_id"];
        using var f = new Form
        {
            Text = $"Bảng công {Period} - {id} - {person["ho_ten"]}",
            Size = new Size(1000, 650), StartPosition = FormStartPosition.CenterParent
        };
        var grid = NewGrid();
        void Fill()
        {
            grid.DataSource = AttendanceService.Days(id, _from.Value, _to.Value);
            Headers(grid, "work_date:Ngày", "check_in:Giờ vào", "check_out:Giờ ra", "late_minutes:Phút muộn",
                "early_minutes:Phút về sớm", "ot_hours:Giờ tăng ca", "work_day:Công",
                "status:Tình trạng", "edited_by:Người sửa");
            if (grid.Columns["id"] is { } c) c.Visible = false;
        }
        grid.CellDoubleClick += (_, e) => Run(() =>
        {
            if (e.RowIndex < 0 || !AuthService.CanEditStaff) return;
            if (grid.Rows[e.RowIndex].DataBoundItem is DataRowView day && EditDay(day)) Fill();
        });
        f.Controls.Add(grid);
        f.Load += (_, _) => Run(Fill);
        f.ShowDialog(this);
        Reload();
    }

    private bool EditDay(DataRowView day)
    {
        using var f = new Form
        {
            Text = "Sửa công", ClientSize = new Size(320, 180), FormBorderStyle = FormBorderStyle.FixedDialog,
            StartPosition = FormStartPosition.CenterParent, MaximizeBox = false, MinimizeBox = false
        };
        var type = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Left = 110, Top = 15, Width = 190 };
        type.Items.AddRange(new object[] { "Đi làm", "Nghỉ phép", "Nghỉ không phép" });
        var status = day["status"].ToString();
        type.SelectedItem = status is "Nghỉ phép" or "Nghỉ không phép" ? status : "Đi làm";
        var tin = new TextBox { Text = day["check_in"].ToString(), Left = 110, Top = 55, Width = 190 };
        var tout = new TextBox { Text = day["check_out"].ToString(), Left = 110, Top = 95, Width = 190 };
        var ok = new Button { Text = "Lưu", Left = 225, Top = 135, DialogResult = DialogResult.OK };
        f.Controls.AddRange(new Control[] { type, tin, tout, ok });
        string[] labels = ["Loại", "Giờ vào (HH:mm)", "Giờ ra (HH:mm)"];
        for (int i = 0; i < labels.Length; i++)
            f.Controls.Add(new Label { Text = labels[i], Left = 10, Top = 18 + i * 40, AutoSize = true });
        f.AcceptButton = ok;
        if (f.ShowDialog(this) != DialogResult.OK) return false;

        static TimeOnly? Time(string s) => TimeOnly.TryParse(s, out var t) ? t : null;
        AttendanceService.SaveDay((int)day["id"], Time(tin.Text), Time(tout.Text),
            type.Text == "Đi làm" ? null : type.Text);
        return true;
    }

    private void Export()
    {
        if (_grid.DataSource is not DataTable t) return;
        using var dlg = new SaveFileDialog { Filter = "Excel|*.xlsx", FileName = $"ChamCong_{_from.Value:ddMMyyyy}_{_to.Value:ddMMyyyy}.xlsx" };
        if (dlg.ShowDialog() != DialogResult.OK) return;
        using var book = new XLWorkbook();
        var sheet = book.Worksheets.Add("Chấm công");
        sheet.Cell(1, 1).InsertTable(t);
        for (int i = 0; i < t.Columns.Count; i++)
            sheet.Cell(1, i + 1).Value = _grid.Columns[t.Columns[i].ColumnName]!.HeaderText;
        sheet.Columns().AdjustToContents();
        book.SaveAs(dlg.FileName);
        MessageBox.Show("Đã xuất file Excel.", "Thông báo");
    }

    private static void Run(Action a)
    {
        try { a(); }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi"); }
    }
}
