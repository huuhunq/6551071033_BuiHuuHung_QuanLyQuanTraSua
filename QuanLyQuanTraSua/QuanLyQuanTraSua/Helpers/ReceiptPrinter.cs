using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using QuanLyQuanTraSua.Models;

namespace QuanLyQuanTraSua.Helpers
{
    /// <summary>
    /// Hỗ trợ xem trước và in hóa đơn bán hàng BoBaFlow dùng chung cho Bán hàng POS và Lịch sử hóa đơn.
    /// </summary>
    public static class ReceiptPrinter
    {
        public static void ShowPreview(
            IWin32Window owner,
            Order order,
            List<OrderDetail> details,
            decimal? customerPaid = null,
            decimal? changeAmount = null)
        {
            using PrintDocument printDoc = new PrintDocument();
            printDoc.DocumentName = $"HoaDon_{order.OrderCode}";

            printDoc.PrintPage += (s, e) =>
            {
                if (e.Graphics == null) return;
                Graphics g = e.Graphics;

                float left = 60f;
                float width = 440f;
                float y = 48f;

                using Font titleFont = new Font("Segoe UI", 16F, FontStyle.Bold);
                using Font subFont = new Font("Segoe UI", 9.5F);
                using Font boldFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                using Pen linePen = new Pen(Color.Gray, 1f);
                using StringFormat centerFmt = new StringFormat { Alignment = StringAlignment.Center };
                using StringFormat rightFmt = new StringFormat { Alignment = StringAlignment.Far };

                g.DrawString("BoBaFlow - Trà Sữa & Đồ Uống", titleFont, Brushes.Black, left + width / 2f, y, centerFmt);
                y += 30;
                g.DrawString("HÓA ĐƠN BÁN HÀNG", boldFont, Brushes.Black, left + width / 2f, y, centerFmt);
                y += 28;

                g.DrawLine(linePen, left, y, left + width, y);
                y += 12;

                g.DrawString($"Mã hóa đơn: {order.OrderCode}", boldFont, Brushes.Black, left, y);
                y += 20;
                g.DrawString($"Thời gian: {order.CreatedAt:dd/MM/yyyy HH:mm:ss}", subFont, Brushes.Black, left, y);
                y += 20;
                if (!string.IsNullOrWhiteSpace(order.EmployeeName))
                {
                    g.DrawString($"Nhân viên: {order.EmployeeName}", subFont, Brushes.Black, left, y);
                    y += 20;
                }
                g.DrawString($"Thanh toán: {order.PaymentMethod}", subFont, Brushes.Black, left, y);
                y += 24;

                g.DrawLine(linePen, left, y, left + width, y);
                y += 10;

                g.DrawString("Tên món", boldFont, Brushes.Black, left, y);
                g.DrawString("SL", boldFont, Brushes.Black, left + 270, y, rightFmt);
                g.DrawString("Đơn giá", boldFont, Brushes.Black, left + 350, y, rightFmt);
                g.DrawString("T.Tiền", boldFont, Brushes.Black, left + width, y, rightFmt);
                y += 22;
                g.DrawLine(linePen, left, y, left + width, y);
                y += 10;

                foreach (OrderDetail item in details)
                {
                    g.DrawString(item.ProductName, subFont, Brushes.Black, new RectangleF(left, y, 240, 22));
                    g.DrawString(item.Quantity.ToString(), subFont, Brushes.Black, left + 270, y, rightFmt);
                    g.DrawString($"{item.UnitPrice:N0}", subFont, Brushes.Black, left + 350, y, rightFmt);
                    g.DrawString($"{item.SubTotal:N0}", subFont, Brushes.Black, left + width, y, rightFmt);
                    y += 22;
                }

                y += 6;
                g.DrawLine(linePen, left, y, left + width, y);
                y += 12;

                g.DrawString("TỔNG CỘNG:", boldFont, Brushes.Black, left, y);
                g.DrawString($"{order.TotalAmount:N0} đ", boldFont, Brushes.Black, left + width, y, rightFmt);
                y += 22;

                if (customerPaid.HasValue)
                {
                    g.DrawString("Tiền khách đưa:", subFont, Brushes.Black, left, y);
                    g.DrawString($"{customerPaid.Value:N0} đ", subFont, Brushes.Black, left + width, y, rightFmt);
                    y += 20;
                }

                if (changeAmount.HasValue)
                {
                    g.DrawString("Tiền thừa:", subFont, Brushes.Black, left, y);
                    g.DrawString($"{changeAmount.Value:N0} đ", subFont, Brushes.Black, left + width, y, rightFmt);
                    y += 24;
                }

                y += 10;
                g.DrawString("Cảm ơn quý khách và hẹn gặp lại!", subFont, Brushes.Black, left + width / 2f, y, centerFmt);
            };

            using PrintPreviewDialog previewDialog = new PrintPreviewDialog
            {
                Document = printDoc,
                Width = 780,
                Height = 640,
                StartPosition = FormStartPosition.CenterParent
            };
            previewDialog.ShowDialog(owner);
        }
    }
}
