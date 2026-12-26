using DoraCom.Core;
using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoraCom.HR
{
    public partial class frmStaffEdit : Form
    {
        private string? _editId;   // null = thêm mới, có giá trị = sửa
        public frmStaffEdit(string? editId = null)
        {
            InitializeComponent();
            _editId = editId;
        }

        private void frmStaffEdit_Load(object sender, EventArgs e)
        {
            cboDept.DataSource = StaffService.GetDepts();
            cboGender.Items.AddRange(new object[] { "Nam", "Nữ" });
            cboGender.SelectedIndex = 0;

            cboTitle.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTitle.DataSource = TitleCatalog.Titles;
            cboTitle.SelectedIndex = 0;      // mặc định chọn "Nhân viên"

            //if (_editId == null)
            //{
            //    Text = "Thêm nhân viên";
            //    txtStaffId.Text = StaffService.GenerateId(DateTime.Today);
            //    txtStaffId.ReadOnly = true;     // mã do hệ thống cấp, không cho gõ tay
            //    dtpBirth.Value = new DateTime(2000, 1, 1);
            //    dtpStart.Value = DateTime.Today;
            //    return;
            //}

            //Text = "Cập nhật nhân viên";
            //var s = StaffService.Get(_editId);
            //if (s == null)
            //{
            //    MessageBox.Show("Không tìm thấy nhân viên");
            //    DialogResult = DialogResult.Cancel;
            //    Close();
            //    return;
            //}

            if (_editId == null)
            {
                // ----- THÊM MỚI -----
                Text = "Thêm nhân viên";
                txtStaffId.Text = StaffService.GenerateId(DateTime.Today);
                txtStaffId.ReadOnly = true;
                txtStaffId.TabStop = false;
                txtStaffId.Cursor = Cursors.Default;
                txtStaffId.BackColor = SystemColors.Control;
                btnSearch.Visible = false;
                dtpBirth.Value = new DateTime(2000, 1, 1);
                dtpStart.Value = DateTime.Today;
                txtName.Focus();
            }
            else
            {
                // ----- CẬP NHẬT -----
                Text = "Cập nhật nhân viên";
                txtStaffId.ReadOnly = false;
                btnSearch.Visible = true;
                if (!LoadStaffToForm(_editId))
                {
                    MessageBox.Show("Không tìm thấy nhân viên");
                    DialogResult = DialogResult.Cancel;
                    Close();
                    return;
                }
                txtStaffId.Focus();
                txtStaffId.SelectAll();
            }

            //txtStaffId.Text = s.StaffId;
            //txtStaffId.ReadOnly = true;            // không cho đổi mã khi sửa
            //txtName.Text = s.HoTen;
            //dtpBirth.Value = s.NgaySinh.ToDateTime(TimeOnly.MinValue);
            //cboGender.SelectedItem = s.GioiTinh;
            //txtPhone.Text = s.Phone;
            //txtEmail.Text = s.Email;
            //txtAddress.Text = s.DiaChi;
            //cboTitle.Text = s.ChucVu;
            //cboDept.SelectedItem = s.DeptName;
            //dtpStart.Value = s.StartDate.ToDateTime(TimeOnly.MinValue);
            //numLcb.Value = s.Lcb;
        }
        //Nạp dữ liệu nhân viên vào form
        private bool LoadStaffToForm(string id)
        {
            var s = StaffService.Get(id);
            if (s == null) return false;

            txtStaffId.Text = s.StaffId;
            txtName.Text = s.HoTen;
            dtpBirth.Value = s.NgaySinh.ToDateTime(TimeOnly.MinValue);
            cboGender.SelectedItem = s.GioiTinh;
            txtPhone.Text = s.Phone;
            txtEmail.Text = s.Email;
            txtAddress.Text = s.DiaChi;
            cboTitle.Text = s.ChucVu;
            cboDept.SelectedItem = s.DeptName;
            dtpStart.Value = s.StartDate.ToDateTime(TimeOnly.MinValue);
            //numLcb.Value = s.Lcb;
            numLcb.Value = Math.Min(s.Lcb, numLcb.Maximum);
            return true;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string id = txtStaffId.Text.Trim();
            if (id == "") return;

            if (LoadStaffToForm(id))
            {
                _editId = id;   // từ giờ Lưu sẽ cập nhật đúng nhân viên này
            }
            else
            {
                MessageBox.Show("Không tìm thấy nhân viên có mã này", "Tìm kiếm",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtStaffId.Focus();
                txtStaffId.SelectAll();
            }
        }

        private void txtStaffId_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && btnSearch.Visible)
            {
                e.SuppressKeyPress = true;
                btnSearch.PerformClick();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_editId != null && txtStaffId.Text.Trim() != _editId)
            {
                MessageBox.Show("Bạn đã đổi mã nhân viên. Vui lòng bấm Tìm kiếm để nạp thông tin trước khi lưu.");
                return;
            }

            if (txtStaffId.Text.Trim() == "" || txtName.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập Mã NV và Họ tên");
                return;
            }
            if (cboTitle.SelectedIndex < 0)
            {
                MessageBox.Show("Vui lòng chọn chức vụ");
                return;
            }

            var s = new StaffInfo
            {
                StaffId = txtStaffId.Text.Trim(),
                HoTen = txtName.Text.Trim(),
                NgaySinh = DateOnly.FromDateTime(dtpBirth.Value),
                GioiTinh = cboGender.Text,
                Phone = txtPhone.Text,
                Email = txtEmail.Text,
                DiaChi = txtAddress.Text,
                ChucVu = cboTitle.Text,
                DeptName = cboDept.Text,
                StartDate = DateOnly.FromDateTime(dtpStart.Value),
                Lcb = numLcb.Value
            };

            try
            {
                if (_editId == null) StaffService.Add(s);
                else StaffService.Update(s);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (PostgresException ex) when (ex.SqlState == "23505")
            {
                if (_editId == null)
                {
                    txtStaffId.Text = StaffService.GenerateId(DateTime.Today);
                    MessageBox.Show($"Mã vừa bị người khác dùng. Đã cấp mã mới: {txtStaffId.Text}\nBấm Lưu lại.",
                        "Trùng mã", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Mã nhân viên này đã tồn tại");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void txtStaffId_Enter(object sender, EventArgs e)
        {
            if (txtStaffId.ReadOnly) txtName.Focus();   // đẩy con trỏ sang ô Họ tê
        }
    }
}
