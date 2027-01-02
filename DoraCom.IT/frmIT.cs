using DoraCom.Core;

namespace DoraCom.IT;

public class frmIT : Form
{
    private readonly string _connectionString;
    private readonly string _userId;
    private readonly ucAppShell _shell = new();

    public frmIT(string connectionString, string userId)
    {
        _connectionString = connectionString;
        _userId = userId;

        Text = "DoraCom - Phần mềm IT";
        MinimumSize = new Size(1100, 650);
        Size = new Size(1280, 760);
        StartPosition = FormStartPosition.CenterScreen;
        WindowState = FormWindowState.Maximized;

        Controls.Add(_shell);
        BuildMenu();
        _shell.SetHomeImage(Path.Combine(AppContext.BaseDirectory, "Images", "background.png"));
        _shell.LogoutRequested += (_, _) => DialogResult = DialogResult.Abort;   // frmMain đóng theo

        Load += (_, _) =>
        {
            // Kiểm tra trực tiếp từ database trước khi hiện dữ liệu
            if (!new PermissionService(_connectionString).CanOpen(_userId, PermissionService.AppIT))
            {
                MessageBox.Show("Bạn không có quyền truy cập. Hãy liên hệ IT để được cấp quyền.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
            }
        };
    }

    private static Control Soon(string title, string description, string phase) =>
        new ucPlaceholder(title, description, phase);

    private void BuildMenu()
    {
        _shell.AddGroup("Chính");
        _shell.AddItem("dash", "Tổng quan", "Dashboard", () => Soon("Tổng quan (Dashboard)",
            "Thống kê tình trạng thiết bị, yêu cầu hỗ trợ, hệ thống và công việc IT.", "giai đoạn 4"));

        _shell.AddGroup("Quản trị hệ thống");
        _shell.AddItem("acc", "Tài khoản - Quyền truy cập", "Accounts - Permissions",
            () => new ucAccounts(_connectionString, _userId));
        _shell.AddItem("staff", "Nhân sự IT", "IT Personnel", () => Soon("Nhân sự IT (IT Personnel)",
            "Danh sách nhân sự IT, phân công công việc, lịch sử công việc, ca trực.", "giai đoạn 3"));

        _shell.AddGroup("Danh mục hệ thống");
        _shell.AddItem("dept", "Bộ phận", "Departments", () => new ucCatalog(CatalogKind.Department));
        _shell.AddItem("title", "Chức vụ", "Job Titles", () => new ucCatalog(CatalogKind.Title));

        //_shell.AddGroup("Sản xuất");
        //_shell.AddItem("help", "Lưu trình sản xuất", "Routing", () => Soon("",
        //    "Tiếp nhận và xử lý yêu cầu do nhân viên gửi từ web SFCS, phân công kỹ thuật viên.", "giai đoạn 3"));

        _shell.AddGroup("Thiết bị - hạ tầng"); 
        _shell.AddItem("asset", "Thiết bị - tài sản", "IT Assets", () => new ucAssets());
        _shell.AddItem("net", "Mạng - hạ tầng", "Network", () => Soon("Mạng - hạ tầng (Network - Infrastructure)",
            "Server, switch, router, địa chỉ IP, VLAN, Wi-Fi, sơ đồ mạng.", "giai đoạn 5"));
        _shell.AddItem("sw", "Phần mềm - bản quyền", "Software & Licenses", () => new ucLicenses());

        _shell.AddGroup("Hỗ trợ - bảo trì");
        _shell.AddItem("help", "Hỗ trợ kỹ thuật", "Helpdesk", () => Soon("Hỗ trợ kỹ thuật (Helpdesk)",
            "Tiếp nhận và xử lý yêu cầu do nhân viên gửi từ web SFCS, phân công kỹ thuật viên.", "giai đoạn 3"));
        _shell.AddItem("maint", "Bảo trì -& kiểm tra", "Maintenance", () => Soon("Bảo trì - kiểm tra (Maintenance)",
            "Lịch bảo trì, kiểm tra định kỳ, lịch sử sửa chữa, chi phí.", "giai đoạn 3"));

        _shell.AddGroup("Báo cáo");
        _shell.AddItem("report", "Báo cáo - thống kê", "Reports - Analytics", () => Soon("Báo cáo - thống kê",
            "Báo cáo tài sản, sự cố, chi phí bảo trì; xuất Excel/PDF.", "giai đoạn 4"));
    }
}