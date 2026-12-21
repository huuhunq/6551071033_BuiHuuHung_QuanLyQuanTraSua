using System;
using System.Drawing;
using System.Windows.Forms;
using QuanLyQuanTraSua.Helpers;

namespace QuanLyQuanTraSua.Forms
{
    /// <summary>
    /// Form chính của ứng dụng BoBaFlow gồm Sidebar điều hướng bên trái và vùng nội dung bên phải.
    /// </summary>
    public partial class FrmMain : Form
    {
        private Form? _currentChildForm;
        private Button? _activeNavButton;

        public FrmMain()
        {
            InitializeComponent();
            if (!UiHelper.IsDesignMode())
            {
                SetupThemeAndIcons();
            }
        }

        private void SetupThemeAndIcons()
        {
            using Bitmap appBmp = IconHelper.CreateIcon(AppIconType.BobaCup, ThemeColors.PrimaryPurpleDark, 32);
            Icon = Icon.FromHandle(appBmp.GetHicon());

            picLogo.Image = IconHelper.CreateIcon(AppIconType.BobaCup, Color.White, 34);
            UiHelper.ApplyRoundedCorners(lblClock, 10);
            lblFooterInfo.Text = "BoBaFlow POS • v1.0\r\nQuản lý quán trà sữa";

            pnlBrand.Paint += (s, e) =>
            {
                using Pen dividerPen = new Pen(Color.FromArgb(90, 255, 255, 255), 1f);
                e.Graphics.DrawLine(dividerPen, 6, pnlBrand.Height - 2, pnlBrand.Width - 6, pnlBrand.Height - 2);
            };

            // Áp dụng bo góc và hiệu ứng cho 5 nút Sidebar
            ConfigureNavButton(btnNavDashboard, AppIconType.Home);
            ConfigureNavButton(btnNavProducts, AppIconType.Products);
            ConfigureNavButton(btnNavEmployees, AppIconType.Employees);
            ConfigureNavButton(btnNavSales, AppIconType.SalesCart);
            ConfigureNavButton(btnNavInvoices, AppIconType.Invoices);
            ConfigureNavButton(btnNavStatistics, AppIconType.Statistics);
        }

        private void ConfigureNavButton(Button button, AppIconType iconType)
        {
            button.Tag = iconType;
            button.Cursor = Cursors.Hand;
            button.Image = IconHelper.CreateIcon(iconType, Color.White, 20);
            UiHelper.ApplyRoundedCorners(button, 10);

            button.MouseEnter += (s, e) =>
            {
                if (button != _activeNavButton)
                {
                    button.BackColor = ThemeColors.PrimaryPurpleHover;
                }
            };

            button.MouseLeave += (s, e) =>
            {
                if (button != _activeNavButton)
                {
                    button.BackColor = ThemeColors.PrimaryPurple;
                }
            };
        }

        private void FrmMain_Load(object? sender, EventArgs e)
        {
            if (UiHelper.IsDesignMode()) return;

            UpdateClockText();
            OpenDashboard();
        }

        private void tmrClock_Tick(object? sender, EventArgs e)
        {
            UpdateClockText();
        }

        private void UpdateClockText()
        {
            lblClock.Text = DateTime.Now.ToString("dd/MM/yyyy  HH:mm:ss");
        }

        private void SetActiveNavButton(Button activeButton)
        {
            Button[] navButtons =
            {
                btnNavDashboard,
                btnNavProducts,
                btnNavEmployees,
                btnNavSales,
                btnNavInvoices,
                btnNavStatistics
            };

            foreach (Button btn in navButtons)
            {
                btn.BackColor = ThemeColors.PrimaryPurple;
                btn.ForeColor = Color.White;
                if (btn.Tag is AppIconType iconType)
                {
                    btn.Image?.Dispose();
                    btn.Image = IconHelper.CreateIcon(iconType, Color.White, 20);
                }
            }

            _activeNavButton = activeButton;
            activeButton.BackColor = Color.White;
            activeButton.ForeColor = ThemeColors.PrimaryPurpleDeep;
            if (activeButton.Tag is AppIconType activeIcon)
            {
                activeButton.Image?.Dispose();
                activeButton.Image = IconHelper.CreateIcon(activeIcon, ThemeColors.PrimaryPurpleDeep, 20);
            }
        }

        private void LoadChildForm(Form childForm, string title, string subtitle, Button navButton)
        {
            if (_currentChildForm != null)
            {
                _currentChildForm.Close();
                _currentChildForm.Dispose();
                _currentChildForm = null;
            }

            SetActiveNavButton(navButton);
            lblPageTitle.Text = title;
            lblPageSubtitle.Text = subtitle;

            _currentChildForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            pnlContent.Controls.Clear();
            pnlContent.Controls.Add(childForm);
            childForm.Show();
        }

        private void OpenDashboard()
        {
            LoadChildForm(
                new FrmDashboard(),
                "Trang chủ",
                "Tổng quan số lượng sản phẩm, đơn hàng và doanh thu trong tuần",
                btnNavDashboard
            );
        }

        public void NavigateToSales()
        {
            btnNavSales_Click(this, EventArgs.Empty);
        }

        public void NavigateToInvoices(int tabIndex = 0)
        {
            if (tabIndex == 1)
                btnNavStatistics_Click(this, EventArgs.Empty);
            else
                btnNavInvoices_Click(this, EventArgs.Empty);
        }

        private void btnNavDashboard_Click(object? sender, EventArgs e)
        {
            OpenDashboard();
        }

        private void btnNavProducts_Click(object? sender, EventArgs e)
        {
            LoadChildForm(
                new FrmProducts(),
                "Quản lý sản phẩm",
                "Thêm, sửa, xóa, lọc danh mục và cập nhật trạng thái món",
                btnNavProducts
            );
        }

        private void btnNavEmployees_Click(object? sender, EventArgs e)
        {
            LoadChildForm(
                new FrmEmployees(),
                "Quản lý nhân viên",
                "Thêm, sửa, xóa và phân công nhân viên bán hàng",
                btnNavEmployees
            );
        }

        private void btnNavSales_Click(object? sender, EventArgs e)
        {
            LoadChildForm(
                new FrmSales(),
                "Bán hàng (POS)",
                "Chọn món vào giỏ hàng, tính tiền tự động và thanh toán hóa đơn",
                btnNavSales
            );
        }

        private void btnNavInvoices_Click(object? sender, EventArgs e)
        {
            LoadChildForm(
                new FrmInvoices(initialTabIndex: 0),
                "Quản lý hóa đơn",
                "Tra cứu lịch sử hóa đơn theo mã hoặc ngày và xem chi tiết món",
                btnNavInvoices
            );
        }

        private void btnNavStatistics_Click(object? sender, EventArgs e)
        {
            LoadChildForm(
                new FrmInvoices(initialTabIndex: 1),
                "Thống kê doanh thu",
                "Theo dõi doanh thu hôm nay, tháng này và sản phẩm bán chạy",
                btnNavStatistics
            );
        }
    }
}
