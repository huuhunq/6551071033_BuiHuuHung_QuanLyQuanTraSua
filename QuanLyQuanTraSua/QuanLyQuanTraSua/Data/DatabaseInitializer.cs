using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

namespace QuanLyQuanTraSua.Data
{
    /// <summary>
    /// Tự động khởi tạo bảng và dữ liệu mẫu ban đầu cho SQLite (chỉ chạy nếu bảng chưa có dữ liệu).
    /// </summary>
    public static class DatabaseInitializer
    {
        public static void Initialize()
        {
            using SqliteConnection connection = DatabaseHelper.GetConnection();
            CreateTables(connection);
            SeedCategories(connection);
            SeedProducts(connection);
        }

        private static void CreateTables(SqliteConnection connection)
        {
            string sql = @"
                CREATE TABLE IF NOT EXISTS Categories (
                    CategoryId INTEGER PRIMARY KEY AUTOINCREMENT,
                    CategoryName TEXT NOT NULL
                );

                CREATE TABLE IF NOT EXISTS Products (
                    ProductId INTEGER PRIMARY KEY AUTOINCREMENT,
                    ProductName TEXT NOT NULL,
                    CategoryId INTEGER,
                    Price REAL NOT NULL,
                    IsAvailable INTEGER DEFAULT 1,
                    FOREIGN KEY (CategoryId) REFERENCES Categories(CategoryId)
                );

                CREATE TABLE IF NOT EXISTS Orders (
                    OrderId INTEGER PRIMARY KEY AUTOINCREMENT,
                    CreatedAt TEXT NOT NULL,
                    TotalAmount REAL NOT NULL,
                    PaymentMethod TEXT
                );

                CREATE TABLE IF NOT EXISTS OrderDetails (
                    OrderDetailId INTEGER PRIMARY KEY AUTOINCREMENT,
                    OrderId INTEGER NOT NULL,
                    ProductId INTEGER NOT NULL,
                    Quantity INTEGER NOT NULL,
                    UnitPrice REAL NOT NULL,
                    SubTotal REAL NOT NULL,
                    FOREIGN KEY (OrderId) REFERENCES Orders(OrderId),
                    FOREIGN KEY (ProductId) REFERENCES Products(ProductId)
                );";

            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = sql;
            command.ExecuteNonQuery();
        }

        private static void SeedCategories(SqliteConnection connection)
        {
            using SqliteCommand checkCmd = connection.CreateCommand();
            checkCmd.CommandText = "SELECT COUNT(*) FROM Categories;";
            long count = Convert.ToInt64(checkCmd.ExecuteScalar());
            if (count > 0) return;

            string[] defaultCategories =
            {
                "Trà sữa",
                "Trà trái cây",
                "Trà nguyên chất",
                "Topping"
            };

            using SqliteTransaction transaction = connection.BeginTransaction();
            foreach (string categoryName in defaultCategories)
            {
                using SqliteCommand insertCmd = connection.CreateCommand();
                insertCmd.Transaction = transaction;
                insertCmd.CommandText = "INSERT INTO Categories (CategoryName) VALUES (@CategoryName);";
                insertCmd.Parameters.AddWithValue("@CategoryName", categoryName);
                insertCmd.ExecuteNonQuery();
            }
            transaction.Commit();
        }

        private static void SeedProducts(SqliteConnection connection)
        {
            using SqliteCommand checkCmd = connection.CreateCommand();
            checkCmd.CommandText = "SELECT COUNT(*) FROM Products;";
            long count = Convert.ToInt64(checkCmd.ExecuteScalar());
            if (count > 0) return;

            Dictionary<string, int> categoryIds = new Dictionary<string, int>();
            using (SqliteCommand catCmd = connection.CreateCommand())
            {
                catCmd.CommandText = "SELECT CategoryId, CategoryName FROM Categories;";
                using SqliteDataReader reader = catCmd.ExecuteReader();
                while (reader.Read())
                {
                    categoryIds[reader.GetString(1)] = reader.GetInt32(0);
                }
            }

            (string Name, string Category, decimal Price, int IsAvailable)[] sampleProducts =
            {
                // Trà sữa
                ("Trà sữa trân châu đường đen", "Trà sữa", 35000m, 1),
                ("Trà sữa truyền thống", "Trà sữa", 28000m, 1),
                ("Trà sữa Matcha đậu đỏ", "Trà sữa", 38000m, 1),
                ("Trà sữa Ô Long nướng", "Trà sữa", 34000m, 1),
                ("Trà sữa Khoai môn tươi", "Trà sữa", 36000m, 1),
                ("Trà sữa Socola Bỉ", "Trà sữa", 36000m, 1),
                ("Trà sữa Hạnh nhân", "Trà sữa", 34000m, 1),
                ("Trà sữa Thái xanh", "Trà sữa", 30000m, 1),

                // Trà trái cây
                ("Trà đào cam sả", "Trà trái cây", 35000m, 1),
                ("Trà vải hoa hồng", "Trà trái cây", 36000m, 1),
                ("Trà dâu tằm pha lê", "Trà trái cây", 38000m, 1),
                ("Trà xoài chanh dây", "Trà trái cây", 36000m, 1),
                ("Trà ổi hồng hạt chia", "Trà trái cây", 35000m, 1),
                ("Trà tắc mật ong", "Trà trái cây", 28000m, 1),
                ("Trà mãng cầu xiêm", "Trà trái cây", 40000m, 1),
                ("Trà bưởi hồng mật ong", "Trà trái cây", 39000m, 0),

                // Trà nguyên chất
                ("Hồng trà nguyên chất", "Trà nguyên chất", 22000m, 1),
                ("Lục trà lài", "Trà nguyên chất", 22000m, 1),
                ("Ô Long nguyên chất", "Trà nguyên chất", 25000m, 1),
                ("Trà đen Macchiato", "Trà nguyên chất", 32000m, 1),
                ("Trà xanh hoa nhài", "Trà nguyên chất", 24000m, 1),

                // Topping
                ("Trân châu đen", "Topping", 6000m, 1),
                ("Trân châu trắng giòn", "Topping", 7000m, 1),
                ("Thạch phô mai", "Topping", 8000m, 1),
                ("Kem cheese", "Topping", 10000m, 1),
                ("Pudding trứng", "Topping", 8000m, 1),
                ("Thạch củ năng", "Topping", 7000m, 1),
                ("Nha đam đường phèn", "Topping", 6000m, 1)
            };

            using SqliteTransaction transaction = connection.BeginTransaction();
            foreach (var item in sampleProducts)
            {
                if (!categoryIds.TryGetValue(item.Category, out int categoryId))
                {
                    continue;
                }

                using SqliteCommand insertCmd = connection.CreateCommand();
                insertCmd.Transaction = transaction;
                insertCmd.CommandText = @"
                    INSERT INTO Products (ProductName, CategoryId, Price, IsAvailable)
                    VALUES (@ProductName, @CategoryId, @Price, @IsAvailable);";
                insertCmd.Parameters.AddWithValue("@ProductName", item.Name);
                insertCmd.Parameters.AddWithValue("@CategoryId", categoryId);
                insertCmd.Parameters.AddWithValue("@Price", Convert.ToDouble(item.Price));
                insertCmd.Parameters.AddWithValue("@IsAvailable", item.IsAvailable);
                insertCmd.ExecuteNonQuery();
            }
            transaction.Commit();
        }
    }
}
