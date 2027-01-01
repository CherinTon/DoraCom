using System.Data;
using DoraCom.Core;

namespace DoraCom.IT;

public class frmAssignAsset : Form
{
    private readonly ComboBox _dept = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 200 };
    private readonly TextBox _search = new() { PlaceholderText = "Nhập mã NV hoặc họ tên", Width = 260 };
    private readonly ComboBox _location = new() { Width = 400 };   // chọn hoặc tự gõ
    private readonly TextBox _note = new() { Width = 400, Text = "Cấp phát thiết bị mới" };
    private readonly Button _ok = new() { Text = "Cấp phát", AutoSize = true };
    private readonly Button _cancel = new() { Text = "Hủy", AutoSize = true, DialogResult = DialogResult.Cancel };
    private readonly DataGridView _grid = new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, MultiSelect = false, AllowUserToAddRows = false,
        RowHeadersVisible = false, BackgroundColor = Color.White,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    };

    public frmAssignAsset(int assetId, string title)
    {
        Text = $"Cấp phát {title}";
        Size = new Size(820, 560);
        StartPosition = FormStartPosition.CenterParent;

        var top = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(8) };
        top.Controls.AddRange(new Control[] { _dept, _search });

        var buttons = new FlowLayoutPanel { AutoSize = true, Margin = Padding.Empty };
        buttons.Controls.AddRange(new Control[] { _ok, _cancel });
        CancelButton = _cancel;   // phím Esc cũng là Hủy
        var bottom = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom, AutoSize = true, Padding = new Padding(8),
            FlowDirection = FlowDirection.TopDown, WrapContents = false
        };
        bottom.Controls.AddRange(new Control[]
        {
            new Label { Text = "Vị trí lắp đặt (*), ví dụ: Xưởng D1 - QC", AutoSize = true }, _location,
            new Label { Text = "Ghi chú", AutoSize = true }, _note, buttons
        });
        Controls.Add(_grid);
        Controls.Add(top);
        Controls.Add(bottom);

        _dept.SelectedIndexChanged += (_, _) => Run(Reload);
        _search.TextChanged += (_, _) => Run(Reload);
        _ok.Click += (_, _) => Run(() =>
        {
            if (!Complete || _grid.CurrentRow?.DataBoundItem is not DataRowView v)
                throw new InvalidOperationException("Hãy chọn nhân viên và nhập vị trí.");
            if (MessageBox.Show($"Cấp cho {v["staff_id"]} - {v["ho_ten"]} ({v["dept_name"]})\nVị trí: {_location.Text}?",
                    "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            AssetAssignService.Assign(assetId, (string)v["staff_id"], _location.Text, _note.Text);
            DialogResult = DialogResult.OK;
        });
        // Không tự chọn người đầu danh sách, trừ khi chỉ còn đúng 1 kết quả
        _grid.DataBindingComplete += (_, _) =>
        {
            if (_grid.Rows.Count == 1) return;
            _grid.CurrentCell = null;
            _grid.ClearSelection();
        };
        Load += (_, _) => Run(() =>
        {
            foreach (DataRow row in AssetAssignService.Locations().Rows) _location.Items.Add(row[0]);
            _dept.Items.Add("Tất cả phòng ban");
            _dept.Items.AddRange(StaffService.GetDepts().ToArray<object>());
            _dept.SelectedIndex = 0;   // gọi Reload
        });
    }

    private bool Complete => _grid.CurrentRow != null && _location.Text.Trim() != "";

    // Enter: đủ thông tin thì nhảy tới nút Cấp phát, Enter lần nữa để cấp
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.Enter && !_ok.Focused && !_cancel.Focused
            && !_dept.DroppedDown && !_location.DroppedDown)
        {
            if (Complete) _ok.Focus();
            else MessageBox.Show("Hãy chọn nhân viên và nhập vị trí", "Thông báo");
            return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    private void Reload()
    {
        _grid.DataSource = AssetAssignService.SearchStaff(
            _dept.SelectedIndex > 0 ? _dept.Text : "", _search.Text);
        string[] headers = ["Mã NV", "Họ tên", "Phòng ban", "Chức vụ"];
        for (int i = 0; i < headers.Length; i++) _grid.Columns[i].HeaderText = headers[i];
        _grid.Columns["dept_name"]!.Visible = false;   // đã lọc ở ô phía trên
    }

    private static void Run(Action a)
    {
        try { a(); }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Thông báo"); }
    }
}
