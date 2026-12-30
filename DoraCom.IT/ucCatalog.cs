using System.Data;
using DoraCom.Core;

namespace DoraCom.IT;

public class ucCatalog : UserControl, IShellPage
{
    private readonly CatalogKind _kind;
    private readonly TextBox _name = new() { Width = 280, Font = new Font("Segoe UI", 10) };
    private readonly Button _add = new() { Text = "Thêm mới" };
    private readonly Button _rename = new() { Text = "Lưu tên" };
    private readonly Button _delete = new() { Text = "Xóa" };
    private readonly DataGridView _grid = new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        AllowUserToResizeRows = false,
        MultiSelect = false,
        RowHeadersVisible = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        BackgroundColor = Color.White,
        BorderStyle = BorderStyle.None,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    };
    private DataTable? _table;

    public string StatusText { get; private set; } = "";
    public event EventHandler? StatusChanged;

    public ucCatalog(CatalogKind kind)
    {
        _kind = kind;
        string what = kind == CatalogKind.Department ? "bộ phận" : "chức vụ";
        _name.PlaceholderText = $"Tên {what}";

        var bar = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 58,
            Padding = new Padding(10, 12, 10, 0),
            BackColor = Color.FromArgb(240, 243, 247)
        };
        Style(_add, Color.FromArgb(40, 167, 69));
        Style(_rename, Color.FromArgb(31, 111, 190));
        Style(_delete, Color.FromArgb(200, 50, 50));
        bar.Controls.AddRange(new Control[] { _name, _add, _rename, _delete });

        Controls.Add(_grid);
        Controls.Add(bar);

        // Chỉ người có quyền sửa IT mới thao tác được
        bool canEdit = AuthService.CanEditIT;
        foreach (Control c in new Control[] { _name, _add, _rename, _delete }) c.Enabled = canEdit;
        if (!canEdit) foreach (var b in new[] { _add, _rename, _delete }) b.BackColor = Color.FromArgb(190, 195, 205);

        Load += (_, _) => Run(Reload);
        _grid.SelectionChanged += (_, _) =>
        {
            if (_grid.CurrentRow?.Cells["name"].Value is string s) _name.Text = s;
        };
        _add.Click += (_, _) => Run(() => { CatalogService.Add(_kind, _name.Text); Reload(); _name.Clear(); });
        _rename.Click += (_, _) => Run(() =>
        {
            if (SelectedId is not { } id) return;
            CatalogService.Rename(_kind, id, _name.Text);
            Reload();
        });
        _delete.Click += (_, _) => Run(() =>
        {
            if (SelectedId is not { } id) return;
            if (MessageBox.Show($"Xóa {what} '{_grid.CurrentRow!.Cells["name"].Value}'?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            CatalogService.Delete(_kind, id);
            Reload();
        });
    }

    private int? SelectedId =>
        _grid.CurrentRow?.Cells["id"].Value is int i ? i : null;

    private void Reload()
    {
        _table = CatalogService.GetAll(_kind);
        _grid.DataSource = _table;
        _grid.Columns["id"]!.Visible = false;
        _grid.Columns["name"]!.HeaderText = _kind == CatalogKind.Department ? "Bộ phận" : "Chức vụ";
        _grid.Columns["used"]!.HeaderText = "Số nhân viên đang dùng";
        UpdateStatus();
    }

    // Ô tìm kiếm trên thanh trên của khung
    public void Search(string keyword)
    {
        if (_table == null) return;
        string k = keyword.Trim().Replace("'", "''").Replace("[", "[[]").Replace("*", "[*]").Replace("%", "[%]");
        _table.DefaultView.RowFilter = k == "" ? "" : $"name LIKE '%{k}%'";
        UpdateStatus();
    }

    private void UpdateStatus()
    {
        StatusText = $"Tổng: {_table?.DefaultView.Count ?? 0} mục";
        StatusChanged?.Invoke(this, EventArgs.Empty);
    }

    private static void Style(Button b, Color color)
    {
        b.FlatStyle = FlatStyle.Flat;
        b.FlatAppearance.BorderSize = 0;
        b.BackColor = color;
        b.ForeColor = Color.White;
        b.Size = new Size(100, 32);
        b.Font = new Font("Segoe UI", 9, FontStyle.Bold);
        b.Margin = new Padding(8, 0, 0, 0);
    }

    private static void Run(Action a)
    {
        try { a(); }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
    }
}