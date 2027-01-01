using System.Data;
using DoraCom.Core;

namespace DoraCom.IT;

public class frmInstallSoftware : Form
{
    private readonly ComboBox _dept = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 200 };
    private readonly TextBox _search = new() { PlaceholderText = "Mã TS, mã NV, họ tên, vị trí", Width = 300 };
    private readonly DataGridView _grid = new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, MultiSelect = false, AllowUserToAddRows = false,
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
        bottom.Controls.AddRange(new Control[] { ok, cancel });
        CancelButton = cancel;
        Controls.Add(_grid);
        Controls.Add(top);
        Controls.Add(bottom);

        _dept.SelectedIndexChanged += (_, _) => Run(Reload);
        _search.TextChanged += (_, _) => Run(Reload);
        ok.Click += (_, _) => Run(() =>
        {
            if (_grid.CurrentRow?.DataBoundItem is not DataRowView v)
                throw new InvalidOperationException("Hãy chọn máy cần cài.");
            if (MessageBox.Show($"Cài {softwareName} vào {v["asset_code"]} - {v["ho_ten"]}?",
                    "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            LicenseService.Install(softwareId, (int)v["id"]);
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
