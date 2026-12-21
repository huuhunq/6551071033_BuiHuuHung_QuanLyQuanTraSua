using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using QuanLyQuanTraSua.Data;

namespace QuanLyQuanTraSua.Services
{
    public class DashboardSummary
    {
        public int TotalProducts { get; set; }
        public int TotalOrders { get; set; }
        public decimal TodayRevenue { get; set; }
        public int TodayOrders { get; set; }
        public decimal MonthRevenue { get; set; }
    }

    public class DailyRevenuePoint
    {
        public DateTime Date { get; set; }
        public string Label { get; set; } = string.Empty;
        public decimal Revenue { get; set; }
    }

    public class TopProductStat
    {
        public string ProductName { get; set; } = string.Empty;
        public int TotalQuantity { get; set; }
        public decimal TotalRevenue { get; set; }
    }

    /// <summary>
    /// Xử lý truy vấn thống kê doanh thu, đơn hàng và sản phẩm bán chạy từ SQLite.
    /// </summary>
    public class StatisticsService
    {
        public DashboardSummary GetSummary()
        {
            DashboardSummary summary = new DashboardSummary();

            DateTime today = DateTime.Today;
            string todayStart = today.ToString("yyyy-MM-dd 00:00:00");
            string todayEnd = today.ToString("yyyy-MM-dd 23:59:59");

            DateTime monthStart = new DateTime(today.Year, today.Month, 1);
            DateTime monthEnd = monthStart.AddMonths(1).AddSeconds(-1);

            using SqliteConnection connection = DatabaseHelper.GetConnection();

            using (SqliteCommand cmd = connection.CreateCommand())
            {
                cmd.CommandText = "SELECT COUNT(*) FROM Products;";
                summary.TotalProducts = Convert.ToInt32(cmd.ExecuteScalar());
            }

            using (SqliteCommand cmd = connection.CreateCommand())
            {
                cmd.CommandText = "SELECT COUNT(*) FROM Orders;";
                summary.TotalOrders = Convert.ToInt32(cmd.ExecuteScalar());
            }

            using (SqliteCommand cmd = connection.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT COUNT(*), IFNULL(SUM(TotalAmount), 0)
                    FROM Orders
                    WHERE CreatedAt >= @Start AND CreatedAt <= @End;";
                cmd.Parameters.AddWithValue("@Start", todayStart);
                cmd.Parameters.AddWithValue("@End", todayEnd);

                using SqliteDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    summary.TodayOrders = reader.GetInt32(0);
                    summary.TodayRevenue = Convert.ToDecimal(reader.GetDouble(1));
                }
            }

            using (SqliteCommand cmd = connection.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT IFNULL(SUM(TotalAmount), 0)
                    FROM Orders
                    WHERE CreatedAt >= @Start AND CreatedAt <= @End;";
                cmd.Parameters.AddWithValue("@Start", monthStart.ToString("yyyy-MM-dd 00:00:00"));
                cmd.Parameters.AddWithValue("@End", monthEnd.ToString("yyyy-MM-dd 23:59:59"));

                summary.MonthRevenue = Convert.ToDecimal(cmd.ExecuteScalar());
            }

            return summary;
        }

        /// <summary>
        /// Lấy doanh thu 7 ngày trong tuần hiện tại (từ Thứ 2 đến Chủ Nhật).
        /// </summary>
        public decimal[] GetWeeklyRevenues(DateTime referenceDate)
        {
            int diffFromMonday = ((int)referenceDate.DayOfWeek - (int)DayOfWeek.Monday + 7) % 7;
            DateTime monday = referenceDate.Date.AddDays(-diffFromMonday);
            DateTime sunday = monday.AddDays(6);

            Dictionary<string, decimal> revenueByDay = GetRevenueByDayMap(monday, sunday);
            decimal[] weekly = new decimal[7];

            for (int i = 0; i < 7; i++)
            {
                string key = monday.AddDays(i).ToString("yyyy-MM-dd");
                weekly[i] = revenueByDay.TryGetValue(key, out decimal val) ? val : 0m;
            }

            return weekly;
        }

        /// <summary>
        /// Lấy doanh thu từng ngày trong N ngày gần nhất (mặc định 7 ngày).
        /// </summary>
        public List<DailyRevenuePoint> GetRecentDailyRevenues(int days = 7)
        {
            DateTime endDate = DateTime.Today;
            DateTime startDate = endDate.AddDays(-(days - 1));
            Dictionary<string, decimal> revenueByDay = GetRevenueByDayMap(startDate, endDate);

            List<DailyRevenuePoint> points = new List<DailyRevenuePoint>();
            for (int i = 0; i < days; i++)
            {
                DateTime day = startDate.AddDays(i);
                string key = day.ToString("yyyy-MM-dd");
                points.Add(new DailyRevenuePoint
                {
                    Date = day,
                    Label = day.ToString("dd/MM"),
                    Revenue = revenueByDay.TryGetValue(key, out decimal val) ? val : 0m
                });
            }

            return points;
        }

        public List<TopProductStat> GetTopSellingProducts(int limit = 10)
        {
            List<TopProductStat> results = new List<TopProductStat>();

            using SqliteConnection connection = DatabaseHelper.GetConnection();
            using SqliteCommand cmd = connection.CreateCommand();
            cmd.CommandText = @"
                SELECT IFNULL(p.ProductName, 'Sản phẩm đã xóa') AS ProductName,
                       SUM(d.Quantity) AS TotalQty,
                       SUM(d.SubTotal) AS TotalRev
                FROM OrderDetails d
                LEFT JOIN Products p ON d.ProductId = p.ProductId
                GROUP BY d.ProductId, p.ProductName
                ORDER BY TotalQty DESC, TotalRev DESC
                LIMIT @Limit;";
            cmd.Parameters.AddWithValue("@Limit", limit);

            using SqliteDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                results.Add(new TopProductStat
                {
                    ProductName = reader.GetString(0),
                    TotalQuantity = reader.GetInt32(1),
                    TotalRevenue = Convert.ToDecimal(reader.GetDouble(2))
                });
            }

            return results;
        }

        private static Dictionary<string, decimal> GetRevenueByDayMap(DateTime startDate, DateTime endDate)
        {
            Dictionary<string, decimal> map = new Dictionary<string, decimal>();

            using SqliteConnection connection = DatabaseHelper.GetConnection();
            using SqliteCommand cmd = connection.CreateCommand();
            cmd.CommandText = @"
                SELECT substr(CreatedAt, 1, 10) AS OrderDay, IFNULL(SUM(TotalAmount), 0)
                FROM Orders
                WHERE CreatedAt >= @Start AND CreatedAt <= @End
                GROUP BY substr(CreatedAt, 1, 10);";
            cmd.Parameters.AddWithValue("@Start", startDate.Date.ToString("yyyy-MM-dd 00:00:00"));
            cmd.Parameters.AddWithValue("@End", endDate.Date.ToString("yyyy-MM-dd 23:59:59"));

            using SqliteDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                string dayKey = reader.GetString(0);
                decimal amount = Convert.ToDecimal(reader.GetDouble(1));
                map[dayKey] = amount;
            }

            return map;
        }
    }
}
