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
    /// Form quản lý nhân viên (thêm, sửa, xóa, tìm kiếm và đổi trạng thái làm việc).
    /// </summary>
    public partial class FrmEmployees : Form
    {
        private readonly EmployeeService _employeeService = new EmployeeService();
        private bool _isLoadingData;

        public FrmEmployees()
        {
            InitializeComponent();
            if (!UiHelper.IsDesignMode())
            {
                ApplyUiStyles();
            }
        }

        private void ApplyUiStyles()
        {
            UiHelper.StyleCard(pnlEmployeeListCard, 14);
            UiHelper.StyleCard(pnlEmployeeFormCard, 14);
            UiHelper.ApplyRoundedCorners(pnlEmpSearchBar, 10);

            UiHelper.StyleDataGridView(dgvEmployees);

            UiHelper.StyleButton(btnSearchEmployee, ThemeColors.PrimaryPurple, Color.White, 8);
            btnSearchEmployee.Image = IconHelper.CreateIcon(AppIconType.Search, Color.White, 16);

            UiHelper.StyleButton(btnRefreshEmployee, Color.White, ThemeColors.PrimaryPurpleDeep, 8, ThemeColors.BorderPurple);
            btnRefreshEmployee.Image = IconHelper.CreateIcon(AppIconType.Refresh, ThemeColors.PrimaryPurpleDeep, 16);

            UiHelper.StyleButton(btnAddEmployee, ThemeColors.PrimaryPurple, Color.White, 10);
            btnAddEmployee.Image = IconHelper.CreateIcon(AppIconType.Add, Color.White, 18);

            UiHelper.StyleButton(btnUpdateEmployee, ThemeColors.LavenderSoft, ThemeColors.PrimaryPurpleDeep, 10);
            btnUpdateEmployee.Image = IconHelper.CreateIcon(AppIconType.Edit, ThemeColors.PrimaryPurpleDeep, 18);

            UiHelper.StyleButton(btnDeleteEmployee, ThemeColors.DangerSoft, Color.FromArgb(220, 38, 38), 10);
            btnDeleteEmployee.Image = IconHelper.CreateIcon(AppIconType.Delete, Color.FromArgb(220, 38, 38), 18);

            UiHelper.StyleButton(btnToggleEmployeeStatus, ThemeColors.WarningSoft, Color.FromArgb(180, 83, 9), 10);
            btnToggleEmployeeStatus.Image = IconHelper.CreateIcon(AppIconType.Toggle, Color.FromArgb(180, 83, 9), 18);

            UiHelper.StyleButton(btnClearEmployeeForm, ThemeColors.CreamBackground, ThemeColors.TextPrimary, 10, ThemeColors.BorderLight);
            btnClearEmployeeForm.Image = IconHelper.CreateIcon(AppIconType.Clear, ThemeColors.TextSecondary, 16);
        }

        private void FrmEmployees_Load(object? sender, EventArgs e)
        {
            if (UiHelper.IsDesignMode()) return;

            txtSearchEmployee.KeyDown += txtSearchEmployee_KeyDown;
            txtSearchEmployee.TextChanged += txtSearchEmployee_TextChanged;
            dgvEmployees.CellClick += dgvEmployees_CellClick;

            LoadEmployees();
            ClearInputFields();
        }

        private void LoadEmployees(int? selectEmployeeId = null)
        {
            try
            {
                _isLoadingData = true;

                List<Employee> employees = _employeeService.GetEmployees(txtSearchEmployee.Text.Trim());
                dgvEmployees.Rows.Clear();
                DataGridViewRow? rowToSelect = null;

                foreach (Employee emp in employees)
                {
                    int rowIndex = dgvEmployees.Rows.Add(
                        emp.EmployeeId,
                        emp.EmployeeName,
                        emp.Phone,
                        emp.Role,
                        emp.StatusText
                    );

                    DataGridViewRow row = dgvEmployees.Rows[rowIndex];
                    row.Tag = emp;

                    row.Cells[colEmpStatus.Index].Style.ForeColor = emp.IsActive
                        ? ThemeColors.Success
                        : ThemeColors.Danger;
                    row.Cells[colEmpStatus.Index].Style.Font = ThemeColors.FontBold;

                    if (selectEmployeeId.HasValue && emp.EmployeeId == selectEmployeeId.Value)
                    {
                        rowToSelect = row;
                    }
                }

                if (rowToSelect != null)
                {
                    rowToSelect.Selected = true;
                    dgvEmployees.CurrentCell = rowToSelect.Cells[0];
                    FillFormFromEmployee((Employee)rowToSelect.Tag!);
                }
                else
                {
                    dgvEmployees.ClearSelection();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể tải danh sách nhân viên.\nChi tiết: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isLoadingData = false;
            }
        }

        private void FillFormFromEmployee(Employee emp)
        {
            txtEmployeeId.Text = emp.EmployeeId.ToString();
            txtEmployeeName.Text = emp.EmployeeName;
            txtPhone.Text = emp.Phone;
            cboRole.SelectedItem = emp.Role;
            if (cboRole.SelectedIndex < 0 && cboRole.Items.Count > 0)
            {
                cboRole.SelectedIndex = 0;
            }
            cboEmployeeStatus.SelectedIndex = emp.IsActive ? 0 : 1;

            lblEmpFormSubtitle.Text = $"Đang chọn nhân viên #{emp.EmployeeId} (có thể sửa hoặc đổi trạng thái)";
            lblEmpFormSubtitle.ForeColor = ThemeColors.PrimaryPurpleDeep;
        }

        private Employee BuildEmployeeFromInput(int employeeId = 0)
        {
            return new Employee
            {
                EmployeeId = employeeId,
                EmployeeName = txtEmployeeName.Text.Trim(),
                Phone = txtPhone.Text.Trim(),
                Role = cboRole.SelectedItem?.ToString() ?? "Thu ngân",
                IsActive = cboEmployeeStatus.SelectedIndex == 0
            };
        }

        private bool ValidateEmployeeInput()
        {
            if (string.IsNullOrWhiteSpace(txtEmployeeName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên nhân viên.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmployeeName.Focus();
                return false;
            }

            return true;
        }

        private void ClearInputFields()
        {
            txtEmployeeId.Clear();
            txtEmployeeName.Clear();
            txtPhone.Clear();
            if (cboRole.Items.Count > 0) cboRole.SelectedIndex = 0;
            if (cboEmployeeStatus.Items.Count > 0) cboEmployeeStatus.SelectedIndex = 0;

            lblEmpFormSubtitle.Text = "Nhập thông tin nhân viên mới hoặc chọn để sửa";
            lblEmpFormSubtitle.ForeColor = ThemeColors.TextSecondary;
            dgvEmployees.ClearSelection();
            txtEmployeeName.Focus();
        }

        private void btnAddEmployee_Click(object? sender, EventArgs e)
        {
            if (!ValidateEmployeeInput()) return;

            try
            {
                Employee emp = BuildEmployeeFromInput();
                int newId = _employeeService.AddEmployee(emp);

                MessageBox.Show("Thêm nhân viên mới thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadEmployees(newId);
                ClearInputFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể thêm nhân viên.\nChi tiết: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdateEmployee_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtEmployeeId.Text, out int employeeId) || employeeId <= 0)
            {
                MessageBox.Show("Vui lòng chọn một nhân viên trong danh sách để cập nhật.", "Chưa chọn nhân viên", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateEmployeeInput()) return;

            try
            {
                Employee updated = BuildEmployeeFromInput(employeeId);
                _employeeService.UpdateEmployee(updated);

                MessageBox.Show("Cập nhật thông tin nhân viên thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadEmployees(employeeId);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể cập nhật nhân viên.\nChi tiết: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteEmployee_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtEmployeeId.Text, out int employeeId) || employeeId <= 0)
            {
                MessageBox.Show("Vui lòng chọn một nhân viên trong danh sách để xóa.", "Chưa chọn nhân viên", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa nhân viên \"{txtEmployeeName.Text.Trim()}\" không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm != DialogResult.Yes) return;

            try
            {
                _employeeService.DeleteEmployee(employeeId);
                MessageBox.Show("Xóa nhân viên thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadEmployees();
                ClearInputFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể xóa nhân viên", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnToggleEmployeeStatus_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtEmployeeId.Text, out int employeeId) || employeeId <= 0)
            {
                MessageBox.Show("Vui lòng chọn một nhân viên để đổi trạng thái làm việc.", "Chưa chọn nhân viên", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                bool isActive = _employeeService.ToggleActive(employeeId);
                string statusText = isActive ? "Đang làm" : "Nghỉ việc";
                MessageBox.Show($"Đã chuyển trạng thái nhân viên sang: {statusText}.", "Cập nhật trạng thái", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadEmployees(employeeId);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể đổi trạng thái.\nChi tiết: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClearEmployeeForm_Click(object? sender, EventArgs e)
        {
            ClearInputFields();
        }

        private void btnSearchEmployee_Click(object? sender, EventArgs e)
        {
            LoadEmployees();
        }

        private void btnRefreshEmployee_Click(object? sender, EventArgs e)
        {
            _isLoadingData = true;
            txtSearchEmployee.Clear();
            _isLoadingData = false;

            LoadEmployees();
            ClearInputFields();
        }

        private void txtSearchEmployee_TextChanged(object? sender, EventArgs e)
        {
            if (_isLoadingData) return;
            LoadEmployees();
        }

        private void txtSearchEmployee_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                LoadEmployees();
            }
        }

        private void dgvEmployees_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isLoadingData || dgvEmployees.CurrentRow == null) return;
            if (dgvEmployees.CurrentRow.Tag is Employee emp)
            {
                FillFormFromEmployee(emp);
            }
        }

        private void dgvEmployees_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (_isLoadingData || e.RowIndex < 0) return;
            if (dgvEmployees.Rows[e.RowIndex].Tag is Employee emp)
            {
                FillFormFromEmployee(emp);
            }
        }
    }
}
