namespace QuanLyQuanTraSua.Forms
{
    partial class FrmProducts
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
            tlpProductsLayout = new TableLayoutPanel();
            pnlProductListCard = new Panel();
            dgvProducts = new DataGridView();
            colProductId = new DataGridViewTextBoxColumn();
            colProductName = new DataGridViewTextBoxColumn();
            colCategoryName = new DataGridViewTextBoxColumn();
            colPrice = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            pnlSearchBar = new Panel();
            btnRefresh = new Button();
            btnSearch = new Button();
            cboFilterCategory = new ComboBox();
            lblFilterCategory = new Label();
            txtSearch = new TextBox();
            lblSearch = new Label();
            lblListTitle = new Label();
            pnlProductFormCard = new Panel();
            btnClearForm = new Button();
            btnToggleStatus = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            btnAdd = new Button();
            cboStatus = new ComboBox();
            lblStatus = new Label();
            nudPrice = new NumericUpDown();
            lblPrice = new Label();
            cboCategory = new ComboBox();
            lblCategory = new Label();
            txtProductName = new TextBox();
            lblProductName = new Label();
            txtProductId = new TextBox();
            lblProductId = new Label();
            lblFormSubtitle = new Label();
            lblFormTitle = new Label();
            tlpProductsLayout.SuspendLayout();
            pnlProductListCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            pnlSearchBar.SuspendLayout();
            pnlProductFormCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudPrice).BeginInit();
            SuspendLayout();
            // 
            // tlpProductsLayout
            // 
            tlpProductsLayout.ColumnCount = 2;
            tlpProductsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64F));
            tlpProductsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
            tlpProductsLayout.Controls.Add(pnlProductListCard, 0, 0);
            tlpProductsLayout.Controls.Add(pnlProductFormCard, 1, 0);
            tlpProductsLayout.Dock = DockStyle.Fill;
            tlpProductsLayout.Location = new Point(0, 0);
            tlpProductsLayout.Name = "tlpProductsLayout";
            tlpProductsLayout.RowCount = 1;
            tlpProductsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpProductsLayout.Size = new Size(995, 627);
            tlpProductsLayout.TabIndex = 0;
            // 
            // pnlProductListCard
            // 
            pnlProductListCard.BackColor = Color.White;
            pnlProductListCard.Controls.Add(dgvProducts);
            pnlProductListCard.Controls.Add(pnlSearchBar);
            pnlProductListCard.Controls.Add(lblListTitle);
            pnlProductListCard.Dock = DockStyle.Fill;
            pnlProductListCard.Location = new Point(0, 0);
            pnlProductListCard.Margin = new Padding(0, 0, 14, 0);
            pnlProductListCard.Name = "pnlProductListCard";
            pnlProductListCard.Padding = new Padding(20);
            pnlProductListCard.Size = new Size(622, 627);
            pnlProductListCard.TabIndex = 0;
            // 
            // lblListTitle
            // 
            lblListTitle.AutoSize = true;
            lblListTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblListTitle.ForeColor = Color.FromArgb(31, 41, 55);
            lblListTitle.Location = new Point(20, 18);
            lblListTitle.Name = "lblListTitle";
            lblListTitle.Size = new Size(165, 21);
            lblListTitle.TabIndex = 0;
            lblListTitle.Text = "Danh sách sản phẩm";
            // 
            // pnlSearchBar
            // 
            pnlSearchBar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlSearchBar.BackColor = Color.FromArgb(250, 247, 242);
            pnlSearchBar.Controls.Add(btnRefresh);
            pnlSearchBar.Controls.Add(btnSearch);
            pnlSearchBar.Controls.Add(cboFilterCategory);
            pnlSearchBar.Controls.Add(lblFilterCategory);
            pnlSearchBar.Controls.Add(txtSearch);
            pnlSearchBar.Controls.Add(lblSearch);
            pnlSearchBar.Location = new Point(20, 52);
            pnlSearchBar.Name = "pnlSearchBar";
            pnlSearchBar.Size = new Size(582, 74);
            pnlSearchBar.TabIndex = 1;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblSearch.ForeColor = Color.FromArgb(107, 114, 128);
            lblSearch.Location = new Point(12, 10);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(105, 15);
            lblSearch.TabIndex = 0;
            lblSearch.Text = "Tìm theo tên món";
            // 
            // txtSearch
            // 
            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 9.5F);
            txtSearch.Location = new Point(12, 31);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Nhập tên trà sữa, topping...";
            txtSearch.Size = new Size(200, 24);
            txtSearch.TabIndex = 1;
            // 
            // lblFilterCategory
            // 
            lblFilterCategory.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblFilterCategory.AutoSize = true;
            lblFilterCategory.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblFilterCategory.ForeColor = Color.FromArgb(107, 114, 128);
            lblFilterCategory.Location = new Point(224, 10);
            lblFilterCategory.Name = "lblFilterCategory";
            lblFilterCategory.Size = new Size(98, 15);
            lblFilterCategory.TabIndex = 2;
            lblFilterCategory.Text = "Lọc theo danh mục";
            // 
            // cboFilterCategory
            // 
            cboFilterCategory.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cboFilterCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilterCategory.Font = new Font("Segoe UI", 9.5F);
            cboFilterCategory.FormattingEnabled = true;
            cboFilterCategory.Items.AddRange(new object[] { "Tất cả danh mục", "Trà sữa", "Trà trái cây", "Trà nguyên chất", "Topping" });
            cboFilterCategory.Location = new Point(224, 30);
            cboFilterCategory.Name = "cboFilterCategory";
            cboFilterCategory.Size = new Size(162, 24);
            cboFilterCategory.TabIndex = 3;
            // 
            // btnSearch
            // 
            btnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSearch.BackColor = Color.FromArgb(167, 139, 250);
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSearch.ForeColor = Color.White;
            btnSearch.ImageAlign = ContentAlignment.MiddleLeft;
            btnSearch.Location = new Point(402, 26);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(84, 33);
            btnSearch.TabIndex = 4;
            btnSearch.Text = "Tìm";
            btnSearch.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefresh.BackColor = Color.White;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.FromArgb(91, 33, 182);
            btnRefresh.ImageAlign = ContentAlignment.MiddleLeft;
            btnRefresh.Location = new Point(494, 26);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(76, 33);
            btnRefresh.TabIndex = 5;
            btnRefresh.Text = "Tải lại";
            btnRefresh.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // dgvProducts
            // 
            dgvProducts.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProducts.Columns.AddRange(new DataGridViewColumn[] { colProductId, colProductName, colCategoryName, colPrice, colStatus });
            dgvProducts.Location = new Point(20, 140);
            dgvProducts.Name = "dgvProducts";
            dgvProducts.Size = new Size(582, 467);
            dgvProducts.TabIndex = 2;
            dgvProducts.SelectionChanged += dgvProducts_SelectionChanged;
            // 
            // colProductId
            // 
            colProductId.FillWeight = 55F;
            colProductId.HeaderText = "Mã SP";
            colProductId.Name = "colProductId";
            // 
            // colProductName
            // 
            colProductName.FillWeight = 145F;
            colProductName.HeaderText = "Tên sản phẩm";
            colProductName.Name = "colProductName";
            // 
            // colCategoryName
            // 
            colCategoryName.FillWeight = 100F;
            colCategoryName.HeaderText = "Danh mục";
            colCategoryName.Name = "colCategoryName";
            // 
            // colPrice
            // 
            colPrice.FillWeight = 85F;
            colPrice.HeaderText = "Giá bán";
            colPrice.Name = "colPrice";
            // 
            // colStatus
            // 
            colStatus.FillWeight = 85F;
            colStatus.HeaderText = "Trạng thái";
            colStatus.Name = "colStatus";
            // 
            // pnlProductFormCard
            // 
            pnlProductFormCard.BackColor = Color.White;
            pnlProductFormCard.Controls.Add(btnClearForm);
            pnlProductFormCard.Controls.Add(btnToggleStatus);
            pnlProductFormCard.Controls.Add(btnDelete);
            pnlProductFormCard.Controls.Add(btnUpdate);
            pnlProductFormCard.Controls.Add(btnAdd);
            pnlProductFormCard.Controls.Add(cboStatus);
            pnlProductFormCard.Controls.Add(lblStatus);
            pnlProductFormCard.Controls.Add(nudPrice);
            pnlProductFormCard.Controls.Add(lblPrice);
            pnlProductFormCard.Controls.Add(cboCategory);
            pnlProductFormCard.Controls.Add(lblCategory);
            pnlProductFormCard.Controls.Add(txtProductName);
            pnlProductFormCard.Controls.Add(lblProductName);
            pnlProductFormCard.Controls.Add(txtProductId);
            pnlProductFormCard.Controls.Add(lblProductId);
            pnlProductFormCard.Controls.Add(lblFormSubtitle);
            pnlProductFormCard.Controls.Add(lblFormTitle);
            pnlProductFormCard.Dock = DockStyle.Fill;
            pnlProductFormCard.Location = new Point(642, 0);
            pnlProductFormCard.Margin = new Padding(6, 0, 0, 0);
            pnlProductFormCard.Name = "pnlProductFormCard";
            pnlProductFormCard.Padding = new Padding(20);
            pnlProductFormCard.Size = new Size(353, 627);
            pnlProductFormCard.TabIndex = 1;
            // 
            // lblFormTitle
            // 
            lblFormTitle.AutoSize = true;
            lblFormTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblFormTitle.ForeColor = Color.FromArgb(31, 41, 55);
            lblFormTitle.Location = new Point(20, 18);
            lblFormTitle.Name = "lblFormTitle";
            lblFormTitle.Size = new Size(158, 21);
            lblFormTitle.TabIndex = 0;
            lblFormTitle.Text = "Thông tin sản phẩm";
            // 
            // lblFormSubtitle
            // 
            lblFormSubtitle.AutoSize = true;
            lblFormSubtitle.Font = new Font("Segoe UI", 8.5F);
            lblFormSubtitle.ForeColor = Color.FromArgb(107, 114, 128);
            lblFormSubtitle.Location = new Point(20, 42);
            lblFormSubtitle.Name = "lblFormSubtitle";
            lblFormSubtitle.Size = new Size(216, 15);
            lblFormSubtitle.TabIndex = 1;
            lblFormSubtitle.Text = "Nhập thông tin để thêm hoặc cập nhật món";
            // 
            // lblProductId
            // 
            lblProductId.AutoSize = true;
            lblProductId.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblProductId.ForeColor = Color.FromArgb(55, 65, 81);
            lblProductId.Location = new Point(20, 78);
            lblProductId.Name = "lblProductId";
            lblProductId.Size = new Size(88, 15);
            lblProductId.TabIndex = 2;
            lblProductId.Text = "Mã sản phẩm";
            // 
            // txtProductId
            // 
            txtProductId.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtProductId.BackColor = Color.FromArgb(250, 247, 242);
            txtProductId.BorderStyle = BorderStyle.FixedSingle;
            txtProductId.Font = new Font("Segoe UI", 10F);
            txtProductId.Location = new Point(20, 98);
            txtProductId.Name = "txtProductId";
            txtProductId.PlaceholderText = "Tự động tạo";
            txtProductId.ReadOnly = true;
            txtProductId.Size = new Size(313, 25);
            txtProductId.TabIndex = 3;
            // 
            // lblProductName
            // 
            lblProductName.AutoSize = true;
            lblProductName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblProductName.ForeColor = Color.FromArgb(55, 65, 81);
            lblProductName.Location = new Point(20, 138);
            lblProductName.Name = "lblProductName";
            lblProductName.Size = new Size(92, 15);
            lblProductName.TabIndex = 4;
            lblProductName.Text = "Tên sản phẩm *";
            // 
            // txtProductName
            // 
            txtProductName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtProductName.BorderStyle = BorderStyle.FixedSingle;
            txtProductName.Font = new Font("Segoe UI", 10F);
            txtProductName.Location = new Point(20, 158);
            txtProductName.Name = "txtProductName";
            txtProductName.PlaceholderText = "VD: Trà sữa trân châu đường đen";
            txtProductName.Size = new Size(313, 25);
            txtProductName.TabIndex = 5;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCategory.ForeColor = Color.FromArgb(55, 65, 81);
            lblCategory.Location = new Point(20, 198);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(65, 15);
            lblCategory.TabIndex = 6;
            lblCategory.Text = "Danh mục";
            // 
            // cboCategory
            // 
            cboCategory.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategory.Font = new Font("Segoe UI", 10F);
            cboCategory.FormattingEnabled = true;
            cboCategory.Items.AddRange(new object[] { "Trà sữa", "Trà trái cây", "Trà nguyên chất", "Topping" });
            cboCategory.Location = new Point(20, 218);
            cboCategory.Name = "cboCategory";
            cboCategory.Size = new Size(313, 25);
            cboCategory.TabIndex = 7;
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPrice.ForeColor = Color.FromArgb(55, 65, 81);
            lblPrice.Location = new Point(20, 258);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(85, 15);
            lblPrice.TabIndex = 8;
            lblPrice.Text = "Giá bán (VNĐ)";
            // 
            // nudPrice
            // 
            nudPrice.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            nudPrice.BorderStyle = BorderStyle.FixedSingle;
            nudPrice.Font = new Font("Segoe UI", 10F);
            nudPrice.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
            nudPrice.Location = new Point(20, 278);
            nudPrice.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            nudPrice.Name = "nudPrice";
            nudPrice.Size = new Size(313, 25);
            nudPrice.TabIndex = 9;
            nudPrice.ThousandsSeparator = true;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStatus.ForeColor = Color.FromArgb(55, 65, 81);
            lblStatus.Location = new Point(20, 318);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(69, 15);
            lblStatus.TabIndex = 10;
            lblStatus.Text = "Trạng thái";
            // 
            // cboStatus
            // 
            cboStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.Font = new Font("Segoe UI", 10F);
            cboStatus.FormattingEnabled = true;
            cboStatus.Items.AddRange(new object[] { "Còn hàng", "Hết hàng" });
            cboStatus.Location = new Point(20, 338);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(313, 25);
            cboStatus.TabIndex = 11;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(167, 139, 250);
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.ImageAlign = ContentAlignment.MiddleLeft;
            btnAdd.Location = new Point(20, 392);
            btnAdd.Name = "btnAdd";
            btnAdd.Padding = new Padding(10, 0, 10, 0);
            btnAdd.Size = new Size(150, 42);
            btnAdd.TabIndex = 12;
            btnAdd.Text = " Thêm mới";
            btnAdd.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnUpdate.BackColor = Color.FromArgb(243, 238, 255);
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnUpdate.ForeColor = Color.FromArgb(91, 33, 182);
            btnUpdate.ImageAlign = ContentAlignment.MiddleLeft;
            btnUpdate.Location = new Point(183, 392);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Padding = new Padding(10, 0, 10, 0);
            btnUpdate.Size = new Size(150, 42);
            btnUpdate.TabIndex = 13;
            btnUpdate.Text = " Cập nhật";
            btnUpdate.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(254, 226, 226);
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnDelete.ForeColor = Color.FromArgb(220, 38, 38);
            btnDelete.ImageAlign = ContentAlignment.MiddleLeft;
            btnDelete.Location = new Point(20, 446);
            btnDelete.Name = "btnDelete";
            btnDelete.Padding = new Padding(10, 0, 10, 0);
            btnDelete.Size = new Size(150, 42);
            btnDelete.TabIndex = 14;
            btnDelete.Text = " Xóa món";
            btnDelete.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnToggleStatus
            // 
            btnToggleStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnToggleStatus.BackColor = Color.FromArgb(254, 243, 199);
            btnToggleStatus.FlatAppearance.BorderSize = 0;
            btnToggleStatus.FlatStyle = FlatStyle.Flat;
            btnToggleStatus.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnToggleStatus.ForeColor = Color.FromArgb(180, 83, 9);
            btnToggleStatus.ImageAlign = ContentAlignment.MiddleLeft;
            btnToggleStatus.Location = new Point(183, 446);
            btnToggleStatus.Name = "btnToggleStatus";
            btnToggleStatus.Padding = new Padding(8, 0, 8, 0);
            btnToggleStatus.Size = new Size(150, 42);
            btnToggleStatus.TabIndex = 15;
            btnToggleStatus.Text = " Đổi trạng thái";
            btnToggleStatus.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnToggleStatus.UseVisualStyleBackColor = false;
            btnToggleStatus.Click += btnToggleStatus_Click;
            // 
            // btnClearForm
            // 
            btnClearForm.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnClearForm.BackColor = Color.FromArgb(250, 247, 242);
            btnClearForm.FlatAppearance.BorderSize = 0;
            btnClearForm.FlatStyle = FlatStyle.Flat;
            btnClearForm.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnClearForm.ForeColor = Color.FromArgb(75, 85, 99);
            btnClearForm.ImageAlign = ContentAlignment.MiddleLeft;
            btnClearForm.Location = new Point(20, 502);
            btnClearForm.Name = "btnClearForm";
            btnClearForm.Size = new Size(313, 40);
            btnClearForm.TabIndex = 16;
            btnClearForm.Text = " Làm mới ô nhập";
            btnClearForm.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnClearForm.UseVisualStyleBackColor = false;
            btnClearForm.Click += btnClearForm_Click;
            // 
            // FrmProducts
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 247, 242);
            ClientSize = new Size(995, 627);
            Controls.Add(tlpProductsLayout);
            Name = "FrmProducts";
            Text = "Quản lý sản phẩm";
            Load += FrmProducts_Load;
            tlpProductsLayout.ResumeLayout(false);
            pnlProductListCard.ResumeLayout(false);
            pnlProductListCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            pnlSearchBar.ResumeLayout(false);
            pnlSearchBar.PerformLayout();
            pnlProductFormCard.ResumeLayout(false);
            pnlProductFormCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudPrice).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpProductsLayout;
        private Panel pnlProductListCard;
        private Label lblListTitle;
        private Panel pnlSearchBar;
        private Label lblSearch;
        private TextBox txtSearch;
        private Label lblFilterCategory;
        private ComboBox cboFilterCategory;
        private Button btnSearch;
        private Button btnRefresh;
        private DataGridView dgvProducts;
        private DataGridViewTextBoxColumn colProductId;
        private DataGridViewTextBoxColumn colProductName;
        private DataGridViewTextBoxColumn colCategoryName;
        private DataGridViewTextBoxColumn colPrice;
        private DataGridViewTextBoxColumn colStatus;
        private Panel pnlProductFormCard;
        private Label lblFormTitle;
        private Label lblFormSubtitle;
        private Label lblProductId;
        private TextBox txtProductId;
        private Label lblProductName;
        private TextBox txtProductName;
        private Label lblCategory;
        private ComboBox cboCategory;
        private Label lblPrice;
        private NumericUpDown nudPrice;
        private Label lblStatus;
        private ComboBox cboStatus;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnToggleStatus;
        private Button btnClearForm;
    }
}
