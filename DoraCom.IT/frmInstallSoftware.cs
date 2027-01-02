using System.Data;
using DoraCom.Core;

namespace DoraCom.IT;

public class frmInstallSoftware : Form
{
    private readonly ComboBox _dept = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 200 };
    private readonly TextBox _search = new() { PlaceholderText = "Mã TS, mã NV, họ tên, vị trí", Width = 300 };
    private readonly DataGridView _grid = new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, MultiSelect = true, AllowUserToAddRows = false,
        RowHeadersVisible = false, BackgroundColor = Color.White,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    };

    public frmInstallSoftware(int softwareId, string softwareName)
    {
        Text = $"Cài {softwareName}";
        Size = new Size(900, 560);
        StartPosition = FormStartPosition.CenterParent;

        var top = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(8) };
        top.Controls.AddRange(new Control[] { _dept, _search });
        var ok = new Button { Text = "Cài đặt", AutoSize = true };
        var cancel = new Button { Text = "Hủy", AutoSize = true, DialogResult = DialogResult.Cancel };
        var bottom = new FlowLayoutPanel { Dock = DockStyle.Bottom, AutoSize = true, Padding = new Padding(8) };
        var all = new Button { Text = "Chọn tất cả", AutoSize = true };
        var count = new Label { AutoSize = true, Margin = new Padding(12, 7, 0, 0), Text = "Đã chọn: 0 máy" };
        bottom.Controls.AddRange(new Control[] { all, ok, cancel, count });
        all.Click += (_, _) => _grid.SelectAll();
        _grid.SelectionChanged += (_, _) => count.Text = $"Đã chọn: {_grid.SelectedRows.Count} máy";
        _grid.DataBindingComplete += (_, _) => _grid.ClearSelection();   // không tự chọn sẵn
        CancelButton = cancel;
        Controls.Add(_grid);
        Controls.Add(top);
        Controls.Add(bottom);

        _dept.SelectedIndexChanged += (_, _) => Run(Reload);
        _search.TextChanged += (_, _) => Run(Reload);
        ok.Click += (_, _) => Run(() =>
        {
            var ids = _grid.SelectedRows.Cast<DataGridViewRow>()
                .Select(x => (int)((DataRowView)x.DataBoundItem!)["id"]).ToArray();
            if (ids.Length == 0) throw new InvalidOperationException("Hãy chọn máy cần cài.");
            if (MessageBox.Show($"Cài {softwareName} vào {ids.Length} máy?",
                    "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            int done = SoftwareInstallService.InstallMany(softwareId, ids);
            MessageBox.Show($"Đã ghi nhận cài cho {done} máy.", "Thông báo");
            DialogResult = DialogResult.OK;
        });
        Load += (_, _) => Run(() =>
        {
            _dept.Items.Add("Tất cả phòng ban");
            _dept.Items.AddRange(StaffService.GetDepts().ToArray<object>());
            _dept.SelectedIndex = 0;
        });

        void Reload()
        {
            _grid.DataSource = SoftwareInstallService.SearchAssets(softwareId,
                _dept.SelectedIndex > 0 ? _dept.Text : "", _search.Text);
            string[] headers = ["", "Mã TS", "Thiết bị", "Mã NV", "Người dùng", "Vị trí"];
            for (int i = 1; i < headers.Length; i++) _grid.Columns[i].HeaderText = headers[i];
            _grid.Columns["id"]!.Visible = false;
        }
    }

    private static void Run(Action a)
    {
        try { a(); }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Thông báo"); }
    }
}
