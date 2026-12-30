using System.Data;
using DoraCom.Core;

namespace DoraCom.IT;

public class ucAccounts : UserControl, IShellPage
{
    private readonly PermissionService _service;
    private readonly string _userId;
    private string _keyword = "";

    private readonly ComboBox _role = new() { Width = 130, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly Button _save = new() { Text = "Cập nhật quyền", AutoSize = true };
    private readonly Button _reset = new() { Text = "Đặt lại mật khẩu", AutoSize = true };
    private readonly DataGridView _grid = new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        MultiSelect = false,
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        RowHeadersVisible = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        BackgroundColor = Color.White,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    };
    private readonly DataGridView _apps = new()
    {
        Dock = DockStyle.Fill,
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        RowHeadersVisible = false,
        BackgroundColor = Color.White,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    };

    public string StatusText { get; private set; } = "";
    public event EventHandler? StatusChanged;

    public ucAccounts(string connectionString, string userId)
    {
        _service = new PermissionService(connectionString);
        _userId = userId;

        _role.Items.AddRange(PermissionService.Roles);
        var bar = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(8) };
        bar.Controls.Add(new Label { Text = "Vai trò:", AutoSize = true, Margin = new Padding(0, 7, 4, 0) });
        bar.Controls.AddRange(new Control[] { _role, _save, _reset });

        var split = new SplitContainer { Dock = DockStyle.Fill };
        split.Panel1.Controls.Add(_grid);
        split.Panel2.Controls.Add(_apps);
        Controls.Add(split);
        Controls.Add(bar);

        // Chỉ IT Manager đổi được vai trò và quyền app; IT có quyền sửa được đặt lại mật khẩu
        _role.Enabled = _save.Enabled = AuthService.IsItManager;
        _reset.Enabled = AuthService.CanEditIT;

        Load += (_, _) => Run(() => { split.SplitterDistance = split.Width / 2; Reload(); });
        _grid.SelectionChanged += (_, _) => Run(ShowAccess);
        _role.SelectionChangeCommitted += (_, _) => ApplyDefaults();
        _save.Click += (_, _) => Run(Save);
        _reset.Click += (_, _) => Run(ResetPassword);
    }

    public void Search(string keyword)
    {
        _keyword = keyword;
        Run(Reload);
    }

    private void Reload()
    {
        _grid.DataSource = _service.GetAccounts(_keyword);
        _grid.Columns["staff_id"]!.HeaderText = "Mã NV";
        _grid.Columns["full_name"]!.HeaderText = "Họ tên";
        _grid.Columns["dept_name"]!.HeaderText = "Phòng ban";
        _grid.Columns["title_name"]!.HeaderText = "Chức vụ";
        _grid.Columns["acc_role"]!.HeaderText = "Quyền hệ thống";

        var (withAccess, total) = _service.GetCounts();
        StatusText = $"Nhân viên có quyền / Tổng nhân viên: {withAccess} / {total}";
        StatusChanged?.Invoke(this, EventArgs.Empty);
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
        _apps.Columns["app_name"]!.HeaderText = "Tên ứng dụng";
        _apps.Columns["allowed"]!.HeaderText = "Được vào";
        _apps.Columns["can_edit"]!.HeaderText = "Được sửa";
        _apps.Columns["update_time"]!.HeaderText = "Cập nhật lúc";
        _apps.Columns["update_time"]!.DefaultCellStyle.Format = "HH:mm dd/MM/yyyy";
        _apps.Columns["update_by"]!.HeaderText = "Cập nhật bởi";
        foreach (var name in new[] { "app_id", "app_name", "update_time", "update_by" })
            _apps.Columns[name]!.ReadOnly = true;
        _apps.ReadOnly = !AuthService.IsItManager;   // IT thường chỉ xem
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

    private void ResetPassword()
    {
        if (SelectedId is not { } id) return;
        if (MessageBox.Show($"Đặt lại mật khẩu của {id} về mặc định?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

        if (AuthService.ResetPassword(id, out string error))
            MessageBox.Show("Đã đặt lại mật khẩu về mặc định.", "Thông báo");
        else
            MessageBox.Show(error, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private static void Run(Action a)
    {
        try { a(); }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi"); }
    }
}