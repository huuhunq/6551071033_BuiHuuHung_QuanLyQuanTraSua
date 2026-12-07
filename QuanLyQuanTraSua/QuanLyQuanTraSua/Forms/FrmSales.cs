using System;
using System.Drawing;
using System.Windows.Forms;
using QuanLyQuanTraSua.Helpers;

namespace QuanLyQuanTraSua.Forms
{
    /// <summary>
    /// Form 3: Giao diện bán hàng POS (chọn món, quản lý giỏ hàng, tính tiền thừa và thanh toán).
    /// </summary>
    public partial class FrmSales : Form
    {
        private decimal _currentTotalAmount = 0m;

        public FrmSales()
        {
            InitializeComponent();
            if (!UiHelper.IsDesignMode())
            {
                ApplyUiStyles();
            }
        }

        private void ApplyUiStyles()
        {
            UiHelper.StyleCard(pnlMenuCard, 14);
            UiHelper.StyleCard(pnlCartCard, 14);
            UiHelper.ApplyRoundedCorners(pnlMenuFilter, 10);
            UiHelper.ApplyRoundedCorners(flpMenuItems, 10);
            UiHelper.ApplyRoundedCorners(pnlPaymentSummary, 10);

            UiHelper.StyleDataGridView(dgvCart);
            colCartUnitPrice.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colCartQuantity.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colCartSubTotal.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            UiHelper.StyleButton(btnMenuSearch, ThemeColors.PrimaryPurple, Color.White, 8);
            btnMenuSearch.Image = IconHelper.CreateIcon(AppIconType.Search, Color.White, 16);

            UiHelper.StyleButton(btnDecreaseQty, ThemeColors.LavenderSoft, ThemeColors.PrimaryPurpleDeep, 8);
            UiHelper.StyleButton(btnIncreaseQty, ThemeColors.LavenderSoft, ThemeColors.PrimaryPurpleDeep, 8);
            UiHelper.StyleButton(btnRemoveItem, ThemeColors.DangerSoft, Color.FromArgb(220, 38, 38), 8);
            UiHelper.StyleButton(btnClearCart, ThemeColors.CreamBackground, ThemeColors.TextSecondary, 8, ThemeColors.BorderLight);

            UiHelper.StyleButton(btnCheckout, ThemeColors.PrimaryPurple, Color.White, 10);
            btnCheckout.Image = IconHelper.CreateIcon(AppIconType.Check, Color.White, 18);

            UiHelper.StyleButton(btnPrintReceipt, ThemeColors.LavenderSoft, ThemeColors.PrimaryPurpleDeep, 10);
            btnPrintReceipt.Image = IconHelper.CreateIcon(AppIconType.Print, ThemeColors.PrimaryPurpleDeep, 18);
        }

        private void FrmSales_Load(object? sender, EventArgs e)
        {
            if (UiHelper.IsDesignMode()) return;

            cboCategoryFilter.SelectedIndex = 0;
            cboPaymentMethod.SelectedIndex = 0;
            UpdateChangeDisplay();
        }

        private void UpdateChangeDisplay()
        {
            decimal change = nudCustomerPaid.Value - _currentTotalAmount;
            if (change < 0) change = 0;
            lblChangeAmount.Text = $"{change:N0} đ";
        }

        private void nudCustomerPaid_ValueChanged(object? sender, EventArgs e)
        {
            UpdateChangeDisplay();
        }

        private void btnMenuSearch_Click(object? sender, EventArgs e)
        {
            MessageBox.Show(
                "Chức năng tìm kiếm và lọc sản phẩm từ cơ sở dữ liệu SQLite chưa được kết nối.",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void btnDecreaseQty_Click(object? sender, EventArgs e)
        {
            if (dgvCart.Rows.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
        }

        private void btnIncreaseQty_Click(object? sender, EventArgs e)
        {
            if (dgvCart.Rows.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
        }

        private void btnRemoveItem_Click(object? sender, EventArgs e)
        {
            if (dgvCart.Rows.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
        }

        private void btnClearCart_Click(object? sender, EventArgs e)
        {
            dgvCart.Rows.Clear();
            _currentTotalAmount = 0m;
            lblTotalAmount.Text = "0 đ";
            nudCustomerPaid.Value = 0;
            UpdateChangeDisplay();
        }

        private void btnCheckout_Click(object? sender, EventArgs e)
        {
            if (dgvCart.Rows.Count == 0)
            {
                MessageBox.Show(
                    "Giỏ hàng đang trống. Vui lòng chọn sản phẩm trước khi thanh toán.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }
        }

        private void btnPrintReceipt_Click(object? sender, EventArgs e)
        {
            MessageBox.Show(
                "Vui lòng tạo và thanh toán hóa đơn để xem trước hoặc in hóa đơn.",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}
