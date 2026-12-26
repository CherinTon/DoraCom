using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DoraCom.Core;

namespace DoraCom.HR
{
    public partial class frmHR : Form
    {
        private readonly Color _menuNormal = Color.FromArgb(38, 70, 110);
        private readonly Color _menuActive = Color.FromArgb(240, 150, 30);   // cam
        private Button? _activeButton;
        private UserControl? _currentPage;
        public frmHR()
        {
            InitializeComponent();
            //Cherin 25/12/2026 (added) Gắn sự kiện đăng xuất của ucUserBar vào DialogResult của frmHR
            userBar.LogoutRequested += (s, e) => DialogResult = DialogResult.Abort;
            userBar.BringToFront();
            // Thêm thanh người dùng + nút Đăng xuất
            //var userBar = new DoraCom.Core.ucUserBar { Dock = DockStyle.Right, Width = 330 };
            //userBar.LogoutRequested += (s, e) => DialogResult = DialogResult.Abort;
            //pnlTop.Controls.Add(userBar);

            //Cherin 25/12/2026 Thêm kéo thả menubar bên trái
            var splitter = new Splitter
            {
                Dock = DockStyle.Left,
                Width = 5,
                BackColor = Color.FromArgb(31, 58, 95),
                MinSize = 120,      // menu hẹp nhất 120px
                MinExtra = 400,     // vùng nội dung luôn còn ít nhất 400px
                Cursor = Cursors.VSplit
            };
            Controls.Add(splitter);
            Controls.SetChildIndex(splitter, Controls.GetChildIndex(pnlLeft));   // đặt ngay sau pnlLeft
        }

        private void frmHR_Load(object sender, EventArgs e)
        {
            if (!AuthService.IsHR)
            {
                MessageBox.Show("Bạn không có quyền truy cập phần mềm HR");
                Close();
                return;
            }
            //lblUser.Text = AuthService.Current!.HoTen;
            LayoutTopBar();
            ShowPage(new ucStaff(), btnMenuStaff);   // trang mặc định
        }
        // Hàm tự viết: thay nội dung vùng giữa và tô màu nút đang chọn
        private void ShowPage(UserControl page, Button menuButton)
        {
            pnlContent.Controls.Clear();
            _currentPage?.Dispose();
            _currentPage = page;
            page.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(page);

            if (_activeButton != null) _activeButton.BackColor = _menuNormal;
            menuButton.BackColor = _menuActive;
            _activeButton = menuButton;

            txtSearch.Clear();
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnMenuStaff_Click(object sender, EventArgs e)
        {
            ShowPage(new ucStaff(), btnMenuStaff);
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (_currentPage is ucStaff staff) staff.Search(txtSearch.Text);
        }
        // Căn ô tìm kiếm ra giữa thanh trên, tên người dùng sát mép phải
        private void LayoutTopBar()
        {   //Cherin 25/12/2026 (added) Căn ô tìm kiếm ra giữa thanh trên, tên người dùng sát mép phải
            int leftEdge = lblBrand.Right + 20;                 // sau chữ DORACOM
            int rightEdge = pnlTop.Width - userBar.Width - 20;  // trước thanh người dùng
            int free = rightEdge - leftEdge;

            userBar.Left = pnlTop.Width - userBar.Width - 10;
            userBar.Top = (pnlTop.Height - userBar.Height) / 2;

            int center = pnlTop.Width / 2;
            int leftLimit = lblBrand.Right + 20;
            int rightLimit = userBar.Left - 20;

            // nửa bề rộng tối đa để vẫn cân đối quanh tâm cửa sổ
            int half = Math.Min(center - leftLimit, rightLimit - center);
            txtSearch.Width = Math.Max(150, Math.Min(500, half * 2));
            txtSearch.Left = center - txtSearch.Width / 2;
            txtSearch.Top = (pnlTop.Height - txtSearch.Height) / 2;

            //txtSearch.Left = (pnlTop.Width - txtSearch.Width) / 2;
            //txtSearch.Top = (pnlTop.Height - txtSearch.Height) / 2;
            //Cherin 25/12/2026  (added) Căn nút đăng xuất và tên người dùng ra mép phải
            //btnLogout.Left = pnlTop.Width - btnLogout.Width - 20;
            // btnLogout.Top = (pnlTop.Height - btnLogout.Height) / 2;


            //lblUser.Left = pnlTop.Width - lblUser.Width - 20;
            //lblUser.Top = (pnlTop.Height - lblUser.Height) / 2;
        }

        private void pnlTop_Resize(object sender, EventArgs e)
        {
            LayoutTopBar();
        }

        private void lblUser_Click(object sender, EventArgs e)
        {

        }

        
        private void dgvNhanVien_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void userBar_Load(object sender, EventArgs e)
        {

        }
        //Cherin 25/12/2026 (Deleted) Gắn sự kiện đăng xuất của ucUserBar vào DialogResult của frmHR
        //private void btnLogout_Click(object sender, EventArgs e)
        //{
        //    var ok = MessageBox.Show("Bạn muốn đăng xuất?", "Đăng xuất",
        //        MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        //    if (ok != DialogResult.Yes) return;

        //    DialogResult = DialogResult.Abort;   // báo cho frmMain biết đây là đăng xuất
        //}
    }
}
