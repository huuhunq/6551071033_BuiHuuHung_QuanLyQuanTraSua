namespace QuanLyQuanTraSua.Forms
{
    partial class FrmMain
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
            components = new System.ComponentModel.Container();
            pnlSidebar = new Panel();
            pnlSidebarFooter = new Panel();
            lblFooterInfo = new Label();
            pnlNavMenu = new Panel();
            btnNavStatistics = new Button();
            btnNavInvoices = new Button();
            btnNavSales = new Button();
            btnNavEmployees = new Button();
            btnNavProducts = new Button();
            btnNavDashboard = new Button();
            pnlBrand = new Panel();
            lblAppTagline = new Label();
            lblAppName = new Label();
            picLogo = new PictureBox();
            pnlMainContainer = new Panel();
            pnlContent = new Panel();
            pnlTopBar = new Panel();
            lblClock = new Label();
            lblPageSubtitle = new Label();
            lblPageTitle = new Label();
            pnlTopDivider = new Panel();
            tmrClock = new System.Windows.Forms.Timer(components);
            pnlSidebar.SuspendLayout();
            pnlSidebarFooter.SuspendLayout();
            pnlNavMenu.SuspendLayout();
            pnlBrand.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            pnlMainContainer.SuspendLayout();
            pnlTopBar.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(167, 139, 250);
            pnlSidebar.Controls.Add(pnlNavMenu);
            pnlSidebar.Controls.Add(pnlSidebarFooter);
            pnlSidebar.Controls.Add(pnlBrand);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Padding = new Padding(14, 16, 14, 16);
            pnlSidebar.Size = new Size(245, 740);
            pnlSidebar.TabIndex = 0;
            // 
            // pnlBrand
            // 
            pnlBrand.Controls.Add(lblAppTagline);
            pnlBrand.Controls.Add(lblAppName);
            pnlBrand.Controls.Add(picLogo);
            pnlBrand.Dock = DockStyle.Top;
            pnlBrand.Location = new Point(14, 16);
            pnlBrand.Name = "pnlBrand";
            pnlBrand.Size = new Size(217, 88);
            pnlBrand.TabIndex = 0;
            // 
            // picLogo
            // 
            picLogo.Location = new Point(6, 14);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(42, 42);
            picLogo.SizeMode = PictureBoxSizeMode.CenterImage;
            picLogo.TabIndex = 0;
            picLogo.TabStop = false;
            // 
            // lblAppName
            // 
            lblAppName.AutoSize = true;
            lblAppName.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblAppName.ForeColor = Color.White;
            lblAppName.Location = new Point(54, 10);
            lblAppName.Name = "lblAppName";
            lblAppName.Size = new Size(116, 30);
            lblAppName.TabIndex = 1;
            lblAppName.Text = "BoBaFlow";
            // 
            // lblAppTagline
            // 
            lblAppTagline.AutoSize = true;
            lblAppTagline.Font = new Font("Segoe UI", 8.5F);
            lblAppTagline.ForeColor = Color.FromArgb(243, 238, 255);
            lblAppTagline.Location = new Point(56, 40);
            lblAppTagline.Name = "lblAppTagline";
            lblAppTagline.Size = new Size(135, 15);
            lblAppTagline.TabIndex = 2;
            lblAppTagline.Text = "Quản lý quán trà sữa";
            // 
            // pnlNavMenu
            // 
            pnlNavMenu.Controls.Add(btnNavStatistics);
            pnlNavMenu.Controls.Add(btnNavInvoices);
            pnlNavMenu.Controls.Add(btnNavSales);
            pnlNavMenu.Controls.Add(btnNavEmployees);
            pnlNavMenu.Controls.Add(btnNavProducts);
            pnlNavMenu.Controls.Add(btnNavDashboard);
            pnlNavMenu.Dock = DockStyle.Fill;
            pnlNavMenu.Location = new Point(14, 104);
            pnlNavMenu.Name = "pnlNavMenu";
            pnlNavMenu.Padding = new Padding(0, 12, 0, 12);
            pnlNavMenu.Size = new Size(217, 560);
            pnlNavMenu.TabIndex = 1;
            // 
            // btnNavDashboard
            // 
            btnNavDashboard.Dock = DockStyle.Top;
            btnNavDashboard.FlatAppearance.BorderSize = 0;
            btnNavDashboard.FlatStyle = FlatStyle.Flat;
            btnNavDashboard.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnNavDashboard.ForeColor = Color.White;
            btnNavDashboard.ImageAlign = ContentAlignment.MiddleLeft;
            btnNavDashboard.Location = new Point(0, 12);
            btnNavDashboard.Name = "btnNavDashboard";
            btnNavDashboard.Padding = new Padding(14, 0, 10, 0);
            btnNavDashboard.Size = new Size(217, 48);
            btnNavDashboard.TabIndex = 0;
            btnNavDashboard.Text = "  Trang chủ";
            btnNavDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnNavDashboard.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNavDashboard.UseVisualStyleBackColor = true;
            btnNavDashboard.Click += btnNavDashboard_Click;
            // 
            // btnNavProducts
            // 
            btnNavProducts.Dock = DockStyle.Top;
            btnNavProducts.FlatAppearance.BorderSize = 0;
            btnNavProducts.FlatStyle = FlatStyle.Flat;
            btnNavProducts.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnNavProducts.ForeColor = Color.White;
            btnNavProducts.ImageAlign = ContentAlignment.MiddleLeft;
            btnNavProducts.Location = new Point(0, 60);
            btnNavProducts.Name = "btnNavProducts";
            btnNavProducts.Padding = new Padding(14, 0, 10, 0);
            btnNavProducts.Size = new Size(217, 48);
            btnNavProducts.TabIndex = 1;
            btnNavProducts.Text = "  Quản lý sản phẩm";
            btnNavProducts.TextAlign = ContentAlignment.MiddleLeft;
            btnNavProducts.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNavProducts.UseVisualStyleBackColor = true;
            btnNavProducts.Click += btnNavProducts_Click;
            // 
            // btnNavEmployees
            // 
            btnNavEmployees.Dock = DockStyle.Top;
            btnNavEmployees.FlatAppearance.BorderSize = 0;
            btnNavEmployees.FlatStyle = FlatStyle.Flat;
            btnNavEmployees.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnNavEmployees.ForeColor = Color.White;
            btnNavEmployees.ImageAlign = ContentAlignment.MiddleLeft;
            btnNavEmployees.Location = new Point(0, 108);
            btnNavEmployees.Name = "btnNavEmployees";
            btnNavEmployees.Padding = new Padding(14, 0, 10, 0);
            btnNavEmployees.Size = new Size(217, 48);
            btnNavEmployees.TabIndex = 2;
            btnNavEmployees.Text = "  Nhân viên";
            btnNavEmployees.TextAlign = ContentAlignment.MiddleLeft;
            btnNavEmployees.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNavEmployees.UseVisualStyleBackColor = true;
            btnNavEmployees.Click += btnNavEmployees_Click;
            // 
            // btnNavSales
            // 
            btnNavSales.Dock = DockStyle.Top;
            btnNavSales.FlatAppearance.BorderSize = 0;
            btnNavSales.FlatStyle = FlatStyle.Flat;
            btnNavSales.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnNavSales.ForeColor = Color.White;
            btnNavSales.ImageAlign = ContentAlignment.MiddleLeft;
            btnNavSales.Location = new Point(0, 108);
            btnNavSales.Name = "btnNavSales";
            btnNavSales.Padding = new Padding(14, 0, 10, 0);
            btnNavSales.Size = new Size(217, 48);
            btnNavSales.TabIndex = 2;
            btnNavSales.Text = "  Bán hàng";
            btnNavSales.TextAlign = ContentAlignment.MiddleLeft;
            btnNavSales.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNavSales.UseVisualStyleBackColor = true;
            btnNavSales.Click += btnNavSales_Click;
            // 
            // btnNavInvoices
            // 
            btnNavInvoices.Dock = DockStyle.Top;
            btnNavInvoices.FlatAppearance.BorderSize = 0;
            btnNavInvoices.FlatStyle = FlatStyle.Flat;
            btnNavInvoices.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnNavInvoices.ForeColor = Color.White;
            btnNavInvoices.ImageAlign = ContentAlignment.MiddleLeft;
            btnNavInvoices.Location = new Point(0, 156);
            btnNavInvoices.Name = "btnNavInvoices";
            btnNavInvoices.Padding = new Padding(14, 0, 10, 0);
            btnNavInvoices.Size = new Size(217, 48);
            btnNavInvoices.TabIndex = 3;
            btnNavInvoices.Text = "  Hóa đơn";
            btnNavInvoices.TextAlign = ContentAlignment.MiddleLeft;
            btnNavInvoices.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNavInvoices.UseVisualStyleBackColor = true;
            btnNavInvoices.Click += btnNavInvoices_Click;
            // 
            // btnNavStatistics
            // 
            btnNavStatistics.Dock = DockStyle.Top;
            btnNavStatistics.FlatAppearance.BorderSize = 0;
            btnNavStatistics.FlatStyle = FlatStyle.Flat;
            btnNavStatistics.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnNavStatistics.ForeColor = Color.White;
            btnNavStatistics.ImageAlign = ContentAlignment.MiddleLeft;
            btnNavStatistics.Location = new Point(0, 204);
            btnNavStatistics.Name = "btnNavStatistics";
            btnNavStatistics.Padding = new Padding(14, 0, 10, 0);
            btnNavStatistics.Size = new Size(217, 48);
            btnNavStatistics.TabIndex = 4;
            btnNavStatistics.Text = "  Thống kê doanh thu";
            btnNavStatistics.TextAlign = ContentAlignment.MiddleLeft;
            btnNavStatistics.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNavStatistics.UseVisualStyleBackColor = true;
            btnNavStatistics.Click += btnNavStatistics_Click;
            // 
            // pnlSidebarFooter
            // 
            pnlSidebarFooter.Controls.Add(lblFooterInfo);
            pnlSidebarFooter.Dock = DockStyle.Bottom;
            pnlSidebarFooter.Location = new Point(14, 664);
            pnlSidebarFooter.Name = "pnlSidebarFooter";
            pnlSidebarFooter.Size = new Size(217, 60);
            pnlSidebarFooter.TabIndex = 2;
            // 
            // lblFooterInfo
            // 
            lblFooterInfo.Dock = DockStyle.Fill;
            lblFooterInfo.Font = new Font("Segoe UI", 8.5F);
            lblFooterInfo.ForeColor = Color.FromArgb(243, 238, 255);
            lblFooterInfo.Location = new Point(0, 0);
            lblFooterInfo.Name = "lblFooterInfo";
            lblFooterInfo.Size = new Size(217, 60);
            lblFooterInfo.TabIndex = 0;
            lblFooterInfo.Text = "BoBaFlow POS v1.0\r\nC# WinForms • .NET 10";
            lblFooterInfo.TextAlign = ContentAlignment.BottomLeft;
            // 
            // pnlMainContainer
            // 
            pnlMainContainer.BackColor = Color.FromArgb(250, 247, 242);
            pnlMainContainer.Controls.Add(pnlContent);
            pnlMainContainer.Controls.Add(pnlTopDivider);
            pnlMainContainer.Controls.Add(pnlTopBar);
            pnlMainContainer.Dock = DockStyle.Fill;
            pnlMainContainer.Location = new Point(245, 0);
            pnlMainContainer.Name = "pnlMainContainer";
            pnlMainContainer.Size = new Size(1035, 740);
            pnlMainContainer.TabIndex = 1;
            // 
            // pnlTopBar
            // 
            pnlTopBar.BackColor = Color.White;
            pnlTopBar.Controls.Add(lblClock);
            pnlTopBar.Controls.Add(lblPageSubtitle);
            pnlTopBar.Controls.Add(lblPageTitle);
            pnlTopBar.Dock = DockStyle.Top;
            pnlTopBar.Location = new Point(0, 0);
            pnlTopBar.Name = "pnlTopBar";
            pnlTopBar.Padding = new Padding(24, 12, 24, 12);
            pnlTopBar.Size = new Size(1035, 72);
            pnlTopBar.TabIndex = 0;
            // 
            // lblPageTitle
            // 
            lblPageTitle.AutoSize = true;
            lblPageTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblPageTitle.ForeColor = Color.FromArgb(31, 41, 55);
            lblPageTitle.Location = new Point(24, 11);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Size = new Size(107, 28);
            lblPageTitle.TabIndex = 0;
            lblPageTitle.Text = "Trang chủ";
            // 
            // lblPageSubtitle
            // 
            lblPageSubtitle.AutoSize = true;
            lblPageSubtitle.Font = new Font("Segoe UI", 9F);
            lblPageSubtitle.ForeColor = Color.FromArgb(107, 114, 128);
            lblPageSubtitle.Location = new Point(26, 41);
            lblPageSubtitle.Name = "lblPageSubtitle";
            lblPageSubtitle.Size = new Size(259, 15);
            lblPageSubtitle.TabIndex = 1;
            lblPageSubtitle.Text = "Tổng quan hoạt động kinh doanh quán trà sữa";
            // 
            // lblClock
            // 
            lblClock.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblClock.BackColor = Color.FromArgb(243, 238, 255);
            lblClock.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblClock.ForeColor = Color.FromArgb(91, 33, 182);
            lblClock.Location = new Point(820, 19);
            lblClock.Name = "lblClock";
            lblClock.Size = new Size(190, 34);
            lblClock.TabIndex = 2;
            lblClock.Text = "07/12/2026  10:30:00";
            lblClock.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlTopDivider
            // 
            pnlTopDivider.BackColor = Color.FromArgb(232, 226, 217);
            pnlTopDivider.Dock = DockStyle.Top;
            pnlTopDivider.Location = new Point(0, 72);
            pnlTopDivider.Name = "pnlTopDivider";
            pnlTopDivider.Size = new Size(1035, 1);
            pnlTopDivider.TabIndex = 1;
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.FromArgb(250, 247, 242);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(0, 73);
            pnlContent.Name = "pnlContent";
            pnlContent.Padding = new Padding(20);
            pnlContent.Size = new Size(1035, 667);
            pnlContent.TabIndex = 2;
            // 
            // tmrClock
            // 
            tmrClock.Enabled = true;
            tmrClock.Interval = 1000;
            tmrClock.Tick += tmrClock_Tick;
            // 
            // FrmMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1280, 740);
            Controls.Add(pnlMainContainer);
            Controls.Add(pnlSidebar);
            MinimumSize = new Size(1100, 660);
            Name = "FrmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BoBaFlow - Quản lý quán trà sữa";
            Load += FrmMain_Load;
            pnlSidebar.ResumeLayout(false);
            pnlSidebarFooter.ResumeLayout(false);
            pnlNavMenu.ResumeLayout(false);
            pnlBrand.ResumeLayout(false);
            pnlBrand.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            pnlMainContainer.ResumeLayout(false);
            pnlTopBar.ResumeLayout(false);
            pnlTopBar.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSidebar;
        private Panel pnlBrand;
        private PictureBox picLogo;
        private Label lblAppName;
        private Label lblAppTagline;
        private Panel pnlNavMenu;
        private Button btnNavDashboard;
        private Button btnNavProducts;
        private Button btnNavEmployees;
        private Button btnNavSales;
        private Button btnNavInvoices;
        private Button btnNavStatistics;
        private Panel pnlSidebarFooter;
        private Label lblFooterInfo;
        private Panel pnlMainContainer;
        private Panel pnlTopBar;
        private Label lblPageTitle;
        private Label lblPageSubtitle;
        private Label lblClock;
        private Panel pnlTopDivider;
        private Panel pnlContent;
        private System.Windows.Forms.Timer tmrClock;
    }
}
