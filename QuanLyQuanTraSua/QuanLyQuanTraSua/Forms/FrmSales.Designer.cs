namespace QuanLyQuanTraSua.Forms
{
    partial class FrmSales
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
            tlpSalesLayout = new TableLayoutPanel();
            pnlMenuCard = new Panel();
            flpMenuItems = new FlowLayoutPanel();
            lblMenuEmptyHint = new Label();
            pnlMenuFilter = new Panel();
            btnMenuSearch = new Button();
            cboCategoryFilter = new ComboBox();
            txtSearchMenu = new TextBox();
            lblMenuTitle = new Label();
            pnlCartCard = new Panel();
            cboSalesEmployee = new ComboBox();
            lblSalesEmployee = new Label();
            btnPrintReceipt = new Button();
            btnCheckout = new Button();
            pnlPaymentSummary = new Panel();
            flpQuickCash = new FlowLayoutPanel();
            btnCashExact = new Button();
            btnCash50k = new Button();
            btnCash100k = new Button();
            btnCash200k = new Button();
            btnCash500k = new Button();
            lblChangeAmount = new Label();
            lblChangeTitle = new Label();
            nudCustomerPaid = new NumericUpDown();
            lblCustomerPaidTitle = new Label();
            cboPaymentMethod = new ComboBox();
            lblPaymentMethodTitle = new Label();
            lblTotalAmount = new Label();
            lblTotalTitle = new Label();
            pnlCartActions = new Panel();
            btnClearCart = new Button();
            btnRemoveItem = new Button();
            btnIncreaseQty = new Button();
            btnDecreaseQty = new Button();
            dgvCart = new DataGridView();
            colCartProductId = new DataGridViewTextBoxColumn();
            colCartProductName = new DataGridViewTextBoxColumn();
            colCartUnitPrice = new DataGridViewTextBoxColumn();
            colCartQuantity = new DataGridViewTextBoxColumn();
            colCartSubTotal = new DataGridViewTextBoxColumn();
            lblCartTitle = new Label();
            tlpSalesLayout.SuspendLayout();
            pnlMenuCard.SuspendLayout();
            flpMenuItems.SuspendLayout();
            pnlMenuFilter.SuspendLayout();
            pnlCartCard.SuspendLayout();
            pnlPaymentSummary.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCustomerPaid).BeginInit();
            pnlCartActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            flpQuickCash.SuspendLayout();
            SuspendLayout();
            // 
            // tlpSalesLayout
            // 
            tlpSalesLayout.ColumnCount = 2;
            tlpSalesLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            tlpSalesLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            tlpSalesLayout.Controls.Add(pnlMenuCard, 0, 0);
            tlpSalesLayout.Controls.Add(pnlCartCard, 1, 0);
            tlpSalesLayout.Dock = DockStyle.Fill;
            tlpSalesLayout.Location = new Point(0, 0);
            tlpSalesLayout.Name = "tlpSalesLayout";
            tlpSalesLayout.RowCount = 1;
            tlpSalesLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpSalesLayout.Size = new Size(995, 627);
            tlpSalesLayout.TabIndex = 0;
            // 
            // pnlMenuCard
            // 
            pnlMenuCard.BackColor = Color.White;
            pnlMenuCard.Controls.Add(flpMenuItems);
            pnlMenuCard.Controls.Add(pnlMenuFilter);
            pnlMenuCard.Controls.Add(lblMenuTitle);
            pnlMenuCard.Dock = DockStyle.Fill;
            pnlMenuCard.Location = new Point(0, 0);
            pnlMenuCard.Margin = new Padding(0, 0, 14, 0);
            pnlMenuCard.Name = "pnlMenuCard";
            pnlMenuCard.Padding = new Padding(20);
            pnlMenuCard.Size = new Size(563, 627);
            pnlMenuCard.TabIndex = 0;
            // 
            // lblMenuTitle
            // 
            lblMenuTitle.AutoSize = true;
            lblMenuTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblMenuTitle.ForeColor = Color.FromArgb(31, 41, 55);
            lblMenuTitle.Location = new Point(20, 18);
            lblMenuTitle.Name = "lblMenuTitle";
            lblMenuTitle.Size = new Size(156, 21);
            lblMenuTitle.TabIndex = 0;
            lblMenuTitle.Text = "Thực đơn BoBaFlow";
            // 
            // pnlMenuFilter
            // 
            pnlMenuFilter.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlMenuFilter.BackColor = Color.FromArgb(250, 247, 242);
            pnlMenuFilter.Controls.Add(btnMenuSearch);
            pnlMenuFilter.Controls.Add(cboCategoryFilter);
            pnlMenuFilter.Controls.Add(txtSearchMenu);
            pnlMenuFilter.Location = new Point(20, 52);
            pnlMenuFilter.Name = "pnlMenuFilter";
            pnlMenuFilter.Size = new Size(523, 52);
            pnlMenuFilter.TabIndex = 1;
            // 
            // txtSearchMenu
            // 
            txtSearchMenu.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSearchMenu.BorderStyle = BorderStyle.FixedSingle;
            txtSearchMenu.Font = new Font("Segoe UI", 9.5F);
            txtSearchMenu.Location = new Point(12, 14);
            txtSearchMenu.Name = "txtSearchMenu";
            txtSearchMenu.PlaceholderText = "Tìm tên món nhanh...";
            txtSearchMenu.Size = new Size(218, 24);
            txtSearchMenu.TabIndex = 0;
            // 
            // cboCategoryFilter
            // 
            cboCategoryFilter.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cboCategoryFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategoryFilter.Font = new Font("Segoe UI", 9.5F);
            cboCategoryFilter.FormattingEnabled = true;
            cboCategoryFilter.Items.AddRange(new object[] { "Tất cả danh mục", "Trà sữa", "Trà trái cây", "Trà nguyên chất", "Topping" });
            cboCategoryFilter.Location = new Point(240, 14);
            cboCategoryFilter.Name = "cboCategoryFilter";
            cboCategoryFilter.Size = new Size(165, 24);
            cboCategoryFilter.TabIndex = 1;
            // 
            // btnMenuSearch
            // 
            btnMenuSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnMenuSearch.BackColor = Color.FromArgb(167, 139, 250);
            btnMenuSearch.FlatAppearance.BorderSize = 0;
            btnMenuSearch.FlatStyle = FlatStyle.Flat;
            btnMenuSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnMenuSearch.ForeColor = Color.White;
            btnMenuSearch.ImageAlign = ContentAlignment.MiddleLeft;
            btnMenuSearch.Location = new Point(417, 10);
            btnMenuSearch.Name = "btnMenuSearch";
            btnMenuSearch.Size = new Size(94, 32);
            btnMenuSearch.TabIndex = 2;
            btnMenuSearch.Text = " Lọc món";
            btnMenuSearch.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnMenuSearch.UseVisualStyleBackColor = false;
            btnMenuSearch.Click += btnMenuSearch_Click;
            // 
            // flpMenuItems
            // 
            flpMenuItems.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flpMenuItems.AutoScroll = true;
            flpMenuItems.BackColor = Color.FromArgb(252, 250, 247);
            flpMenuItems.Controls.Add(lblMenuEmptyHint);
            flpMenuItems.Location = new Point(20, 118);
            flpMenuItems.Name = "flpMenuItems";
            flpMenuItems.Padding = new Padding(12);
            flpMenuItems.Size = new Size(523, 489);
            flpMenuItems.TabIndex = 2;
            // 
            // lblMenuEmptyHint
            // 
            lblMenuEmptyHint.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
            lblMenuEmptyHint.ForeColor = Color.FromArgb(107, 114, 128);
            lblMenuEmptyHint.Location = new Point(15, 12);
            lblMenuEmptyHint.Name = "lblMenuEmptyHint";
            lblMenuEmptyHint.Size = new Size(480, 64);
            lblMenuEmptyHint.TabIndex = 0;
            lblMenuEmptyHint.Text = "Danh sách món đang trống.\r\nThực đơn sản phẩm sẽ hiển thị tại đây khi có dữ liệu từ SQLite.";
            // 
            // pnlCartCard
            // 
            pnlCartCard.BackColor = Color.White;
            pnlCartCard.Controls.Add(cboSalesEmployee);
            pnlCartCard.Controls.Add(lblSalesEmployee);
            pnlCartCard.Controls.Add(btnPrintReceipt);
            pnlCartCard.Controls.Add(btnCheckout);
            pnlCartCard.Controls.Add(pnlPaymentSummary);
            pnlCartCard.Controls.Add(pnlCartActions);
            pnlCartCard.Controls.Add(dgvCart);
            pnlCartCard.Controls.Add(lblCartTitle);
            pnlCartCard.Dock = DockStyle.Fill;
            pnlCartCard.Location = new Point(583, 0);
            pnlCartCard.Margin = new Padding(6, 0, 0, 0);
            pnlCartCard.Name = "pnlCartCard";
            pnlCartCard.Padding = new Padding(20);
            pnlCartCard.Size = new Size(412, 627);
            pnlCartCard.TabIndex = 1;
            // 
            // lblCartTitle
            // 
            lblCartTitle.AutoSize = true;
            lblCartTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCartTitle.ForeColor = Color.FromArgb(31, 41, 55);
            lblCartTitle.Location = new Point(20, 18);
            lblCartTitle.Name = "lblCartTitle";
            lblCartTitle.Size = new Size(78, 21);
            lblCartTitle.TabIndex = 0;
            lblCartTitle.Text = "Giỏ hàng";
            // 
            // lblSalesEmployee
            // 
            lblSalesEmployee.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblSalesEmployee.AutoSize = true;
            lblSalesEmployee.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSalesEmployee.ForeColor = Color.FromArgb(91, 33, 182);
            lblSalesEmployee.Location = new Point(156, 20);
            lblSalesEmployee.Name = "lblSalesEmployee";
            lblSalesEmployee.Size = new Size(34, 15);
            lblSalesEmployee.TabIndex = 6;
            lblSalesEmployee.Text = "NV:";
            // 
            // cboSalesEmployee
            // 
            cboSalesEmployee.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cboSalesEmployee.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSalesEmployee.Font = new Font("Segoe UI", 9F);
            cboSalesEmployee.FormattingEnabled = true;
            cboSalesEmployee.Location = new Point(192, 16);
            cboSalesEmployee.Name = "cboSalesEmployee";
            cboSalesEmployee.Size = new Size(200, 23);
            cboSalesEmployee.TabIndex = 7;
            // 
            // dgvCart
            // 
            dgvCart.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCart.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCart.Columns.AddRange(new DataGridViewColumn[] { colCartProductId, colCartProductName, colCartUnitPrice, colCartQuantity, colCartSubTotal });
            dgvCart.Location = new Point(20, 52);
            dgvCart.Name = "dgvCart";
            dgvCart.Size = new Size(372, 204);
            dgvCart.TabIndex = 1;
            // 
            // colCartProductId
            // 
            colCartProductId.HeaderText = "Mã";
            colCartProductId.Name = "colCartProductId";
            colCartProductId.Visible = false;
            // 
            // colCartProductName
            // 
            colCartProductName.FillWeight = 135F;
            colCartProductName.HeaderText = "Tên món";
            colCartProductName.Name = "colCartProductName";
            // 
            // colCartUnitPrice
            // 
            colCartUnitPrice.FillWeight = 80F;
            colCartUnitPrice.HeaderText = "Đơn giá";
            colCartUnitPrice.Name = "colCartUnitPrice";
            // 
            // colCartQuantity
            // 
            colCartQuantity.FillWeight = 50F;
            colCartQuantity.HeaderText = "SL";
            colCartQuantity.Name = "colCartQuantity";
            // 
            // colCartSubTotal
            // 
            colCartSubTotal.FillWeight = 90F;
            colCartSubTotal.HeaderText = "Thành tiền";
            colCartSubTotal.Name = "colCartSubTotal";
            // 
            // pnlCartActions
            // 
            pnlCartActions.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlCartActions.Controls.Add(btnClearCart);
            pnlCartActions.Controls.Add(btnRemoveItem);
            pnlCartActions.Controls.Add(btnIncreaseQty);
            pnlCartActions.Controls.Add(btnDecreaseQty);
            pnlCartActions.Location = new Point(20, 264);
            pnlCartActions.Name = "pnlCartActions";
            pnlCartActions.Size = new Size(372, 40);
            pnlCartActions.TabIndex = 2;
            // 
            // btnDecreaseQty
            // 
            btnDecreaseQty.BackColor = Color.FromArgb(243, 238, 255);
            btnDecreaseQty.FlatAppearance.BorderSize = 0;
            btnDecreaseQty.FlatStyle = FlatStyle.Flat;
            btnDecreaseQty.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDecreaseQty.ForeColor = Color.FromArgb(91, 33, 182);
            btnDecreaseQty.Location = new Point(0, 2);
            btnDecreaseQty.Name = "btnDecreaseQty";
            btnDecreaseQty.Size = new Size(46, 34);
            btnDecreaseQty.TabIndex = 0;
            btnDecreaseQty.Text = "-";
            btnDecreaseQty.UseVisualStyleBackColor = false;
            btnDecreaseQty.Click += btnDecreaseQty_Click;
            // 
            // btnIncreaseQty
            // 
            btnIncreaseQty.BackColor = Color.FromArgb(243, 238, 255);
            btnIncreaseQty.FlatAppearance.BorderSize = 0;
            btnIncreaseQty.FlatStyle = FlatStyle.Flat;
            btnIncreaseQty.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnIncreaseQty.ForeColor = Color.FromArgb(91, 33, 182);
            btnIncreaseQty.Location = new Point(54, 2);
            btnIncreaseQty.Name = "btnIncreaseQty";
            btnIncreaseQty.Size = new Size(46, 34);
            btnIncreaseQty.TabIndex = 1;
            btnIncreaseQty.Text = "+";
            btnIncreaseQty.UseVisualStyleBackColor = false;
            btnIncreaseQty.Click += btnIncreaseQty_Click;
            // 
            // btnRemoveItem
            // 
            btnRemoveItem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRemoveItem.BackColor = Color.FromArgb(254, 226, 226);
            btnRemoveItem.FlatAppearance.BorderSize = 0;
            btnRemoveItem.FlatStyle = FlatStyle.Flat;
            btnRemoveItem.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRemoveItem.ForeColor = Color.FromArgb(220, 38, 38);
            btnRemoveItem.Location = new Point(170, 2);
            btnRemoveItem.Name = "btnRemoveItem";
            btnRemoveItem.Size = new Size(96, 34);
            btnRemoveItem.TabIndex = 2;
            btnRemoveItem.Text = "Xóa món";
            btnRemoveItem.UseVisualStyleBackColor = false;
            btnRemoveItem.Click += btnRemoveItem_Click;
            // 
            // btnClearCart
            // 
            btnClearCart.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClearCart.BackColor = Color.FromArgb(250, 247, 242);
            btnClearCart.FlatAppearance.BorderSize = 0;
            btnClearCart.FlatStyle = FlatStyle.Flat;
            btnClearCart.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnClearCart.ForeColor = Color.FromArgb(107, 114, 128);
            btnClearCart.Location = new Point(274, 2);
            btnClearCart.Name = "btnClearCart";
            btnClearCart.Size = new Size(98, 34);
            btnClearCart.TabIndex = 3;
            btnClearCart.Text = "Xóa giỏ";
            btnClearCart.UseVisualStyleBackColor = false;
            btnClearCart.Click += btnClearCart_Click;
            // 
            // pnlPaymentSummary
            // 
            pnlPaymentSummary.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlPaymentSummary.BackColor = Color.FromArgb(250, 247, 242);
            pnlPaymentSummary.Controls.Add(flpQuickCash);
            pnlPaymentSummary.Controls.Add(lblChangeAmount);
            pnlPaymentSummary.Controls.Add(lblChangeTitle);
            pnlPaymentSummary.Controls.Add(nudCustomerPaid);
            pnlPaymentSummary.Controls.Add(lblCustomerPaidTitle);
            pnlPaymentSummary.Controls.Add(cboPaymentMethod);
            pnlPaymentSummary.Controls.Add(lblPaymentMethodTitle);
            pnlPaymentSummary.Controls.Add(lblTotalAmount);
            pnlPaymentSummary.Controls.Add(lblTotalTitle);
            pnlPaymentSummary.Location = new Point(20, 314);
            pnlPaymentSummary.Name = "pnlPaymentSummary";
            pnlPaymentSummary.Padding = new Padding(14);
            pnlPaymentSummary.Size = new Size(372, 230);
            pnlPaymentSummary.TabIndex = 3;
            // 
            // lblTotalTitle
            // 
            lblTotalTitle.AutoSize = true;
            lblTotalTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblTotalTitle.ForeColor = Color.FromArgb(31, 41, 55);
            lblTotalTitle.Location = new Point(14, 16);
            lblTotalTitle.Name = "lblTotalTitle";
            lblTotalTitle.Size = new Size(80, 19);
            lblTotalTitle.TabIndex = 0;
            lblTotalTitle.Text = "Tổng tiền:";
            // 
            // lblTotalAmount
            // 
            lblTotalAmount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTotalAmount.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTotalAmount.ForeColor = Color.FromArgb(91, 33, 182);
            lblTotalAmount.Location = new Point(150, 11);
            lblTotalAmount.Name = "lblTotalAmount";
            lblTotalAmount.Size = new Size(206, 28);
            lblTotalAmount.TabIndex = 1;
            lblTotalAmount.Text = "0 đ";
            lblTotalAmount.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblPaymentMethodTitle
            // 
            lblPaymentMethodTitle.AutoSize = true;
            lblPaymentMethodTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPaymentMethodTitle.ForeColor = Color.FromArgb(75, 85, 99);
            lblPaymentMethodTitle.Location = new Point(14, 58);
            lblPaymentMethodTitle.Name = "lblPaymentMethodTitle";
            lblPaymentMethodTitle.Size = new Size(86, 17);
            lblPaymentMethodTitle.TabIndex = 2;
            lblPaymentMethodTitle.Text = "Thanh toán:";
            // 
            // cboPaymentMethod
            // 
            cboPaymentMethod.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cboPaymentMethod.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPaymentMethod.Font = new Font("Segoe UI", 9.5F);
            cboPaymentMethod.FormattingEnabled = true;
            cboPaymentMethod.Items.AddRange(new object[] { "Tiền mặt", "Chuyển khoản", "Ví điện tử" });
            cboPaymentMethod.Location = new Point(168, 54);
            cboPaymentMethod.Name = "cboPaymentMethod";
            cboPaymentMethod.Size = new Size(188, 24);
            cboPaymentMethod.TabIndex = 3;
            // 
            // lblCustomerPaidTitle
            // 
            lblCustomerPaidTitle.AutoSize = true;
            lblCustomerPaidTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCustomerPaidTitle.ForeColor = Color.FromArgb(75, 85, 99);
            lblCustomerPaidTitle.Location = new Point(14, 102);
            lblCustomerPaidTitle.Name = "lblCustomerPaidTitle";
            lblCustomerPaidTitle.Size = new Size(116, 17);
            lblCustomerPaidTitle.TabIndex = 4;
            lblCustomerPaidTitle.Text = "Tiền khách đưa:";
            // 
            // nudCustomerPaid
            // 
            nudCustomerPaid.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            nudCustomerPaid.BorderStyle = BorderStyle.FixedSingle;
            nudCustomerPaid.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            nudCustomerPaid.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
            nudCustomerPaid.Location = new Point(168, 98);
            nudCustomerPaid.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            nudCustomerPaid.Name = "nudCustomerPaid";
            nudCustomerPaid.Size = new Size(188, 25);
            nudCustomerPaid.TabIndex = 5;
            nudCustomerPaid.TextAlign = HorizontalAlignment.Right;
            nudCustomerPaid.ThousandsSeparator = true;
            nudCustomerPaid.ValueChanged += nudCustomerPaid_ValueChanged;
            // 
            // flpQuickCash
            // 
            flpQuickCash.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            flpQuickCash.Controls.Add(btnCashExact);
            flpQuickCash.Controls.Add(btnCash50k);
            flpQuickCash.Controls.Add(btnCash100k);
            flpQuickCash.Controls.Add(btnCash200k);
            flpQuickCash.Controls.Add(btnCash500k);
            flpQuickCash.Location = new Point(14, 134);
            flpQuickCash.Name = "flpQuickCash";
            flpQuickCash.Size = new Size(344, 34);
            flpQuickCash.TabIndex = 8;
            // 
            // btnCashExact
            // 
            btnCashExact.BackColor = Color.FromArgb(243, 238, 255);
            btnCashExact.FlatAppearance.BorderSize = 0;
            btnCashExact.FlatStyle = FlatStyle.Flat;
            btnCashExact.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnCashExact.ForeColor = Color.FromArgb(91, 33, 182);
            btnCashExact.Location = new Point(0, 2);
            btnCashExact.Margin = new Padding(0, 2, 6, 2);
            btnCashExact.Name = "btnCashExact";
            btnCashExact.Size = new Size(66, 28);
            btnCashExact.TabIndex = 0;
            btnCashExact.Text = "Đủ tiền";
            btnCashExact.UseVisualStyleBackColor = false;
            btnCashExact.Click += btnCashExact_Click;
            // 
            // btnCash50k
            // 
            btnCash50k.BackColor = Color.White;
            btnCash50k.FlatAppearance.BorderSize = 0;
            btnCash50k.FlatStyle = FlatStyle.Flat;
            btnCash50k.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnCash50k.ForeColor = Color.FromArgb(55, 65, 81);
            btnCash50k.Location = new Point(72, 2);
            btnCash50k.Margin = new Padding(0, 2, 6, 2);
            btnCash50k.Name = "btnCash50k";
            btnCash50k.Size = new Size(58, 28);
            btnCash50k.TabIndex = 1;
            btnCash50k.Text = "50k";
            btnCash50k.UseVisualStyleBackColor = false;
            btnCash50k.Click += btnCashQuick_Click;
            // 
            // btnCash100k
            // 
            btnCash100k.BackColor = Color.White;
            btnCash100k.FlatAppearance.BorderSize = 0;
            btnCash100k.FlatStyle = FlatStyle.Flat;
            btnCash100k.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnCash100k.ForeColor = Color.FromArgb(55, 65, 81);
            btnCash100k.Location = new Point(136, 2);
            btnCash100k.Margin = new Padding(0, 2, 6, 2);
            btnCash100k.Name = "btnCash100k";
            btnCash100k.Size = new Size(62, 28);
            btnCash100k.TabIndex = 2;
            btnCash100k.Text = "100k";
            btnCash100k.UseVisualStyleBackColor = false;
            btnCash100k.Click += btnCashQuick_Click;
            // 
            // btnCash200k
            // 
            btnCash200k.BackColor = Color.White;
            btnCash200k.FlatAppearance.BorderSize = 0;
            btnCash200k.FlatStyle = FlatStyle.Flat;
            btnCash200k.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnCash200k.ForeColor = Color.FromArgb(55, 65, 81);
            btnCash200k.Location = new Point(204, 2);
            btnCash200k.Margin = new Padding(0, 2, 6, 2);
            btnCash200k.Name = "btnCash200k";
            btnCash200k.Size = new Size(62, 28);
            btnCash200k.TabIndex = 3;
            btnCash200k.Text = "200k";
            btnCash200k.UseVisualStyleBackColor = false;
            btnCash200k.Click += btnCashQuick_Click;
            // 
            // btnCash500k
            // 
            btnCash500k.BackColor = Color.White;
            btnCash500k.FlatAppearance.BorderSize = 0;
            btnCash500k.FlatStyle = FlatStyle.Flat;
            btnCash500k.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnCash500k.ForeColor = Color.FromArgb(55, 65, 81);
            btnCash500k.Location = new Point(272, 2);
            btnCash500k.Margin = new Padding(0, 2, 0, 2);
            btnCash500k.Name = "btnCash500k";
            btnCash500k.Size = new Size(62, 28);
            btnCash500k.TabIndex = 4;
            btnCash500k.Text = "500k";
            btnCash500k.UseVisualStyleBackColor = false;
            btnCash500k.Click += btnCashQuick_Click;
            // 
            // lblChangeTitle
            // 
            lblChangeTitle.AutoSize = true;
            lblChangeTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblChangeTitle.ForeColor = Color.FromArgb(31, 41, 55);
            lblChangeTitle.Location = new Point(14, 184);
            lblChangeTitle.Name = "lblChangeTitle";
            lblChangeTitle.Size = new Size(78, 19);
            lblChangeTitle.TabIndex = 6;
            lblChangeTitle.Text = "Tiền thừa:";
            // 
            // lblChangeAmount
            // 
            lblChangeAmount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblChangeAmount.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblChangeAmount.ForeColor = Color.FromArgb(16, 185, 129);
            lblChangeAmount.Location = new Point(150, 180);
            lblChangeAmount.Name = "lblChangeAmount";
            lblChangeAmount.Size = new Size(206, 26);
            lblChangeAmount.TabIndex = 7;
            lblChangeAmount.Text = "0 đ";
            lblChangeAmount.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnCheckout
            // 
            btnCheckout.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnCheckout.BackColor = Color.FromArgb(167, 139, 250);
            btnCheckout.FlatAppearance.BorderSize = 0;
            btnCheckout.FlatStyle = FlatStyle.Flat;
            btnCheckout.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnCheckout.ForeColor = Color.White;
            btnCheckout.ImageAlign = ContentAlignment.MiddleLeft;
            btnCheckout.Location = new Point(20, 556);
            btnCheckout.Name = "btnCheckout";
            btnCheckout.Padding = new Padding(12, 0, 12, 0);
            btnCheckout.Size = new Size(220, 48);
            btnCheckout.TabIndex = 4;
            btnCheckout.Text = " Xác nhận thanh toán";
            btnCheckout.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnCheckout.UseVisualStyleBackColor = false;
            btnCheckout.Click += btnCheckout_Click;
            // 
            // btnPrintReceipt
            // 
            btnPrintReceipt.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnPrintReceipt.BackColor = Color.FromArgb(243, 238, 255);
            btnPrintReceipt.FlatAppearance.BorderSize = 0;
            btnPrintReceipt.FlatStyle = FlatStyle.Flat;
            btnPrintReceipt.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnPrintReceipt.ForeColor = Color.FromArgb(91, 33, 182);
            btnPrintReceipt.ImageAlign = ContentAlignment.MiddleLeft;
            btnPrintReceipt.Location = new Point(248, 556);
            btnPrintReceipt.Name = "btnPrintReceipt";
            btnPrintReceipt.Padding = new Padding(10, 0, 10, 0);
            btnPrintReceipt.Size = new Size(144, 48);
            btnPrintReceipt.TabIndex = 5;
            btnPrintReceipt.Text = " In hóa đơn";
            btnPrintReceipt.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnPrintReceipt.UseVisualStyleBackColor = false;
            btnPrintReceipt.Click += btnPrintReceipt_Click;
            // 
            // FrmSales
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 247, 242);
            ClientSize = new Size(995, 627);
            Controls.Add(tlpSalesLayout);
            Name = "FrmSales";
            Text = "Bán hàng (POS)";
            Load += FrmSales_Load;
            tlpSalesLayout.ResumeLayout(false);
            pnlMenuCard.ResumeLayout(false);
            pnlMenuCard.PerformLayout();
            flpMenuItems.ResumeLayout(false);
            pnlMenuFilter.ResumeLayout(false);
            pnlMenuFilter.PerformLayout();
            pnlCartCard.ResumeLayout(false);
            pnlCartCard.PerformLayout();
            pnlPaymentSummary.ResumeLayout(false);
            pnlPaymentSummary.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudCustomerPaid).EndInit();
            pnlCartActions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            flpQuickCash.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpSalesLayout;
        private Panel pnlMenuCard;
        private Label lblMenuTitle;
        private Panel pnlMenuFilter;
        private TextBox txtSearchMenu;
        private ComboBox cboCategoryFilter;
        private Button btnMenuSearch;
        private FlowLayoutPanel flpMenuItems;
        private Label lblMenuEmptyHint;
        private Panel pnlCartCard;
        private Label lblCartTitle;
        private Label lblSalesEmployee;
        private ComboBox cboSalesEmployee;
        private DataGridView dgvCart;
        private DataGridViewTextBoxColumn colCartProductId;
        private DataGridViewTextBoxColumn colCartProductName;
        private DataGridViewTextBoxColumn colCartUnitPrice;
        private DataGridViewTextBoxColumn colCartQuantity;
        private DataGridViewTextBoxColumn colCartSubTotal;
        private Panel pnlCartActions;
        private Button btnDecreaseQty;
        private Button btnIncreaseQty;
        private Button btnRemoveItem;
        private Button btnClearCart;
        private Panel pnlPaymentSummary;
        private FlowLayoutPanel flpQuickCash;
        private Button btnCashExact;
        private Button btnCash50k;
        private Button btnCash100k;
        private Button btnCash200k;
        private Button btnCash500k;
        private Label lblTotalTitle;
        private Label lblTotalAmount;
        private Label lblPaymentMethodTitle;
        private ComboBox cboPaymentMethod;
        private Label lblCustomerPaidTitle;
        private NumericUpDown nudCustomerPaid;
        private Label lblChangeTitle;
        private Label lblChangeAmount;
        private Button btnCheckout;
        private Button btnPrintReceipt;
    }
}
