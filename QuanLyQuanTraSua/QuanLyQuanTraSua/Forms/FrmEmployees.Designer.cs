namespace QuanLyQuanTraSua.Forms
{
    partial class FrmEmployees
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            tlpEmployeesLayout = new TableLayoutPanel();
            pnlEmployeeListCard = new Panel();
            dgvEmployees = new DataGridView();
            colEmpId = new DataGridViewTextBoxColumn();
            colEmpName = new DataGridViewTextBoxColumn();
            colEmpPhone = new DataGridViewTextBoxColumn();
            colEmpRole = new DataGridViewTextBoxColumn();
            colEmpStatus = new DataGridViewTextBoxColumn();
            pnlEmpSearchBar = new Panel();
            btnRefreshEmployee = new Button();
            btnSearchEmployee = new Button();
            txtSearchEmployee = new TextBox();
            lblSearchEmployee = new Label();
            lblEmpListTitle = new Label();
            pnlEmployeeFormCard = new Panel();
            btnClearEmployeeForm = new Button();
            btnToggleEmployeeStatus = new Button();
            btnDeleteEmployee = new Button();
            btnUpdateEmployee = new Button();
            btnAddEmployee = new Button();
            cboEmployeeStatus = new ComboBox();
            lblEmpStatus = new Label();
            cboRole = new ComboBox();
            lblEmpRole = new Label();
            txtPhone = new TextBox();
            lblEmpPhone = new Label();
            txtEmployeeName = new TextBox();
            lblEmpName = new Label();
            txtEmployeeId = new TextBox();
            lblEmpId = new Label();
            lblEmpFormSubtitle = new Label();
            lblEmpFormTitle = new Label();
            tlpEmployeesLayout.SuspendLayout();
            pnlEmployeeListCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEmployees).BeginInit();
            pnlEmpSearchBar.SuspendLayout();
            pnlEmployeeFormCard.SuspendLayout();
            SuspendLayout();
            // 
            // tlpEmployeesLayout
            // 
            tlpEmployeesLayout.ColumnCount = 2;
            tlpEmployeesLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64F));
            tlpEmployeesLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
            tlpEmployeesLayout.Controls.Add(pnlEmployeeListCard, 0, 0);
            tlpEmployeesLayout.Controls.Add(pnlEmployeeFormCard, 1, 0);
            tlpEmployeesLayout.Dock = DockStyle.Fill;
            tlpEmployeesLayout.Location = new Point(0, 0);
            tlpEmployeesLayout.Name = "tlpEmployeesLayout";
            tlpEmployeesLayout.RowCount = 1;
            tlpEmployeesLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpEmployeesLayout.Size = new Size(995, 627);
            tlpEmployeesLayout.TabIndex = 0;
            // 
            // pnlEmployeeListCard
            // 
            pnlEmployeeListCard.BackColor = Color.White;
            pnlEmployeeListCard.Controls.Add(dgvEmployees);
            pnlEmployeeListCard.Controls.Add(pnlEmpSearchBar);
            pnlEmployeeListCard.Controls.Add(lblEmpListTitle);
            pnlEmployeeListCard.Dock = DockStyle.Fill;
            pnlEmployeeListCard.Location = new Point(0, 0);
            pnlEmployeeListCard.Margin = new Padding(0, 0, 14, 0);
            pnlEmployeeListCard.Name = "pnlEmployeeListCard";
            pnlEmployeeListCard.Padding = new Padding(20);
            pnlEmployeeListCard.Size = new Size(622, 627);
            pnlEmployeeListCard.TabIndex = 0;
            // 
            // lblEmpListTitle
            // 
            lblEmpListTitle.AutoSize = true;
            lblEmpListTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblEmpListTitle.ForeColor = Color.FromArgb(31, 41, 55);
            lblEmpListTitle.Location = new Point(20, 18);
            lblEmpListTitle.Name = "lblEmpListTitle";
            lblEmpListTitle.Size = new Size(166, 21);
            lblEmpListTitle.TabIndex = 0;
            lblEmpListTitle.Text = "Danh sách nhân viên";
            // 
            // pnlEmpSearchBar
            // 
            pnlEmpSearchBar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlEmpSearchBar.BackColor = Color.FromArgb(250, 247, 242);
            pnlEmpSearchBar.Controls.Add(btnRefreshEmployee);
            pnlEmpSearchBar.Controls.Add(btnSearchEmployee);
            pnlEmpSearchBar.Controls.Add(txtSearchEmployee);
            pnlEmpSearchBar.Controls.Add(lblSearchEmployee);
            pnlEmpSearchBar.Location = new Point(20, 52);
            pnlEmpSearchBar.Name = "pnlEmpSearchBar";
            pnlEmpSearchBar.Size = new Size(582, 74);
            pnlEmpSearchBar.TabIndex = 1;
            // 
            // lblSearchEmployee
            // 
            lblSearchEmployee.AutoSize = true;
            lblSearchEmployee.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblSearchEmployee.ForeColor = Color.FromArgb(107, 114, 128);
            lblSearchEmployee.Location = new Point(12, 10);
            lblSearchEmployee.Name = "lblSearchEmployee";
            lblSearchEmployee.Size = new Size(163, 15);
            lblSearchEmployee.TabIndex = 0;
            lblSearchEmployee.Text = "Tìm theo tên hoặc số điện thoại";
            // 
            // txtSearchEmployee
            // 
            txtSearchEmployee.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSearchEmployee.BorderStyle = BorderStyle.FixedSingle;
            txtSearchEmployee.Font = new Font("Segoe UI", 9.5F);
            txtSearchEmployee.Location = new Point(12, 31);
            txtSearchEmployee.Name = "txtSearchEmployee";
            txtSearchEmployee.PlaceholderText = "Nhập tên nhân viên, SĐT...";
            txtSearchEmployee.Size = new Size(376, 24);
            txtSearchEmployee.TabIndex = 1;
            // 
            // btnSearchEmployee
            // 
            btnSearchEmployee.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSearchEmployee.BackColor = Color.FromArgb(167, 139, 250);
            btnSearchEmployee.FlatAppearance.BorderSize = 0;
            btnSearchEmployee.FlatStyle = FlatStyle.Flat;
            btnSearchEmployee.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSearchEmployee.ForeColor = Color.White;
            btnSearchEmployee.ImageAlign = ContentAlignment.MiddleLeft;
            btnSearchEmployee.Location = new Point(400, 26);
            btnSearchEmployee.Name = "btnSearchEmployee";
            btnSearchEmployee.Size = new Size(84, 33);
            btnSearchEmployee.TabIndex = 2;
            btnSearchEmployee.Text = "Tìm";
            btnSearchEmployee.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSearchEmployee.UseVisualStyleBackColor = false;
            btnSearchEmployee.Click += btnSearchEmployee_Click;
            // 
            // btnRefreshEmployee
            // 
            btnRefreshEmployee.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefreshEmployee.BackColor = Color.White;
            btnRefreshEmployee.FlatAppearance.BorderSize = 0;
            btnRefreshEmployee.FlatStyle = FlatStyle.Flat;
            btnRefreshEmployee.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRefreshEmployee.ForeColor = Color.FromArgb(91, 33, 182);
            btnRefreshEmployee.ImageAlign = ContentAlignment.MiddleLeft;
            btnRefreshEmployee.Location = new Point(492, 26);
            btnRefreshEmployee.Name = "btnRefreshEmployee";
            btnRefreshEmployee.Size = new Size(78, 33);
            btnRefreshEmployee.TabIndex = 3;
            btnRefreshEmployee.Text = "Tải lại";
            btnRefreshEmployee.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnRefreshEmployee.UseVisualStyleBackColor = false;
            btnRefreshEmployee.Click += btnRefreshEmployee_Click;
            // 
            // dgvEmployees
            // 
            dgvEmployees.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvEmployees.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEmployees.Columns.AddRange(new DataGridViewColumn[] { colEmpId, colEmpName, colEmpPhone, colEmpRole, colEmpStatus });
            dgvEmployees.Location = new Point(20, 140);
            dgvEmployees.Name = "dgvEmployees";
            dgvEmployees.Size = new Size(582, 467);
            dgvEmployees.TabIndex = 2;
            dgvEmployees.SelectionChanged += dgvEmployees_SelectionChanged;
            // 
            // colEmpId
            // 
            colEmpId.FillWeight = 50F;
            colEmpId.HeaderText = "Mã NV";
            colEmpId.Name = "colEmpId";
            // 
            // colEmpName
            // 
            colEmpName.FillWeight = 140F;
            colEmpName.HeaderText = "Tên nhân viên";
            colEmpName.Name = "colEmpName";
            // 
            // colEmpPhone
            // 
            colEmpPhone.FillWeight = 95F;
            colEmpPhone.HeaderText = "Số điện thoại";
            colEmpPhone.Name = "colEmpPhone";
            // 
            // colEmpRole
            // 
            colEmpRole.FillWeight = 85F;
            colEmpRole.HeaderText = "Chức vụ";
            colEmpRole.Name = "colEmpRole";
            // 
            // colEmpStatus
            // 
            colEmpStatus.FillWeight = 85F;
            colEmpStatus.HeaderText = "Trạng thái";
            colEmpStatus.Name = "colEmpStatus";
            // 
            // pnlEmployeeFormCard
            // 
            pnlEmployeeFormCard.BackColor = Color.White;
            pnlEmployeeFormCard.Controls.Add(btnClearEmployeeForm);
            pnlEmployeeFormCard.Controls.Add(btnToggleEmployeeStatus);
            pnlEmployeeFormCard.Controls.Add(btnDeleteEmployee);
            pnlEmployeeFormCard.Controls.Add(btnUpdateEmployee);
            pnlEmployeeFormCard.Controls.Add(btnAddEmployee);
            pnlEmployeeFormCard.Controls.Add(cboEmployeeStatus);
            pnlEmployeeFormCard.Controls.Add(lblEmpStatus);
            pnlEmployeeFormCard.Controls.Add(cboRole);
            pnlEmployeeFormCard.Controls.Add(lblEmpRole);
            pnlEmployeeFormCard.Controls.Add(txtPhone);
            pnlEmployeeFormCard.Controls.Add(lblEmpPhone);
            pnlEmployeeFormCard.Controls.Add(txtEmployeeName);
            pnlEmployeeFormCard.Controls.Add(lblEmpName);
            pnlEmployeeFormCard.Controls.Add(txtEmployeeId);
            pnlEmployeeFormCard.Controls.Add(lblEmpId);
            pnlEmployeeFormCard.Controls.Add(lblEmpFormSubtitle);
            pnlEmployeeFormCard.Controls.Add(lblEmpFormTitle);
            pnlEmployeeFormCard.Dock = DockStyle.Fill;
            pnlEmployeeFormCard.Location = new Point(642, 0);
            pnlEmployeeFormCard.Margin = new Padding(6, 0, 0, 0);
            pnlEmployeeFormCard.Name = "pnlEmployeeFormCard";
            pnlEmployeeFormCard.Padding = new Padding(20);
            pnlEmployeeFormCard.Size = new Size(353, 627);
            pnlEmployeeFormCard.TabIndex = 1;
            // 
            // lblEmpFormTitle
            // 
            lblEmpFormTitle.AutoSize = true;
            lblEmpFormTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblEmpFormTitle.ForeColor = Color.FromArgb(31, 41, 55);
            lblEmpFormTitle.Location = new Point(20, 18);
            lblEmpFormTitle.Name = "lblEmpFormTitle";
            lblEmpFormTitle.Size = new Size(165, 21);
            lblEmpFormTitle.TabIndex = 0;
            lblEmpFormTitle.Text = "Thông tin nhân viên";
            // 
            // lblEmpFormSubtitle
            // 
            lblEmpFormSubtitle.AutoSize = true;
            lblEmpFormSubtitle.Font = new Font("Segoe UI", 8.5F);
            lblEmpFormSubtitle.ForeColor = Color.FromArgb(107, 114, 128);
            lblEmpFormSubtitle.Location = new Point(20, 42);
            lblEmpFormSubtitle.Name = "lblEmpFormSubtitle";
            lblEmpFormSubtitle.Size = new Size(258, 15);
            lblEmpFormSubtitle.TabIndex = 1;
            lblEmpFormSubtitle.Text = "Nhập thông tin nhân viên mới hoặc chọn để sửa";
            // 
            // lblEmpId
            // 
            lblEmpId.AutoSize = true;
            lblEmpId.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEmpId.ForeColor = Color.FromArgb(55, 65, 81);
            lblEmpId.Location = new Point(20, 78);
            lblEmpId.Name = "lblEmpId";
            lblEmpId.Size = new Size(85, 15);
            lblEmpId.TabIndex = 2;
            lblEmpId.Text = "Mã nhân viên";
            // 
            // txtEmployeeId
            // 
            txtEmployeeId.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtEmployeeId.BackColor = Color.FromArgb(250, 247, 242);
            txtEmployeeId.BorderStyle = BorderStyle.FixedSingle;
            txtEmployeeId.Font = new Font("Segoe UI", 10F);
            txtEmployeeId.Location = new Point(20, 98);
            txtEmployeeId.Name = "txtEmployeeId";
            txtEmployeeId.PlaceholderText = "Tự động tạo";
            txtEmployeeId.ReadOnly = true;
            txtEmployeeId.Size = new Size(313, 25);
            txtEmployeeId.TabIndex = 3;
            // 
            // lblEmpName
            // 
            lblEmpName.AutoSize = true;
            lblEmpName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEmpName.ForeColor = Color.FromArgb(55, 65, 81);
            lblEmpName.Location = new Point(20, 138);
            lblEmpName.Name = "lblEmpName";
            lblEmpName.Size = new Size(94, 15);
            lblEmpName.TabIndex = 4;
            lblEmpName.Text = "Tên nhân viên *";
            // 
            // txtEmployeeName
            // 
            txtEmployeeName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtEmployeeName.BorderStyle = BorderStyle.FixedSingle;
            txtEmployeeName.Font = new Font("Segoe UI", 10F);
            txtEmployeeName.Location = new Point(20, 158);
            txtEmployeeName.Name = "txtEmployeeName";
            txtEmployeeName.PlaceholderText = "VD: Nguyễn Văn A";
            txtEmployeeName.Size = new Size(313, 25);
            txtEmployeeName.TabIndex = 5;
            // 
            // lblEmpPhone
            // 
            lblEmpPhone.AutoSize = true;
            lblEmpPhone.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEmpPhone.ForeColor = Color.FromArgb(55, 65, 81);
            lblEmpPhone.Location = new Point(20, 198);
            lblEmpPhone.Name = "lblEmpPhone";
            lblEmpPhone.Size = new Size(80, 15);
            lblEmpPhone.TabIndex = 6;
            lblEmpPhone.Text = "Số điện thoại";
            // 
            // txtPhone
            // 
            txtPhone.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtPhone.BorderStyle = BorderStyle.FixedSingle;
            txtPhone.Font = new Font("Segoe UI", 10F);
            txtPhone.Location = new Point(20, 218);
            txtPhone.Name = "txtPhone";
            txtPhone.PlaceholderText = "VD: 0901234567";
            txtPhone.Size = new Size(313, 25);
            txtPhone.TabIndex = 7;
            // 
            // lblEmpRole
            // 
            lblEmpRole.AutoSize = true;
            lblEmpRole.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEmpRole.ForeColor = Color.FromArgb(55, 65, 81);
            lblEmpRole.Location = new Point(20, 258);
            lblEmpRole.Name = "lblEmpRole";
            lblEmpRole.Size = new Size(54, 15);
            lblEmpRole.TabIndex = 8;
            lblEmpRole.Text = "Chức vụ";
            // 
            // cboRole
            // 
            cboRole.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRole.Font = new Font("Segoe UI", 10F);
            cboRole.FormattingEnabled = true;
            cboRole.Items.AddRange(new object[] { "Thu ngân", "Pha chế", "Quản lý" });
            cboRole.Location = new Point(20, 278);
            cboRole.Name = "cboRole";
            cboRole.Size = new Size(313, 25);
            cboRole.TabIndex = 9;
            // 
            // lblEmpStatus
            // 
            lblEmpStatus.AutoSize = true;
            lblEmpStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEmpStatus.ForeColor = Color.FromArgb(55, 65, 81);
            lblEmpStatus.Location = new Point(20, 318);
            lblEmpStatus.Name = "lblEmpStatus";
            lblEmpStatus.Size = new Size(69, 15);
            lblEmpStatus.TabIndex = 10;
            lblEmpStatus.Text = "Trạng thái";
            // 
            // cboEmployeeStatus
            // 
            cboEmployeeStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboEmployeeStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEmployeeStatus.Font = new Font("Segoe UI", 10F);
            cboEmployeeStatus.FormattingEnabled = true;
            cboEmployeeStatus.Items.AddRange(new object[] { "Đang làm", "Nghỉ việc" });
            cboEmployeeStatus.Location = new Point(20, 338);
            cboEmployeeStatus.Name = "cboEmployeeStatus";
            cboEmployeeStatus.Size = new Size(313, 25);
            cboEmployeeStatus.TabIndex = 11;
            // 
            // btnAddEmployee
            // 
            btnAddEmployee.BackColor = Color.FromArgb(167, 139, 250);
            btnAddEmployee.FlatAppearance.BorderSize = 0;
            btnAddEmployee.FlatStyle = FlatStyle.Flat;
            btnAddEmployee.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAddEmployee.ForeColor = Color.White;
            btnAddEmployee.ImageAlign = ContentAlignment.MiddleLeft;
            btnAddEmployee.Location = new Point(20, 392);
            btnAddEmployee.Name = "btnAddEmployee";
            btnAddEmployee.Padding = new Padding(10, 0, 10, 0);
            btnAddEmployee.Size = new Size(150, 42);
            btnAddEmployee.TabIndex = 12;
            btnAddEmployee.Text = " Thêm mới";
            btnAddEmployee.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAddEmployee.UseVisualStyleBackColor = false;
            btnAddEmployee.Click += btnAddEmployee_Click;
            // 
            // btnUpdateEmployee
            // 
            btnUpdateEmployee.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnUpdateEmployee.BackColor = Color.FromArgb(243, 238, 255);
            btnUpdateEmployee.FlatAppearance.BorderSize = 0;
            btnUpdateEmployee.FlatStyle = FlatStyle.Flat;
            btnUpdateEmployee.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnUpdateEmployee.ForeColor = Color.FromArgb(91, 33, 182);
            btnUpdateEmployee.ImageAlign = ContentAlignment.MiddleLeft;
            btnUpdateEmployee.Location = new Point(183, 392);
            btnUpdateEmployee.Name = "btnUpdateEmployee";
            btnUpdateEmployee.Padding = new Padding(10, 0, 10, 0);
            btnUpdateEmployee.Size = new Size(150, 42);
            btnUpdateEmployee.TabIndex = 13;
            btnUpdateEmployee.Text = " Cập nhật";
            btnUpdateEmployee.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnUpdateEmployee.UseVisualStyleBackColor = false;
            btnUpdateEmployee.Click += btnUpdateEmployee_Click;
            // 
            // btnDeleteEmployee
            // 
            btnDeleteEmployee.BackColor = Color.FromArgb(254, 226, 226);
            btnDeleteEmployee.FlatAppearance.BorderSize = 0;
            btnDeleteEmployee.FlatStyle = FlatStyle.Flat;
            btnDeleteEmployee.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnDeleteEmployee.ForeColor = Color.FromArgb(220, 38, 38);
            btnDeleteEmployee.ImageAlign = ContentAlignment.MiddleLeft;
            btnDeleteEmployee.Location = new Point(20, 446);
            btnDeleteEmployee.Name = "btnDeleteEmployee";
            btnDeleteEmployee.Padding = new Padding(10, 0, 10, 0);
            btnDeleteEmployee.Size = new Size(150, 42);
            btnDeleteEmployee.TabIndex = 14;
            btnDeleteEmployee.Text = " Xóa NV";
            btnDeleteEmployee.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnDeleteEmployee.UseVisualStyleBackColor = false;
            btnDeleteEmployee.Click += btnDeleteEmployee_Click;
            // 
            // btnToggleEmployeeStatus
            // 
            btnToggleEmployeeStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnToggleEmployeeStatus.BackColor = Color.FromArgb(254, 243, 199);
            btnToggleEmployeeStatus.FlatAppearance.BorderSize = 0;
            btnToggleEmployeeStatus.FlatStyle = FlatStyle.Flat;
            btnToggleEmployeeStatus.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnToggleEmployeeStatus.ForeColor = Color.FromArgb(180, 83, 9);
            btnToggleEmployeeStatus.ImageAlign = ContentAlignment.MiddleLeft;
            btnToggleEmployeeStatus.Location = new Point(183, 446);
            btnToggleEmployeeStatus.Name = "btnToggleEmployeeStatus";
            btnToggleEmployeeStatus.Padding = new Padding(8, 0, 8, 0);
            btnToggleEmployeeStatus.Size = new Size(150, 42);
            btnToggleEmployeeStatus.TabIndex = 15;
            btnToggleEmployeeStatus.Text = " Đổi trạng thái";
            btnToggleEmployeeStatus.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnToggleEmployeeStatus.UseVisualStyleBackColor = false;
            btnToggleEmployeeStatus.Click += btnToggleEmployeeStatus_Click;
            // 
            // btnClearEmployeeForm
            // 
            btnClearEmployeeForm.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnClearEmployeeForm.BackColor = Color.FromArgb(250, 247, 242);
            btnClearEmployeeForm.FlatAppearance.BorderSize = 0;
            btnClearEmployeeForm.FlatStyle = FlatStyle.Flat;
            btnClearEmployeeForm.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnClearEmployeeForm.ForeColor = Color.FromArgb(75, 85, 99);
            btnClearEmployeeForm.ImageAlign = ContentAlignment.MiddleLeft;
            btnClearEmployeeForm.Location = new Point(20, 502);
            btnClearEmployeeForm.Name = "btnClearEmployeeForm";
            btnClearEmployeeForm.Size = new Size(313, 40);
            btnClearEmployeeForm.TabIndex = 16;
            btnClearEmployeeForm.Text = " Làm mới ô nhập";
            btnClearEmployeeForm.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnClearEmployeeForm.UseVisualStyleBackColor = false;
            btnClearEmployeeForm.Click += btnClearEmployeeForm_Click;
            // 
            // FrmEmployees
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 247, 242);
            ClientSize = new Size(995, 627);
            Controls.Add(tlpEmployeesLayout);
            Name = "FrmEmployees";
            Text = "Quản lý nhân viên";
            Load += FrmEmployees_Load;
            tlpEmployeesLayout.ResumeLayout(false);
            pnlEmployeeListCard.ResumeLayout(false);
            pnlEmployeeListCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEmployees).EndInit();
            pnlEmpSearchBar.ResumeLayout(false);
            pnlEmpSearchBar.PerformLayout();
            pnlEmployeeFormCard.ResumeLayout(false);
            pnlEmployeeFormCard.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpEmployeesLayout;
        private Panel pnlEmployeeListCard;
        private Label lblEmpListTitle;
        private Panel pnlEmpSearchBar;
        private Label lblSearchEmployee;
        private TextBox txtSearchEmployee;
        private Button btnSearchEmployee;
        private Button btnRefreshEmployee;
        private DataGridView dgvEmployees;
        private DataGridViewTextBoxColumn colEmpId;
        private DataGridViewTextBoxColumn colEmpName;
        private DataGridViewTextBoxColumn colEmpPhone;
        private DataGridViewTextBoxColumn colEmpRole;
        private DataGridViewTextBoxColumn colEmpStatus;
        private Panel pnlEmployeeFormCard;
        private Label lblEmpFormTitle;
        private Label lblEmpFormSubtitle;
        private Label lblEmpId;
        private TextBox txtEmployeeId;
        private Label lblEmpName;
        private TextBox txtEmployeeName;
        private Label lblEmpPhone;
        private TextBox txtPhone;
        private Label lblEmpRole;
        private ComboBox cboRole;
        private Label lblEmpStatus;
        private ComboBox cboEmployeeStatus;
        private Button btnAddEmployee;
        private Button btnUpdateEmployee;
        private Button btnDeleteEmployee;
        private Button btnToggleEmployeeStatus;
        private Button btnClearEmployeeForm;
    }
}
