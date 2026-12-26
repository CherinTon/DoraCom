namespace DoraCom.HR
{
    partial class frmStaffEdit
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            txtStaffId = new TextBox();
            txtName = new TextBox();
            dtpBirth = new DateTimePicker();
            cboGender = new ComboBox();
            txtEmail = new TextBox();
            txtPhone = new TextBox();
            txtAddress = new TextBox();
            cboDept = new ComboBox();
            cboTitle = new ComboBox();
            dtpStart = new DateTimePicker();
            numLcb = new NumericUpDown();
            btnSearch = new Button();
            btnSave = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)numLcb).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Consolas", 12F);
            label1.Location = new Point(21, 49);
            label1.Name = "label1";
            label1.Size = new Size(72, 19);
            label1.TabIndex = 0;
            label1.Text = "ID NV: ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Consolas", 12F);
            label2.Location = new Point(12, 116);
            label2.Name = "label2";
            label2.Size = new Size(72, 19);
            label2.TabIndex = 1;
            label2.Text = "Họ tên:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Consolas", 12F);
            label3.Location = new Point(12, 188);
            label3.Name = "label3";
            label3.Size = new Size(99, 19);
            label3.TabIndex = 2;
            label3.Text = "Ngày sinh:";
            label3.Click += frmStaffEdit_Load;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Consolas", 12F);
            label4.Location = new Point(492, 188);
            label4.Name = "label4";
            label4.Size = new Size(99, 19);
            label4.TabIndex = 3;
            label4.Text = "Giới tính:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Consolas", 12F);
            label5.Location = new Point(492, 260);
            label5.Name = "label5";
            label5.Size = new Size(135, 19);
            label5.TabIndex = 4;
            label5.Text = "Số điện thoại:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Consolas", 12F);
            label6.Location = new Point(12, 260);
            label6.Name = "label6";
            label6.Size = new Size(63, 19);
            label6.TabIndex = 5;
            label6.Text = "Email:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Consolas", 12F);
            label7.Location = new Point(12, 332);
            label7.Name = "label7";
            label7.Size = new Size(81, 19);
            label7.TabIndex = 6;
            label7.Text = "Địa chỉ:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Consolas", 12F);
            label8.Location = new Point(492, 404);
            label8.Name = "label8";
            label8.Size = new Size(81, 19);
            label8.TabIndex = 7;
            label8.Text = "Chức vụ:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Consolas", 12F);
            label9.Location = new Point(12, 404);
            label9.Name = "label9";
            label9.Size = new Size(99, 19);
            label9.TabIndex = 8;
            label9.Text = "Phòng ban:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Consolas", 12F);
            label10.Location = new Point(8, 476);
            label10.Name = "label10";
            label10.Size = new Size(126, 19);
            label10.TabIndex = 9;
            label10.Text = "Ngày vào làm:";
            label10.Click += frmStaffEdit_Load;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Consolas", 12F);
            label11.Location = new Point(492, 476);
            label11.Name = "label11";
            label11.Size = new Size(126, 19);
            label11.TabIndex = 10;
            label11.Text = "Lương cơ bản:";
            // 
            // txtStaffId
            // 
            txtStaffId.Location = new Point(136, 47);
            txtStaffId.Name = "txtStaffId";
            txtStaffId.Size = new Size(178, 23);
            txtStaffId.TabIndex = 11;
            txtStaffId.Enter += txtStaffId_Enter;
            txtStaffId.KeyDown += txtStaffId_KeyDown;
            // 
            // txtName
            // 
            txtName.Location = new Point(136, 114);
            txtName.Name = "txtName";
            txtName.Size = new Size(322, 23);
            txtName.TabIndex = 12;
            // 
            // dtpBirth
            // 
            dtpBirth.Format = DateTimePickerFormat.Custom;
            dtpBirth.Location = new Point(136, 186);
            dtpBirth.Name = "dtpBirth";
            dtpBirth.Size = new Size(178, 23);
            dtpBirth.TabIndex = 13;
            // 
            // cboGender
            // 
            cboGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cboGender.FormattingEnabled = true;
            cboGender.Location = new Point(634, 186);
            cboGender.Name = "cboGender";
            cboGender.Size = new Size(121, 23);
            cboGender.TabIndex = 14;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(136, 258);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(322, 23);
            txtEmail.TabIndex = 15;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(634, 258);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(202, 23);
            txtPhone.TabIndex = 16;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(136, 330);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(700, 23);
            txtAddress.TabIndex = 17;
            // 
            // cboDept
            // 
            cboDept.FormattingEnabled = true;
            cboDept.Location = new Point(136, 402);
            cboDept.Name = "cboDept";
            cboDept.Size = new Size(218, 23);
            cboDept.TabIndex = 18;
            // 
            // cboTitle
            // 
            cboTitle.FormattingEnabled = true;
            cboTitle.Location = new Point(634, 402);
            cboTitle.Name = "cboTitle";
            cboTitle.Size = new Size(202, 23);
            cboTitle.TabIndex = 19;
            // 
            // dtpStart
            // 
            dtpStart.Location = new Point(136, 474);
            dtpStart.Name = "dtpStart";
            dtpStart.Size = new Size(218, 23);
            dtpStart.TabIndex = 20;
            // 
            // numLcb
            // 
            numLcb.Increment = new decimal(new int[] { 500000, 0, 0, 0 });
            numLcb.Location = new Point(634, 474);
            numLcb.Maximum = new decimal(new int[] { 999999999, 0, 0, 0 });
            numLcb.Name = "numLcb";
            numLcb.Size = new Size(202, 23);
            numLcb.TabIndex = 21;
            numLcb.TextAlign = HorizontalAlignment.Right;
            numLcb.ThousandsSeparator = true;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(352, 40);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(106, 37);
            btnSearch.TabIndex = 22;
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(634, 40);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(106, 37);
            btnSave.TabIndex = 23;
            btnSave.Text = "Lưu lại";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(845, 40);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(106, 37);
            btnCancel.TabIndex = 24;
            btnCancel.Text = "Hủy bỏ";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // frmStaffEdit
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 536);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(btnSearch);
            Controls.Add(numLcb);
            Controls.Add(dtpStart);
            Controls.Add(cboTitle);
            Controls.Add(cboDept);
            Controls.Add(txtAddress);
            Controls.Add(txtPhone);
            Controls.Add(txtEmail);
            Controls.Add(cboGender);
            Controls.Add(dtpBirth);
            Controls.Add(txtName);
            Controls.Add(txtStaffId);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "frmStaffEdit";
            StartPosition = FormStartPosition.CenterParent;
            Text = "DoraCom - Cập nhật thông tin Nhân viên";
            Load += frmStaffEdit_Load;
            ((System.ComponentModel.ISupportInitialize)numLcb).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label11;
        private TextBox txtStaffId;
        private TextBox txtName;
        private DateTimePicker dtpBirth;
        private ComboBox cboGender;
        private TextBox txtEmail;
        private TextBox txtPhone;
        private TextBox txtAddress;
        private ComboBox cboDept;
        private ComboBox cboTitle;
        private DateTimePicker dtpStart;
        private NumericUpDown numLcb;
        private Button btnSearch;
        private Button btnSave;
        private Button btnCancel;
    }
}