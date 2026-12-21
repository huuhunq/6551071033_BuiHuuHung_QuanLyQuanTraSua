using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using QuanLyQuanTraSua.Data;
using QuanLyQuanTraSua.Models;

namespace QuanLyQuanTraSua.Services
{
    /// <summary>
    /// Xử lý nghiệp vụ CRUD và truy vấn SQLite cho bảng Employees.
    /// </summary>
    public class EmployeeService
    {
        public List<Employee> GetEmployees(string? keyword = null, bool onlyActive = false)
        {
            List<Employee> employees = new List<Employee>();

            using SqliteConnection connection = DatabaseHelper.GetConnection();
            using SqliteCommand command = connection.CreateCommand();

            string sql = @"
                SELECT EmployeeId, EmployeeName, IFNULL(Phone, ''), IFNULL(Role, 'Thu ngân'), IsActive
                FROM Employees
                WHERE 1 = 1";

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                sql += " AND (LOWER(EmployeeName) LIKE LOWER(@Keyword) OR IFNULL(Phone, '') LIKE @Keyword)";
                command.Parameters.AddWithValue("@Keyword", $"%{keyword.Trim()}%");
            }

            if (onlyActive)
            {
                sql += " AND IsActive = 1";
            }

            sql += " ORDER BY EmployeeId DESC;";
            command.CommandText = sql;

            using SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                employees.Add(new Employee
                {
                    EmployeeId = reader.GetInt32(0),
                    EmployeeName = reader.GetString(1),
                    Phone = reader.GetString(2),
                    Role = reader.GetString(3),
                    IsActive = reader.GetInt32(4) == 1
                });
            }

            return employees;
        }

        public int AddEmployee(Employee employee)
        {
            ValidateEmployee(employee);

            using SqliteConnection connection = DatabaseHelper.GetConnection();
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO Employees (EmployeeName, Phone, Role, IsActive)
                VALUES (@EmployeeName, @Phone, @Role, @IsActive);
                SELECT last_insert_rowid();";

            command.Parameters.AddWithValue("@EmployeeName", employee.EmployeeName.Trim());
            command.Parameters.AddWithValue("@Phone", employee.Phone?.Trim() ?? string.Empty);
            command.Parameters.AddWithValue("@Role", string.IsNullOrWhiteSpace(employee.Role) ? "Thu ngân" : employee.Role.Trim());
            command.Parameters.AddWithValue("@IsActive", employee.IsActive ? 1 : 0);

            return Convert.ToInt32(command.ExecuteScalar());
        }

        public void UpdateEmployee(Employee employee)
        {
            if (employee.EmployeeId <= 0)
            {
                throw new ArgumentException("Mã nhân viên không hợp lệ.");
            }
            ValidateEmployee(employee);

            using SqliteConnection connection = DatabaseHelper.GetConnection();
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = @"
                UPDATE Employees
                SET EmployeeName = @EmployeeName,
                    Phone = @Phone,
                    Role = @Role,
                    IsActive = @IsActive
                WHERE EmployeeId = @EmployeeId;";

            command.Parameters.AddWithValue("@EmployeeId", employee.EmployeeId);
            command.Parameters.AddWithValue("@EmployeeName", employee.EmployeeName.Trim());
            command.Parameters.AddWithValue("@Phone", employee.Phone?.Trim() ?? string.Empty);
            command.Parameters.AddWithValue("@Role", string.IsNullOrWhiteSpace(employee.Role) ? "Thu ngân" : employee.Role.Trim());
            command.Parameters.AddWithValue("@IsActive", employee.IsActive ? 1 : 0);

            int affected = command.ExecuteNonQuery();
            if (affected == 0)
            {
                throw new InvalidOperationException("Không tìm thấy nhân viên cần cập nhật.");
            }
        }

        public void DeleteEmployee(int employeeId)
        {
            if (employeeId <= 0)
            {
                throw new ArgumentException("Mã nhân viên không hợp lệ.");
            }

            using SqliteConnection connection = DatabaseHelper.GetConnection();

            using (SqliteCommand checkCmd = connection.CreateCommand())
            {
                checkCmd.CommandText = "SELECT COUNT(*) FROM Orders WHERE EmployeeId = @EmployeeId;";
                checkCmd.Parameters.AddWithValue("@EmployeeId", employeeId);
                long usedCount = Convert.ToInt64(checkCmd.ExecuteScalar());
                if (usedCount > 0)
                {
                    throw new InvalidOperationException(
                        "Nhân viên này đã lập hóa đơn bán hàng nên không thể xóa.\nBạn có thể chuyển trạng thái sang 'Nghỉ việc'."
                    );
                }
            }

            using SqliteCommand deleteCmd = connection.CreateCommand();
            deleteCmd.CommandText = "DELETE FROM Employees WHERE EmployeeId = @EmployeeId;";
            deleteCmd.Parameters.AddWithValue("@EmployeeId", employeeId);

            int affected = deleteCmd.ExecuteNonQuery();
            if (affected == 0)
            {
                throw new InvalidOperationException("Không tìm thấy nhân viên để xóa.");
            }
        }

        public bool ToggleActive(int employeeId)
        {
            if (employeeId <= 0)
            {
                throw new ArgumentException("Mã nhân viên không hợp lệ.");
            }

            using SqliteConnection connection = DatabaseHelper.GetConnection();
            using SqliteCommand cmd = connection.CreateCommand();
            cmd.CommandText = @"
                UPDATE Employees
                SET IsActive = CASE WHEN IsActive = 1 THEN 0 ELSE 1 END
                WHERE EmployeeId = @EmployeeId;
                SELECT IsActive FROM Employees WHERE EmployeeId = @EmployeeId;";
            cmd.Parameters.AddWithValue("@EmployeeId", employeeId);

            object? result = cmd.ExecuteScalar();
            if (result == null)
            {
                throw new InvalidOperationException("Không tìm thấy nhân viên.");
            }

            return Convert.ToInt32(result) == 1;
        }

        private static void ValidateEmployee(Employee employee)
        {
            if (string.IsNullOrWhiteSpace(employee.EmployeeName))
            {
                throw new ArgumentException("Tên nhân viên không được để trống.");
            }
        }
    }
}
