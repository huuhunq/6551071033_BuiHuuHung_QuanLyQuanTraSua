using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using QuanLyQuanTraSua.Helpers;
using QuanLyQuanTraSua.Models;
using QuanLyQuanTraSua.Services;

namespace QuanLyQuanTraSua.Forms
{
    /// <summary>
    /// Form 4: Quản lý hóa đơn và thống kê doanh thu.
    /// Giao diện gồm 2 tab: Lịch sử hóa đơn và Thống kê doanh thu.
    /// </summary>
    public partial class FrmInvoices : Form
    {
        private readonly OrderService _orderService = new OrderService();
        private bool _isLoadingOrders;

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
                Load += FrmInvoices_Load;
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

        private void FrmInvoices_Load(object? sender, EventArgs e)
        {
            if (UiHelper.IsDesignMode()) return;

            dtpFromDate.Value = DateTime.Today;
            dtpToDate.Value = DateTime.Today;

            dgvOrders.SelectionChanged += dgvOrders_SelectionChanged;
            dgvOrders.CellClick += dgvOrders_CellClick;
            txtSearchOrderId.KeyDown += txtSearchOrderId_KeyDown;

            LoadOrders();
        }

        private void LoadOrders()
        {
            if (chkFilterDate.Checked && dtpFromDate.Value.Date > dtpToDate.Value.Date)
            {
                MessageBox.Show(
                    "Ngày bắt đầu không được lớn hơn ngày kết thúc.",
                    "Khoảng ngày không hợp lệ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            try
            {
                _isLoadingOrders = true;

                string keyword = txtSearchOrderId.Text.Trim();
                DateTime? fromDate = chkFilterDate.Checked ? dtpFromDate.Value.Date : null;
                DateTime? toDate = chkFilterDate.Checked ? dtpToDate.Value.Date : null;

                List<Order> orders = _orderService.GetOrders(keyword, fromDate, toDate);

                dgvOrders.Rows.Clear();
                foreach (Order order in orders)
                {
                    int idx = dgvOrders.Rows.Add(
                        order.OrderCode,
                        order.CreatedAt.ToString("dd/MM/yyyy HH:mm:ss"),
                        order.PaymentMethod,
                        $"{order.TotalAmount:N0} đ"
                    );
                    dgvOrders.Rows[idx].Tag = order;
                }

                if (dgvOrders.Rows.Count > 0)
                {
                    dgvOrders.Rows[0].Selected = true;
                    dgvOrders.CurrentCell = dgvOrders.Rows[0].Cells[0];
                    if (dgvOrders.Rows[0].Tag is Order firstOrder)
                    {
                        LoadOrderDetail(firstOrder);
                    }
                }
                else
                {
                    ClearOrderDetail();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Không thể tải danh sách hóa đơn.\nChi tiết: {ex.Message}",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                _isLoadingOrders = false;
            }
        }

        private void LoadOrderDetail(Order order)
        {
            try
            {
                lblDetailOrderCode.Text = $"Mã hóa đơn: {order.OrderCode}";
                lblDetailOrderTime.Text = $"Thời gian: {order.CreatedAt:dd/MM/yyyy HH:mm:ss}";
                lblDetailPaymentMethod.Text = $"Thanh toán: {order.PaymentMethod}";
                lblDetailTotalAmount.Text = $"Tổng: {order.TotalAmount:N0} đ";

                List<OrderDetail> details = _orderService.GetOrderDetails(order.OrderId);
                dgvOrderDetails.Rows.Clear();

                foreach (OrderDetail item in details)
                {
                    dgvOrderDetails.Rows.Add(
                        item.ProductName,
                        $"{item.UnitPrice:N0} đ",
                        item.Quantity,
                        $"{item.SubTotal:N0} đ"
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Không thể tải chi tiết hóa đơn.\nChi tiết: {ex.Message}",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void ClearOrderDetail()
        {
            lblDetailOrderCode.Text = "Mã hóa đơn: --";
            lblDetailOrderTime.Text = "Thời gian: --";
            lblDetailPaymentMethod.Text = "Thanh toán: --";
            lblDetailTotalAmount.Text = "Tổng: 0 đ";
            dgvOrderDetails.Rows.Clear();
        }

        private void dgvOrders_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isLoadingOrders || dgvOrders.CurrentRow == null) return;
            if (dgvOrders.CurrentRow.Tag is Order order)
            {
                LoadOrderDetail(order);
            }
        }

        private void dgvOrders_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (_isLoadingOrders || e.RowIndex < 0) return;
            if (dgvOrders.Rows[e.RowIndex].Tag is Order order)
            {
                LoadOrderDetail(order);
            }
        }

        private void txtSearchOrderId_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                LoadOrders();
            }
        }

        private void chkFilterDate_CheckedChanged(object? sender, EventArgs e)
        {
            bool enabled = chkFilterDate.Checked;
            dtpFromDate.Enabled = enabled;
            dtpToDate.Enabled = enabled;
        }

        private void btnFilterOrders_Click(object? sender, EventArgs e)
        {
            LoadOrders();
        }

        private void btnResetOrderFilter_Click(object? sender, EventArgs e)
        {
            txtSearchOrderId.Clear();
            chkFilterDate.Checked = false;
            dtpFromDate.Value = DateTime.Today;
            dtpToDate.Value = DateTime.Today;
            LoadOrders();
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
