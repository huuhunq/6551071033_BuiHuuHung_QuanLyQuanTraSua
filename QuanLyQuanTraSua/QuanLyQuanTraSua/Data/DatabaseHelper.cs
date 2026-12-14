using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace QuanLyQuanTraSua.Data
{
    /// <summary>
    /// Lớp quản lý chuỗi kết nối và mở kết nối tới cơ sở dữ liệu SQLite (bobaflow.db).
    /// </summary>
    public static class DatabaseHelper
    {
        private static readonly string DatabasePath =
            Path.Combine(AppContext.BaseDirectory, "bobaflow.db");

        public static string ConnectionString => $"Data Source={DatabasePath}";

        public static string GetDatabaseFilePath() => DatabasePath;

        /// <summary>
        /// Tạo và mở một kết nối SQLite mới, đồng thời bật kiểm tra khóa ngoại.
        /// </summary>
        public static SqliteConnection GetConnection()
        {
            SqliteConnection connection = new SqliteConnection(ConnectionString);
            connection.Open();

            using SqliteCommand pragmaCmd = connection.CreateCommand();
            pragmaCmd.CommandText = "PRAGMA foreign_keys = ON;";
            pragmaCmd.ExecuteNonQuery();

            return connection;
        }
    }
}
