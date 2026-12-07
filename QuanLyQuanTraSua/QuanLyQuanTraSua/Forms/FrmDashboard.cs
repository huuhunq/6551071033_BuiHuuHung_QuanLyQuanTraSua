using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using QuanLyQuanTraSua.Helpers;

namespace QuanLyQuanTraSua.Forms
{
    /// <summary>
    /// Form 1: Trang chủ (Dashboard) hiển thị các chỉ số tổng quan,
    /// biểu đồ doanh thu trong tuần và danh sách 5 hóa đơn gần nhất.
    /// </summary>
    public partial class FrmDashboard : Form
    {
        private readonly string[] _weekDays = { "T2", "T3", "T4", "T5", "T6", "T7", "CN" };
        private decimal[] _weeklyRevenues = new decimal[7];

        public FrmDashboard()
        {
            InitializeComponent();
            if (!UiHelper.IsDesignMode())
            {
                ApplyUiStyles();
            }
        }

        private void ApplyUiStyles()
        {
            // Bo góc 4 thẻ KPI
            UiHelper.StyleCard(pnlCardTotalProducts, 14);
            UiHelper.StyleCard(pnlCardTotalOrders, 14);
            UiHelper.StyleCard(pnlCardTodayRevenue, 14);
            UiHelper.StyleCard(pnlCardTodayOrders, 14);

            // Bo góc icon nền của KPI
            UiHelper.ApplyRoundedCorners(picCardTotalProducts, 10);
            UiHelper.ApplyRoundedCorners(picCardTotalOrders, 10);
            UiHelper.ApplyRoundedCorners(picCardTodayRevenue, 10);
            UiHelper.ApplyRoundedCorners(picCardTodayOrders, 10);

            picCardTotalProducts.Image = IconHelper.CreateIcon(AppIconType.Products, ThemeColors.PrimaryPurpleDark, 22);
            picCardTotalOrders.Image = IconHelper.CreateIcon(AppIconType.Invoices, ThemeColors.PrimaryPurpleDark, 22);
            picCardTodayRevenue.Image = IconHelper.CreateIcon(AppIconType.Statistics, ThemeColors.Success, 22);
            picCardTodayOrders.Image = IconHelper.CreateIcon(AppIconType.SalesCart, ThemeColors.PrimaryPurpleDark, 22);

            // Bo góc 2 card lớn bên dưới
            UiHelper.StyleCard(pnlWeeklyChartCard, 14);
            UiHelper.StyleCard(pnlRecentOrdersCard, 14);
            UiHelper.ApplyRoundedCorners(pnlChartCanvas, 10);

            // Tạo kiểu DataGridView 5 hóa đơn gần nhất
            UiHelper.StyleDataGridView(dgvRecentOrders);
            colTotalAmount.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        private void pnlChartCanvas_Resize(object? sender, EventArgs e)
        {
            pnlChartCanvas.Invalidate();
        }

        private void pnlChartCanvas_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int left = 48;
            int right = pnlChartCanvas.Width - 24;
            int top = 24;
            int bottom = pnlChartCanvas.Height - 40;

            if (right <= left + 40 || bottom <= top + 40) return;

            using Pen gridPen = new Pen(ThemeColors.BorderLight, 1f) { DashStyle = DashStyle.Dot };
            using Pen axisPen = new Pen(Color.FromArgb(203, 213, 225), 1.4f);
            using SolidBrush labelBrush = new SolidBrush(ThemeColors.TextSecondary);
            using Font labelFont = new Font("Segoe UI", 8.5F);

            // Vẽ các đường lưới ngang
            int gridSteps = 4;
            for (int i = 0; i <= gridSteps; i++)
            {
                int y = bottom - (bottom - top) * i / gridSteps;
                g.DrawLine(i == 0 ? axisPen : gridPen, left, y, right, y);
            }

            // Vẽ trục Y
            g.DrawLine(axisPen, left, top, left, bottom);

            decimal maxVal = 0;
            foreach (decimal val in _weeklyRevenues)
            {
                if (val > maxVal) maxVal = val;
            }

            int count = _weekDays.Length;
            float slotWidth = (float)(right - left) / count;
            float barWidth = Math.Min(36f, slotWidth * 0.52f);

            using SolidBrush barBrush = new SolidBrush(ThemeColors.PrimaryPurple);
            using StringFormat centerFmt = new StringFormat { Alignment = StringAlignment.Center };

            for (int i = 0; i < count; i++)
            {
                float centerX = left + slotWidth * i + slotWidth / 2f;
                g.DrawString(_weekDays[i], labelFont, labelBrush, centerX, bottom + 10, centerFmt);

                if (maxVal > 0 && _weeklyRevenues[i] > 0)
                {
                    float ratio = (float)(_weeklyRevenues[i] / maxVal);
                    float barHeight = Math.Max(4f, (bottom - top) * ratio);
                    RectangleF barRect = new RectangleF(centerX - barWidth / 2f, bottom - barHeight, barWidth, barHeight);
                    using GraphicsPath barPath = UiHelper.CreateRoundedPath(Rectangle.Round(barRect), 6);
                    g.FillPath(barBrush, barPath);
                }
            }

            if (maxVal == 0)
            {
                using Font emptyFont = new Font("Segoe UI", 9.5F, FontStyle.Italic);
                g.DrawString(
                    "Chưa có dữ liệu doanh thu trong tuần",
                    emptyFont,
                    labelBrush,
                    (left + right) / 2f,
                    (top + bottom) / 2f - 10,
                    centerFmt
                );
            }
        }
    }
}
