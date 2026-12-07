using System;
using System.Drawing;
using System.Windows.Forms;
using QuanLyQuanTraSua.Helpers;

namespace QuanLyQuanTraSua.Forms
{
    /// <summary>
    /// Form 2: Quản lý sản phẩm (thêm, sửa, xóa, tìm kiếm, lọc danh mục và đổi trạng thái).
    /// </summary>
    public partial class FrmProducts : Form
    {
        public FrmProducts()
        {
            InitializeComponent();
            if (!UiHelper.IsDesignMode())
            {
                ApplyUiStyles();
            }
        }

        private void ApplyUiStyles()
        {
            UiHelper.StyleCard(pnlProductListCard, 14);
            UiHelper.StyleCard(pnlProductFormCard, 14);
            UiHelper.ApplyRoundedCorners(pnlSearchBar, 10);

            UiHelper.StyleDataGridView(dgvProducts);
            colPrice.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            // Tạo kiểu và gắn icon cho các nút thao tác
            UiHelper.StyleButton(btnSearch, ThemeColors.PrimaryPurple, Color.White, 8);
            btnSearch.Image = IconHelper.CreateIcon(AppIconType.Search, Color.White, 16);

            UiHelper.StyleButton(btnRefresh, Color.White, ThemeColors.PrimaryPurpleDeep, 8, ThemeColors.BorderPurple);
            btnRefresh.Image = IconHelper.CreateIcon(AppIconType.Refresh, ThemeColors.PrimaryPurpleDeep, 16);

            UiHelper.StyleButton(btnAdd, ThemeColors.PrimaryPurple, Color.White, 10);
            btnAdd.Image = IconHelper.CreateIcon(AppIconType.Add, Color.White, 18);

            UiHelper.StyleButton(btnUpdate, ThemeColors.LavenderSoft, ThemeColors.PrimaryPurpleDeep, 10);
            btnUpdate.Image = IconHelper.CreateIcon(AppIconType.Edit, ThemeColors.PrimaryPurpleDeep, 18);

            UiHelper.StyleButton(btnDelete, ThemeColors.DangerSoft, Color.FromArgb(220, 38, 38), 10);
            btnDelete.Image = IconHelper.CreateIcon(AppIconType.Delete, Color.FromArgb(220, 38, 38), 18);

            UiHelper.StyleButton(btnToggleStatus, ThemeColors.WarningSoft, Color.FromArgb(180, 83, 9), 10);
            btnToggleStatus.Image = IconHelper.CreateIcon(AppIconType.Toggle, Color.FromArgb(180, 83, 9), 18);

            UiHelper.StyleButton(btnClearForm, ThemeColors.CreamBackground, ThemeColors.TextPrimary, 10, ThemeColors.BorderLight);
            btnClearForm.Image = IconHelper.CreateIcon(AppIconType.Clear, ThemeColors.TextSecondary, 16);
        }

        private void FrmProducts_Load(object? sender, EventArgs e)
        {
            if (UiHelper.IsDesignMode()) return;

            cboFilterCategory.SelectedIndex = 0;
            cboCategory.SelectedIndex = 0;
            cboStatus.SelectedIndex = 0;
        }

        private bool ValidateProductInput()
        {
            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên sản phẩm.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtProductName.Focus();
                return false;
            }

            if (nudPrice.Value <= 0)
            {
                MessageBox.Show("Giá bán phải lớn hơn 0.", "Giá không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudPrice.Focus();
                return false;
            }

            return true;
        }

        private void ClearInputFields()
        {
            txtProductId.Clear();
            txtProductName.Clear();
            cboCategory.SelectedIndex = 0;
            nudPrice.Value = 0;
            cboStatus.SelectedIndex = 0;
            txtProductName.Focus();
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateProductInput()) return;

            MessageBox.Show(
                "Dữ liệu sản phẩm hợp lệ. Chức năng lưu vào cơ sở dữ liệu SQLite chưa được kết nối.",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProductId.Text))
            {
                MessageBox.Show("Vui lòng chọn một sản phẩm trong danh sách để cập nhật.", "Chưa chọn sản phẩm", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateProductInput()) return;

            MessageBox.Show(
                "Chức năng cập nhật sản phẩm vào cơ sở dữ liệu SQLite chưa được kết nối.",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProductId.Text))
            {
                MessageBox.Show("Vui lòng chọn một sản phẩm trong danh sách để xóa.", "Chưa chọn sản phẩm", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(
                "Chức năng xóa sản phẩm khỏi cơ sở dữ liệu SQLite chưa được kết nối.",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void btnToggleStatus_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProductId.Text))
            {
                MessageBox.Show("Vui lòng chọn một sản phẩm để đổi trạng thái còn hàng / hết hàng.", "Chưa chọn sản phẩm", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(
                "Chức năng đổi trạng thái sản phẩm trong cơ sở dữ liệu SQLite chưa được kết nối.",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void btnClearForm_Click(object? sender, EventArgs e)
        {
            ClearInputFields();
        }

        private void btnSearch_Click(object? sender, EventArgs e)
        {
            MessageBox.Show(
                "Chức năng tìm kiếm và lọc sản phẩm từ cơ sở dữ liệu SQLite chưa được kết nối.",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void btnRefresh_Click(object? sender, EventArgs e)
        {
            txtSearch.Clear();
            cboFilterCategory.SelectedIndex = 0;
            ClearInputFields();
        }

        private void dgvProducts_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null || dgvProducts.CurrentRow.Index < 0) return;
        }
    }
}
