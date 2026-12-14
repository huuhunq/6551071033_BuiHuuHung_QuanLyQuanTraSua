namespace QuanLyQuanTraSua.Models
{
    /// <summary>
    /// Đại diện cho danh mục đồ uống / topping trong bảng Categories.
    /// </summary>
    public class Category
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;

        public override string ToString() => CategoryName;
    }
}
