using System.Data;
using DoraCom.Core;

namespace DoraCom.IT;

public class frmMachineSoftware : Form
{
    public frmMachineSoftware(string keyword = "")
    {
        Text = "Phần mềm theo máy";
        Size = new Size(1300, 700);
        StartPosition = FormStartPosition.CenterParent;

        var search = new TextBox { Text = keyword, Width = 260, PlaceholderText = "Mã TS, người dùng, phần mềm..." };
        var missing = new CheckBox { Text = "Máy CHƯA cài phần mềm này", AutoSize = true };
        var filter = new ucFilterBar(("Bộ phận", "dept_name"), ("Vị trí", "location"), ("Phần mềm", "software_name"),
            ("Nhóm", "category"), ("Cảnh báo", "warning"));
        var remove = new Button { Text = "Gỡ cài đặt", AutoSize = true, Enabled = AuthService.CanEditIT };
        var allow = new Button { Text = "Bỏ cảnh báo", AutoSize = true, Enabled = AuthService.CanEditIT };
        var revoke = new Button { Text = "Bật lại cảnh báo", AutoSize = true, Enabled = AuthService.CanEditIT };
        var excel = new Button { Text = "Xuất Excel", AutoSize = true };
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill, ReadOnly = true, MultiSelect = false, AllowUserToAddRows = false,
            RowHeadersVisible = false, BackgroundColor = Color.White,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };
        var bar = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(8) };
        bar.Controls.AddRange(new Control[] { search, missing, filter, remove, allow, revoke, excel });
        Controls.Add(grid);
        Controls.Add(bar);

        void Reload()
        {
            if (missing.Checked && search.Text.Trim() == "") { grid.DataSource = null; return; }
            var t = MachineSoftwareService.Search(search.Text, missing.Checked);
            filter.Apply(t);
            grid.DataSource = t;
            string[] names = ["asset_code:Mã TS", "asset_name:Thiết bị", "ho_ten:Người dùng",
                "dept_name:Bộ phận", "location:Vị trí", "software_name:Phần mềm", "category:Nhóm",
                "sw_dept:PM dành cho", "installed_at:Cài lúc", "warning:Cảnh báo"];
            foreach (var n in names)
            {
                var p = n.Split(':');
                if (grid.Columns[p[0]] is { } col) col.HeaderText = p[1];
            }
            if (grid.Columns["id"] is { } id) id.Visible = false;
        }

        void Run(Action a)
        {
            try { a(); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi"); }
        }

        // Dòng đang chọn, chỉ nhận dòng có phần mềm
        (int Id, DataRowView Row)? Selected() =>
            grid.CurrentRow?.DataBoundItem is DataRowView v && v.Row.Table.Columns.Contains("id")
                && v["id"] is int n ? (n, v) : null;

        allow.Click += (_, _) => Run(() =>
        {
            if (Selected() is not { } sel || (string)sel.Row["warning"] != "Khác bộ phận") return;
            if (AskReason($"{sel.Row["software_name"]} - {sel.Row["asset_code"]}", sel.Row["dept_name"].ToString()!)
                is not { } answer) return;
            MachineSoftwareService.Allow(sel.Id, answer.Whole, answer.Note);
            Reload();
        });
        revoke.Click += (_, _) => Run(() =>
        {
            if (Selected() is not { } sel || (string)sel.Row["warning"] != "Đã cho phép") return;
            if (MessageBox.Show("Bật lại cảnh báo? Nếu đã cho phép cả bộ phận thì áp dụng lại cho cả bộ phận.",
                    "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            MachineSoftwareService.Revoke(sel.Id);
            Reload();
        });

        search.TextChanged += (_, _) => Run(Reload);
        missing.CheckedChanged += (_, _) => Run(Reload);
        filter.Changed += (_, _) => Run(Reload);
        excel.Click += (_, _) => Run(() => GridExporter.Export(grid, "PhanMemTheoMay"));
        remove.Click += (_, _) => Run(() =>
        {
            if (grid.CurrentRow?.DataBoundItem is not DataRowView v ||
                !v.Row.Table.Columns.Contains("id") || v["id"] is not int installId) return;
            if (MessageBox.Show($"Gỡ {v["software_name"]} khỏi máy {v["asset_code"]}?",
                    "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            LicenseService.Remove(installId);
            Reload();
        });
        Load += (_, _) => Run(Reload);
    }

    // Hỏi lý do và phạm vi cho phép; trả về null nếu bấm Hủy
    private (bool Whole, string Note)? AskReason(string title, string dept)
    {
        using var f = new Form
        {
            Text = title, ClientSize = new Size(420, 150), StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false
        };
        var label = new Label { Text = "Lý do (*)", Left = 12, Top = 12, AutoSize = true };
        var note = new TextBox { Left = 12, Top = 36, Width = 396 };
        var whole = new CheckBox { Text = $"Cho phép cả bộ phận {dept}", Left = 12, Top = 72, AutoSize = true, Enabled = dept != "" };
        var ok = new Button { Text = "Đồng ý", Left = 245, Top = 108, DialogResult = DialogResult.OK };
        var cancel = new Button { Text = "Hủy", Left = 333, Top = 108, DialogResult = DialogResult.Cancel };
        f.Controls.AddRange(new Control[] { label, note, whole, ok, cancel });
        f.AcceptButton = ok;
        f.CancelButton = cancel;
        f.FormClosing += (_, e) =>
        {
            if (f.DialogResult != DialogResult.OK || note.Text.Trim() != "") return;
            MessageBox.Show("Hãy nhập lý do.", "Thông báo");
            e.Cancel = true;
        };
        return f.ShowDialog(this) == DialogResult.OK ? (whole.Checked, note.Text) : null;
    }
}
