//using DocumentFormat.OpenXml.Drawing;
//using DocumentFormat.OpenXml.Wordprocessing;
using DoraCom.Core;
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
            DoubleBuffered = true;
            SetDoubleBuffered(pnlContent);
            SetDoubleBuffered(pnlTop);
            SetDoubleBuffered(pnlLeft);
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
            ShowHome();   // trang mặc định
        }
        //Cherin 25/12/2026 (added) Thêm biến lưu ảnh nền để không đọc lại từ đĩa mỗi lần về trang Home
        private Image? _homeImage;

        private void ShowHome()
        {
            pnlContent.Controls.Clear();
            _currentPage?.Dispose();
            _currentPage = null;

            if (_activeButton != null) _activeButton.BackColor = _menuNormal;
            _activeButton = null;
            txtSearch.Clear();

            if (_homeImage == null)
            {
                string path = Path.Combine(AppContext.BaseDirectory, "Images", "background.png");
                //MessageBox.Show(path + "\n" + File.GetLastWriteTime(path));
                if (File.Exists(path))
                {
                    // Đọc vào bộ nhớ để không khóa file ảnh trên đĩa
                    using var fs = new FileStream(path, FileMode.Open, FileAccess.Read);
                    _homeImage = new Bitmap(fs);
                }
            }

            pnlContent.BackColor = Color.White;
            pnlContent.BackgroundImage = _homeImage;
            pnlContent.BackgroundImageLayout = ImageLayout.Stretch;   // Kéo đầy khung, có thể méo
            //Zoom Vừa khung, giữ tỉ lệ, có thể chừa viền hai bên
            //Stretch Kéo đầy khung, có thể méo
            //Center Giữ nguyên cỡ, đặt giữa
            //Tile    Lát gạch lặp lại
        }
        // Cherin 25/12/2026 (added) Tắt nhấp nháy khi đổi trang
        private static void SetDoubleBuffered(Control c) =>
        typeof(Control).GetProperty("DoubleBuffered",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!
            .SetValue(c, true);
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
            pnlContent.BackgroundImage = null;
            txtSearch.Clear();
        }

        //private void panel4_Paint(object sender, PaintEventArgs e)
        //{

        //}

        private void btnMenuStaff_Click(object sender, EventArgs e)
        {
            ShowPage(new ucStaff(), btnMenuStaff);
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (_currentPage is ucStaff staff) staff.Search(txtSearch.Text);
            if (_currentPage is ucAttendance attendance) attendance.Search(txtSearch.Text);
        }
        // Căn ô tìm kiếm ra giữa thanh trên, tên người dùng sát mép phải
        private void LayoutTopBar()
        {   //Cherin 25/12/2026 (added) Căn ô tìm kiếm ra giữa thanh trên, tên người dùng sát mép phải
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
        }

        private void pnlTop_Resize(object sender, EventArgs e)
        {
            LayoutTopBar();
        }

        private void lblBrand_Click(object sender, EventArgs e)
        {
            ShowHome();
        }
        //Cherin 25/12/2026 (added) Giải phóng ảnh nền khi đóng form
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            _homeImage?.Dispose();
        }

        private void btnAttendanceData_Click(object sender, EventArgs e)
        {
            ShowPage(new ucAttendance(), (Button)sender);
        }
    }
}
