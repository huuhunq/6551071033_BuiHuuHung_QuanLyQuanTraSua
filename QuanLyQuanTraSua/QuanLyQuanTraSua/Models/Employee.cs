namespace QuanLyQuanTraSua.Models
{
    /// <summary>
    /// Đại diện cho nhân viên quán trà sữa trong bảng Employees.
    /// </summary>
    public class Employee
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Role { get; set; } = "Thu ngân";
        public bool IsActive { get; set; } = true;

        public string StatusText => IsActive ? "Đang làm" : "Nghỉ việc";
        public string DisplayLabel => $"{EmployeeName} ({Role})";

        public override string ToString() => DisplayLabel;
    }
}
