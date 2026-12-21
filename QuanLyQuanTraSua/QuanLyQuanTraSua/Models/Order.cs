using System;

namespace QuanLyQuanTraSua.Models
{
    /// <summary>
    /// Đại diện cho hóa đơn bán hàng trong bảng Orders.
    /// </summary>
    public class Order
    {
        public int OrderId { get; set; }
        public DateTime CreatedAt { get; set; }
        public decimal TotalAmount { get; set; }
        public string PaymentMethod { get; set; } = "Tiền mặt";
        public int? EmployeeId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;

        public string OrderCode => $"HD{OrderId:D4}";
    }
}
