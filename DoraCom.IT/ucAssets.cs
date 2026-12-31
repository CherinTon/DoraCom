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
        Add("Thu hồi", () => Move(["dang_dung"], "trong_kho", "thu_hoi", "Thu hồi"), edit);
        Add("Gửi sửa", () => Move(["trong_kho"], "sua_chua", "sua_chua", "Gửi sửa"), edit);
        Add("Sửa xong", () => Move(["sua_chua"], "trong_kho", "hoan_thanh_sua_chua", "Sửa xong"), edit);
        Add("Thanh lý", () => Move(["trong_kho", "sua_chua"], "thanh_ly", "thanh_ly", "Thanh lý"), edit);
        Add("Lịch sử", History, true);

        Controls.Add(_grid);
        Controls.Add(bar);

        // Tô đỏ: nhân viên đang giữ thiết bị đã nghỉ việc, cần thu hồi.
        _grid.RowPrePaint += (_, e) =>
        {
            if (e.RowIndex < 0 || e.RowIndex >= _grid.Rows.Count) return;
            var row = _grid.Rows[e.RowIndex];
            if (row.DataBoundItem is DataRowView v && v["recall"] != DBNull.Value &&
                (bool)v["recall"])
                row.DefaultCellStyle.BackColor = Color.MistyRose;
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
        _grid.DataSource = t;

        string[] cols =
        [
            "asset_code:Mã TS",
            "asset_name:Tên thiết bị",
            "asset_type_name:Loại thiết bị",
            "brand:Hãng",
            "model:Model",
            "serial_no:Serial",
            "status_text:Trạng thái",
            "staff_id:Mã NV",
            "ho_ten:Người sử dụng",
            "dept_name:Phòng ban sử dụng",
            "location:Vị trí",
            "buy_date:Ngày mua",
            "warranty_end:Hết bảo hành",
            "purchase_price:Giá mua",
            "note:Ghi chú"
        ];

        foreach (var c in cols)
        {
            var p = c.Split(':');
            if (_grid.Columns.Contains(p[0]))
                _grid.Columns[p[0]]!.HeaderText = p[1];
        }

        foreach (var hidden in new[] { "id", "status", "asset_type", "managed_by_dept", "recall" })
            if (_grid.Columns.Contains(hidden))
                _grid.Columns[hidden]!.Visible = false;

        var rows = t.Rows.Cast<DataRow>().ToList();
        StatusText =
            $"Tổng: {rows.Count} | Đang dùng: {rows.Count(r => (string)r["status"] == "dang_dung")}" +
            $" | Trong kho: {rows.Count(r => (string)r["status"] == "trong_kho")}" +
            $" | Đang sửa: {rows.Count(r => (string)r["status"] == "sua_chua")}" +
            $" | Cần thu hồi: {rows.Count(r => (bool)r["recall"])}";

        StatusChanged?.Invoke(this, EventArgs.Empty);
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
        if (string.IsNullOrWhiteSpace(box.Text)) return null;
        if (!decimal.TryParse(box.Text.Trim(), out var value) || value < 0)
            throw new InvalidOperationException("Giá mua không hợp lệ.");
        return value;
    }

    private void Edit(DataRowView? r)
    {
        var name = new TextBox { Text = r?["asset_name"].ToString() };

        var type = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            DisplayMember = "type_name",
            ValueMember = "type_code",
            DataSource = AssetService.GetTypes()
        };

        if (r != null)
            type.SelectedValue = r["asset_type"].ToString();

        var brand = new TextBox { Text = r?["brand"].ToString() };
        var model = new TextBox { Text = r?["model"].ToString() };
        var serial = new TextBox { Text = r?["serial_no"].ToString() };
        var buy = Picker(r?["buy_date"]);
        var war = Picker(r?["warranty_end"]);
        var price = new TextBox { Text = r?["purchase_price"].ToString() };
        var location = new TextBox { Text = r?["location"].ToString() };
        var note = new TextBox { Text = r?["note"].ToString(), Multiline = true, Height = 60 };

        if (!Ask(
            r == null ? "Thêm thiết bị CNTT" : "Sửa thiết bị CNTT",
            ("Tên thiết bị", name),
            ("Loại thiết bị", type),
            ("Hãng sản xuất", brand),
            ("Model", model),
            ("Serial", serial),
            ("Ngày mua", buy),
            ("Hết bảo hành", war),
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
            throw new InvalidOperationException("Chỉ có thể cấp phát thiết bị đang ở trong kho.");

        var staff = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            DisplayMember = "label",
            ValueMember = "staff_id",
            DataSource = AssetService.ActiveStaff()
        };

        var note = new TextBox { Multiline = true, Height = 55 };

        if (!Ask($"Cấp phát {r["asset_code"]}", ("Nhân viên", staff), ("Ghi chú", note)))
            return;

        if (staff.SelectedValue is not string id)
            throw new InvalidOperationException("Chưa chọn nhân viên nhận thiết bị.");

        AssetService.Move(
            (int)r["id"],
            ["trong_kho"],
            "dang_dung",
            "ban_giao",
            id,
            note.Text);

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
        using var f = new Form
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
