namespace QuanLyQuanTraSua.Models
{
    /// <summary>
    /// Đại diện cho từng dòng món trong hóa đơn (bảng OrderDetails).
    /// </summary>
    public class OrderDetail
    {
        public int OrderDetailId { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal SubTotal { get; set; }
    }
}
