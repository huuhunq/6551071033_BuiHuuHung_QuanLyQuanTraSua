using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using QuanLyQuanTraSua.Helpers;
using QuanLyQuanTraSua.Models;
using QuanLyQuanTraSua.Services;

namespace QuanLyQuanTraSua.Forms
{
    /// <summary>
    /// Form 2: Quản lý sản phẩm (thêm, sửa, xóa, tìm kiếm, lọc danh mục và đổi trạng thái).
    /// </summary>
    public partial class FrmProducts : Form
    {
        private readonly ProductService _productService = new ProductService();
        private bool _isLoadingData;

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

            cboFilterCategory.SelectedIndexChanged += cboFilterCategory_SelectedIndexChanged;
            txtSearch.KeyDown += txtSearch_KeyDown;
            txtSearch.TextChanged += txtSearch_TextChanged;
            dgvProducts.CellClick += dgvProducts_CellClick;

            LoadCategories();
            LoadProducts();
            ClearInputFields();
        }

        private void LoadCategories()
        {
            try
            {
                _isLoadingData = true;
                List<Category> categories = _productService.GetCategories();

                cboFilterCategory.Items.Clear();
                cboFilterCategory.Items.Add(new Category { CategoryId = 0, CategoryName = "Tất cả danh mục" });
                foreach (Category category in categories)
                {
                    cboFilterCategory.Items.Add(category);
                }
                cboFilterCategory.DisplayMember = nameof(Category.CategoryName);
                cboFilterCategory.SelectedIndex = 0;

                cboCategory.Items.Clear();
                foreach (Category category in categories)
                {
                    cboCategory.Items.Add(category);
                }
                cboCategory.DisplayMember = nameof(Category.CategoryName);
                if (cboCategory.Items.Count > 0)
                {
                    cboCategory.SelectedIndex = 0;
                }

                cboStatus.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể tải danh mục sản phẩm.\nChi tiết: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isLoadingData = false;
            }
        }

        private void LoadProducts(int? selectProductId = null)
        {
            try
            {
                _isLoadingData = true;

                string keyword = txtSearch.Text.Trim();
                int? categoryId = null;
                if (cboFilterCategory.SelectedItem is Category selectedFilter && selectedFilter.CategoryId > 0)
                {
                    categoryId = selectedFilter.CategoryId;
                }

                List<Product> products = _productService.GetProducts(keyword, categoryId);

                dgvProducts.Rows.Clear();
                DataGridViewRow? rowToSelect = null;

                foreach (Product product in products)
                {
                    int rowIndex = dgvProducts.Rows.Add(
                        product.ProductId,
                        product.ProductName,
                        product.CategoryName,
                        $"{product.Price:N0} đ",
                        product.StatusText
                    );

                    DataGridViewRow row = dgvProducts.Rows[rowIndex];
                    row.Tag = product;

                    // Tô màu trạng thái còn hàng / hết hàng
                    row.Cells[colStatus.Index].Style.ForeColor = product.IsAvailable
                        ? ThemeColors.Success
                        : ThemeColors.Danger;
                    row.Cells[colStatus.Index].Style.Font = ThemeColors.FontBold;

                    if (selectProductId.HasValue && product.ProductId == selectProductId.Value)
                    {
                        rowToSelect = row;
                    }
                }

                if (rowToSelect != null)
                {
                    rowToSelect.Selected = true;
                    dgvProducts.CurrentCell = rowToSelect.Cells[0];
                    FillFormFromProduct((Product)rowToSelect.Tag!);
                }
                else
                {
                    dgvProducts.ClearSelection();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể tải danh sách sản phẩm.\nChi tiết: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isLoadingData = false;
            }
        }

        private void FillFormFromProduct(Product product)
        {
            txtProductId.Text = product.ProductId.ToString();
            txtProductName.Text = product.ProductName;
            nudPrice.Value = Math.Min(nudPrice.Maximum, Math.Max(nudPrice.Minimum, product.Price));
            cboStatus.SelectedIndex = product.IsAvailable ? 0 : 1;
            lblFormSubtitle.Text = $"Đang chọn sản phẩm #{product.ProductId} (có thể sửa, xóa hoặc đổi trạng thái)";
            lblFormSubtitle.ForeColor = ThemeColors.PrimaryPurpleDeep;

            for (int i = 0; i < cboCategory.Items.Count; i++)
            {
                if (cboCategory.Items[i] is Category cat && cat.CategoryId == product.CategoryId)
                {
                    cboCategory.SelectedIndex = i;
                    break;
                }
            }
        }

        private Product BuildProductFromInput(int productId = 0)
        {
            int categoryId = (cboCategory.SelectedItem as Category)?.CategoryId ?? 0;
            bool isAvailable = cboStatus.SelectedIndex == 0;

            return new Product
            {
                ProductId = productId,
                ProductName = txtProductName.Text.Trim(),
                CategoryId = categoryId,
                Price = nudPrice.Value,
                IsAvailable = isAvailable
            };
        }

        private bool ValidateProductInput()
        {
            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên sản phẩm.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtProductName.Focus();
                return false;
            }

            if (cboCategory.SelectedItem is not Category)
            {
                MessageBox.Show("Vui lòng chọn danh mục sản phẩm.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboCategory.Focus();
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
            if (cboCategory.Items.Count > 0)
            {
                cboCategory.SelectedIndex = 0;
            }
            nudPrice.Value = 0;
            cboStatus.SelectedIndex = 0;
            lblFormSubtitle.Text = "Nhập thông tin để thêm món mới hoặc chọn từ bảng để sửa";
            lblFormSubtitle.ForeColor = ThemeColors.TextSecondary;
            dgvProducts.ClearSelection();
            txtProductName.Focus();
        }

        private void txtSearch_TextChanged(object? sender, EventArgs e)
        {
            if (_isLoadingData) return;
            LoadProducts();
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateProductInput()) return;

            try
            {
                Product newProduct = BuildProductFromInput();
                int newId = _productService.AddProduct(newProduct);

                MessageBox.Show("Thêm sản phẩm mới thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadProducts(newId);
                ClearInputFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể thêm sản phẩm.\nChi tiết: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtProductId.Text, out int productId) || productId <= 0)
            {
                MessageBox.Show("Vui lòng chọn một sản phẩm trong danh sách để cập nhật.", "Chưa chọn sản phẩm", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateProductInput()) return;

            try
            {
                Product updated = BuildProductFromInput(productId);
                _productService.UpdateProduct(updated);

                MessageBox.Show("Cập nhật sản phẩm thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadProducts(productId);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể cập nhật sản phẩm.\nChi tiết: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtProductId.Text, out int productId) || productId <= 0)
            {
                MessageBox.Show("Vui lòng chọn một sản phẩm trong danh sách để xóa.", "Chưa chọn sản phẩm", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa sản phẩm \"{txtProductName.Text.Trim()}\" không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm != DialogResult.Yes) return;

            try
            {
                _productService.DeleteProduct(productId);
                MessageBox.Show("Xóa sản phẩm thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadProducts();
                ClearInputFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể xóa sản phẩm", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnToggleStatus_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtProductId.Text, out int productId) || productId <= 0)
            {
                MessageBox.Show("Vui lòng chọn một sản phẩm để đổi trạng thái còn hàng / hết hàng.", "Chưa chọn sản phẩm", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                bool isAvailable = _productService.ToggleAvailability(productId);
                string statusText = isAvailable ? "Còn hàng" : "Hết hàng";
                MessageBox.Show($"Đã chuyển trạng thái sản phẩm sang: {statusText}.", "Cập nhật trạng thái", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadProducts(productId);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể đổi trạng thái.\nChi tiết: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClearForm_Click(object? sender, EventArgs e)
        {
            ClearInputFields();
        }

        private void btnSearch_Click(object? sender, EventArgs e)
        {
            LoadProducts();
        }

        private void btnRefresh_Click(object? sender, EventArgs e)
        {
            _isLoadingData = true;
            txtSearch.Clear();
            if (cboFilterCategory.Items.Count > 0)
            {
                cboFilterCategory.SelectedIndex = 0;
            }
            _isLoadingData = false;

            LoadProducts();
            ClearInputFields();
        }

        private void cboFilterCategory_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_isLoadingData) return;
            LoadProducts();
        }

        private void txtSearch_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                LoadProducts();
            }
        }

        private void dgvProducts_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isLoadingData || dgvProducts.CurrentRow == null) return;
            if (dgvProducts.CurrentRow.Tag is Product product)
            {
                FillFormFromProduct(product);
            }
        }

        private void dgvProducts_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (_isLoadingData || e.RowIndex < 0) return;
            if (dgvProducts.Rows[e.RowIndex].Tag is Product product)
            {
                FillFormFromProduct(product);
            }
        }
    }
}
