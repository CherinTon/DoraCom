using DoraCom.Core;
using Npgsql;
using System.Data;

namespace DoraCom.HR
{
    public partial class ucStaff : UserControl
    {
        private string _keyword = "";

        public ucStaff()
        {
            InitializeComponent();
            //Cherin 26/12/2026: Bật double buffering cho bảng để cuộn và vẽ mượt hơn
            typeof(DataGridView).GetProperty("DoubleBuffered",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!
            .SetValue(dgvStaff, true);
            //Thiết kế nút theo màu sắc bootstrap
            StyleButton(btnAdd, Color.FromArgb(40, 167, 69));
            StyleButton(btnEdit, Color.FromArgb(31, 111, 190));
            StyleButton(btnResign, Color.FromArgb(240, 150, 30));
            StyleButton(btnDelete, Color.FromArgb(200, 50, 50));
            StyleButton(btnResetPw, Color.FromArgb(100, 110, 125));
            StyleButton(btnRefresh, Color.FromArgb(100, 110, 125));
            StyleButton(btnExport, Color.FromArgb(16, 124, 65));   // xanh Excel
            StyleButton(btnSyncAcc, Color.FromArgb(100, 110, 125));
            Load += ucStaff_Load;
        }
        //Cherin 26/12/2026: load dữ liệu nhân viên khi mở trang HR
        private void ucStaff_Load(object? sender, EventArgs e)
        {
            if (DesignMode) return;
            InitFilters();
            cboDeptFilter.SelectedIndexChanged += Filter_Changed;
            cboStatusFilter.SelectedIndexChanged += Filter_Changed;
            btnSyncAcc.Visible = AuthService.CanEditStaff;
            LoadStaff(_keyword);
            UpdateClock();
            //Cherin 27/12/2026: Giữ nút hiện nhưng chỉ HR bấm được
            bool canEdit = AuthService.CanEditStaff;
            foreach (var b in new[] { btnAdd, btnEdit, btnResign, btnDelete, btnResetPw, btnSyncAcc })
            {
                b.Enabled = canEdit;
                if (!canEdit)
                {
                    //b.BackColor = Color.FromArgb(190, 195, 205);   // xám nhạt
                    //b.ForeColor = Color.FromArgb(120, 125, 135);
                    b.Cursor = Cursors.No;
                }
            }
        }
        //Cherin 27/12/2026: đồng bộ tài khoản cho nhân viên chưa có tài khoản
        private void btnSyncAcc_Click(object sender, EventArgs e)
        {
            var ok = MessageBox.Show(
                "Tạo tài khoản (mật khẩu mặc định) cho mọi nhân viên chưa có tài khoản?",
                "Đồng bộ tài khoản", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (ok != DialogResult.Yes) return;

            try
            {
                int n = AccountService.CreateMissingAccounts();
                MessageBox.Show($"Đã tạo {n} tài khoản mới.");
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        // frmHR gọi hàm này khi người dùng gõ vào ô tìm kiếm
        public void Search(string keyword)
        {
            _keyword = keyword;
            LoadStaff(keyword);
        }
        private DataTable? _table;
        private static void StyleButton(Button b, Color color)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.BackColor = color;
            b.ForeColor = Color.White;
            b.Font = new Font("Consolas", 10, FontStyle.Bold);
            b.Cursor = Cursors.Hand;
            b.Size = new Size(136, 34);
            b.Margin = new Padding(0, 0, 6, 0);

        }

        // Cột đầu tiên luôn là mã NV
        private string? SelectedId()
        {
            if (dgvStaff.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một nhân viên trong danh sách");
                return null;
            }
            return dgvStaff.CurrentRow.Cells["ID NV"].Value?.ToString();
        }

        private void LoadStaff(string keyword)
        {
            string dept = cboDeptFilter.SelectedIndex > 0 ? cboDeptFilter.SelectedItem?.ToString() ?? "" : "";
            string status = cboStatusFilter.SelectedItem?.ToString() ?? "Tất cả";

            using var conn = Db.GetConnection();
            using var cmd = new NpgsqlCommand($@"
            SELECT {StaffService.BuildSelectColumns()}
            FROM dora_employ
                WHERE (staff_id ILIKE @k OR ho_ten ILIKE @k)
                  AND (@dept = '' OR dept_name = @dept)
                  AND (@status = 'Tất cả'
                       OR (@status = 'Đang làm'     AND end_date IS NULL)
                       OR (@status = 'Đã nghỉ' AND end_date IS NOT NULL))
                ORDER BY staff_id", conn);
            cmd.Parameters.AddWithValue("k", "%" + keyword.Trim() + "%");
            cmd.Parameters.AddWithValue("dept", dept);
            cmd.Parameters.AddWithValue("status", status);

            var table = new DataTable();
            new NpgsqlDataAdapter(cmd).Fill(table);
            _table = table;
            dgvStaff.DataSource = table;
            FormatGrid();
            UpdateSummary();
        }
        //Cherin 26/12/2026: hiển thị tổng số nhân viên và số nhân viên đã nghỉ việc
        private void UpdateSummary()
        {
            int total = dgvStaff.Rows.Count;
            int resigned = _table!.AsEnumerable().Count(r => r["Ngày nghỉ việc"] != DBNull.Value);
            lblTotal.Text = $"Tổng: {total} nhân viên" + (resigned > 0 ? $"   ({resigned} nv đã nghỉ việc.)" : "");
        }
        //Cherin 26/12/2026: hiển thị thời gian hiện tại
        private void UpdateClock()
        {
            lblClock.Text = DateTime.Now.ToString("HH:mm 'ngày' dd/MM/yyyy");
        }

        private void timerClock_Tick(object? sender, EventArgs e) => UpdateClock();
        private void FormatGrid()
        {
            dgvStaff.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgvStaff.BackgroundColor = Color.WhiteSmoke;
            dgvStaff.RowHeadersVisible = false;

            SetCol("ID NV", 90);
            SetCol("Họ tên", 200);
            SetCol("Ngày sinh", 100);
            SetCol("Giới tính", 70);
            SetCol("Số điện thoại", 120);
            SetCol("Email", 200);
            SetCol("Chức vụ", 120);
            SetCol("Phòng ban", 140);
            SetCol("Lương cơ bản", 100);
            SetCol("Ngày vào làm", 120);
            SetCol("Ngày nghỉ việc", 120);
            SetCol("Địa chỉ", 400);

            if (dgvStaff.Columns.Contains("Lương cơ bản"))
                dgvStaff.Columns["Lương cơ bản"].DefaultCellStyle.Format = "N0";

            // Cột STT (số thứ tự), đặt đầu tiên
            if (!dgvStaff.Columns.Contains("STT"))
            {
                var col = new DataGridViewTextBoxColumn
                {
                    Name = "STT",
                    HeaderText = "STT",
                    Width = 50,
                    ReadOnly = true,
                    SortMode = DataGridViewColumnSortMode.NotSortable
                };
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvStaff.Columns.Insert(0, col);
            }
            NumberRows();
        }
        private void NumberRows()
        {
            for (int i = 0; i < dgvStaff.Rows.Count; i++)
                dgvStaff.Rows[i].Cells["STT"].Value = i + 1;
        }
        private void SetCol(string name, int width)
        {
            if (dgvStaff.Columns.Contains(name))
                dgvStaff.Columns[name].Width = width;
        }

        // ---------- Các nút ----------

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (new frmStaffEdit().ShowDialog() == DialogResult.OK) LoadStaff(_keyword);
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            var id = SelectedId();
            if (id == null) return;
            if (new frmStaffEdit(id).ShowDialog() == DialogResult.OK) LoadStaff(_keyword);
        }

        private void btnResign_Click(object sender, EventArgs e)
        {
            var id = SelectedId();
            if (id == null) return;
            var ok = MessageBox.Show(
                $"Nhân viên {id} nghỉ việc từ hôm nay và khóa tài khoản?",
                "Xác nhận nghỉ việc", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);
            if (ok != DialogResult.Yes) return;

            //StaffService.Resign(id, DateOnly.FromDateTime(DateTime.Today));
            //LoadStaff(_keyword);
            // Cherin 27/12/2026: thêm try catch để bắt lỗi quyền
            try
            {
                StaffService.Resign(id, DateOnly.FromDateTime(DateTime.Today));
                LoadStaff(_keyword);
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Không có quyền");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var id = SelectedId();
            if (id == null) return;
            var ok = MessageBox.Show(
                $"Xóa nhân viên  '{id}'? Không thể khôi phục.",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);
            if (ok != DialogResult.Yes) return;

            //if (!StaffService.Delete(id, out string error))
            //    MessageBox.Show(error, "Không xóa được", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //else
            //    LoadStaff(_keyword);
            //Cherin 27/12/2026: thêm try catch để bắt lỗi quyền
            try
            {
                if (!StaffService.Delete(id, out string error))
                    MessageBox.Show(error, "Không xóa được", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    LoadStaff(_keyword);
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Không có quyền");
            }
        }

        private void btnResetPw_Click(object sender, EventArgs e)
        {
            var id = SelectedId();
            if (id == null) return;
            var ok = MessageBox.Show($"Đặt lại mật khẩu của {id} về mặc định?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (ok != DialogResult.Yes) return;

            if (AuthService.ResetPassword(id, out string error))
                MessageBox.Show("Reset password done!");
            else
                MessageBox.Show(error);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadStaff(_keyword);
        }
        //Thêm số thứ tự cho các dòng trong DataGridView
        private void dgvStaff_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            if (!dgvStaff.Columns.Contains("STT")) return;
            var cell = dgvStaff.Rows[e.RowIndex].Cells["STT"];
            int n = e.RowIndex + 1;
            if (cell.Value is not int v || v != n) cell.Value = n;
        }
        //Cherin 26/12/2026: những nhân viên đã nghỉ việc sẽ hiển thị chữ màu xám và in nghiêng
        private Font? _italicFont;
        private void dgvStaff_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {

            if (e.RowIndex < 0 || !dgvStaff.Columns.Contains("Ngày nghỉ việc")) return;
            if (dgvStaff.Rows[e.RowIndex].Cells["Ngày nghỉ việc"].Value is not (null or DBNull))
            {
                e.CellStyle.ForeColor = Color.Gray;
                _italicFont ??= new Font(dgvStaff.Font, FontStyle.Italic);
                e.CellStyle.Font = _italicFont;
            }
        }
        private void btnExport_Click(object sender, EventArgs e)
        {
            if (!AuthService.IsHR)
            {
                MessageBox.Show("Bạn không có quyền xuất báo cáo");
                return;
            }
            if (_table == null || _table.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất");
                return;
            }

            using var dlg = new SaveFileDialog
            {
                Filter = "Excel (*.xlsx)|*.xlsx",
                FileName = $"DanhSachNhanVien_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"
            };
            if (dlg.ShowDialog() != DialogResult.OK) return;

            try
            {
                ExcelExporter.Export(_table, dlg.FileName,
                    "DANH SÁCH NHÂN VIÊN - DORACOM", AuthService.Current!.HoTen);

                if (MessageBox.Show("Đã xuất file Excel. Mở ngay? ", "Xuất Excel",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                {
                    System.Diagnostics.Process.Start(
                        new System.Diagnostics.ProcessStartInfo(dlg.FileName) { UseShellExecute = true });
                }
            }
            catch (IOException)
            {
                MessageBox.Show("Không ghi được file. Nếu file đang mở trong Excel, hãy đóng lại rồi thử lại.",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        //Cherin 26/12/2026: double click vào 1 nhân viên sẽ hiện ra cập nhật thông tin
        private void dgvStaff_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || !AuthService.CanEditStaff) return;   // bỏ qua khi nhấp đúp vào dòng tiêu đề cột
            btnEdit.PerformClick();       // dùng lại đúng logic của nút Cập nhật
        }
        //Cherin 26/12/2026: thêm combobox lọc phòng ban và trạng thái
        private bool _loading;   // chặn nạp lại nhiều lần khi đang khởi tạo combobox

        private void InitFilters()
        {
            _loading = true;
            //Cherin 26/12/2026: nạp danh sách phòng ban từ cơ sở dữ liệu
            var depts = new List<string> { "Tất cả" };
            depts.AddRange(StaffService.GetDepts());
            cboDeptFilter.DataSource = depts;
            //Cherin 26/12/2026: nạp danh sách trạng thái nhân viên
            cboStatusFilter.DataSource = new List<string> { "Tất cả", "Đang làm", "Đã nghỉ" };
            cboStatusFilter.SelectedIndex = 1;      // mặc định chỉ hiện người đang làm

            _loading = false;
        }
        //Cherin 26/12/2026: khi thay đổi bộ lọc thì nạp lại danh sách nhân viên
        private void Filter_Changed(object? sender, EventArgs e)
        {
            if (!_loading) LoadStaff(_keyword);
        }


    }
}