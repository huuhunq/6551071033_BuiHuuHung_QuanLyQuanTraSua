using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using QuanLyQuanTraSua.Helpers;

namespace QuanLyQuanTraSua.Forms
{
    /// <summary>
    /// Form 4: Quản lý hóa đơn và thống kê doanh thu.
    /// Giao diện gồm 2 tab: Lịch sử hóa đơn và Thống kê doanh thu.
    /// </summary>
    public partial class FrmInvoices : Form
    {
        public FrmInvoices(int initialTabIndex = 0)
        {
            InitializeComponent();
            if (initialTabIndex >= 0 && initialTabIndex < tabMain.TabCount)
            {
                tabMain.SelectedIndex = initialTabIndex;
            }

            if (!UiHelper.IsDesignMode())
            {
                ApplyUiStyles();
            }
        }

        private void ApplyUiStyles()
        {
            // Tab Hóa đơn
            UiHelper.StyleCard(pnlInvoiceFilter, 12);
            UiHelper.StyleCard(pnlOrdersListCard, 14);
            UiHelper.StyleCard(pnlOrderDetailCard, 14);
            UiHelper.ApplyRoundedCorners(pnlOrderMeta, 10);

            UiHelper.StyleButton(btnFilterOrders, ThemeColors.PrimaryPurple, Color.White, 8);
            btnFilterOrders.Image = IconHelper.CreateIcon(AppIconType.Search, Color.White, 16);

            UiHelper.StyleButton(btnResetOrderFilter, ThemeColors.LavenderSoft, ThemeColors.PrimaryPurpleDeep, 8);
            btnResetOrderFilter.Image = IconHelper.CreateIcon(AppIconType.Refresh, ThemeColors.PrimaryPurpleDeep, 16);

            UiHelper.StyleDataGridView(dgvOrders);
            colInvTotalAmount.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            UiHelper.StyleDataGridView(dgvOrderDetails);
            colDetailUnitPrice.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colDetailQuantity.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colDetailSubTotal.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            // Tab Thống kê
            UiHelper.StyleCard(pnlStatTodayRevenue, 14);
            UiHelper.StyleCard(pnlStatMonthRevenue, 14);
            UiHelper.StyleCard(pnlStatTotalOrders, 14);
            UiHelper.StyleCard(pnlStatBestSeller, 14);
            UiHelper.StyleCard(pnlDailyChartCard, 14);
            UiHelper.StyleCard(pnlTopProductsCard, 14);
            UiHelper.ApplyRoundedCorners(pnlDailyChartCanvas, 10);

            UiHelper.StyleDataGridView(dgvTopProducts);
            colTopRank.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colTopQtySold.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colTopRevenue.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        private void chkFilterDate_CheckedChanged(object? sender, EventArgs e)
        {
            bool enabled = chkFilterDate.Checked;
            dtpFromDate.Enabled = enabled;
            dtpToDate.Enabled = enabled;
        }

        private void btnFilterOrders_Click(object? sender, EventArgs e)
        {
            MessageBox.Show(
                "Chức năng tra cứu và lọc hóa đơn chưa có dữ liệu từ cơ sở dữ liệu SQLite.",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void btnResetOrderFilter_Click(object? sender, EventArgs e)
        {
            txtSearchOrderId.Clear();
            chkFilterDate.Checked = false;
            dtpFromDate.Value = DateTime.Today;
            dtpToDate.Value = DateTime.Today;
        }

        private void pnlDailyChartCanvas_Resize(object? sender, EventArgs e)
        {
            pnlDailyChartCanvas.Invalidate();
        }

        private void pnlDailyChartCanvas_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int left = 48;
            int right = pnlDailyChartCanvas.Width - 24;
            int top = 24;
            int bottom = pnlDailyChartCanvas.Height - 38;

            if (right <= left + 40 || bottom <= top + 40) return;

            using Pen gridPen = new Pen(ThemeColors.BorderLight, 1f) { DashStyle = DashStyle.Dot };
            using Pen axisPen = new Pen(Color.FromArgb(203, 213, 225), 1.4f);
            using SolidBrush textBrush = new SolidBrush(ThemeColors.TextSecondary);
            using Font emptyFont = new Font("Segoe UI", 9.5F, FontStyle.Italic);
            using StringFormat centerFmt = new StringFormat { Alignment = StringAlignment.Center };

            for (int i = 0; i <= 4; i++)
            {
                int y = bottom - (bottom - top) * i / 4;
                g.DrawLine(i == 0 ? axisPen : gridPen, left, y, right, y);
            }

            g.DrawLine(axisPen, left, top, left, bottom);
            g.DrawString(
                "Biểu đồ doanh thu theo ngày sẽ hiển thị khi có dữ liệu hóa đơn",
                emptyFont,
                textBrush,
                (left + right) / 2f,
                (top + bottom) / 2f - 10,
                centerFmt
            );
        }
    }
}
