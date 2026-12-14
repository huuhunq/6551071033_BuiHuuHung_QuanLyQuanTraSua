using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using QuanLyQuanTraSua.Data;
using QuanLyQuanTraSua.Models;

namespace QuanLyQuanTraSua.Services
{
    /// <summary>
    /// Xử lý nghiệp vụ và truy vấn SQLite cho danh mục và sản phẩm.
    /// </summary>
    public class ProductService
    {
        public List<Category> GetCategories()
        {
            List<Category> categories = new List<Category>();

            using SqliteConnection connection = DatabaseHelper.GetConnection();
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = @"
                SELECT CategoryId, CategoryName
                FROM Categories
                ORDER BY CategoryId ASC;";

            using SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                categories.Add(new Category
                {
                    CategoryId = reader.GetInt32(0),
                    CategoryName = reader.GetString(1)
                });
            }

            return categories;
        }

        public List<Product> GetProducts(string? keyword = null, int? categoryId = null, bool onlyAvailable = false)
        {
            List<Product> products = new List<Product>();

            using SqliteConnection connection = DatabaseHelper.GetConnection();
            using SqliteCommand command = connection.CreateCommand();

            string sql = @"
                SELECT p.ProductId, p.ProductName, p.CategoryId, IFNULL(c.CategoryName, '') AS CategoryName, p.Price, p.IsAvailable
                FROM Products p
                LEFT JOIN Categories c ON p.CategoryId = c.CategoryId
                WHERE 1 = 1";

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                sql += " AND LOWER(p.ProductName) LIKE LOWER(@Keyword)";
                command.Parameters.AddWithValue("@Keyword", $"%{keyword.Trim()}%");
            }

            if (categoryId.HasValue && categoryId.Value > 0)
            {
                sql += " AND p.CategoryId = @CategoryId";
                command.Parameters.AddWithValue("@CategoryId", categoryId.Value);
            }

            if (onlyAvailable)
            {
                sql += " AND p.IsAvailable = 1";
            }

            sql += " ORDER BY p.ProductId DESC;";
            command.CommandText = sql;

            using SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                products.Add(new Product
                {
                    ProductId = reader.GetInt32(0),
                    ProductName = reader.GetString(1),
                    CategoryId = reader.IsDBNull(2) ? 0 : reader.GetInt32(2),
                    CategoryName = reader.GetString(3),
                    Price = Convert.ToDecimal(reader.GetDouble(4)),
                    IsAvailable = reader.GetInt32(5) == 1
                });
            }

            return products;
        }

        public int AddProduct(Product product)
        {
            ValidateProduct(product);

            using SqliteConnection connection = DatabaseHelper.GetConnection();
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO Products (ProductName, CategoryId, Price, IsAvailable)
                VALUES (@ProductName, @CategoryId, @Price, @IsAvailable);
                SELECT last_insert_rowid();";

            command.Parameters.AddWithValue("@ProductName", product.ProductName.Trim());
            command.Parameters.AddWithValue("@CategoryId", product.CategoryId);
            command.Parameters.AddWithValue("@Price", Convert.ToDouble(product.Price));
            command.Parameters.AddWithValue("@IsAvailable", product.IsAvailable ? 1 : 0);

            object? result = command.ExecuteScalar();
            return Convert.ToInt32(result);
        }

        public void UpdateProduct(Product product)
        {
            if (product.ProductId <= 0)
            {
                throw new ArgumentException("Mã sản phẩm không hợp lệ.");
            }
            ValidateProduct(product);

            using SqliteConnection connection = DatabaseHelper.GetConnection();
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = @"
                UPDATE Products
                SET ProductName = @ProductName,
                    CategoryId = @CategoryId,
                    Price = @Price,
                    IsAvailable = @IsAvailable
                WHERE ProductId = @ProductId;";

            command.Parameters.AddWithValue("@ProductId", product.ProductId);
            command.Parameters.AddWithValue("@ProductName", product.ProductName.Trim());
            command.Parameters.AddWithValue("@CategoryId", product.CategoryId);
            command.Parameters.AddWithValue("@Price", Convert.ToDouble(product.Price));
            command.Parameters.AddWithValue("@IsAvailable", product.IsAvailable ? 1 : 0);

            int affected = command.ExecuteNonQuery();
            if (affected == 0)
            {
                throw new InvalidOperationException("Không tìm thấy sản phẩm cần cập nhật.");
            }
        }

        public void DeleteProduct(int productId)
        {
            if (productId <= 0)
            {
                throw new ArgumentException("Mã sản phẩm không hợp lệ.");
            }

            using SqliteConnection connection = DatabaseHelper.GetConnection();

            // Kiểm tra xem sản phẩm đã từng bán trong OrderDetails chưa để tránh lỗi khóa ngoại
            using (SqliteCommand checkCmd = connection.CreateCommand())
            {
                checkCmd.CommandText = "SELECT COUNT(*) FROM OrderDetails WHERE ProductId = @ProductId;";
                checkCmd.Parameters.AddWithValue("@ProductId", productId);
                long usedCount = Convert.ToInt64(checkCmd.ExecuteScalar());
                if (usedCount > 0)
                {
                    throw new InvalidOperationException(
                        "Sản phẩm này đã tồn tại trong hóa đơn bán hàng nên không thể xóa.\nBạn có thể chuyển trạng thái sang 'Hết hàng'."
                    );
                }
            }

            using SqliteCommand deleteCmd = connection.CreateCommand();
            deleteCmd.CommandText = "DELETE FROM Products WHERE ProductId = @ProductId;";
            deleteCmd.Parameters.AddWithValue("@ProductId", productId);

            int affected = deleteCmd.ExecuteNonQuery();
            if (affected == 0)
            {
                throw new InvalidOperationException("Không tìm thấy sản phẩm để xóa.");
            }
        }

        public bool ToggleAvailability(int productId)
        {
            if (productId <= 0)
            {
                throw new ArgumentException("Mã sản phẩm không hợp lệ.");
            }

            using SqliteConnection connection = DatabaseHelper.GetConnection();
            using SqliteCommand updateCmd = connection.CreateCommand();
            updateCmd.CommandText = @"
                UPDATE Products
                SET IsAvailable = CASE WHEN IsAvailable = 1 THEN 0 ELSE 1 END
                WHERE ProductId = @ProductId;
                SELECT IsAvailable FROM Products WHERE ProductId = @ProductId;";
            updateCmd.Parameters.AddWithValue("@ProductId", productId);

            object? result = updateCmd.ExecuteScalar();
            if (result == null)
            {
                throw new InvalidOperationException("Không tìm thấy sản phẩm.");
            }

            return Convert.ToInt32(result) == 1;
        }

        private static void ValidateProduct(Product product)
        {
            if (string.IsNullOrWhiteSpace(product.ProductName))
            {
                throw new ArgumentException("Tên sản phẩm không được để trống.");
            }

            if (product.CategoryId <= 0)
            {
                throw new ArgumentException("Vui lòng chọn danh mục sản phẩm.");
            }

            if (product.Price <= 0)
            {
                throw new ArgumentException("Giá bán sản phẩm phải lớn hơn 0.");
            }
        }
    }
}
