using System.Data;
using DoraCom.Core;

namespace DoraCom.IT;

public class ucLicenses : UserControl, IShellPage
{
    private readonly DataGridView _grid = NewGrid();
    private string _keyword = "";
    public string StatusText { get; private set; } = "";
    public event EventHandler? StatusChanged;



    private static DataGridView NewGrid() => new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, MultiSelect = false, AllowUserToAddRows = false,
        RowHeadersVisible = false, BackgroundColor = Color.White,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    };

    private static readonly Dictionary<string, string> Cycles = new()
    {
        ["one_time"] = "Trả một lần", ["monthly"] = "Hàng tháng",
        ["yearly"] = "Hàng năm", ["free"] = "Miễn phí"
    };
    //Cherin 01012027: add filter
    private readonly ucFilterBar _filter = new(
    ("Nhóm phần mềm", "category"), ("Hãng", "vendor"), ("Tình trạng", "state"),
    ("Loại license", "license_type"), ("Bộ phận sử dụng", "managed_by_dept"));
    public ucLicenses()
    {
        var bar = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(8) };
        void Add(string text, Action action, bool enabled)
        {
            var b = new Button { Text = text, AutoSize = true, Enabled = enabled };
            b.Click += (_, _) => Run(action);
            bar.Controls.Add(b);
        }
        bool edit = AuthService.CanEditIT;
        Add("Thêm", () => Edit(null), edit);
        Add("Sửa", () => { if (Row is { } r) Edit(r); }, edit);
        Add("Install", Install, edit);
        Add("Máy đã cài đặt", ShowInstalls, true);
        Add("Ngừng / Dùng lại", Toggle, edit);
        Add("Phần mềm theo máy", () => { using var f = new frmMachineSoftware(); f.ShowDialog(this); Reload(); }, true);
        //Cherin 01012027: add filter
        bar.Controls.Add(_filter);
        _filter.Changed += (_, _) => Run(Reload);
        _grid.CellDoubleClick += (_, e) =>
        {
            if (e.RowIndex >= 0 && edit && Row is { } r) Run(() => Edit(r));
        };

        _grid.Sorted += (_, _) => Number();

        Controls.Add(_grid);
        Controls.Add(bar);
        _grid.RowPrePaint += (_, e) =>
        {
            var row = _grid.Rows[e.RowIndex];
            if (row.DataBoundItem is DataRowView v)
                row.DefaultCellStyle.BackColor = (string)v["state"] switch
                {
                    "Hết hạn" => Color.MistyRose,
                    "Sắp hết hạn" => Color.LightYellow,
                    "Ngừng sử dụng" => Color.Gainsboro,
                    _ => Color.White
                };
        };
        Add("Xuất Excel", () => GridExporter.Export(_grid, "PhanMem"), true);

        _grid.CellFormatting += (_, e) =>
        {
            if (_grid.Columns[e.ColumnIndex].Name == "billing_cycle" &&
                e.Value is string code && Cycles.TryGetValue(code, out var text))
            {
                e.Value = text;
                e.FormattingApplied = true;
            }
        };
        Load += (_, _) => Run(Reload);
    }

    public void Search(string keyword) { _keyword = keyword.Trim(); Run(Reload); }
    private DataRowView? Row => _grid.CurrentRow?.DataBoundItem as DataRowView;

    private static void Headers(DataGridView g, params string[] cols)
    {
        foreach (var c in cols)
        {
            var p = c.Split(':');
            if (g.Columns[p[0]] is { } col) col.HeaderText = p[1];
        }
    }
    //Cherin 01012027: Sắp xếp hiển thị các cột theo thứ tự
    private void ArrangeColumns()
    {
        string[] order = ["stt", "software_code", "software_name", "vendor", "license_type",
        "category", "managed_by_dept", "billing_cycle", "account_email", "purchase_date",
        "invoice_no", "seats", "used", "remain", "expire_date", "state", "price", "note"];
        for (int i = 0; i < order.Length; i++)
            if (_grid.Columns[order[i]] is { } c) c.DisplayIndex = i;

        if (_grid.Columns["stt"] is { } stt) stt.HeaderText = "STT";
        if (_grid.Columns["software_name"] is { } name) name.HeaderText = "Tên PM";
        if (_grid.Columns["seats"] is { } seats) seats.HeaderText = "Số bản đã mua";
        Number();
    }

    private void Number()
    {
        int n = 1;
        foreach (DataGridViewRow row in _grid.Rows) row.Cells["stt"].Value = n++;
    }
    private void Reload()
    {
        var t = LicenseService.GetAll(_keyword);
        t.Columns.Add("stt", typeof(int));
        _filter.Apply(t);
        _grid.DataSource = t;
        Headers(_grid, "software_code:Mã PM", "category:Nhóm PM", "billing_cycle:Chu kỳ",
            "account_email:Email đăng ký", "purchase_date:Ngày mua", "invoice_no:Số hóa đơn", "software_name:Phần mềm", "vendor:Hãng", "license_type:Loại license",
            "seats:Số bản", "used:Đã cài đặt", "remain:Còn lại", "expire_date:Ngày hết hạn",
            "state:Tình trạng", "price:Giá (VNĐ)", "note:Ghi chú");
        Headers(_grid, "managed_by_dept: Bộ phận sử dụng");
        foreach (var hidden in new[] { "id", "license_key", "status" })
            if (_grid.Columns[hidden] is { } h) h.Visible = false;   // key chỉ xem trong ô Sửa
        if (_grid.Columns["price"] is { } price)
        {
            price.DefaultCellStyle.Format = "N0";
            price.DefaultCellStyle.FormatProvider = System.Globalization.CultureInfo.GetCultureInfo("vi-VN");
        }
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
        //var rows = t.Rows.Cast<DataRow>().ToList();
        var rows = t.DefaultView.Cast<DataRowView>().Select(v => v.Row).ToList();
        StatusText = $"Phần mềm: {rows.Count} | Hết hạn: {rows.Count(r => (string)r["state"] == "Hết hạn")}" +
            $" | Sắp hết hạn (30 ngày): {rows.Count(r => (string)r["state"] == "Sắp hết hạn")}";
        StatusChanged?.Invoke(this, EventArgs.Empty);

        ArrangeColumns();
    }

    private void Edit(DataRowView? r)
    {
        TextBox Box(string col) => new() { Text = r?[col].ToString() };
        var name = Box("software_name");
        var vendor = Box("vendor");
        var type = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        type.Items.AddRange(new object[] { "Vĩnh viễn", "Thuê bao", "Miễn phí" });
        type.SelectedItem = r?["license_type"].ToString() ?? "Thuê bao";
        var key = Box("license_key");
        var seats = new NumericUpDown { Minimum = 1, Maximum = 10000, Value = r == null ? 1 : (int)r["seats"] };
        var expire = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", ShowCheckBox = true };
        if (r?["expire_date"] is DateTime d) expire.Value = d;
        else if (r?["expire_date"] is DateOnly o) expire.Value = o.ToDateTime(TimeOnly.MinValue);
        else expire.Checked = false;
        var price = Box("price");
        var note = Box("note");
        //var category = new ComboBox();   // chọn sẵn hoặc tự gõ
        //category.Items.AddRange(new object[] { "OS", "OFFICE", "DESIGN", "SECURITY", "UTILITY", "OTHER" });
        //category.Text = r?["category"].ToString() ?? "OTHER";
        var category = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, BindingContext = new BindingContext() };
        foreach (DataRow row in LicenseService.Categories().Rows) category.Items.Add(row[0]);
        category.SelectedItem = r?["category"].ToString() ?? "Khác";
        var cycle = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        cycle.Items.AddRange(Cycles.Values.ToArray<object>());
        cycle.SelectedItem = Cycles.GetValueOrDefault(r?["billing_cycle"].ToString() ?? "yearly", "Hàng năm");
        type.SelectionChangeCommitted += (_, _) => cycle.SelectedItem =
            type.Text == "Vĩnh viễn" ? "Trả một lần" : type.Text == "Miễn phí" ? "Miễn phí" : "Hàng năm";
        var email = Box("account_email");
        var bought = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", ShowCheckBox = true };
        if (r?["purchase_date"] is DateTime pd) bought.Value = pd;
        else if (r?["purchase_date"] is DateOnly po) bought.Value = po.ToDateTime(TimeOnly.MinValue);
        else bought.Checked = false;
        var invoice = Box("invoice_no");

        if (!Ask(r == null ? "Thêm phần mềm" : "Sửa phần mềm", ("Tên phần mềm (*)", name),
            ("Hãng", vendor), ("Loại license (*)", type), ("License key", key), ("Số bản (*)", seats),
            ("Ngày hết hạn", expire), ("Giá (VNĐ)", price), ("Ghi chú", note),
            ("Nhóm", category), ("Chu kỳ thanh toán", cycle), ("Email đăng ký", email),
            ("Ngày mua", bought), ("Số hóa đơn", invoice))) return;

        var money = price.Text.Replace(".", "").Replace(",", "").Trim();
        if (name.Text.Trim() == "") throw new InvalidOperationException("Yêu cầu nhập đủ thông tin");
        if (money != "" && !money.All(char.IsAsciiDigit)) throw new InvalidOperationException("Giá không hợp lệ.");

        LicenseService.Save(r == null ? null : (int)r["id"], name.Text, vendor.Text, type.Text, key.Text,
            (int)seats.Value, expire.Checked ? DateOnly.FromDateTime(expire.Value) : null,
            money == "" ? null : decimal.Parse(money), note.Text, new SoftwareExtra
            {
                Category = category.Text, Cycle = Cycles.First(c => c.Value == cycle.Text).Key,
                Email = email.Text, InvoiceNo = invoice.Text,
                PurchaseDate = bought.Checked ? DateOnly.FromDateTime(bought.Value) : null
            });
        Reload();
    }

    private void Toggle()
    {
        if (Row is not { } r) return;
        bool retire = (string)r["status"] != "retired";
        var question = retire ? "Ngừng sử dụng" : "Dùng lại";
        if (MessageBox.Show($"{question} {r["software_name"]}?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        LicenseService.SetRetired((int)r["id"], retire);
        Reload();
    }

    private void Install()
    {
        if (Row is not { } r) return;
        using var f = new frmInstallSoftware((int)r["id"], (string)r["software_name"]);
        if (f.ShowDialog(this) == DialogResult.OK) Reload();
    }

    private void ShowInstalls()
    {
        if (Row is not { } r) return;
        int id = (int)r["id"];
        using var f = new Form { Text = $"Máy đã cài đặt {r["software_name"]}", Size = new Size(850, 430), StartPosition = FormStartPosition.CenterParent };
        var grid = NewGrid();
        var remove = new Button { Text = "Gỡ khỏi máy đang chọn", Dock = DockStyle.Bottom, Height = 36, Enabled = AuthService.CanEditIT };
        void Fill()
        {
            grid.DataSource = LicenseService.Installs(id);
            Headers(grid, "asset_code:Mã TS", "asset_name:Thiết bị", "ho_ten:Người dùng",
                "installed_at:Cài đặt lúc", "installed_by:Người cài đặt");
            if (grid.Columns["id"] is { } c) c.Visible = false;
        }
        remove.Click += (_, _) => Run(() =>
        {
            if (grid.CurrentRow?.DataBoundItem is not DataRowView v) return;
            if (MessageBox.Show($"Gỡ khỏi {v["asset_code"]}?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            LicenseService.Remove((int)v["id"]);
            Fill();
        });
        f.Controls.Add(grid);
        f.Controls.Add(remove);
        f.Load += (_, _) => Run(Fill);
        f.ShowDialog(this);
        Reload();
    }

    private bool Ask(string title, params (string Label, Control Input)[] fields)
    {
        var f = new Form   // không dispose ngay để còn đọc giá trị các ô
        {
            Text = title, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false,
            StartPosition = FormStartPosition.CenterParent
        };
        var grid = new TableLayoutPanel { AutoSize = true, ColumnCount = 2, Padding = new Padding(12) };
        foreach (var (label, input) in fields)
        {
            input.Width = 380;
            grid.Controls.Add(new Label { Text = label, AutoSize = true, Margin = new Padding(0, 7, 8, 0) });
            grid.Controls.Add(input);
        }
        var ok = new Button { Text = "Lưu", DialogResult = DialogResult.OK, AutoSize = true };
        grid.Controls.Add(new Label());
        grid.Controls.Add(ok);
        f.Controls.Add(grid);
        f.AcceptButton = ok;
        return f.ShowDialog(this) == DialogResult.OK;
    }

    private static void Run(Action a)
    {
        try { a(); }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi"); }
    }
}
