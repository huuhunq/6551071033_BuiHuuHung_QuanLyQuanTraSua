using System;
using System.Windows.Forms;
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
            Application.Run(new FrmMain());
        }
    }
}
