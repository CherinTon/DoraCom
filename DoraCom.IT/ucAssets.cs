using System.Data;
using DoraCom.Core;

namespace DoraCom.IT;

public class ucAssets : UserControl, IShellPage
{
    private readonly DataGridView _grid = new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        MultiSelect = false,
        AllowUserToAddRows = false,
        RowHeadersVisible = false,
        BackgroundColor = Color.White,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    };

    private string _keyword = "";
    //Cherin 01012027: add bộ lọc
    private readonly ucFilterBar _filter = new(
    ("Loại thiết bị", "asset_type_name"), ("Vị trí", "location"),
    ("Bộ phận", "dept_name"), ("Trạng thái", "status_text"), ("Bảo hành", "warranty_state"));


    public string StatusText { get; private set; } = "";
    public event EventHandler? StatusChanged;

    public ucAssets()
    {
        var bar = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            Padding = new Padding(8)
        };

        void Add(string text, Action action, bool enabled)
        {
            var b = new Button { Text = text, AutoSize = true, Enabled = enabled };
            b.Click += (_, _) => Run(action);
            bar.Controls.Add(b);
        }

        bool edit = AuthService.CanEditIT;
        Add("Thêm", () => Edit(null), edit);
        Add("Sửa", () => { if (Row is { } r) Edit(r); }, edit);
        Add("Cấp phát", Assign, edit);
        //Add("Thu hồi", () => Move(["dang_dung"], "trong_kho", "thu_hoi", "Thu hồi"), edit);
        Add("Thu hồi", Withdraw, edit);
        _grid.MultiSelect = true;
        Add(" Bảo hành", Renew, edit);
        Add("Gửi sửa", () => Move(["trong_kho"], "sua_chua", "sua_chua", "Gửi sửa"), edit);
        Add("Sửa xong", () => Move(["sua_chua"], "trong_kho", "hoan_thanh_sua_chua", "Sửa xong"), edit);
        Add("Thanh lý", () => Move(["trong_kho", "sua_chua"], "thanh_ly", "thanh_ly", "Thanh lý"), edit);
        Add("Lịch sử", History, true);
        Add("PM đã cài", () => { if (Row is { } r) { using var f = new frmMachineSoftware((string)r["asset_code"]); f.ShowDialog(this); } }, true);
        bar.Controls.Add(_filter);
        _filter.Changed += (_, _) => Run(Reload);
        _grid.CellDoubleClick += (_, e) =>      // click để sửa
        {
            if (e.RowIndex >= 0 && edit && Row is { } r) Run(() => Edit(r));
        };

        Controls.Add(_grid);
        Controls.Add(bar);
        Add("Xuất Excel", () => GridExporter.Export(_grid, "ThietBi"), true);

        // Tô đỏ: nhân viên đang giữ thiết bị đã nghỉ việc, cần thu hồi.
        _grid.RowPrePaint += (_, e) =>
        {
            if (e.RowIndex < 0 || e.RowIndex >= _grid.Rows.Count) return;
            var row = _grid.Rows[e.RowIndex];
            if (row.DataBoundItem is DataRowView v && v["recall"] != DBNull.Value &&
                (bool)v["recall"])
                row.DefaultCellStyle.BackColor = Color.MistyRose;
        };

        //Cherin 01/01/2027: bảo hành thiết bị Quá hạn tô đỏ, còn dưới 30 ngày tô vàng:
        _grid.CellFormatting += (_, e) =>
        {
            if (e.RowIndex < 0 || _grid.Columns[e.ColumnIndex].Name != "warranty_end") return;
            if (_grid.Rows[e.RowIndex].DataBoundItem is not DataRowView v ||
                (string)v["status"] == "thanh_ly") return;
            DateTime? end = e.Value switch
            {
                DateTime d => d,
                DateOnly o => o.ToDateTime(TimeOnly.MinValue),
                _ => null
            };
            if (end < DateTime.Today) e.CellStyle!.BackColor = Color.LightCoral;
            else if (end <= DateTime.Today.AddDays(30)) e.CellStyle!.BackColor = Color.Gold;
        };
        Load += (_, _) => Run(Reload);
    }

    public void Search(string keyword)
    {
        _keyword = keyword;
        Run(Reload);
    }

    private DataRowView? Row => _grid.CurrentRow?.DataBoundItem as DataRowView;

    private void Reload()
    {
        var t = AssetService.GetAll(_keyword);

        t.Columns.Add("warranty_state", typeof(string));
        foreach (DataRow row in t.Rows)
        {
            DateTime? end = row["warranty_end"] switch
            {
                DateTime d => d,
                DateOnly o => o.ToDateTime(TimeOnly.MinValue),
                _ => null
            };
            row["warranty_state"] = end == null ? "Không có hạn"
                : end < DateTime.Today ? "Hết hạn"
                : end <= DateTime.Today.AddDays(30) ? "Sắp hết hạn" : "Còn hạn";
        }
        _filter.Apply(t);

        _grid.DataSource = t;

        string[] cols =
        [
            "asset_code:Mã TS",
            "asset_name:Tên thiết bị",
            "asset_type_name:Loại thiết bị",
            "brand:Hãng",
            "model:Model",
            "serial_no:Serial Number",
            "status_text:Trạng thái",
            "staff_id:Mã NV",
            "ho_ten:Người dùng",
            "dept_name:Bộ phận",
            "location:Vị trí",
            "buy_date:Ngày mua",
            "warranty_end:Bảo hành",
            "purchase_price:Giá",
            "note:Ghi chú"
        ];

        foreach (var c in cols)
        {
            var p = c.Split(':');
            if (_grid.Columns.Contains(p[0]))
                _grid.Columns[p[0]]!.HeaderText = p[1];
        }

        foreach (var hidden in new[] { "id", "status", "asset_type", "managed_by_dept", "recall", "warranty_state" })
            if (_grid.Columns.Contains(hidden))
                _grid.Columns[hidden]!.Visible = false;
        //Cherin 31/12/2026 điều chỉnh hiển thị giá tiền và căn chỉnh table
        // 1. Giá tiền có dấu chấm: 17.000.000
        if (_grid.Columns["purchase_price"] is { } price)
        {
            price.DefaultCellStyle.Format = "N0";
            price.DefaultCellStyle.FormatProvider = System.Globalization.CultureInfo.GetCultureInfo("vi-VN");
            price.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            price.HeaderText = "Giá mua (VNĐ)";
        }

        // 2. Độ rộng cột (đơn vị pixel)
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
        void W(string col, int width)
        {
            if (_grid.Columns[col] is { } c) c.Width = width;
        }
        W("asset_code", 100);
        W("asset_name", 280);
        W("asset_type_name", 120);
        W("brand", 100);
        W("model", 140);
        W("serial_no", 150);
        W("location", 170);
        W("status_text", 90);
        W("staff_id", 90);
        W("ho_ten", 160);
        W("dept_name", 80);
        W("buy_date", 100);
        W("warranty_end", 100);
        W("purchase_price", 100);

        // Cột Ghi chú lấp phần còn trống, tối thiểu 250
        if (_grid.Columns["note"] is { } note)
        {
            note.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            note.MinimumWidth = 250;
        }

        //var rows = t.Rows.Cast<DataRow>().ToList();
        var rows = t.DefaultView.Cast<DataRowView>().Select(v => v.Row).ToList();
        StatusText =
            $"Tổng: {rows.Count} | Đang dùng: {rows.Count(r => (string)r["status"] == "dang_dung")}" +
            $" | Trong kho: {rows.Count(r => (string)r["status"] == "trong_kho")}" +
            $" | Đang sửa: {rows.Count(r => (string)r["status"] == "sua_chua")}" +
            $" | Cần thu hồi: {rows.Count(r => (bool)r["recall"])}";

        StatusChanged?.Invoke(this, EventArgs.Empty);
    }
    private void Withdraw()
    {
        if (Row is not { } r) return;
        if (MessageBox.Show($"Thu hồi {r["asset_code"]} về Kho IT?", "Xác nhận",
                MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        AssetAssignService.Return((int)r["id"], "Thu hồi về kho");
        Reload();
    }
    private static DateTimePicker Picker(object? value)
    {
        var p = new DateTimePicker
        {
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "dd/MM/yyyy",
            ShowCheckBox = true
        };

        if (value is DateTime d) p.Value = d;
        else if (value is DateOnly o) p.Value = o.ToDateTime(TimeOnly.MinValue);
        else p.Checked = false;

        return p;
    }

    private static DateOnly? Date(DateTimePicker p) =>
        p.Checked ? DateOnly.FromDateTime(p.Value) : null;

    private static decimal? DecimalOrNull(TextBox box)
    {
        var s = box.Text.Replace(".", "").Replace(",", "").Replace(" ", "");
        if (s == "") return null;
        if (!decimal.TryParse(s, System.Globalization.NumberStyles.None,
                System.Globalization.CultureInfo.InvariantCulture, out var value))
            throw new InvalidOperationException("Giá trị không hợp lệ.");
        return value;
    }

    private void Edit(DataRowView? r)
    {
        var name = new TextBox { Text = r?["asset_name"].ToString() };

        var type = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            BindingContext = new BindingContext(),
            DisplayMember = "type_name",
            ValueMember = "type_code",
            DataSource = AssetService.GetTypes()
        };

        if (r != null) type.SelectedValue = r["asset_type"].ToString();
        else type.SelectedIndex = -1;   // thêm mới: buộc người dùng tự chọn

        var brand = new TextBox { Text = r?["brand"].ToString() };
        var model = new TextBox { Text = r?["model"].ToString() };
        var serial = new TextBox { Text = r?["serial_no"].ToString() };
        var buy = Picker(r?["buy_date"]);
        var war = Picker(r?["warranty_end"]);
        var price = new TextBox { Text = r?["purchase_price"].ToString() };
        var location = new TextBox { Text = r?["location"].ToString() };
        var note = new TextBox { Text = r?["note"].ToString(), Multiline = true, Height = 60 };

        name.Tag = type.Tag = serial.Tag = "required";
        if (!Ask(
            r == null ? "Thêm thiết bị CNTT" : "Sửa thiết bị CNTT",
            ("Tên thiết bị (*)", name),
            ("Loại thiết bị (*)", type),
            ("Hãng sản xuất", brand),
            ("Model", model),
            ("Serial Number (*)", serial),
            ("Ngày mua", buy),
            ("Hạn bảo hành", war),
            ("Giá mua (VNĐ)", price),
            ("Vị trí", location),
            ("Ghi chú", note)))
            return;

        if (type.SelectedValue is not string typeCode)
            throw new InvalidOperationException("Bạn chưa chọn loại thiết bị.");

        AssetService.Save(
            r == null ? null : (int)r["id"],
            name.Text,
            typeCode,
            brand.Text,
            model.Text,
            serial.Text,
            Date(buy),
            Date(war),
            DecimalOrNull(price),
            location.Text,
            note.Text);

        Reload();
    }

    private void Assign()
    {
        if (Row is not { } r) return;
        if ((string)r["status"] != "trong_kho")
            throw new InvalidOperationException("Chỉ cấp phát được thiết bị trong kho.");
        using var f = new frmAssignAsset((int)r["id"], (string)r["asset_code"]);
        if (f.ShowDialog(this) == DialogResult.OK) Reload();
    }
    //Cherin 01012027: Gia hạn bảo hành nhiều thiết bị cùng lúc
    private void Renew()
    {
        var ids = _grid.SelectedRows.Cast<DataGridViewRow>()
            .Select(x => (int)((DataRowView)x.DataBoundItem!)["id"]).ToArray();
        if (ids.Length == 0) return;
        var until = Picker(DateTime.Today.AddYears(1));
        if (!Ask($"Gia hạn {ids.Length} thiết bị", ("Hạn mới", until)) || Date(until) is not { } d) return;
        AssetAssignService.ExtendWarranty(ids, d);
        Reload();
    }
    private void Move(string[] from, string to, string actionCode, string actionText)
    {
        if (Row is not { } r) return;

        var note = new TextBox { Multiline = true, Height = 55 };

        if (!Ask($"{actionText} {r["asset_code"]}", ("Ghi chú", note)))
            return;

        AssetService.Move(
            (int)r["id"],
            from,
            to,
            actionCode,
            null,
            note.Text);

        Reload();
    }

    private void History()
    {
        if (Row is not { } r) return;

        using var f = new Form
        {
            Text = $"Lịch sử {r["asset_code"]}",
            Size = new Size(850, 430),
            StartPosition = FormStartPosition.CenterParent
        };

        f.Controls.Add(new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            DataSource = AssetService.History((int)r["id"])
        });

        f.ShowDialog(this);
    }

    private bool Ask(string title, params (string Label, Control Input)[] fields)
    {
         var f = new Form
        {
            Text = title,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            StartPosition = FormStartPosition.CenterParent
        };

        var grid = new TableLayoutPanel
        {
            AutoSize = true,
            ColumnCount = 2,
            Padding = new Padding(12)
        };

        grid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 330));

        foreach (var (label, input) in fields)
        {
            input.Dock = DockStyle.Fill;
            input.Margin = new Padding(3, 4, 3, 4);
            grid.Controls.Add(new Label
            {
                Text = label,
                AutoSize = true,
                Anchor = AnchorStyles.Left,
                Margin = new Padding(0, 7, 8, 0)
            });
            grid.Controls.Add(input);
        }

        var ok = new Button
        {
            Text = "Lưu",
            DialogResult = DialogResult.OK,
            AutoSize = true
        };

        grid.Controls.Add(new Label());
        grid.Controls.Add(ok);
        f.Controls.Add(grid);
        f.AcceptButton = ok;
        //Cherin 31/12/2026 thêm sự kiện FormClosing để kiểm tra dữ liệu nhập vào
        //name.Tag = type.Tag = serial.Tag = "required";
        f.FormClosing += (_, e) =>
        {
            if (f.DialogResult != DialogResult.OK) return;
            var thieu = fields.FirstOrDefault(x =>
                x.Input.Tag as string == "required" && string.IsNullOrWhiteSpace(x.Input.Text));
            if (thieu.Input == null) return;
            MessageBox.Show("Thiếu thông tin!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            thieu.Input.Focus();
            e.Cancel = true;   // giữ hộp thoại, không mất dữ liệu đã nhập
        };
        return f.ShowDialog(this) == DialogResult.OK;
    }

    private static void Run(Action a)
    {
        try
        {
            a();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
