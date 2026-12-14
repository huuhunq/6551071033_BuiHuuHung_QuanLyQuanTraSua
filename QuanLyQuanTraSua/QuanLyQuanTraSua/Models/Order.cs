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

        public string OrderCode => $"HD{OrderId:D4}";
    }
}
