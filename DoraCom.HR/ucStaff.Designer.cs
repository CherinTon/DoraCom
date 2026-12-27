namespace DoraCom.HR
{
    partial class ucStaff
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            dgvStaff = new DataGridView();
            btnRefresh = new Button();
            btnResetPw = new Button();
            btnResign = new Button();
            btnDelete = new Button();
            btnEdit = new Button();
            btnAdd = new Button();
            pnlToolbar = new Panel();
            flowRight = new FlowLayoutPanel();
            cboDeptFilter = new ComboBox();
            cboStatusFilter = new ComboBox();
            btnSyncAcc = new Button();
            btnExport = new Button();
            flowLeft = new FlowLayoutPanel();
            tlpStatus = new TableLayoutPanel();
            lblTotal = new Label();
            lblClock = new Label();
            timerClock = new System.Windows.Forms.Timer(components);
            pnlGrid = new Panel();
            ((System.ComponentModel.ISupportInitialize)dgvStaff).BeginInit();
            pnlToolbar.SuspendLayout();
            flowRight.SuspendLayout();
            flowLeft.SuspendLayout();
            tlpStatus.SuspendLayout();
            pnlGrid.SuspendLayout();
            SuspendLayout();
            // 
            // dgvStaff
            // 
            dgvStaff.AllowUserToAddRows = false;
            dgvStaff.AllowUserToDeleteRows = false;
            dgvStaff.AllowUserToResizeRows = false;
            dgvStaff.BackgroundColor = SystemColors.ActiveCaption;
            dgvStaff.BorderStyle = BorderStyle.None;
            dgvStaff.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStaff.Cursor = Cursors.Hand;
            dgvStaff.Dock = DockStyle.Fill;
            dgvStaff.GridColor = SystemColors.ActiveCaption;
            dgvStaff.Location = new Point(12, 16);
            dgvStaff.Name = "dgvStaff";
            dgvStaff.ReadOnly = true;
            dgvStaff.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStaff.Size = new Size(1151, 412);
            dgvStaff.StandardTab = true;
            dgvStaff.TabIndex = 0;
            dgvStaff.CellDoubleClick += dgvStaff_CellDoubleClick;
            dgvStaff.CellFormatting += dgvStaff_CellFormatting;
            dgvStaff.RowPostPaint += dgvStaff_RowPostPaint;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(422, 22);
            btnRefresh.Margin = new Padding(0, 8, 8, 0);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(130, 40);
            btnRefresh.TabIndex = 5;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnResetPw
            // 
            btnResetPw.Location = new Point(562, 22);
            btnResetPw.Margin = new Padding(0, 8, 8, 0);
            btnResetPw.Name = "btnResetPw";
            btnResetPw.Size = new Size(130, 40);
            btnResetPw.TabIndex = 4;
            btnResetPw.Text = "Reset password";
            btnResetPw.UseVisualStyleBackColor = true;
            btnResetPw.Click += btnResetPw_Click;
            // 
            // btnResign
            // 
            btnResign.Location = new Point(424, 22);
            btnResign.Margin = new Padding(0, 8, 8, 0);
            btnResign.Name = "btnResign";
            btnResign.Size = new Size(130, 40);
            btnResign.TabIndex = 2;
            btnResign.Text = "Nghỉ việc";
            btnResign.UseVisualStyleBackColor = true;
            btnResign.Click += btnResign_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(286, 22);
            btnDelete.Margin = new Padding(0, 8, 8, 0);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(130, 40);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(148, 22);
            btnEdit.Margin = new Padding(0, 8, 8, 0);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(130, 40);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "Cập nhật";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(10, 22);
            btnAdd.Margin = new Padding(0, 8, 8, 0);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(130, 40);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Thêm NV";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // pnlToolbar
            // 
            pnlToolbar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlToolbar.BackColor = Color.FromArgb(199, 245, 245);
            pnlToolbar.Controls.Add(flowRight);
            pnlToolbar.Controls.Add(flowLeft);
            pnlToolbar.Dock = DockStyle.Top;
            pnlToolbar.Font = new Font("Consolas", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            pnlToolbar.Location = new Point(0, 0);
            pnlToolbar.Margin = new Padding(15, 10, 10, 10);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Size = new Size(1179, 68);
            pnlToolbar.TabIndex = 13;
            // 
            // flowRight
            // 
            flowRight.AutoSize = true;
            flowRight.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowRight.Controls.Add(cboDeptFilter);
            flowRight.Controls.Add(cboStatusFilter);
            flowRight.Controls.Add(btnSyncAcc);
            flowRight.Controls.Add(btnRefresh);
            flowRight.Controls.Add(btnExport);
            flowRight.Dock = DockStyle.Right;
            flowRight.Location = new Point(471, 0);
            flowRight.Name = "flowRight";
            flowRight.Padding = new Padding(10, 14, 10, 0);
            flowRight.Size = new Size(708, 68);
            flowRight.TabIndex = 8;
            flowRight.WrapContents = false;
            // 
            // cboDeptFilter
            // 
            cboDeptFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDeptFilter.FormattingEnabled = true;
            cboDeptFilter.Location = new Point(10, 22);
            cboDeptFilter.Margin = new Padding(0, 8, 8, 0);
            cboDeptFilter.Name = "cboDeptFilter";
            cboDeptFilter.Size = new Size(150, 26);
            cboDeptFilter.TabIndex = 7;
            // 
            // cboStatusFilter
            // 
            cboStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatusFilter.FormattingEnabled = true;
            cboStatusFilter.Location = new Point(168, 22);
            cboStatusFilter.Margin = new Padding(0, 8, 8, 0);
            cboStatusFilter.Name = "cboStatusFilter";
            cboStatusFilter.Size = new Size(110, 26);
            cboStatusFilter.TabIndex = 8;
            // 
            // btnSyncAcc
            // 
            btnSyncAcc.Location = new Point(289, 17);
            btnSyncAcc.Name = "btnSyncAcc";
            btnSyncAcc.Size = new Size(130, 40);
            btnSyncAcc.TabIndex = 9;
            btnSyncAcc.Text = "Đồng bộ";
            btnSyncAcc.UseVisualStyleBackColor = true;
            btnSyncAcc.Click += btnSyncAcc_Click;
            // 
            // btnExport
            // 
            btnExport.Location = new Point(560, 22);
            btnExport.Margin = new Padding(0, 8, 8, 0);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(130, 40);
            btnExport.TabIndex = 6;
            btnExport.Text = "Export Data";
            btnExport.UseVisualStyleBackColor = true;
            btnExport.Click += btnExport_Click;
            // 
            // flowLeft
            // 
            flowLeft.AutoSize = true;
            flowLeft.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowLeft.Controls.Add(btnAdd);
            flowLeft.Controls.Add(btnEdit);
            flowLeft.Controls.Add(btnDelete);
            flowLeft.Controls.Add(btnResign);
            flowLeft.Controls.Add(btnResetPw);
            flowLeft.Dock = DockStyle.Left;
            flowLeft.Location = new Point(0, 0);
            flowLeft.Name = "flowLeft";
            flowLeft.Padding = new Padding(10, 14, 10, 0);
            flowLeft.Size = new Size(710, 68);
            flowLeft.TabIndex = 7;
            flowLeft.WrapContents = false;
            // 
            // tlpStatus
            // 
            tlpStatus.BackColor = SystemColors.Info;
            tlpStatus.ColumnCount = 2;
            tlpStatus.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpStatus.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpStatus.Controls.Add(lblTotal, 0, 0);
            tlpStatus.Controls.Add(lblClock, 1, 0);
            tlpStatus.Dock = DockStyle.Bottom;
            tlpStatus.Font = new Font("Consolas", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tlpStatus.Location = new Point(0, 504);
            tlpStatus.Name = "tlpStatus";
            tlpStatus.RowCount = 1;
            tlpStatus.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpStatus.Size = new Size(1179, 24);
            tlpStatus.TabIndex = 14;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.BackColor = SystemColors.Info;
            lblTotal.Dock = DockStyle.Fill;
            lblTotal.Font = new Font("Consolas", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotal.Location = new Point(3, 0);
            lblTotal.Name = "lblTotal";
            lblTotal.Padding = new Padding(10, 0, 0, 0);
            lblTotal.Size = new Size(583, 24);
            lblTotal.TabIndex = 5;
            lblTotal.Text = "label1";
            lblTotal.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblClock
            // 
            lblClock.AutoSize = true;
            lblClock.Dock = DockStyle.Fill;
            lblClock.Font = new Font("Consolas", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblClock.Location = new Point(592, 0);
            lblClock.Name = "lblClock";
            lblClock.Size = new Size(584, 24);
            lblClock.TabIndex = 9;
            lblClock.Text = "label1";
            lblClock.TextAlign = ContentAlignment.MiddleRight;
            // 
            // timerClock
            // 
            timerClock.Enabled = true;
            timerClock.Interval = 1000;
            timerClock.Tick += timerClock_Tick;
            // 
            // pnlGrid
            // 
            pnlGrid.BackColor = Color.WhiteSmoke;
            pnlGrid.Controls.Add(dgvStaff);
            pnlGrid.Dock = DockStyle.Fill;
            pnlGrid.Location = new Point(0, 68);
            pnlGrid.Name = "pnlGrid";
            pnlGrid.Padding = new Padding(12, 16, 16, 8);
            pnlGrid.Size = new Size(1179, 436);
            pnlGrid.TabIndex = 15;
            // 
            // ucStaff
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(pnlGrid);
            Controls.Add(tlpStatus);
            Controls.Add(pnlToolbar);
            Name = "ucStaff";
            Size = new Size(1179, 528);
            Load += ucStaff_Load;
            ((System.ComponentModel.ISupportInitialize)dgvStaff).EndInit();
            pnlToolbar.ResumeLayout(false);
            pnlToolbar.PerformLayout();
            flowRight.ResumeLayout(false);
            flowLeft.ResumeLayout(false);
            tlpStatus.ResumeLayout(false);
            tlpStatus.PerformLayout();
            pnlGrid.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvStaff;
        private Button btnRefresh;
        private Button btnResetPw;
        private Button btnResign;
        private Button btnDelete;
        private Button btnEdit;
        private Button btnAdd;
        private Panel pnlToolbar;
        private Button btnExport;
        private FlowLayoutPanel flowRight;
        private FlowLayoutPanel flowLeft;
        private ComboBox cboDeptFilter;
        private ComboBox cboStatusFilter;
        private TableLayoutPanel tlpStatus;
        private Label lblTotal;
        private System.Windows.Forms.Timer timerClock;
        private Label lblClock;
        private Panel pnlGrid;
        private Button btnSyncAcc;
    }
}
