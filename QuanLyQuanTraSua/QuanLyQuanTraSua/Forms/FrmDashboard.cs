using System;
using System.Collections.Generic;
using System.Windows.Forms;
using QuanLyQuanTraSua.Helpers;
using QuanLyQuanTraSua.Models;
using QuanLyQuanTraSua.Services;

namespace QuanLyQuanTraSua.Forms
{
    /// <summary>
    /// Form 1: Trang chủ (Dashboard) hiển thị các chỉ số tổng quan,
    /// biểu đồ doanh thu trong tuần và danh sách 5 hóa đơn gần nhất.
    /// </summary>
    public partial class FrmDashboard : Form
    {
        private readonly StatisticsService _statisticsService = new StatisticsService();
        private readonly OrderService _orderService = new OrderService();

        private readonly string[] _weekDays = { "T2", "T3", "T4", "T5", "T6", "T7", "CN" };
        private decimal[] _weeklyRevenues = new decimal[7];

        public FrmDashboard()
        {
            InitializeComponent();
            if (!UiHelper.IsDesignMode())
            {
                ApplyUiStyles();
                Load += FrmDashboard_Load;
            }
        }

        private void ApplyUiStyles()
        {
            UiHelper.StyleCard(pnlCardTotalProducts, 14);
            UiHelper.StyleCard(pnlCardTotalOrders, 14);
            UiHelper.StyleCard(pnlCardTodayRevenue, 14);
            UiHelper.StyleCard(pnlCardTodayOrders, 14);

            UiHelper.ApplyRoundedCorners(picCardTotalProducts, 10);
            UiHelper.ApplyRoundedCorners(picCardTotalOrders, 10);
            UiHelper.ApplyRoundedCorners(picCardTodayRevenue, 10);
            UiHelper.ApplyRoundedCorners(picCardTodayOrders, 10);

            picCardTotalProducts.Image = IconHelper.CreateIcon(AppIconType.Products, ThemeColors.PrimaryPurpleDark, 22);
            picCardTotalOrders.Image = IconHelper.CreateIcon(AppIconType.Invoices, ThemeColors.PrimaryPurpleDark, 22);
            picCardTodayRevenue.Image = IconHelper.CreateIcon(AppIconType.Statistics, ThemeColors.Success, 22);
            picCardTodayOrders.Image = IconHelper.CreateIcon(AppIconType.SalesCart, ThemeColors.PrimaryPurpleDark, 22);

            UiHelper.StyleCard(pnlWeeklyChartCard, 14);
            UiHelper.StyleCard(pnlRecentOrdersCard, 14);
            UiHelper.ApplyRoundedCorners(pnlChartCanvas, 10);

            UiHelper.StyleDataGridView(dgvRecentOrders);
            colTotalAmount.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        private void FrmDashboard_Load(object? sender, EventArgs e)
        {
            if (UiHelper.IsDesignMode()) return;
            LoadDashboardData();
        }

        public void LoadDashboardData()
        {
            try
            {
                DashboardSummary summary = _statisticsService.GetSummary();
                lblTotalProductsValue.Text = summary.TotalProducts.ToString("N0");
                lblTotalOrdersValue.Text = summary.TotalOrders.ToString("N0");
                lblTodayRevenueValue.Text = $"{summary.TodayRevenue:N0} đ";
                lblTodayOrdersValue.Text = summary.TodayOrders.ToString("N0");

                _weeklyRevenues = _statisticsService.GetWeeklyRevenues(DateTime.Today);
                pnlChartCanvas.Invalidate();

                List<Order> recentOrders = _orderService.GetRecentOrders(5);
                dgvRecentOrders.Rows.Clear();
                foreach (Order order in recentOrders)
                {
                    dgvRecentOrders.Rows.Add(
                        order.OrderCode,
                        order.CreatedAt.ToString("dd/MM/yyyy HH:mm"),
                        order.PaymentMethod,
                        $"{order.TotalAmount:N0} đ"
                    );
                }

                lblRecentEmptyNote.Visible = recentOrders.Count == 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Không thể tải dữ liệu Dashboard.\nChi tiết: {ex.Message}",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void pnlChartCanvas_Resize(object? sender, EventArgs e)
        {
            pnlChartCanvas.Invalidate();
        }

        private void pnlChartCanvas_Paint(object? sender, PaintEventArgs e)
        {
            UiHelper.DrawBarChart(
                e.Graphics,
                pnlChartCanvas.ClientSize,
                _weekDays,
                _weeklyRevenues,
                "Chưa có dữ liệu doanh thu trong tuần"
            );
        }
    }
}
