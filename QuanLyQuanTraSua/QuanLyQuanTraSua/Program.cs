using System;
using System.Windows.Forms;
using QuanLyQuanTraSua.Data;
using QuanLyQuanTraSua.Forms;

namespace QuanLyQuanTraSua
{
    internal static class Program
    {
        /// <summary>
        /// Điểm khởi chạy chính của ứng dụng BoBaFlow.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                DatabaseInitializer.Initialize();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Không thể khởi tạo cơ sở dữ liệu SQLite (bobaflow.db).\nChi tiết: {ex.Message}",
                    "Lỗi cơ sở dữ liệu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            Application.Run(new FrmMain());
        }
    }
}
