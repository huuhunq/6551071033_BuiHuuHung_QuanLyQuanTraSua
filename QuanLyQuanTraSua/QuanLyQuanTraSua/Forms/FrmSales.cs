using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QuanLyQuanTraSua.Helpers;
using QuanLyQuanTraSua.Models;
using QuanLyQuanTraSua.Services;

namespace QuanLyQuanTraSua.Forms
{
    /// <summary>
    /// Form 3: Giao diện bán hàng POS (chọn món, quản lý giỏ hàng, chọn nhanh tiền khách đưa, thanh toán Transaction và in hóa đơn).
    /// </summary>
    public partial class FrmSales : Form
    {
        private readonly ProductService _productService = new ProductService();
        private readonly OrderService _orderService = new OrderService();
        private readonly EmployeeService _employeeService = new EmployeeService();
        private readonly List<OrderDetail> _cartItems = new List<OrderDetail>();

        private decimal _currentTotalAmount = 0m;
        private bool _isLoadingData;

        // Lưu hóa đơn gần nhất vừa thanh toán để hỗ trợ xem / in lại
        private Order? _lastSavedOrder;
        private List<OrderDetail> _lastSavedDetails = new List<OrderDetail>();
        private decimal _lastCustomerPaid;
        private decimal _lastChangeAmount;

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

            // Các nút chọn nhanh tiền khách đưa
            UiHelper.StyleButton(btnCashExact, ThemeColors.LavenderSoft, ThemeColors.PrimaryPurpleDeep, 6);
            UiHelper.StyleButton(btnCash50k, Color.White, ThemeColors.TextPrimary, 6, ThemeColors.BorderLight);
            UiHelper.StyleButton(btnCash100k, Color.White, ThemeColors.TextPrimary, 6, ThemeColors.BorderLight);
            UiHelper.StyleButton(btnCash200k, Color.White, ThemeColors.TextPrimary, 6, ThemeColors.BorderLight);
            UiHelper.StyleButton(btnCash500k, Color.White, ThemeColors.TextPrimary, 6, ThemeColors.BorderLight);

            btnCash50k.Tag = 50000m;
            btnCash100k.Tag = 100000m;
            btnCash200k.Tag = 200000m;
            btnCash500k.Tag = 500000m;

            UiHelper.StyleButton(btnCheckout, ThemeColors.PrimaryPurple, Color.White, 10);
            btnCheckout.Image = IconHelper.CreateIcon(AppIconType.Check, Color.White, 18);

            UiHelper.StyleButton(btnPrintReceipt, ThemeColors.LavenderSoft, ThemeColors.PrimaryPurpleDeep, 10);
            btnPrintReceipt.Image = IconHelper.CreateIcon(AppIconType.Print, ThemeColors.PrimaryPurpleDeep, 18);
        }

        private void FrmSales_Load(object? sender, EventArgs e)
        {
            if (UiHelper.IsDesignMode()) return;

            cboCategoryFilter.SelectedIndexChanged += cboCategoryFilter_SelectedIndexChanged;
            txtSearchMenu.KeyDown += txtSearchMenu_KeyDown;
            txtSearchMenu.TextChanged += txtSearchMenu_TextChanged;
            cboPaymentMethod.SelectedIndexChanged += cboPaymentMethod_SelectedIndexChanged;

            LoadCategories();
            LoadActiveEmployees();
            cboPaymentMethod.SelectedIndex = 0;
            LoadMenuProducts();
            UpdateChangeDisplay();
        }

        private void LoadActiveEmployees()
        {
            try
            {
                List<Employee> employees = _employeeService.GetEmployees(onlyActive: true);
                cboSalesEmployee.Items.Clear();
                foreach (Employee emp in employees)
                {
                    cboSalesEmployee.Items.Add(emp);
                }

                cboSalesEmployee.DisplayMember = nameof(Employee.DisplayLabel);
                if (cboSalesEmployee.Items.Count > 0)
                {
                    cboSalesEmployee.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể tải danh sách nhân viên.\nChi tiết: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadCategories()
        {
            try
            {
                _isLoadingData = true;
                List<Category> categories = _productService.GetCategories();

                cboCategoryFilter.Items.Clear();
                cboCategoryFilter.Items.Add(new Category { CategoryId = 0, CategoryName = "Tất cả danh mục" });
                foreach (Category category in categories)
                {
                    cboCategoryFilter.Items.Add(category);
                }
                cboCategoryFilter.DisplayMember = nameof(Category.CategoryName);
                cboCategoryFilter.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể tải danh mục món.\nChi tiết: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isLoadingData = false;
            }
        }

        private void LoadMenuProducts()
        {
            try
            {
                string keyword = txtSearchMenu.Text.Trim();
                int? categoryId = null;
                if (cboCategoryFilter.SelectedItem is Category selectedCat && selectedCat.CategoryId > 0)
                {
                    categoryId = selectedCat.CategoryId;
                }

                List<Product> products = _productService.GetProducts(keyword, categoryId, onlyAvailable: true);

                flpMenuItems.SuspendLayout();
                flpMenuItems.Controls.Clear();

                if (products.Count == 0)
                {
                    lblMenuEmptyHint.Text = "Không có sản phẩm còn hàng phù hợp với tìm kiếm.";
                    flpMenuItems.Controls.Add(lblMenuEmptyHint);
                }
                else
                {
                    foreach (Product product in products)
                    {
                        flpMenuItems.Controls.Add(CreateProductCard(product));
                    }
                }

                flpMenuItems.ResumeLayout();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể tải thực đơn sản phẩm.\nChi tiết: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Panel CreateProductCard(Product product)
        {
            Panel card = new Panel
            {
                Width = 166,
                Height = 122,
                BackColor = Color.White,
                Margin = new Padding(6),
                Padding = new Padding(10),
                Cursor = Cursors.Hand,
                Tag = product
            };
            UiHelper.StyleCard(card, 12, ThemeColors.BorderPurple);

            Label lblCat = new Label
            {
                Text = product.CategoryName,
                AutoSize = true,
                MaximumSize = new Size(144, 20),
                BackColor = ThemeColors.LavenderSoft,
                ForeColor = ThemeColors.PrimaryPurpleDeep,
                Padding = new Padding(6, 2, 6, 2),
                Location = new Point(10, 10),
                Font = new Font("Segoe UI", 7.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            UiHelper.ApplyRoundedCorners(lblCat, 6);

            Label lblName = new Label
            {
                Text = product.ProductName,
                AutoSize = false,
                Width = 146,
                Height = 44,
                Location = new Point(10, 35),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = ThemeColors.TextPrimary,
                Cursor = Cursors.Hand
            };

            Label lblPrice = new Label
            {
                Text = $"{product.Price:N0} đ",
                AutoSize = false,
                Width = 90,
                Height = 24,
                Location = new Point(10, 86),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = ThemeColors.Success,
                TextAlign = ContentAlignment.MiddleLeft,
                Cursor = Cursors.Hand
            };

            Label lblAddHint = new Label
            {
                Text = "+ Thêm",
                AutoSize = false,
                Width = 54,
                Height = 24,
                Location = new Point(102, 86),
                BackColor = ThemeColors.LavenderSoft,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = ThemeColors.PrimaryPurpleDeep,
                Cursor = Cursors.Hand
            };
            UiHelper.ApplyRoundedCorners(lblAddHint, 6);

            card.Controls.Add(lblCat);
            card.Controls.Add(lblName);
            card.Controls.Add(lblPrice);
            card.Controls.Add(lblAddHint);

            void OnCardClick(object? s, EventArgs e) => AddProductToCart(product);
            void OnHoverEnter(object? s, EventArgs e) => card.BackColor = Color.FromArgb(248, 245, 255);
            void OnHoverLeave(object? s, EventArgs e) => card.BackColor = Color.White;

            card.Click += OnCardClick;
            card.MouseEnter += OnHoverEnter;
            card.MouseLeave += OnHoverLeave;

            foreach (Control child in card.Controls)
            {
                child.Click += OnCardClick;
                child.MouseEnter += OnHoverEnter;
                child.MouseLeave += OnHoverLeave;
            }

            return card;
        }

        private void AddProductToCart(Product product)
        {
            OrderDetail? existing = _cartItems.FirstOrDefault(x => x.ProductId == product.ProductId);
            if (existing != null)
            {
                existing.Quantity += 1;
                existing.SubTotal = existing.Quantity * existing.UnitPrice;
            }
            else
            {
                _cartItems.Add(new OrderDetail
                {
                    ProductId = product.ProductId,
                    ProductName = product.ProductName,
                    Quantity = 1,
                    UnitPrice = product.Price,
                    SubTotal = product.Price
                });
            }

            RefreshCartGrid(selectProductId: product.ProductId);
        }

        private void RefreshCartGrid(int? selectProductId = null)
        {
            dgvCart.Rows.Clear();
            _currentTotalAmount = 0m;
            DataGridViewRow? rowToSelect = null;

            foreach (OrderDetail item in _cartItems)
            {
                item.SubTotal = item.Quantity * item.UnitPrice;
                _currentTotalAmount += item.SubTotal;

                int idx = dgvCart.Rows.Add(
                    item.ProductId,
                    item.ProductName,
                    $"{item.UnitPrice:N0} đ",
                    item.Quantity,
                    $"{item.SubTotal:N0} đ"
                );

                DataGridViewRow row = dgvCart.Rows[idx];
                row.Tag = item;

                if (selectProductId.HasValue && item.ProductId == selectProductId.Value)
                {
                    rowToSelect = row;
                }
            }

            if (rowToSelect != null)
            {
                rowToSelect.Selected = true;
                dgvCart.CurrentCell = rowToSelect.Cells[colCartProductName.Index];
            }

            lblTotalAmount.Text = $"{_currentTotalAmount:N0} đ";

            if (cboPaymentMethod.SelectedIndex > 0)
            {
                nudCustomerPaid.Value = Math.Min(nudCustomerPaid.Maximum, _currentTotalAmount);
            }

            UpdateChangeDisplay();
        }

        private OrderDetail? GetSelectedCartItem()
        {
            if (dgvCart.CurrentRow == null) return null;
            return dgvCart.CurrentRow.Tag as OrderDetail;
        }

        private void UpdateChangeDisplay()
        {
            decimal change = nudCustomerPaid.Value - _currentTotalAmount;
            if (change < 0) change = 0;
            lblChangeAmount.Text = $"{change:N0} đ";
        }

        private void ClearCart()
        {
            _cartItems.Clear();
            dgvCart.Rows.Clear();
            _currentTotalAmount = 0m;
            lblTotalAmount.Text = "0 đ";
            nudCustomerPaid.Value = 0;
            UpdateChangeDisplay();
        }

        private void btnCashExact_Click(object? sender, EventArgs e)
        {
            nudCustomerPaid.Value = Math.Min(nudCustomerPaid.Maximum, _currentTotalAmount);
        }

        private void btnCashQuick_Click(object? sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is decimal amount)
            {
                nudCustomerPaid.Value = Math.Min(nudCustomerPaid.Maximum, amount);
            }
        }

        private void nudCustomerPaid_ValueChanged(object? sender, EventArgs e)
        {
            UpdateChangeDisplay();
        }

        private void cboPaymentMethod_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_isLoadingData) return;

            if (cboPaymentMethod.SelectedIndex > 0 && _currentTotalAmount > 0)
            {
                nudCustomerPaid.Value = Math.Min(nudCustomerPaid.Maximum, _currentTotalAmount);
            }
        }

        private void cboCategoryFilter_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_isLoadingData) return;
            LoadMenuProducts();
        }

        private void txtSearchMenu_TextChanged(object? sender, EventArgs e)
        {
            if (_isLoadingData) return;
            LoadMenuProducts();
        }

        private void txtSearchMenu_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                LoadMenuProducts();
            }
        }

        private void btnMenuSearch_Click(object? sender, EventArgs e)
        {
            LoadMenuProducts();
        }

        private void btnDecreaseQty_Click(object? sender, EventArgs e)
        {
            OrderDetail? selected = GetSelectedCartItem();
            if (selected == null)
            {
                MessageBox.Show("Vui lòng chọn một món trong giỏ hàng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (selected.Quantity <= 1)
            {
                MessageBox.Show(
                    "Số lượng bán phải lớn hơn 0.\nNếu muốn loại bỏ món này, vui lòng bấm nút 'Xóa món'.",
                    "Số lượng tối thiểu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            selected.Quantity -= 1;
            RefreshCartGrid(selected.ProductId);
        }

        private void btnIncreaseQty_Click(object? sender, EventArgs e)
        {
            OrderDetail? selected = GetSelectedCartItem();
            if (selected == null)
            {
                MessageBox.Show("Vui lòng chọn một món trong giỏ hàng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            selected.Quantity += 1;
            RefreshCartGrid(selected.ProductId);
        }

        private void btnRemoveItem_Click(object? sender, EventArgs e)
        {
            OrderDetail? selected = GetSelectedCartItem();
            if (selected == null)
            {
                MessageBox.Show("Vui lòng chọn một món trong giỏ hàng để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _cartItems.Remove(selected);
            RefreshCartGrid();
        }

        private void btnClearCart_Click(object? sender, EventArgs e)
        {
            if (_cartItems.Count == 0) return;

            DialogResult confirm = MessageBox.Show(
                "Bạn có chắc muốn xóa toàn bộ món trong giỏ hàng?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm == DialogResult.Yes)
            {
                ClearCart();
            }
        }

        private void btnCheckout_Click(object? sender, EventArgs e)
        {
            if (_cartItems.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống. Vui lòng chọn sản phẩm trước khi thanh toán.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string paymentMethod = cboPaymentMethod.SelectedItem?.ToString() ?? "Tiền mặt";
            decimal customerPaid = nudCustomerPaid.Value;

            if (paymentMethod == "Tiền mặt" && customerPaid < _currentTotalAmount)
            {
                MessageBox.Show(
                    $"Số tiền khách đưa ({customerPaid:N0} đ) nhỏ hơn tổng tiền hóa đơn ({_currentTotalAmount:N0} đ).",
                    "Chưa đủ tiền thanh toán",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                nudCustomerPaid.Focus();
                return;
            }

            if (customerPaid < _currentTotalAmount)
            {
                customerPaid = _currentTotalAmount;
            }

            try
            {
                Employee? selectedEmp = cboSalesEmployee.SelectedItem as Employee;
                if (cboSalesEmployee.Items.Count > 0 && selectedEmp == null)
                {
                    MessageBox.Show("Vui lòng chọn nhân viên bán hàng.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cboSalesEmployee.Focus();
                    return;
                }

                Order newOrder = new Order
                {
                    CreatedAt = DateTime.Now,
                    TotalAmount = _currentTotalAmount,
                    PaymentMethod = paymentMethod,
                    EmployeeId = selectedEmp?.EmployeeId,
                    EmployeeName = selectedEmp?.EmployeeName ?? "Chưa ghi nhận"
                };

                List<OrderDetail> detailsSnapshot = _cartItems.Select(item => new OrderDetail
                {
                    ProductId = item.ProductId,
                    ProductName = item.ProductName,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    SubTotal = item.Quantity * item.UnitPrice
                }).ToList();

                _orderService.CreateOrder(newOrder, detailsSnapshot);

                decimal changeAmount = Math.Max(0m, customerPaid - newOrder.TotalAmount);
                _lastSavedOrder = newOrder;
                _lastSavedDetails = detailsSnapshot;
                _lastCustomerPaid = customerPaid;
                _lastChangeAmount = changeAmount;

                ClearCart();

                DialogResult printChoice = MessageBox.Show(
                    $"Thanh toán thành công!\n\n" +
                    $"Mã hóa đơn: {newOrder.OrderCode}\n" +
                    $"Nhân viên bán: {newOrder.EmployeeName}\n" +
                    $"Thời gian: {newOrder.CreatedAt:dd/MM/yyyy HH:mm:ss}\n" +
                    $"Tổng tiền: {newOrder.TotalAmount:N0} đ\n" +
                    $"Tiền thừa: {changeAmount:N0} đ\n\n" +
                    $"Bạn có muốn xem / in hóa đơn ngay không?",
                    "Thanh toán thành công",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information
                );

                if (printChoice == DialogResult.Yes)
                {
                    ReceiptPrinter.ShowPreview(this, _lastSavedOrder, _lastSavedDetails, _lastCustomerPaid, _lastChangeAmount);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Thanh toán thất bại.\nChi tiết: {ex.Message}", "Lỗi thanh toán", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPrintReceipt_Click(object? sender, EventArgs e)
        {
            if (_lastSavedOrder == null || _lastSavedDetails.Count == 0)
            {
                MessageBox.Show(
                    "Chưa có hóa đơn nào được thanh toán trong phiên này.\nVui lòng thanh toán đơn hàng trước khi xem hoặc in hóa đơn.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            ReceiptPrinter.ShowPreview(this, _lastSavedOrder, _lastSavedDetails, _lastCustomerPaid, _lastChangeAmount);
        }
    }
}
