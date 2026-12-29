using System.Data;
using DoraCom.Core;

namespace DoraCom.IT;

public class frmIT : Form
{
    private readonly PermissionService _service;
    private readonly string _userId;
    private readonly TextBox _search = new() { Width = 220, PlaceholderText = "Mã NV hoặc họ tên" };
    private readonly ComboBox _role = new() { Width = 130, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly Button _save = new() { Text = "Cập nhật quyền", AutoSize = true };
    private readonly DataGridView _grid = new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        MultiSelect = false,
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    };

    private readonly DataGridView _apps = new()
    {
        Dock = DockStyle.Fill,
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        RowHeadersVisible = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    };

    private readonly Label _count = new() { Dock = DockStyle.Left, AutoSize = true };
    private readonly Label _clock = new() { Dock = DockStyle.Right, AutoSize = true };
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 1000 };

    public frmIT(string connectionString, string userId)
    {
        _service = new PermissionService(connectionString);
        _userId = userId;
        Text = "DoraCom - IT System";
        Size = new Size(1100, 600);
        StartPosition = FormStartPosition.CenterScreen;

        _role.Items.AddRange(PermissionService.Roles);
        var bar = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(8) };
        bar.Controls.AddRange([_search, _role, _save]);
        var split = new SplitContainer { Dock = DockStyle.Fill };
        split.Panel1.Controls.Add(_grid);
        split.Panel2.Controls.Add(_apps);
        Controls.Add(split);
        Controls.Add(bar);
        var bottom = new Panel { Dock = DockStyle.Bottom, Height = 28, Padding = new Padding(8, 5, 8, 0) };
        bottom.Controls.AddRange([_count, _clock]);
        Controls.Add(bottom);

        _timer.Tick += (_, _) => ShowClock();
        _timer.Start();
        ShowClock();
        FormClosed += (_, _) => _timer.Dispose();

        //Load += (_, _) => Run(() => { split.SplitterDistance = split.Width / 2; Reload(); });
        Load += (_, _) => Run(() =>
        {
            if (!_service.CanOpen(_userId, PermissionService.AppIT))
            {
                MessageBox.Show("Bạn không có quyền truy cập. Hãy liên hệ IT để được cấp quyền.");
                Close();
                return;
            }
            split.SplitterDistance = split.Width / 2;
            Reload();
        });

        _search.TextChanged += (_, _) => Run(Reload);
        _grid.SelectionChanged += (_, _) => Run(ShowAccess);
        _role.SelectionChangeCommitted += (_, _) => ApplyDefaults();
        _save.Click += (_, _) => Run(Save);
    }

    private void Reload()
    {
        _grid.DataSource = _service.GetAccounts(_search.Text);
        _grid.Columns["staff_id"]!.HeaderText = "Mã NV";
        _grid.Columns["full_name"]!.HeaderText = "Họ tên";
        _grid.Columns["dept_name"]!.HeaderText = "Phòng ban";
        _grid.Columns["title_name"]!.HeaderText = "Chức vụ";
        _grid.Columns["acc_role"]!.HeaderText = "Quyền hệ thống";

        var (withAccess, total) = _service.GetCounts();
        _count.Text = $"Nhân viên có quyền / Tổng nhân viên: {withAccess} / {total}";
    }

    private string? SelectedId => _grid.CurrentRow?.Cells["staff_id"].Value?.ToString();

    private void ShowAccess()
    {
        if (SelectedId is not { } id) { _apps.DataSource = null; return; }
        _role.SelectedItem = _grid.CurrentRow!.Cells["acc_role"].Value?.ToString();
        var table = _service.GetAccess(id);
        foreach (DataColumn c in table.Columns) c.ReadOnly = false;
        _apps.DataSource = table;
        _apps.Columns["app_id"]!.HeaderText = "App ID";
        _apps.Columns["app_name"]!.HeaderText = "App Name";
        _apps.Columns["allowed"]!.HeaderText = "Được vào";
        _apps.Columns["can_edit"]!.HeaderText = "Được sửa";
        _apps.Columns["update_time"]!.HeaderText = "Update time";
        _apps.Columns["update_time"]!.DefaultCellStyle.Format = "HH:mm dd/MM/yyyy";
        _apps.Columns["update_by"]!.HeaderText = "Update by";
        foreach (var name in new[] { "app_id", "app_name", "update_time", "update_by" })
            _apps.Columns[name]!.ReadOnly = true;
    }

    private void ApplyDefaults()
    {
        var defaults = PermissionService.Defaults((string)_role.SelectedItem!);
        foreach (DataGridViewRow row in _apps.Rows)
        {
            var appId = (string)row.Cells["app_id"].Value;
            row.Cells["allowed"].Value = defaults.ContainsKey(appId);
            row.Cells["can_edit"].Value = defaults.GetValueOrDefault(appId);
        }
    }

    private void Save()
    {
        if (SelectedId is not { } id || _role.SelectedItem is not string role) return;
        _apps.EndEdit();
        var apps = _apps.Rows.Cast<DataGridViewRow>()
            .Where(r => (bool)r.Cells["allowed"].Value)
            .ToDictionary(r => (string)r.Cells["app_id"].Value, r => (bool)r.Cells["can_edit"].Value);
        if (MessageBox.Show($"Lưu quyền cho {id} (vai trò {role})?", "Xác nhận",
                MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        _service.Save(_userId, id, role, apps);
        Reload();
    }

    private void ShowClock() => _clock.Text =
        DateTime.Now.ToString("HH:mm dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);

    private void Run(Action action)
    {
        try { action(); }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi"); }
    }
}
