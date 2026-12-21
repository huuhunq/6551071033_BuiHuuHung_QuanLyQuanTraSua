namespace QuanLyQuanTraSua.Forms
{
    partial class FrmInvoices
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
            tabMain = new TabControl();
            tabInvoices = new TabPage();
            tlpInvoiceLayout = new TableLayoutPanel();
            pnlOrdersListCard = new Panel();
            dgvOrders = new DataGridView();
            colInvOrderId = new DataGridViewTextBoxColumn();
            colInvCreatedAt = new DataGridViewTextBoxColumn();
            colInvEmployee = new DataGridViewTextBoxColumn();
            colInvPaymentMethod = new DataGridViewTextBoxColumn();
            colInvTotalAmount = new DataGridViewTextBoxColumn();
            lblOrdersListTitle = new Label();
            pnlOrderDetailCard = new Panel();
            btnReprintInvoice = new Button();
            dgvOrderDetails = new DataGridView();
            colDetailProductName = new DataGridViewTextBoxColumn();
            colDetailUnitPrice = new DataGridViewTextBoxColumn();
            colDetailQuantity = new DataGridViewTextBoxColumn();
            colDetailSubTotal = new DataGridViewTextBoxColumn();
            pnlOrderMeta = new Panel();
            lblDetailTotalAmount = new Label();
            lblDetailEmployee = new Label();
            lblDetailPaymentMethod = new Label();
            lblDetailOrderTime = new Label();
            lblDetailOrderCode = new Label();
            lblOrderDetailTitle = new Label();
            pnlInvoiceFilter = new Panel();
            btnExportCsv = new Button();
            btnResetOrderFilter = new Button();
            btnFilterOrders = new Button();
            dtpToDate = new DateTimePicker();
            lblToDate = new Label();
            dtpFromDate = new DateTimePicker();
            chkFilterDate = new CheckBox();
            txtSearchOrderId = new TextBox();
            lblSearchOrderId = new Label();
            tabStatistics = new TabPage();
            tlpStatBottom = new TableLayoutPanel();
            pnlDailyChartCard = new Panel();
            pnlDailyChartCanvas = new Panel();
            lblDailyChartSubtitle = new Label();
            lblDailyChartTitle = new Label();
            pnlTopProductsCard = new Panel();
            dgvTopProducts = new DataGridView();
            colTopRank = new DataGridViewTextBoxColumn();
            colTopProductName = new DataGridViewTextBoxColumn();
            colTopQtySold = new DataGridViewTextBoxColumn();
            colTopRevenue = new DataGridViewTextBoxColumn();
            lblTopProductsTitle = new Label();
            tlpStatCards = new TableLayoutPanel();
            pnlStatBestSeller = new Panel();
            lblStatBestSellerValue = new Label();
            lblStatBestSellerTitle = new Label();
            pnlStatTotalOrders = new Panel();
            lblStatTotalOrdersValue = new Label();
            lblStatTotalOrdersTitle = new Label();
            pnlStatMonthRevenue = new Panel();
            lblStatMonthRevenueValue = new Label();
            lblStatMonthRevenueTitle = new Label();
            pnlStatTodayRevenue = new Panel();
            lblStatTodayRevenueValue = new Label();
            lblStatTodayRevenueTitle = new Label();
            tabMain.SuspendLayout();
            tabInvoices.SuspendLayout();
            tlpInvoiceLayout.SuspendLayout();
            pnlOrdersListCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrders).BeginInit();
            pnlOrderDetailCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrderDetails).BeginInit();
            pnlOrderMeta.SuspendLayout();
            pnlInvoiceFilter.SuspendLayout();
            tabStatistics.SuspendLayout();
            tlpStatBottom.SuspendLayout();
            pnlDailyChartCard.SuspendLayout();
            pnlTopProductsCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTopProducts).BeginInit();
            tlpStatCards.SuspendLayout();
            pnlStatBestSeller.SuspendLayout();
            pnlStatTotalOrders.SuspendLayout();
            pnlStatMonthRevenue.SuspendLayout();
            pnlStatTodayRevenue.SuspendLayout();
            SuspendLayout();
            // 
            // tabMain
            // 
            tabMain.Controls.Add(tabInvoices);
            tabMain.Controls.Add(tabStatistics);
            tabMain.Dock = DockStyle.Fill;
            tabMain.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            tabMain.ItemSize = new Size(180, 36);
            tabMain.Location = new Point(0, 0);
            tabMain.Name = "tabMain";
            tabMain.SelectedIndex = 0;
            tabMain.Size = new Size(995, 627);
            tabMain.SizeMode = TabSizeMode.Fixed;
            tabMain.TabIndex = 0;
            // 
            // tabInvoices
            // 
            tabInvoices.BackColor = Color.FromArgb(250, 247, 242);
            tabInvoices.Controls.Add(tlpInvoiceLayout);
            tabInvoices.Controls.Add(pnlInvoiceFilter);
            tabInvoices.Location = new Point(4, 40);
            tabInvoices.Name = "tabInvoices";
            tabInvoices.Padding = new Padding(8, 12, 8, 4);
            tabInvoices.Size = new Size(987, 583);
            tabInvoices.TabIndex = 0;
            tabInvoices.Text = "Quản lý hóa đơn";
            // 
            // pnlInvoiceFilter
            // 
            pnlInvoiceFilter.BackColor = Color.White;
            pnlInvoiceFilter.Controls.Add(btnExportCsv);
            pnlInvoiceFilter.Controls.Add(btnResetOrderFilter);
            pnlInvoiceFilter.Controls.Add(btnFilterOrders);
            pnlInvoiceFilter.Controls.Add(dtpToDate);
            pnlInvoiceFilter.Controls.Add(lblToDate);
            pnlInvoiceFilter.Controls.Add(dtpFromDate);
            pnlInvoiceFilter.Controls.Add(chkFilterDate);
            pnlInvoiceFilter.Controls.Add(txtSearchOrderId);
            pnlInvoiceFilter.Controls.Add(lblSearchOrderId);
            pnlInvoiceFilter.Dock = DockStyle.Top;
            pnlInvoiceFilter.Location = new Point(8, 12);
            pnlInvoiceFilter.Name = "pnlInvoiceFilter";
            pnlInvoiceFilter.Size = new Size(971, 68);
            pnlInvoiceFilter.TabIndex = 0;
            // 
            // lblSearchOrderId
            // 
            lblSearchOrderId.AutoSize = true;
            lblSearchOrderId.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblSearchOrderId.ForeColor = Color.FromArgb(107, 114, 128);
            lblSearchOrderId.Location = new Point(16, 10);
            lblSearchOrderId.Name = "lblSearchOrderId";
            lblSearchOrderId.Size = new Size(71, 15);
            lblSearchOrderId.TabIndex = 0;
            lblSearchOrderId.Text = "Mã hóa đơn";
            // 
            // txtSearchOrderId
            // 
            txtSearchOrderId.BorderStyle = BorderStyle.FixedSingle;
            txtSearchOrderId.Font = new Font("Segoe UI", 9.5F);
            txtSearchOrderId.Location = new Point(16, 29);
            txtSearchOrderId.Name = "txtSearchOrderId";
            txtSearchOrderId.PlaceholderText = "VD: HD0001";
            txtSearchOrderId.Size = new Size(140, 24);
            txtSearchOrderId.TabIndex = 1;
            // 
            // chkFilterDate
            // 
            chkFilterDate.AutoSize = true;
            chkFilterDate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            chkFilterDate.ForeColor = Color.FromArgb(55, 65, 81);
            chkFilterDate.Location = new Point(170, 31);
            chkFilterDate.Name = "chkFilterDate";
            chkFilterDate.Size = new Size(101, 19);
            chkFilterDate.TabIndex = 2;
            chkFilterDate.Text = "Lọc theo ngày";
            chkFilterDate.UseVisualStyleBackColor = true;
            chkFilterDate.CheckedChanged += chkFilterDate_CheckedChanged;
            // 
            // dtpFromDate
            // 
            dtpFromDate.Enabled = false;
            dtpFromDate.Font = new Font("Segoe UI", 9.5F);
            dtpFromDate.Format = DateTimePickerFormat.Short;
            dtpFromDate.Location = new Point(278, 29);
            dtpFromDate.Name = "dtpFromDate";
            dtpFromDate.Size = new Size(112, 24);
            dtpFromDate.TabIndex = 3;
            // 
            // lblToDate
            // 
            lblToDate.AutoSize = true;
            lblToDate.Font = new Font("Segoe UI", 9F);
            lblToDate.ForeColor = Color.FromArgb(107, 114, 128);
            lblToDate.Location = new Point(396, 33);
            lblToDate.Name = "lblToDate";
            lblToDate.Size = new Size(27, 15);
            lblToDate.TabIndex = 4;
            lblToDate.Text = "đến";
            // 
            // dtpToDate
            // 
            dtpToDate.Enabled = false;
            dtpToDate.Font = new Font("Segoe UI", 9.5F);
            dtpToDate.Format = DateTimePickerFormat.Short;
            dtpToDate.Location = new Point(428, 29);
            dtpToDate.Name = "dtpToDate";
            dtpToDate.Size = new Size(112, 24);
            dtpToDate.TabIndex = 5;
            // 
            // btnFilterOrders
            // 
            btnFilterOrders.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnFilterOrders.BackColor = Color.FromArgb(167, 139, 250);
            btnFilterOrders.FlatAppearance.BorderSize = 0;
            btnFilterOrders.FlatStyle = FlatStyle.Flat;
            btnFilterOrders.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnFilterOrders.ForeColor = Color.White;
            btnFilterOrders.ImageAlign = ContentAlignment.MiddleLeft;
            btnFilterOrders.Location = new Point(628, 19);
            btnFilterOrders.Name = "btnFilterOrders";
            btnFilterOrders.Padding = new Padding(8, 0, 8, 0);
            btnFilterOrders.Size = new Size(98, 34);
            btnFilterOrders.TabIndex = 6;
            btnFilterOrders.Text = " Tìm kiếm";
            btnFilterOrders.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnFilterOrders.UseVisualStyleBackColor = false;
            btnFilterOrders.Click += btnFilterOrders_Click;
            // 
            // btnResetOrderFilter
            // 
            btnResetOrderFilter.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnResetOrderFilter.BackColor = Color.FromArgb(243, 238, 255);
            btnResetOrderFilter.FlatAppearance.BorderSize = 0;
            btnResetOrderFilter.FlatStyle = FlatStyle.Flat;
            btnResetOrderFilter.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnResetOrderFilter.ForeColor = Color.FromArgb(91, 33, 182);
            btnResetOrderFilter.ImageAlign = ContentAlignment.MiddleLeft;
            btnResetOrderFilter.Location = new Point(734, 19);
            btnResetOrderFilter.Name = "btnResetOrderFilter";
            btnResetOrderFilter.Padding = new Padding(8, 0, 8, 0);
            btnResetOrderFilter.Size = new Size(94, 34);
            btnResetOrderFilter.TabIndex = 7;
            btnResetOrderFilter.Text = " Làm mới";
            btnResetOrderFilter.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnResetOrderFilter.UseVisualStyleBackColor = false;
            btnResetOrderFilter.Click += btnResetOrderFilter_Click;
            // 
            // btnExportCsv
            // 
            btnExportCsv.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExportCsv.BackColor = Color.FromArgb(209, 250, 229);
            btnExportCsv.FlatAppearance.BorderSize = 0;
            btnExportCsv.FlatStyle = FlatStyle.Flat;
            btnExportCsv.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnExportCsv.ForeColor = Color.FromArgb(6, 95, 70);
            btnExportCsv.ImageAlign = ContentAlignment.MiddleLeft;
            btnExportCsv.Location = new Point(836, 19);
            btnExportCsv.Name = "btnExportCsv";
            btnExportCsv.Padding = new Padding(8, 0, 8, 0);
            btnExportCsv.Size = new Size(120, 34);
            btnExportCsv.TabIndex = 8;
            btnExportCsv.Text = " Xuất Excel";
            btnExportCsv.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnExportCsv.UseVisualStyleBackColor = false;
            btnExportCsv.Click += btnExportCsv_Click;
            // 
            // tlpInvoiceLayout
            // 
            tlpInvoiceLayout.ColumnCount = 2;
            tlpInvoiceLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54F));
            tlpInvoiceLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46F));
            tlpInvoiceLayout.Controls.Add(pnlOrdersListCard, 0, 0);
            tlpInvoiceLayout.Controls.Add(pnlOrderDetailCard, 1, 0);
            tlpInvoiceLayout.Dock = DockStyle.Fill;
            tlpInvoiceLayout.Location = new Point(8, 80);
            tlpInvoiceLayout.Name = "tlpInvoiceLayout";
            tlpInvoiceLayout.Padding = new Padding(0, 12, 0, 0);
            tlpInvoiceLayout.RowCount = 1;
            tlpInvoiceLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpInvoiceLayout.Size = new Size(971, 499);
            tlpInvoiceLayout.TabIndex = 1;
            // 
            // pnlOrdersListCard
            // 
            pnlOrdersListCard.BackColor = Color.White;
            pnlOrdersListCard.Controls.Add(dgvOrders);
            pnlOrdersListCard.Controls.Add(lblOrdersListTitle);
            pnlOrdersListCard.Dock = DockStyle.Fill;
            pnlOrdersListCard.Location = new Point(0, 12);
            pnlOrdersListCard.Margin = new Padding(0, 0, 12, 0);
            pnlOrdersListCard.Name = "pnlOrdersListCard";
            pnlOrdersListCard.Padding = new Padding(18);
            pnlOrdersListCard.Size = new Size(512, 487);
            pnlOrdersListCard.TabIndex = 0;
            // 
            // lblOrdersListTitle
            // 
            lblOrdersListTitle.AutoSize = true;
            lblOrdersListTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblOrdersListTitle.ForeColor = Color.FromArgb(31, 41, 55);
            lblOrdersListTitle.Location = new Point(18, 16);
            lblOrdersListTitle.Name = "lblOrdersListTitle";
            lblOrdersListTitle.Size = new Size(148, 21);
            lblOrdersListTitle.TabIndex = 0;
            lblOrdersListTitle.Text = "Danh sách hóa đơn";
            // 
            // dgvOrders
            // 
            dgvOrders.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrders.Columns.AddRange(new DataGridViewColumn[] { colInvOrderId, colInvCreatedAt, colInvEmployee, colInvPaymentMethod, colInvTotalAmount });
            dgvOrders.Location = new Point(18, 48);
            dgvOrders.Name = "dgvOrders";
            dgvOrders.Size = new Size(476, 421);
            dgvOrders.TabIndex = 1;
            // 
            // colInvOrderId
            // 
            colInvOrderId.FillWeight = 60F;
            colInvOrderId.HeaderText = "Mã HĐ";
            colInvOrderId.Name = "colInvOrderId";
            // 
            // colInvCreatedAt
            // 
            colInvCreatedAt.FillWeight = 105F;
            colInvCreatedAt.HeaderText = "Thời gian";
            colInvCreatedAt.Name = "colInvCreatedAt";
            // 
            // colInvEmployee
            // 
            colInvEmployee.FillWeight = 95F;
            colInvEmployee.HeaderText = "Nhân viên";
            colInvEmployee.Name = "colInvEmployee";
            // 
            // colInvPaymentMethod
            // 
            colInvPaymentMethod.FillWeight = 78F;
            colInvPaymentMethod.HeaderText = "Thanh toán";
            colInvPaymentMethod.Name = "colInvPaymentMethod";
            // 
            // colInvTotalAmount
            // 
            colInvTotalAmount.FillWeight = 85F;
            colInvTotalAmount.HeaderText = "Tổng tiền";
            colInvTotalAmount.Name = "colInvTotalAmount";
            // 
            // pnlOrderDetailCard
            // 
            pnlOrderDetailCard.BackColor = Color.White;
            pnlOrderDetailCard.Controls.Add(btnReprintInvoice);
            pnlOrderDetailCard.Controls.Add(dgvOrderDetails);
            pnlOrderDetailCard.Controls.Add(pnlOrderMeta);
            pnlOrderDetailCard.Controls.Add(lblOrderDetailTitle);
            pnlOrderDetailCard.Dock = DockStyle.Fill;
            pnlOrderDetailCard.Location = new Point(530, 12);
            pnlOrderDetailCard.Margin = new Padding(6, 0, 0, 0);
            pnlOrderDetailCard.Name = "pnlOrderDetailCard";
            pnlOrderDetailCard.Padding = new Padding(18);
            pnlOrderDetailCard.Size = new Size(441, 487);
            pnlOrderDetailCard.TabIndex = 1;
            // 
            // btnReprintInvoice
            // 
            btnReprintInvoice.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnReprintInvoice.BackColor = Color.FromArgb(243, 238, 255);
            btnReprintInvoice.FlatAppearance.BorderSize = 0;
            btnReprintInvoice.FlatStyle = FlatStyle.Flat;
            btnReprintInvoice.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnReprintInvoice.ForeColor = Color.FromArgb(91, 33, 182);
            btnReprintInvoice.ImageAlign = ContentAlignment.MiddleLeft;
            btnReprintInvoice.Location = new Point(305, 11);
            btnReprintInvoice.Name = "btnReprintInvoice";
            btnReprintInvoice.Padding = new Padding(8, 0, 8, 0);
            btnReprintInvoice.Size = new Size(118, 30);
            btnReprintInvoice.TabIndex = 3;
            btnReprintInvoice.Text = " In hóa đơn";
            btnReprintInvoice.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnReprintInvoice.UseVisualStyleBackColor = false;
            btnReprintInvoice.Click += btnReprintInvoice_Click;
            // 
            // lblOrderDetailTitle
            // 
            lblOrderDetailTitle.AutoSize = true;
            lblOrderDetailTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblOrderDetailTitle.ForeColor = Color.FromArgb(31, 41, 55);
            lblOrderDetailTitle.Location = new Point(18, 16);
            lblOrderDetailTitle.Name = "lblOrderDetailTitle";
            lblOrderDetailTitle.Size = new Size(134, 21);
            lblOrderDetailTitle.TabIndex = 0;
            lblOrderDetailTitle.Text = "Chi tiết hóa đơn";
            // 
            // pnlOrderMeta
            // 
            pnlOrderMeta.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlOrderMeta.BackColor = Color.FromArgb(250, 247, 242);
            pnlOrderMeta.Controls.Add(lblDetailTotalAmount);
            pnlOrderMeta.Controls.Add(lblDetailEmployee);
            pnlOrderMeta.Controls.Add(lblDetailPaymentMethod);
            pnlOrderMeta.Controls.Add(lblDetailOrderTime);
            pnlOrderMeta.Controls.Add(lblDetailOrderCode);
            pnlOrderMeta.Location = new Point(18, 48);
            pnlOrderMeta.Name = "pnlOrderMeta";
            pnlOrderMeta.Padding = new Padding(12);
            pnlOrderMeta.Size = new Size(405, 86);
            pnlOrderMeta.TabIndex = 1;
            // 
            // lblDetailOrderCode
            // 
            lblDetailOrderCode.AutoSize = true;
            lblDetailOrderCode.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblDetailOrderCode.ForeColor = Color.FromArgb(91, 33, 182);
            lblDetailOrderCode.Location = new Point(12, 10);
            lblDetailOrderCode.Name = "lblDetailOrderCode";
            lblDetailOrderCode.Size = new Size(92, 17);
            lblDetailOrderCode.TabIndex = 0;
            lblDetailOrderCode.Text = "Mã hóa đơn: --";
            // 
            // lblDetailOrderTime
            // 
            lblDetailOrderTime.AutoSize = true;
            lblDetailOrderTime.Font = new Font("Segoe UI", 9F);
            lblDetailOrderTime.ForeColor = Color.FromArgb(75, 85, 99);
            lblDetailOrderTime.Location = new Point(12, 33);
            lblDetailOrderTime.Name = "lblDetailOrderTime";
            lblDetailOrderTime.Size = new Size(76, 15);
            lblDetailOrderTime.TabIndex = 1;
            lblDetailOrderTime.Text = "Thời gian: --";
            // 
            // lblDetailPaymentMethod
            // 
            lblDetailPaymentMethod.AutoSize = true;
            lblDetailPaymentMethod.Font = new Font("Segoe UI", 9F);
            lblDetailPaymentMethod.ForeColor = Color.FromArgb(75, 85, 99);
            lblDetailPaymentMethod.Location = new Point(12, 56);
            lblDetailPaymentMethod.Name = "lblDetailPaymentMethod";
            lblDetailPaymentMethod.Size = new Size(86, 15);
            lblDetailPaymentMethod.TabIndex = 2;
            lblDetailPaymentMethod.Text = "Thanh toán: --";
            // 
            // lblDetailEmployee
            // 
            lblDetailEmployee.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblDetailEmployee.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDetailEmployee.ForeColor = Color.FromArgb(55, 65, 81);
            lblDetailEmployee.Location = new Point(196, 54);
            lblDetailEmployee.Name = "lblDetailEmployee";
            lblDetailEmployee.Size = new Size(195, 19);
            lblDetailEmployee.TabIndex = 4;
            lblDetailEmployee.Text = "NV: --";
            lblDetailEmployee.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDetailTotalAmount
            // 
            lblDetailTotalAmount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblDetailTotalAmount.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblDetailTotalAmount.ForeColor = Color.FromArgb(16, 185, 129);
            lblDetailTotalAmount.Location = new Point(218, 12);
            lblDetailTotalAmount.Name = "lblDetailTotalAmount";
            lblDetailTotalAmount.Size = new Size(173, 28);
            lblDetailTotalAmount.TabIndex = 3;
            lblDetailTotalAmount.Text = "Tổng: 0 đ";
            lblDetailTotalAmount.TextAlign = ContentAlignment.MiddleRight;
            // 
            // dgvOrderDetails
            // 
            dgvOrderDetails.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvOrderDetails.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrderDetails.Columns.AddRange(new DataGridViewColumn[] { colDetailProductName, colDetailUnitPrice, colDetailQuantity, colDetailSubTotal });
            dgvOrderDetails.Location = new Point(18, 146);
            dgvOrderDetails.Name = "dgvOrderDetails";
            dgvOrderDetails.Size = new Size(405, 323);
            dgvOrderDetails.TabIndex = 2;
            // 
            // colDetailProductName
            // 
            colDetailProductName.FillWeight = 135F;
            colDetailProductName.HeaderText = "Tên món";
            colDetailProductName.Name = "colDetailProductName";
            // 
            // colDetailUnitPrice
            // 
            colDetailUnitPrice.FillWeight = 80F;
            colDetailUnitPrice.HeaderText = "Đơn giá";
            colDetailUnitPrice.Name = "colDetailUnitPrice";
            // 
            // colDetailQuantity
            // 
            colDetailQuantity.FillWeight = 50F;
            colDetailQuantity.HeaderText = "SL";
            colDetailQuantity.Name = "colDetailQuantity";
            // 
            // colDetailSubTotal
            // 
            colDetailSubTotal.FillWeight = 90F;
            colDetailSubTotal.HeaderText = "Thành tiền";
            colDetailSubTotal.Name = "colDetailSubTotal";
            // 
            // tabStatistics
            // 
            tabStatistics.BackColor = Color.FromArgb(250, 247, 242);
            tabStatistics.Controls.Add(tlpStatBottom);
            tabStatistics.Controls.Add(tlpStatCards);
            tabStatistics.Location = new Point(4, 40);
            tabStatistics.Name = "tabStatistics";
            tabStatistics.Padding = new Padding(8, 12, 8, 4);
            tabStatistics.Size = new Size(987, 583);
            tabStatistics.TabIndex = 1;
            tabStatistics.Text = "Thống kê doanh thu";
            // 
            // tlpStatCards
            // 
            tlpStatCards.ColumnCount = 4;
            tlpStatCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpStatCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpStatCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpStatCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpStatCards.Controls.Add(pnlStatTodayRevenue, 0, 0);
            tlpStatCards.Controls.Add(pnlStatMonthRevenue, 1, 0);
            tlpStatCards.Controls.Add(pnlStatTotalOrders, 2, 0);
            tlpStatCards.Controls.Add(pnlStatBestSeller, 3, 0);
            tlpStatCards.Dock = DockStyle.Top;
            tlpStatCards.Location = new Point(8, 12);
            tlpStatCards.Name = "tlpStatCards";
            tlpStatCards.RowCount = 1;
            tlpStatCards.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpStatCards.Size = new Size(971, 118);
            tlpStatCards.TabIndex = 0;
            // 
            // pnlStatTodayRevenue
            // 
            pnlStatTodayRevenue.BackColor = Color.White;
            pnlStatTodayRevenue.Controls.Add(lblStatTodayRevenueValue);
            pnlStatTodayRevenue.Controls.Add(lblStatTodayRevenueTitle);
            pnlStatTodayRevenue.Dock = DockStyle.Fill;
            pnlStatTodayRevenue.Location = new Point(0, 0);
            pnlStatTodayRevenue.Margin = new Padding(0, 0, 12, 12);
            pnlStatTodayRevenue.Name = "pnlStatTodayRevenue";
            pnlStatTodayRevenue.Padding = new Padding(16);
            pnlStatTodayRevenue.Size = new Size(230, 106);
            pnlStatTodayRevenue.TabIndex = 0;
            // 
            // lblStatTodayRevenueTitle
            // 
            lblStatTodayRevenueTitle.AutoSize = true;
            lblStatTodayRevenueTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStatTodayRevenueTitle.ForeColor = Color.FromArgb(107, 114, 128);
            lblStatTodayRevenueTitle.Location = new Point(16, 16);
            lblStatTodayRevenueTitle.Name = "lblStatTodayRevenueTitle";
            lblStatTodayRevenueTitle.Size = new Size(134, 15);
            lblStatTodayRevenueTitle.TabIndex = 0;
            lblStatTodayRevenueTitle.Text = "Doanh thu hôm nay";
            // 
            // lblStatTodayRevenueValue
            // 
            lblStatTodayRevenueValue.AutoSize = true;
            lblStatTodayRevenueValue.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblStatTodayRevenueValue.ForeColor = Color.FromArgb(16, 185, 129);
            lblStatTodayRevenueValue.Location = new Point(14, 46);
            lblStatTodayRevenueValue.Name = "lblStatTodayRevenueValue";
            lblStatTodayRevenueValue.Size = new Size(51, 32);
            lblStatTodayRevenueValue.TabIndex = 1;
            lblStatTodayRevenueValue.Text = "0 đ";
            // 
            // pnlStatMonthRevenue
            // 
            pnlStatMonthRevenue.BackColor = Color.White;
            pnlStatMonthRevenue.Controls.Add(lblStatMonthRevenueValue);
            pnlStatMonthRevenue.Controls.Add(lblStatMonthRevenueTitle);
            pnlStatMonthRevenue.Dock = DockStyle.Fill;
            pnlStatMonthRevenue.Location = new Point(248, 0);
            pnlStatMonthRevenue.Margin = new Padding(6, 0, 12, 12);
            pnlStatMonthRevenue.Name = "pnlStatMonthRevenue";
            pnlStatMonthRevenue.Padding = new Padding(16);
            pnlStatMonthRevenue.Size = new Size(224, 106);
            pnlStatMonthRevenue.TabIndex = 1;
            // 
            // lblStatMonthRevenueTitle
            // 
            lblStatMonthRevenueTitle.AutoSize = true;
            lblStatMonthRevenueTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStatMonthRevenueTitle.ForeColor = Color.FromArgb(107, 114, 128);
            lblStatMonthRevenueTitle.Location = new Point(16, 16);
            lblStatMonthRevenueTitle.Name = "lblStatMonthRevenueTitle";
            lblStatMonthRevenueTitle.Size = new Size(137, 15);
            lblStatMonthRevenueTitle.TabIndex = 0;
            lblStatMonthRevenueTitle.Text = "Doanh thu tháng này";
            // 
            // lblStatMonthRevenueValue
            // 
            lblStatMonthRevenueValue.AutoSize = true;
            lblStatMonthRevenueValue.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblStatMonthRevenueValue.ForeColor = Color.FromArgb(91, 33, 182);
            lblStatMonthRevenueValue.Location = new Point(14, 46);
            lblStatMonthRevenueValue.Name = "lblStatMonthRevenueValue";
            lblStatMonthRevenueValue.Size = new Size(51, 32);
            lblStatMonthRevenueValue.TabIndex = 1;
            lblStatMonthRevenueValue.Text = "0 đ";
            // 
            // pnlStatTotalOrders
            // 
            pnlStatTotalOrders.BackColor = Color.White;
            pnlStatTotalOrders.Controls.Add(lblStatTotalOrdersValue);
            pnlStatTotalOrders.Controls.Add(lblStatTotalOrdersTitle);
            pnlStatTotalOrders.Dock = DockStyle.Fill;
            pnlStatTotalOrders.Location = new Point(490, 0);
            pnlStatTotalOrders.Margin = new Padding(6, 0, 12, 12);
            pnlStatTotalOrders.Name = "pnlStatTotalOrders";
            pnlStatTotalOrders.Padding = new Padding(16);
            pnlStatTotalOrders.Size = new Size(224, 106);
            pnlStatTotalOrders.TabIndex = 2;
            // 
            // lblStatTotalOrdersTitle
            // 
            lblStatTotalOrdersTitle.AutoSize = true;
            lblStatTotalOrdersTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStatTotalOrdersTitle.ForeColor = Color.FromArgb(107, 114, 128);
            lblStatTotalOrdersTitle.Location = new Point(16, 16);
            lblStatTotalOrdersTitle.Name = "lblStatTotalOrdersTitle";
            lblStatTotalOrdersTitle.Size = new Size(119, 15);
            lblStatTotalOrdersTitle.TabIndex = 0;
            lblStatTotalOrdersTitle.Text = "Tổng số đơn hàng";
            // 
            // lblStatTotalOrdersValue
            // 
            lblStatTotalOrdersValue.AutoSize = true;
            lblStatTotalOrdersValue.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblStatTotalOrdersValue.ForeColor = Color.FromArgb(91, 33, 182);
            lblStatTotalOrdersValue.Location = new Point(14, 46);
            lblStatTotalOrdersValue.Name = "lblStatTotalOrdersValue";
            lblStatTotalOrdersValue.Size = new Size(28, 32);
            lblStatTotalOrdersValue.TabIndex = 1;
            lblStatTotalOrdersValue.Text = "0";
            // 
            // pnlStatBestSeller
            // 
            pnlStatBestSeller.BackColor = Color.White;
            pnlStatBestSeller.Controls.Add(lblStatBestSellerValue);
            pnlStatBestSeller.Controls.Add(lblStatBestSellerTitle);
            pnlStatBestSeller.Dock = DockStyle.Fill;
            pnlStatBestSeller.Location = new Point(732, 0);
            pnlStatBestSeller.Margin = new Padding(6, 0, 0, 12);
            pnlStatBestSeller.Name = "pnlStatBestSeller";
            pnlStatBestSeller.Padding = new Padding(16);
            pnlStatBestSeller.Size = new Size(239, 106);
            pnlStatBestSeller.TabIndex = 3;
            // 
            // lblStatBestSellerTitle
            // 
            lblStatBestSellerTitle.AutoSize = true;
            lblStatBestSellerTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStatBestSellerTitle.ForeColor = Color.FromArgb(107, 114, 128);
            lblStatBestSellerTitle.Location = new Point(16, 16);
            lblStatBestSellerTitle.Name = "lblStatBestSellerTitle";
            lblStatBestSellerTitle.Size = new Size(134, 15);
            lblStatBestSellerTitle.TabIndex = 0;
            lblStatBestSellerTitle.Text = "Sản phẩm bán chạy";
            // 
            // lblStatBestSellerValue
            // 
            lblStatBestSellerValue.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblStatBestSellerValue.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblStatBestSellerValue.ForeColor = Color.FromArgb(31, 41, 55);
            lblStatBestSellerValue.Location = new Point(14, 48);
            lblStatBestSellerValue.Name = "lblStatBestSellerValue";
            lblStatBestSellerValue.Size = new Size(210, 38);
            lblStatBestSellerValue.TabIndex = 1;
            lblStatBestSellerValue.Text = "Chưa có dữ liệu";
            // 
            // tlpStatBottom
            // 
            tlpStatBottom.ColumnCount = 2;
            tlpStatBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56F));
            tlpStatBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44F));
            tlpStatBottom.Controls.Add(pnlDailyChartCard, 0, 0);
            tlpStatBottom.Controls.Add(pnlTopProductsCard, 1, 0);
            tlpStatBottom.Dock = DockStyle.Fill;
            tlpStatBottom.Location = new Point(8, 130);
            tlpStatBottom.Name = "tlpStatBottom";
            tlpStatBottom.RowCount = 1;
            tlpStatBottom.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpStatBottom.Size = new Size(971, 449);
            tlpStatBottom.TabIndex = 1;
            // 
            // pnlDailyChartCard
            // 
            pnlDailyChartCard.BackColor = Color.White;
            pnlDailyChartCard.Controls.Add(pnlDailyChartCanvas);
            pnlDailyChartCard.Controls.Add(lblDailyChartSubtitle);
            pnlDailyChartCard.Controls.Add(lblDailyChartTitle);
            pnlDailyChartCard.Dock = DockStyle.Fill;
            pnlDailyChartCard.Location = new Point(0, 6);
            pnlDailyChartCard.Margin = new Padding(0, 6, 12, 0);
            pnlDailyChartCard.Name = "pnlDailyChartCard";
            pnlDailyChartCard.Padding = new Padding(18);
            pnlDailyChartCard.Size = new Size(531, 443);
            pnlDailyChartCard.TabIndex = 0;
            // 
            // lblDailyChartTitle
            // 
            lblDailyChartTitle.AutoSize = true;
            lblDailyChartTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblDailyChartTitle.ForeColor = Color.FromArgb(31, 41, 55);
            lblDailyChartTitle.Location = new Point(18, 16);
            lblDailyChartTitle.Name = "lblDailyChartTitle";
            lblDailyChartTitle.Size = new Size(192, 21);
            lblDailyChartTitle.TabIndex = 0;
            lblDailyChartTitle.Text = "Biểu đồ doanh thu theo ngày";
            // 
            // lblDailyChartSubtitle
            // 
            lblDailyChartSubtitle.AutoSize = true;
            lblDailyChartSubtitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            lblDailyChartSubtitle.ForeColor = Color.FromArgb(107, 114, 128);
            lblDailyChartSubtitle.Location = new Point(18, 40);
            lblDailyChartSubtitle.Name = "lblDailyChartSubtitle";
            lblDailyChartSubtitle.Size = new Size(277, 15);
            lblDailyChartSubtitle.TabIndex = 1;
            lblDailyChartSubtitle.Text = "Biểu đồ tổng hợp doanh thu bán hàng theo từng ngày";
            // 
            // pnlDailyChartCanvas
            // 
            pnlDailyChartCanvas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlDailyChartCanvas.BackColor = Color.FromArgb(252, 250, 247);
            pnlDailyChartCanvas.Location = new Point(18, 68);
            pnlDailyChartCanvas.Name = "pnlDailyChartCanvas";
            pnlDailyChartCanvas.Size = new Size(495, 357);
            pnlDailyChartCanvas.TabIndex = 2;
            pnlDailyChartCanvas.Paint += pnlDailyChartCanvas_Paint;
            pnlDailyChartCanvas.Resize += pnlDailyChartCanvas_Resize;
            // 
            // pnlTopProductsCard
            // 
            pnlTopProductsCard.BackColor = Color.White;
            pnlTopProductsCard.Controls.Add(dgvTopProducts);
            pnlTopProductsCard.Controls.Add(lblTopProductsTitle);
            pnlTopProductsCard.Dock = DockStyle.Fill;
            pnlTopProductsCard.Location = new Point(549, 6);
            pnlTopProductsCard.Margin = new Padding(6, 6, 0, 0);
            pnlTopProductsCard.Name = "pnlTopProductsCard";
            pnlTopProductsCard.Padding = new Padding(18);
            pnlTopProductsCard.Size = new Size(422, 443);
            pnlTopProductsCard.TabIndex = 1;
            // 
            // lblTopProductsTitle
            // 
            lblTopProductsTitle.AutoSize = true;
            lblTopProductsTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblTopProductsTitle.ForeColor = Color.FromArgb(31, 41, 55);
            lblTopProductsTitle.Location = new Point(18, 16);
            lblTopProductsTitle.Name = "lblTopProductsTitle";
            lblTopProductsTitle.Size = new Size(173, 21);
            lblTopProductsTitle.TabIndex = 0;
            lblTopProductsTitle.Text = "Top sản phẩm bán chạy";
            // 
            // dgvTopProducts
            // 
            dgvTopProducts.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvTopProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTopProducts.Columns.AddRange(new DataGridViewColumn[] { colTopRank, colTopProductName, colTopQtySold, colTopRevenue });
            dgvTopProducts.Location = new Point(18, 48);
            dgvTopProducts.Name = "dgvTopProducts";
            dgvTopProducts.Size = new Size(386, 377);
            dgvTopProducts.TabIndex = 1;
            // 
            // colTopRank
            // 
            colTopRank.FillWeight = 45F;
            colTopRank.HeaderText = "#";
            colTopRank.Name = "colTopRank";
            // 
            // colTopProductName
            // 
            colTopProductName.FillWeight = 140F;
            colTopProductName.HeaderText = "Tên món";
            colTopProductName.Name = "colTopProductName";
            // 
            // colTopQtySold
            // 
            colTopQtySold.FillWeight = 60F;
            colTopQtySold.HeaderText = "SL bán";
            colTopQtySold.Name = "colTopQtySold";
            // 
            // colTopRevenue
            // 
            colTopRevenue.FillWeight = 90F;
            colTopRevenue.HeaderText = "Doanh thu";
            colTopRevenue.Name = "colTopRevenue";
            // 
            // FrmInvoices
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 247, 242);
            ClientSize = new Size(995, 627);
            Controls.Add(tabMain);
            Name = "FrmInvoices";
            Text = "Quản lý hóa đơn & Thống kê";
            tabMain.ResumeLayout(false);
            tabInvoices.ResumeLayout(false);
            tlpInvoiceLayout.ResumeLayout(false);
            pnlOrdersListCard.ResumeLayout(false);
            pnlOrdersListCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrders).EndInit();
            pnlOrderDetailCard.ResumeLayout(false);
            pnlOrderDetailCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrderDetails).EndInit();
            pnlOrderMeta.ResumeLayout(false);
            pnlOrderMeta.PerformLayout();
            pnlInvoiceFilter.ResumeLayout(false);
            pnlInvoiceFilter.PerformLayout();
            tabStatistics.ResumeLayout(false);
            tlpStatBottom.ResumeLayout(false);
            pnlDailyChartCard.ResumeLayout(false);
            pnlDailyChartCard.PerformLayout();
            pnlTopProductsCard.ResumeLayout(false);
            pnlTopProductsCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTopProducts).EndInit();
            tlpStatCards.ResumeLayout(false);
            pnlStatBestSeller.ResumeLayout(false);
            pnlStatBestSeller.PerformLayout();
            pnlStatTotalOrders.ResumeLayout(false);
            pnlStatTotalOrders.PerformLayout();
            pnlStatMonthRevenue.ResumeLayout(false);
            pnlStatMonthRevenue.PerformLayout();
            pnlStatTodayRevenue.ResumeLayout(false);
            pnlStatTodayRevenue.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabMain;
        private TabPage tabInvoices;
        private Panel pnlInvoiceFilter;
        private Label lblSearchOrderId;
        private TextBox txtSearchOrderId;
        private CheckBox chkFilterDate;
        private DateTimePicker dtpFromDate;
        private Label lblToDate;
        private DateTimePicker dtpToDate;
        private Button btnFilterOrders;
        private Button btnResetOrderFilter;
        private Button btnExportCsv;
        private Button btnReprintInvoice;
        private TableLayoutPanel tlpInvoiceLayout;
        private Panel pnlOrdersListCard;
        private Label lblOrdersListTitle;
        private DataGridView dgvOrders;
        private DataGridViewTextBoxColumn colInvOrderId;
        private DataGridViewTextBoxColumn colInvCreatedAt;
        private DataGridViewTextBoxColumn colInvEmployee;
        private DataGridViewTextBoxColumn colInvPaymentMethod;
        private DataGridViewTextBoxColumn colInvTotalAmount;
        private Panel pnlOrderDetailCard;
        private Label lblOrderDetailTitle;
        private Panel pnlOrderMeta;
        private Label lblDetailOrderCode;
        private Label lblDetailOrderTime;
        private Label lblDetailPaymentMethod;
        private Label lblDetailEmployee;
        private Label lblDetailTotalAmount;
        private DataGridView dgvOrderDetails;
        private DataGridViewTextBoxColumn colDetailProductName;
        private DataGridViewTextBoxColumn colDetailUnitPrice;
        private DataGridViewTextBoxColumn colDetailQuantity;
        private DataGridViewTextBoxColumn colDetailSubTotal;
        private TabPage tabStatistics;
        private TableLayoutPanel tlpStatCards;
        private Panel pnlStatTodayRevenue;
        private Label lblStatTodayRevenueTitle;
        private Label lblStatTodayRevenueValue;
        private Panel pnlStatMonthRevenue;
        private Label lblStatMonthRevenueTitle;
        private Label lblStatMonthRevenueValue;
        private Panel pnlStatTotalOrders;
        private Label lblStatTotalOrdersTitle;
        private Label lblStatTotalOrdersValue;
        private Panel pnlStatBestSeller;
        private Label lblStatBestSellerTitle;
        private Label lblStatBestSellerValue;
        private TableLayoutPanel tlpStatBottom;
        private Panel pnlDailyChartCard;
        private Label lblDailyChartTitle;
        private Label lblDailyChartSubtitle;
        private Panel pnlDailyChartCanvas;
        private Panel pnlTopProductsCard;
        private Label lblTopProductsTitle;
        private DataGridView dgvTopProducts;
        private DataGridViewTextBoxColumn colTopRank;
        private DataGridViewTextBoxColumn colTopProductName;
        private DataGridViewTextBoxColumn colTopQtySold;
        private DataGridViewTextBoxColumn colTopRevenue;
    }
}
