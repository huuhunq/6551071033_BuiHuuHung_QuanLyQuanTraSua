using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using QuanLyQuanTraSua.Data;
using QuanLyQuanTraSua.Models;

namespace QuanLyQuanTraSua.Services
{
    /// <summary>
    /// Xử lý nghiệp vụ tạo hóa đơn (dùng Transaction) và truy xuất chi tiết hóa đơn từ SQLite.
    /// </summary>
    public class OrderService
    {
        /// <summary>
        /// Lưu hóa đơn và danh sách chi tiết món vào SQLite trong cùng một Transaction.
        /// Trả về OrderId tự động tạo.
        /// </summary>
        public int CreateOrder(Order order, List<OrderDetail> details)
        {
            if (order == null)
            {
                throw new ArgumentNullException(nameof(order));
            }

            if (details == null || details.Count == 0)
            {
                throw new ArgumentException("Giỏ hàng phải có ít nhất 1 sản phẩm.");
            }

            decimal totalAmount = 0m;
            foreach (OrderDetail detail in details)
            {
                if (detail.ProductId <= 0)
                {
                    throw new ArgumentException("Mã sản phẩm trong giỏ hàng không hợp lệ.");
                }

                if (detail.Quantity <= 0)
                {
                    throw new ArgumentException($"Số lượng bán của món \"{detail.ProductName}\" phải lớn hơn 0.");
                }

                if (detail.UnitPrice < 0)
                {
                    throw new ArgumentException($"Đơn giá của món \"{detail.ProductName}\" không hợp lệ.");
                }

                detail.SubTotal = detail.Quantity * detail.UnitPrice;
                totalAmount += detail.SubTotal;
            }

            order.TotalAmount = totalAmount;
            if (order.CreatedAt == default)
            {
                order.CreatedAt = DateTime.Now;
            }

            using SqliteConnection connection = DatabaseHelper.GetConnection();
            using SqliteTransaction transaction = connection.BeginTransaction();

            try
            {
                using (SqliteCommand insertOrderCmd = connection.CreateCommand())
                {
                    insertOrderCmd.Transaction = transaction;
                    insertOrderCmd.CommandText = @"
                        INSERT INTO Orders (CreatedAt, TotalAmount, PaymentMethod, EmployeeId)
                        VALUES (@CreatedAt, @TotalAmount, @PaymentMethod, @EmployeeId);
                        SELECT last_insert_rowid();";

                    insertOrderCmd.Parameters.AddWithValue("@CreatedAt", order.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss"));
                    insertOrderCmd.Parameters.AddWithValue("@TotalAmount", Convert.ToDouble(order.TotalAmount));
                    insertOrderCmd.Parameters.AddWithValue("@PaymentMethod", order.PaymentMethod ?? "Tiền mặt");
                    insertOrderCmd.Parameters.AddWithValue(
                        "@EmployeeId",
                        order.EmployeeId.HasValue && order.EmployeeId.Value > 0 ? order.EmployeeId.Value : DBNull.Value
                    );

                    object? idResult = insertOrderCmd.ExecuteScalar();
                    order.OrderId = Convert.ToInt32(idResult);
                }

                foreach (OrderDetail detail in details)
                {
                    detail.OrderId = order.OrderId;

                    using SqliteCommand insertDetailCmd = connection.CreateCommand();
                    insertDetailCmd.Transaction = transaction;
                    insertDetailCmd.CommandText = @"
                        INSERT INTO OrderDetails (OrderId, ProductId, Quantity, UnitPrice, SubTotal)
                        VALUES (@OrderId, @ProductId, @Quantity, @UnitPrice, @SubTotal);";

                    insertDetailCmd.Parameters.AddWithValue("@OrderId", detail.OrderId);
                    insertDetailCmd.Parameters.AddWithValue("@ProductId", detail.ProductId);
                    insertDetailCmd.Parameters.AddWithValue("@Quantity", detail.Quantity);
                    insertDetailCmd.Parameters.AddWithValue("@UnitPrice", Convert.ToDouble(detail.UnitPrice));
                    insertDetailCmd.Parameters.AddWithValue("@SubTotal", Convert.ToDouble(detail.SubTotal));

                    insertDetailCmd.ExecuteNonQuery();
                }

                transaction.Commit();
                return order.OrderId;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public Order? GetOrderById(int orderId)
        {
            using SqliteConnection connection = DatabaseHelper.GetConnection();
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = @"
                SELECT o.OrderId, o.CreatedAt, o.TotalAmount, IFNULL(o.PaymentMethod, 'Tiền mặt'),
                       o.EmployeeId, IFNULL(e.EmployeeName, 'Chưa ghi nhận')
                FROM Orders o
                LEFT JOIN Employees e ON o.EmployeeId = e.EmployeeId
                WHERE o.OrderId = @OrderId;";
            command.Parameters.AddWithValue("@OrderId", orderId);

            using SqliteDataReader reader = command.ExecuteReader();
            if (!reader.Read()) return null;

            return ReadOrder(reader);
        }

        public List<OrderDetail> GetOrderDetails(int orderId)
        {
            List<OrderDetail> details = new List<OrderDetail>();

            using SqliteConnection connection = DatabaseHelper.GetConnection();
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = @"
                SELECT d.OrderDetailId, d.OrderId, d.ProductId, IFNULL(p.ProductName, 'Sản phẩm đã xóa'),
                       d.Quantity, d.UnitPrice, d.SubTotal
                FROM OrderDetails d
                LEFT JOIN Products p ON d.ProductId = p.ProductId
                WHERE d.OrderId = @OrderId
                ORDER BY d.OrderDetailId ASC;";
            command.Parameters.AddWithValue("@OrderId", orderId);

            using SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                details.Add(new OrderDetail
                {
                    OrderDetailId = reader.GetInt32(0),
                    OrderId = reader.GetInt32(1),
                    ProductId = reader.GetInt32(2),
                    ProductName = reader.GetString(3),
                    Quantity = reader.GetInt32(4),
                    UnitPrice = Convert.ToDecimal(reader.GetDouble(5)),
                    SubTotal = Convert.ToDecimal(reader.GetDouble(6))
                });
            }

            return details;
        }

        /// <summary>
        /// Lấy danh sách hóa đơn có hỗ trợ tìm theo mã hóa đơn (VD: HD0001 hoặc 1) và lọc theo khoảng ngày.
        /// </summary>
        public List<Order> GetOrders(string? searchCodeOrId = null, DateTime? fromDate = null, DateTime? toDate = null)
        {
            List<Order> orders = new List<Order>();

            using SqliteConnection connection = DatabaseHelper.GetConnection();
            using SqliteCommand command = connection.CreateCommand();

            string sql = @"
                SELECT o.OrderId, o.CreatedAt, o.TotalAmount, IFNULL(o.PaymentMethod, 'Tiền mặt'),
                       o.EmployeeId, IFNULL(e.EmployeeName, 'Chưa ghi nhận')
                FROM Orders o
                LEFT JOIN Employees e ON o.EmployeeId = e.EmployeeId
                WHERE 1 = 1";

            if (!string.IsNullOrWhiteSpace(searchCodeOrId))
            {
                string normalized = searchCodeOrId.Trim();
                if (normalized.StartsWith("HD", StringComparison.OrdinalIgnoreCase))
                {
                    normalized = normalized.Substring(2).Trim();
                }

                if (int.TryParse(normalized, out int parsedOrderId) && parsedOrderId > 0)
                {
                    sql += " AND o.OrderId = @OrderId";
                    command.Parameters.AddWithValue("@OrderId", parsedOrderId);
                }
                else
                {
                    sql += " AND 1 = 0";
                }
            }

            if (fromDate.HasValue)
            {
                sql += " AND o.CreatedAt >= @FromDate";
                command.Parameters.AddWithValue("@FromDate", fromDate.Value.Date.ToString("yyyy-MM-dd 00:00:00"));
            }

            if (toDate.HasValue)
            {
                sql += " AND o.CreatedAt <= @ToDate";
                command.Parameters.AddWithValue("@ToDate", toDate.Value.Date.ToString("yyyy-MM-dd 23:59:59"));
            }

            sql += " ORDER BY o.OrderId DESC;";
            command.CommandText = sql;

            using SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                orders.Add(ReadOrder(reader));
            }

            return orders;
        }

        /// <summary>
        /// Lấy N hóa đơn gần nhất (mặc định 5 hóa đơn) để hiển thị trên Dashboard.
        /// </summary>
        public List<Order> GetRecentOrders(int limit = 5)
        {
            List<Order> orders = new List<Order>();

            using SqliteConnection connection = DatabaseHelper.GetConnection();
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = @"
                SELECT o.OrderId, o.CreatedAt, o.TotalAmount, IFNULL(o.PaymentMethod, 'Tiền mặt'),
                       o.EmployeeId, IFNULL(e.EmployeeName, 'Chưa ghi nhận')
                FROM Orders o
                LEFT JOIN Employees e ON o.EmployeeId = e.EmployeeId
                ORDER BY o.OrderId DESC
                LIMIT @Limit;";
            command.Parameters.AddWithValue("@Limit", limit);

            using SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                orders.Add(ReadOrder(reader));
            }

            return orders;
        }

        private static Order ReadOrder(SqliteDataReader reader)
        {
            DateTime.TryParse(reader.GetString(1), out DateTime createdAt);
            return new Order
            {
                OrderId = reader.GetInt32(0),
                CreatedAt = createdAt,
                TotalAmount = Convert.ToDecimal(reader.GetDouble(2)),
                PaymentMethod = reader.GetString(3),
                EmployeeId = reader.IsDBNull(4) ? null : reader.GetInt32(4),
                EmployeeName = reader.GetString(5)
            };
        }
    }
}
