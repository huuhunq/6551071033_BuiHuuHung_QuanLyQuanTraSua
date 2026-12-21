namespace QuanLyQuanTraSua.Forms
{
    partial class FrmDashboard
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
            tlpKpiCards = new TableLayoutPanel();
            pnlCardTodayOrders = new Panel();
            picCardTodayOrders = new PictureBox();
            lblTodayOrdersValue = new Label();
            lblTodayOrdersTitle = new Label();
            pnlCardTodayRevenue = new Panel();
            picCardTodayRevenue = new PictureBox();
            lblTodayRevenueValue = new Label();
            lblTodayRevenueTitle = new Label();
            pnlCardTotalOrders = new Panel();
            picCardTotalOrders = new PictureBox();
            lblTotalOrdersValue = new Label();
            lblTotalOrdersTitle = new Label();
            pnlCardTotalProducts = new Panel();
            picCardTotalProducts = new PictureBox();
            lblTotalProductsValue = new Label();
            lblTotalProductsTitle = new Label();
            tlpMainGrid = new TableLayoutPanel();
            pnlWeeklyChartCard = new Panel();
            btnRefreshDashboard = new Button();
            pnlChartCanvas = new Panel();
            lblChartSubtitle = new Label();
            lblChartTitle = new Label();
            pnlRecentOrdersCard = new Panel();
            btnQuickSales = new Button();
            lblRecentEmptyNote = new Label();
            dgvRecentOrders = new DataGridView();
            colOrderId = new DataGridViewTextBoxColumn();
            colCreatedAt = new DataGridViewTextBoxColumn();
            colPaymentMethod = new DataGridViewTextBoxColumn();
            colTotalAmount = new DataGridViewTextBoxColumn();
            lblRecentSubtitle = new Label();
            lblRecentTitle = new Label();
            tlpKpiCards.SuspendLayout();
            pnlCardTodayOrders.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picCardTodayOrders).BeginInit();
            pnlCardTodayRevenue.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picCardTodayRevenue).BeginInit();
            pnlCardTotalOrders.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picCardTotalOrders).BeginInit();
            pnlCardTotalProducts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picCardTotalProducts).BeginInit();
            tlpMainGrid.SuspendLayout();
            pnlWeeklyChartCard.SuspendLayout();
            pnlRecentOrdersCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecentOrders).BeginInit();
            SuspendLayout();
            // 
            // tlpKpiCards
            // 
            tlpKpiCards.ColumnCount = 4;
            tlpKpiCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKpiCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKpiCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKpiCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKpiCards.Controls.Add(pnlCardTotalProducts, 0, 0);
            tlpKpiCards.Controls.Add(pnlCardTotalOrders, 1, 0);
            tlpKpiCards.Controls.Add(pnlCardTodayRevenue, 2, 0);
            tlpKpiCards.Controls.Add(pnlCardTodayOrders, 3, 0);
            tlpKpiCards.Dock = DockStyle.Top;
            tlpKpiCards.Location = new Point(0, 0);
            tlpKpiCards.Name = "tlpKpiCards";
            tlpKpiCards.RowCount = 1;
            tlpKpiCards.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpKpiCards.Size = new Size(995, 130);
            tlpKpiCards.TabIndex = 0;
            // 
            // pnlCardTotalProducts
            // 
            pnlCardTotalProducts.BackColor = Color.White;
            pnlCardTotalProducts.Controls.Add(picCardTotalProducts);
            pnlCardTotalProducts.Controls.Add(lblTotalProductsValue);
            pnlCardTotalProducts.Controls.Add(lblTotalProductsTitle);
            pnlCardTotalProducts.Dock = DockStyle.Fill;
            pnlCardTotalProducts.Location = new Point(0, 0);
            pnlCardTotalProducts.Margin = new Padding(0, 0, 12, 12);
            pnlCardTotalProducts.Name = "pnlCardTotalProducts";
            pnlCardTotalProducts.Padding = new Padding(18);
            pnlCardTotalProducts.Size = new Size(236, 118);
            pnlCardTotalProducts.TabIndex = 0;
            // 
            // lblTotalProductsTitle
            // 
            lblTotalProductsTitle.AutoSize = true;
            lblTotalProductsTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTotalProductsTitle.ForeColor = Color.FromArgb(107, 114, 128);
            lblTotalProductsTitle.Location = new Point(18, 18);
            lblTotalProductsTitle.Name = "lblTotalProductsTitle";
            lblTotalProductsTitle.Size = new Size(124, 17);
            lblTotalProductsTitle.TabIndex = 0;
            lblTotalProductsTitle.Text = "Tổng số sản phẩm";
            // 
            // lblTotalProductsValue
            // 
            lblTotalProductsValue.AutoSize = true;
            lblTotalProductsValue.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTotalProductsValue.ForeColor = Color.FromArgb(91, 33, 182);
            lblTotalProductsValue.Location = new Point(16, 48);
            lblTotalProductsValue.Name = "lblTotalProductsValue";
            lblTotalProductsValue.Size = new Size(34, 41);
            lblTotalProductsValue.TabIndex = 1;
            lblTotalProductsValue.Text = "0";
            // 
            // picCardTotalProducts
            // 
            picCardTotalProducts.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            picCardTotalProducts.BackColor = Color.FromArgb(243, 238, 255);
            picCardTotalProducts.Location = new Point(178, 16);
            picCardTotalProducts.Name = "picCardTotalProducts";
            picCardTotalProducts.Size = new Size(40, 40);
            picCardTotalProducts.SizeMode = PictureBoxSizeMode.CenterImage;
            picCardTotalProducts.TabIndex = 2;
            picCardTotalProducts.TabStop = false;
            // 
            // pnlCardTotalOrders
            // 
            pnlCardTotalOrders.BackColor = Color.White;
            pnlCardTotalOrders.Controls.Add(picCardTotalOrders);
            pnlCardTotalOrders.Controls.Add(lblTotalOrdersValue);
            pnlCardTotalOrders.Controls.Add(lblTotalOrdersTitle);
            pnlCardTotalOrders.Dock = DockStyle.Fill;
            pnlCardTotalOrders.Location = new Point(254, 0);
            pnlCardTotalOrders.Margin = new Padding(6, 0, 12, 12);
            pnlCardTotalOrders.Name = "pnlCardTotalOrders";
            pnlCardTotalOrders.Padding = new Padding(18);
            pnlCardTotalOrders.Size = new Size(230, 118);
            pnlCardTotalOrders.TabIndex = 1;
            // 
            // lblTotalOrdersTitle
            // 
            lblTotalOrdersTitle.AutoSize = true;
            lblTotalOrdersTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTotalOrdersTitle.ForeColor = Color.FromArgb(107, 114, 128);
            lblTotalOrdersTitle.Location = new Point(18, 18);
            lblTotalOrdersTitle.Name = "lblTotalOrdersTitle";
            lblTotalOrdersTitle.Size = new Size(114, 17);
            lblTotalOrdersTitle.TabIndex = 0;
            lblTotalOrdersTitle.Text = "Tổng số hóa đơn";
            // 
            // lblTotalOrdersValue
            // 
            lblTotalOrdersValue.AutoSize = true;
            lblTotalOrdersValue.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTotalOrdersValue.ForeColor = Color.FromArgb(91, 33, 182);
            lblTotalOrdersValue.Location = new Point(16, 48);
            lblTotalOrdersValue.Name = "lblTotalOrdersValue";
            lblTotalOrdersValue.Size = new Size(34, 41);
            lblTotalOrdersValue.TabIndex = 1;
            lblTotalOrdersValue.Text = "0";
            // 
            // picCardTotalOrders
            // 
            picCardTotalOrders.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            picCardTotalOrders.BackColor = Color.FromArgb(243, 238, 255);
            picCardTotalOrders.Location = new Point(172, 16);
            picCardTotalOrders.Name = "picCardTotalOrders";
            picCardTotalOrders.Size = new Size(40, 40);
            picCardTotalOrders.SizeMode = PictureBoxSizeMode.CenterImage;
            picCardTotalOrders.TabIndex = 2;
            picCardTotalOrders.TabStop = false;
            // 
            // pnlCardTodayRevenue
            // 
            pnlCardTodayRevenue.BackColor = Color.White;
            pnlCardTodayRevenue.Controls.Add(picCardTodayRevenue);
            pnlCardTodayRevenue.Controls.Add(lblTodayRevenueValue);
            pnlCardTodayRevenue.Controls.Add(lblTodayRevenueTitle);
            pnlCardTodayRevenue.Dock = DockStyle.Fill;
            pnlCardTodayRevenue.Location = new Point(502, 0);
            pnlCardTodayRevenue.Margin = new Padding(6, 0, 12, 12);
            pnlCardTodayRevenue.Name = "pnlCardTodayRevenue";
            pnlCardTodayRevenue.Padding = new Padding(18);
            pnlCardTodayRevenue.Size = new Size(230, 118);
            pnlCardTodayRevenue.TabIndex = 2;
            // 
            // lblTodayRevenueTitle
            // 
            lblTodayRevenueTitle.AutoSize = true;
            lblTodayRevenueTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTodayRevenueTitle.ForeColor = Color.FromArgb(107, 114, 128);
            lblTodayRevenueTitle.Location = new Point(18, 18);
            lblTodayRevenueTitle.Name = "lblTodayRevenueTitle";
            lblTodayRevenueTitle.Size = new Size(134, 17);
            lblTodayRevenueTitle.TabIndex = 0;
            lblTodayRevenueTitle.Text = "Doanh thu hôm nay";
            // 
            // lblTodayRevenueValue
            // 
            lblTodayRevenueValue.AutoSize = true;
            lblTodayRevenueValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTodayRevenueValue.ForeColor = Color.FromArgb(16, 185, 129);
            lblTodayRevenueValue.Location = new Point(16, 50);
            lblTodayRevenueValue.Name = "lblTodayRevenueValue";
            lblTodayRevenueValue.Size = new Size(57, 37);
            lblTodayRevenueValue.TabIndex = 1;
            lblTodayRevenueValue.Text = "0 đ";
            // 
            // picCardTodayRevenue
            // 
            picCardTodayRevenue.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            picCardTodayRevenue.BackColor = Color.FromArgb(209, 250, 229);
            picCardTodayRevenue.Location = new Point(172, 16);
            picCardTodayRevenue.Name = "picCardTodayRevenue";
            picCardTodayRevenue.Size = new Size(40, 40);
            picCardTodayRevenue.SizeMode = PictureBoxSizeMode.CenterImage;
            picCardTodayRevenue.TabIndex = 2;
            picCardTodayRevenue.TabStop = false;
            // 
            // pnlCardTodayOrders
            // 
            pnlCardTodayOrders.BackColor = Color.White;
            pnlCardTodayOrders.Controls.Add(picCardTodayOrders);
            pnlCardTodayOrders.Controls.Add(lblTodayOrdersValue);
            pnlCardTodayOrders.Controls.Add(lblTodayOrdersTitle);
            pnlCardTodayOrders.Dock = DockStyle.Fill;
            pnlCardTodayOrders.Location = new Point(750, 0);
            pnlCardTodayOrders.Margin = new Padding(6, 0, 0, 12);
            pnlCardTodayOrders.Name = "pnlCardTodayOrders";
            pnlCardTodayOrders.Padding = new Padding(18);
            pnlCardTodayOrders.Size = new Size(245, 118);
            pnlCardTodayOrders.TabIndex = 3;
            // 
            // lblTodayOrdersTitle
            // 
            lblTodayOrdersTitle.AutoSize = true;
            lblTodayOrdersTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTodayOrdersTitle.ForeColor = Color.FromArgb(107, 114, 128);
            lblTodayOrdersTitle.Location = new Point(18, 18);
            lblTodayOrdersTitle.Name = "lblTodayOrdersTitle";
            lblTodayOrdersTitle.Size = new Size(134, 17);
            lblTodayOrdersTitle.TabIndex = 0;
            lblTodayOrdersTitle.Text = "Số đơn hàng hôm nay";
            // 
            // lblTodayOrdersValue
            // 
            lblTodayOrdersValue.AutoSize = true;
            lblTodayOrdersValue.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTodayOrdersValue.ForeColor = Color.FromArgb(91, 33, 182);
            lblTodayOrdersValue.Location = new Point(16, 48);
            lblTodayOrdersValue.Name = "lblTodayOrdersValue";
            lblTodayOrdersValue.Size = new Size(34, 41);
            lblTodayOrdersValue.TabIndex = 1;
            lblTodayOrdersValue.Text = "0";
            // 
            // picCardTodayOrders
            // 
            picCardTodayOrders.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            picCardTodayOrders.BackColor = Color.FromArgb(243, 238, 255);
            picCardTodayOrders.Location = new Point(187, 16);
            picCardTodayOrders.Name = "picCardTodayOrders";
            picCardTodayOrders.Size = new Size(40, 40);
            picCardTodayOrders.SizeMode = PictureBoxSizeMode.CenterImage;
            picCardTodayOrders.TabIndex = 2;
            picCardTodayOrders.TabStop = false;
            // 
            // tlpMainGrid
            // 
            tlpMainGrid.ColumnCount = 2;
            tlpMainGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tlpMainGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tlpMainGrid.Controls.Add(pnlWeeklyChartCard, 0, 0);
            tlpMainGrid.Controls.Add(pnlRecentOrdersCard, 1, 0);
            tlpMainGrid.Dock = DockStyle.Fill;
            tlpMainGrid.Location = new Point(0, 130);
            tlpMainGrid.Name = "tlpMainGrid";
            tlpMainGrid.RowCount = 1;
            tlpMainGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpMainGrid.Size = new Size(995, 497);
            tlpMainGrid.TabIndex = 1;
            // 
            // pnlWeeklyChartCard
            // 
            pnlWeeklyChartCard.BackColor = Color.White;
            pnlWeeklyChartCard.Controls.Add(btnRefreshDashboard);
            pnlWeeklyChartCard.Controls.Add(pnlChartCanvas);
            pnlWeeklyChartCard.Controls.Add(lblChartSubtitle);
            pnlWeeklyChartCard.Controls.Add(lblChartTitle);
            pnlWeeklyChartCard.Dock = DockStyle.Fill;
            pnlWeeklyChartCard.Location = new Point(0, 8);
            pnlWeeklyChartCard.Margin = new Padding(0, 8, 12, 0);
            pnlWeeklyChartCard.Name = "pnlWeeklyChartCard";
            pnlWeeklyChartCard.Padding = new Padding(20);
            pnlWeeklyChartCard.Size = new Size(535, 489);
            pnlWeeklyChartCard.TabIndex = 0;
            // 
            // btnRefreshDashboard
            // 
            btnRefreshDashboard.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefreshDashboard.BackColor = Color.FromArgb(243, 238, 255);
            btnRefreshDashboard.FlatAppearance.BorderSize = 0;
            btnRefreshDashboard.FlatStyle = FlatStyle.Flat;
            btnRefreshDashboard.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnRefreshDashboard.ForeColor = Color.FromArgb(91, 33, 182);
            btnRefreshDashboard.ImageAlign = ContentAlignment.MiddleLeft;
            btnRefreshDashboard.Location = new Point(423, 20);
            btnRefreshDashboard.Name = "btnRefreshDashboard";
            btnRefreshDashboard.Padding = new Padding(8, 0, 8, 0);
            btnRefreshDashboard.Size = new Size(92, 32);
            btnRefreshDashboard.TabIndex = 3;
            btnRefreshDashboard.Text = " Làm mới";
            btnRefreshDashboard.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnRefreshDashboard.UseVisualStyleBackColor = false;
            btnRefreshDashboard.Click += btnRefreshDashboard_Click;
            // 
            // lblChartTitle
            // 
            lblChartTitle.AutoSize = true;
            lblChartTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblChartTitle.ForeColor = Color.FromArgb(31, 41, 55);
            lblChartTitle.Location = new Point(20, 18);
            lblChartTitle.Name = "lblChartTitle";
            lblChartTitle.Size = new Size(258, 21);
            lblChartTitle.TabIndex = 0;
            lblChartTitle.Text = "Biểu đồ doanh thu theo ngày trong tuần";
            // 
            // lblChartSubtitle
            // 
            lblChartSubtitle.AutoSize = true;
            lblChartSubtitle.Font = new Font("Segoe UI", 8.5F);
            lblChartSubtitle.ForeColor = Color.FromArgb(107, 114, 128);
            lblChartSubtitle.Location = new Point(20, 42);
            lblChartSubtitle.Name = "lblChartSubtitle";
            lblChartSubtitle.Size = new Size(292, 15);
            lblChartSubtitle.TabIndex = 1;
            lblChartSubtitle.Text = "Tổng hợp doanh thu 7 ngày gần nhất trong tuần";
            // 
            // pnlChartCanvas
            // 
            pnlChartCanvas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlChartCanvas.BackColor = Color.FromArgb(252, 250, 247);
            pnlChartCanvas.Location = new Point(20, 72);
            pnlChartCanvas.Name = "pnlChartCanvas";
            pnlChartCanvas.Size = new Size(495, 397);
            pnlChartCanvas.TabIndex = 2;
            pnlChartCanvas.Paint += pnlChartCanvas_Paint;
            pnlChartCanvas.Resize += pnlChartCanvas_Resize;
            // 
            // pnlRecentOrdersCard
            // 
            pnlRecentOrdersCard.BackColor = Color.White;
            pnlRecentOrdersCard.Controls.Add(btnQuickSales);
            pnlRecentOrdersCard.Controls.Add(lblRecentEmptyNote);
            pnlRecentOrdersCard.Controls.Add(dgvRecentOrders);
            pnlRecentOrdersCard.Controls.Add(lblRecentSubtitle);
            pnlRecentOrdersCard.Controls.Add(lblRecentTitle);
            pnlRecentOrdersCard.Dock = DockStyle.Fill;
            pnlRecentOrdersCard.Location = new Point(553, 8);
            pnlRecentOrdersCard.Margin = new Padding(6, 8, 0, 0);
            pnlRecentOrdersCard.Name = "pnlRecentOrdersCard";
            pnlRecentOrdersCard.Padding = new Padding(20);
            pnlRecentOrdersCard.Size = new Size(442, 489);
            pnlRecentOrdersCard.TabIndex = 1;
            // 
            // btnQuickSales
            // 
            btnQuickSales.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnQuickSales.BackColor = Color.FromArgb(167, 139, 250);
            btnQuickSales.FlatAppearance.BorderSize = 0;
            btnQuickSales.FlatStyle = FlatStyle.Flat;
            btnQuickSales.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnQuickSales.ForeColor = Color.White;
            btnQuickSales.ImageAlign = ContentAlignment.MiddleLeft;
            btnQuickSales.Location = new Point(308, 20);
            btnQuickSales.Name = "btnQuickSales";
            btnQuickSales.Padding = new Padding(8, 0, 8, 0);
            btnQuickSales.Size = new Size(114, 32);
            btnQuickSales.TabIndex = 4;
            btnQuickSales.Text = " Bán hàng";
            btnQuickSales.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnQuickSales.UseVisualStyleBackColor = false;
            btnQuickSales.Click += btnQuickSales_Click;
            // 
            // lblRecentTitle
            // 
            lblRecentTitle.AutoSize = true;
            lblRecentTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblRecentTitle.ForeColor = Color.FromArgb(31, 41, 55);
            lblRecentTitle.Location = new Point(20, 18);
            lblRecentTitle.Name = "lblRecentTitle";
            lblRecentTitle.Size = new Size(154, 21);
            lblRecentTitle.TabIndex = 0;
            lblRecentTitle.Text = "5 hóa đơn gần nhất";
            // 
            // lblRecentSubtitle
            // 
            lblRecentSubtitle.AutoSize = true;
            lblRecentSubtitle.Font = new Font("Segoe UI", 8.5F);
            lblRecentSubtitle.ForeColor = Color.FromArgb(107, 114, 128);
            lblRecentSubtitle.Location = new Point(20, 42);
            lblRecentSubtitle.Name = "lblRecentSubtitle";
            lblRecentSubtitle.Size = new Size(218, 15);
            lblRecentSubtitle.TabIndex = 1;
            lblRecentSubtitle.Text = "Danh sách các giao dịch mới nhất từ SQLite";
            // 
            // dgvRecentOrders
            // 
            dgvRecentOrders.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvRecentOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRecentOrders.Columns.AddRange(new DataGridViewColumn[] { colOrderId, colCreatedAt, colPaymentMethod, colTotalAmount });
            dgvRecentOrders.Location = new Point(20, 72);
            dgvRecentOrders.Name = "dgvRecentOrders";
            dgvRecentOrders.Size = new Size(402, 365);
            dgvRecentOrders.TabIndex = 2;
            // 
            // colOrderId
            // 
            colOrderId.FillWeight = 60F;
            colOrderId.HeaderText = "Mã HĐ";
            colOrderId.Name = "colOrderId";
            // 
            // colCreatedAt
            // 
            colCreatedAt.FillWeight = 110F;
            colCreatedAt.HeaderText = "Thời gian";
            colCreatedAt.Name = "colCreatedAt";
            // 
            // colPaymentMethod
            // 
            colPaymentMethod.FillWeight = 85F;
            colPaymentMethod.HeaderText = "Thanh toán";
            colPaymentMethod.Name = "colPaymentMethod";
            // 
            // colTotalAmount
            // 
            colTotalAmount.FillWeight = 90F;
            colTotalAmount.HeaderText = "Tổng tiền";
            colTotalAmount.Name = "colTotalAmount";
            // 
            // lblRecentEmptyNote
            // 
            lblRecentEmptyNote.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblRecentEmptyNote.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);
            lblRecentEmptyNote.ForeColor = Color.FromArgb(107, 114, 128);
            lblRecentEmptyNote.Location = new Point(20, 446);
            lblRecentEmptyNote.Name = "lblRecentEmptyNote";
            lblRecentEmptyNote.Size = new Size(402, 22);
            lblRecentEmptyNote.TabIndex = 3;
            lblRecentEmptyNote.Text = "Chưa có hóa đơn nào trong hệ thống.";
            // 
            // FrmDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 247, 242);
            ClientSize = new Size(995, 627);
            Controls.Add(tlpMainGrid);
            Controls.Add(tlpKpiCards);
            Name = "FrmDashboard";
            Text = "Dashboard - Trang chủ";
            tlpKpiCards.ResumeLayout(false);
            pnlCardTodayOrders.ResumeLayout(false);
            pnlCardTodayOrders.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picCardTodayOrders).EndInit();
            pnlCardTodayRevenue.ResumeLayout(false);
            pnlCardTodayRevenue.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picCardTodayRevenue).EndInit();
            pnlCardTotalOrders.ResumeLayout(false);
            pnlCardTotalOrders.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picCardTotalOrders).EndInit();
            pnlCardTotalProducts.ResumeLayout(false);
            pnlCardTotalProducts.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picCardTotalProducts).EndInit();
            tlpMainGrid.ResumeLayout(false);
            pnlWeeklyChartCard.ResumeLayout(false);
            pnlWeeklyChartCard.PerformLayout();
            pnlRecentOrdersCard.ResumeLayout(false);
            pnlRecentOrdersCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecentOrders).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpKpiCards;
        private Panel pnlCardTotalProducts;
        private Label lblTotalProductsTitle;
        private Label lblTotalProductsValue;
        private PictureBox picCardTotalProducts;
        private Panel pnlCardTotalOrders;
        private Label lblTotalOrdersTitle;
        private Label lblTotalOrdersValue;
        private PictureBox picCardTotalOrders;
        private Panel pnlCardTodayRevenue;
        private Label lblTodayRevenueTitle;
        private Label lblTodayRevenueValue;
        private PictureBox picCardTodayRevenue;
        private Panel pnlCardTodayOrders;
        private Label lblTodayOrdersTitle;
        private Label lblTodayOrdersValue;
        private PictureBox picCardTodayOrders;
        private TableLayoutPanel tlpMainGrid;
        private Panel pnlWeeklyChartCard;
        private Label lblChartTitle;
        private Label lblChartSubtitle;
        private Panel pnlChartCanvas;
        private Panel pnlRecentOrdersCard;
        private Button btnQuickSales;
        private Button btnRefreshDashboard;
        private Label lblRecentTitle;
        private Label lblRecentSubtitle;
        private DataGridView dgvRecentOrders;
        private DataGridViewTextBoxColumn colOrderId;
        private DataGridViewTextBoxColumn colCreatedAt;
        private DataGridViewTextBoxColumn colPaymentMethod;
        private DataGridViewTextBoxColumn colTotalAmount;
        private Label lblRecentEmptyNote;
    }
}
