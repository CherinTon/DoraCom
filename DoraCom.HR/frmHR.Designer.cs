namespace DoraCom.HR
{
    partial class frmHR
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlTop = new Panel();
            userBar = new DoraCom.Core.ucUserBar();
            txtSearch = new TextBox();
            lblBrand = new Label();
            pnlLeft = new Panel();
            btnMenuStaff = new Button();
            btnAttendanceData = new Button();
            btnMenuPayroll = new Button();
            btnMenuReport = new Button();
            pnlContent = new Panel();
            dgvNhanVien = new DataGridView();
            pnlTop.SuspendLayout();
            pnlLeft.SuspendLayout();
            pnlContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNhanVien).BeginInit();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.FromArgb(31, 58, 95);
            pnlTop.Controls.Add(userBar);
            pnlTop.Controls.Add(txtSearch);
            pnlTop.Controls.Add(lblBrand);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(1484, 75);
            pnlTop.TabIndex = 0;
            pnlTop.Resize += pnlTop_Resize;
            // 
            // userBar
            // 
            userBar.AutoSize = true;
            userBar.BackColor = Color.Transparent;
            userBar.Font = new Font("Consolas", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            userBar.Location = new Point(734, 0);
            userBar.Margin = new Padding(3, 4, 3, 4);
            userBar.Name = "userBar";
            userBar.Size = new Size(440, 75);
            userBar.TabIndex = 4;
            // 
            // txtSearch
            // 
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Consolas", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            txtSearch.Location = new Point(300, 25);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Tìm kiếm nhanh....";
            txtSearch.Size = new Size(350, 26);
            txtSearch.TabIndex = 10;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // lblBrand
            // 
            lblBrand.AutoSize = true;
            lblBrand.Cursor = Cursors.Hand;
            lblBrand.Font = new Font("SVN-Zero", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBrand.ForeColor = SystemColors.ButtonFace;
            lblBrand.Location = new Point(15, 10);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(116, 32);
            lblBrand.TabIndex = 3;
            lblBrand.Text = "DoraCom";
            lblBrand.Click += lblBrand_Click;
            // 
            // pnlLeft
            // 
            pnlLeft.BackColor = Color.FromArgb(38, 70, 110);
            pnlLeft.Controls.Add(btnMenuStaff);
            pnlLeft.Controls.Add(btnAttendanceData);
            pnlLeft.Controls.Add(btnMenuPayroll);
            pnlLeft.Controls.Add(btnMenuReport);
            pnlLeft.Dock = DockStyle.Left;
            pnlLeft.Location = new Point(0, 75);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Size = new Size(200, 687);
            pnlLeft.TabIndex = 1;
            // 
            // btnMenuStaff
            // 
            btnMenuStaff.Dock = DockStyle.Top;
            btnMenuStaff.FlatAppearance.BorderSize = 0;
            btnMenuStaff.FlatStyle = FlatStyle.Flat;
            btnMenuStaff.Font = new Font("Consolas", 11.25F);
            btnMenuStaff.ForeColor = Color.White;
            btnMenuStaff.Location = new Point(0, 180);
            btnMenuStaff.Name = "btnMenuStaff";
            btnMenuStaff.Padding = new Padding(5, 0, 5, 0);
            btnMenuStaff.Size = new Size(200, 60);
            btnMenuStaff.TabIndex = 3;
            btnMenuStaff.Text = "Hồ sơ nhân sự";
            btnMenuStaff.TextAlign = ContentAlignment.MiddleLeft;
            btnMenuStaff.UseVisualStyleBackColor = true;
            btnMenuStaff.Click += btnMenuStaff_Click;
            // 
            // btnAttendanceData
            // 
            btnAttendanceData.Dock = DockStyle.Top;
            btnAttendanceData.FlatAppearance.BorderSize = 0;
            btnAttendanceData.FlatStyle = FlatStyle.Flat;
            btnAttendanceData.Font = new Font("Consolas", 11.25F);
            btnAttendanceData.ForeColor = Color.White;
            btnAttendanceData.Location = new Point(0, 120);
            btnAttendanceData.Name = "btnAttendanceData";
            btnAttendanceData.Padding = new Padding(5, 0, 5, 0);
            btnAttendanceData.Size = new Size(200, 60);
            btnAttendanceData.TabIndex = 2;
            btnAttendanceData.Text = "Dữ liệu chấm công";
            btnAttendanceData.TextAlign = ContentAlignment.MiddleLeft;
            btnAttendanceData.UseVisualStyleBackColor = true;
            btnAttendanceData.Click += btnAttendanceData_Click;
            // 
            // btnMenuPayroll
            // 
            btnMenuPayroll.Dock = DockStyle.Top;
            btnMenuPayroll.FlatAppearance.BorderSize = 0;
            btnMenuPayroll.FlatStyle = FlatStyle.Flat;
            btnMenuPayroll.Font = new Font("Consolas", 11.25F);
            btnMenuPayroll.ForeColor = Color.White;
            btnMenuPayroll.Location = new Point(0, 60);
            btnMenuPayroll.Name = "btnMenuPayroll";
            btnMenuPayroll.Padding = new Padding(5, 0, 5, 0);
            btnMenuPayroll.Size = new Size(200, 60);
            btnMenuPayroll.TabIndex = 1;
            btnMenuPayroll.Text = "Lương - Thuế - Bảo hiểm";
            btnMenuPayroll.TextAlign = ContentAlignment.MiddleLeft;
            btnMenuPayroll.UseVisualStyleBackColor = true;
            // 
            // btnMenuReport
            // 
            btnMenuReport.Dock = DockStyle.Top;
            btnMenuReport.FlatAppearance.BorderSize = 0;
            btnMenuReport.FlatStyle = FlatStyle.Flat;
            btnMenuReport.Font = new Font("Consolas", 11.25F);
            btnMenuReport.ForeColor = Color.White;
            btnMenuReport.Location = new Point(0, 0);
            btnMenuReport.Name = "btnMenuReport";
            btnMenuReport.Padding = new Padding(5, 0, 5, 0);
            btnMenuReport.Size = new Size(200, 60);
            btnMenuReport.TabIndex = 0;
            btnMenuReport.Text = "Báo cáo nhân sự";
            btnMenuReport.TextAlign = ContentAlignment.MiddleLeft;
            btnMenuReport.UseVisualStyleBackColor = true;
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.Gainsboro;
            pnlContent.Controls.Add(dgvNhanVien);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            pnlContent.Location = new Point(200, 75);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1284, 687);
            pnlContent.TabIndex = 2;
            // 
            // dgvNhanVien
            // 
            dgvNhanVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNhanVien.Location = new Point(6, 61);
            dgvNhanVien.Name = "dgvNhanVien";
            dgvNhanVien.Size = new Size(1046, 514);
            dgvNhanVien.TabIndex = 0;
            // 
            // frmHR
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new Size(1484, 762);
            Controls.Add(pnlContent);
            Controls.Add(pnlLeft);
            Controls.Add(pnlTop);
            Font = new Font("Consolas", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ForeColor = SystemColors.WindowText;
            MinimumSize = new Size(1280, 700);
            Name = "frmHR";
            Text = "DoraCom  -  Phần mềm HR";
            WindowState = FormWindowState.Maximized;
            Load += frmHR_Load;
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            pnlLeft.ResumeLayout(false);
            pnlContent.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvNhanVien).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTop;
        private Panel pnlLeft;
        private Panel pnlContent;
        private TextBox txtSearch;
        private Label lblBrand;
        private Button btnMenuReport;
        private Button btnMenuStaff;
        private Button btnAttendanceData;
        private Button btnMenuPayroll;
        private DataGridView dgvNhanVien;
        private Core.ucUserBar userBar;
    }
}