namespace QuanLyQuanTraSua.Models
{
    /// <summary>
    /// Đại diện cho sản phẩm (trà sữa, trà trái cây, topping...) trong bảng Products.
    /// </summary>
    public class Product
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public bool IsAvailable { get; set; } = true;

        public string StatusText => IsAvailable ? "Còn hàng" : "Hết hàng";
    }
}
