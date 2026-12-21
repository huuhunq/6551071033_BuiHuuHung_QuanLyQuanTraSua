using System.Drawing;
using System.Drawing.Drawing2D;

namespace QuanLyQuanTraSua.Helpers
{
    public enum AppIconType
    {
        BobaCup,
        Home,
        Products,
        Employees,
        SalesCart,
        Invoices,
        Statistics,
        Add,
        Edit,
        Delete,
        Search,
        Refresh,
        Toggle,
        Check,
        Print,
        Clear
    }

    /// <summary>
    /// Tạo icon vector sắc nét bằng GDI+ cho các nút chức năng và menu điều hướng.
    /// </summary>
    public static class IconHelper
    {
        public static Bitmap CreateIcon(AppIconType type, Color color, int size = 20)
        {
            Bitmap bmp = new Bitmap(size, size);
            using Graphics g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);

            float s = size / 24f;
            using Pen pen = new Pen(color, 1.8f * s)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round,
                LineJoin = LineJoin.Round
            };
            using SolidBrush brush = new SolidBrush(color);

            switch (type)
            {
                case AppIconType.BobaCup:
                    // Ly trà sữa BoBaFlow
                    g.DrawLine(pen, 14 * s, 2 * s, 12 * s, 7 * s);
                    g.DrawLine(pen, 6 * s, 7 * s, 18 * s, 7 * s);
                    g.DrawPolygon(pen, new[]
                    {
                        new PointF(7 * s, 7 * s),
                        new PointF(17 * s, 7 * s),
                        new PointF(15.2f * s, 21 * s),
                        new PointF(8.8f * s, 21 * s)
                    });
                    // Hạt trân châu
                    g.FillEllipse(brush, 9.6f * s, 16.5f * s, 2.2f * s, 2.2f * s);
                    g.FillEllipse(brush, 12.6f * s, 17f * s, 2.2f * s, 2.2f * s);
                    g.FillEllipse(brush, 11 * s, 14.2f * s, 2.2f * s, 2.2f * s);
                    break;

                case AppIconType.Home:
                    g.DrawLines(pen, new[]
                    {
                        new PointF(3 * s, 11 * s),
                        new PointF(12 * s, 3.5f * s),
                        new PointF(21 * s, 11 * s)
                    });
                    g.DrawRectangle(pen, 6 * s, 11 * s, 12 * s, 9.5f * s);
                    g.DrawRectangle(pen, 10 * s, 15 * s, 4 * s, 5.5f * s);
                    break;

                case AppIconType.Products:
                    g.DrawRectangle(pen, 4 * s, 6 * s, 16 * s, 14 * s);
                    g.DrawLine(pen, 4 * s, 10.5f * s, 20 * s, 10.5f * s);
                    g.DrawLine(pen, 9 * s, 4 * s, 9 * s, 6 * s);
                    g.DrawLine(pen, 15 * s, 4 * s, 15 * s, 6 * s);
                    break;

                case AppIconType.Employees:
                    g.DrawEllipse(pen, 8 * s, 4 * s, 8 * s, 8 * s);
                    g.DrawArc(pen, 4 * s, 13 * s, 16 * s, 12 * s, 180, 180);
                    break;

                case AppIconType.SalesCart:
                    g.DrawLines(pen, new[]
                    {
                        new PointF(2.5f * s, 4.5f * s),
                        new PointF(6 * s, 4.5f * s),
                        new PointF(8 * s, 15 * s),
                        new PointF(18.5f * s, 15 * s),
                        new PointF(20.5f * s, 8 * s),
                        new PointF(7 * s, 8 * s)
                    });
                    g.FillEllipse(brush, 8 * s, 17.5f * s, 2.8f * s, 2.8f * s);
                    g.FillEllipse(brush, 16 * s, 17.5f * s, 2.8f * s, 2.8f * s);
                    break;

                case AppIconType.Invoices:
                    g.DrawRectangle(pen, 5.5f * s, 3.5f * s, 13 * s, 17 * s);
                    g.DrawLine(pen, 8.5f * s, 8 * s, 15.5f * s, 8 * s);
                    g.DrawLine(pen, 8.5f * s, 12 * s, 15.5f * s, 12 * s);
                    g.DrawLine(pen, 8.5f * s, 16 * s, 13 * s, 16 * s);
                    break;

                case AppIconType.Statistics:
                    g.DrawLine(pen, 4 * s, 20 * s, 20 * s, 20 * s);
                    g.DrawRectangle(pen, 6 * s, 13 * s, 3 * s, 7 * s);
                    g.DrawRectangle(pen, 11 * s, 8 * s, 3 * s, 12 * s);
                    g.DrawRectangle(pen, 16 * s, 5 * s, 3 * s, 15 * s);
                    break;

                case AppIconType.Add:
                    g.DrawLine(pen, 12 * s, 5 * s, 12 * s, 19 * s);
                    g.DrawLine(pen, 5 * s, 12 * s, 19 * s, 12 * s);
                    break;

                case AppIconType.Edit:
                    g.DrawPolygon(pen, new[]
                    {
                        new PointF(16 * s, 4 * s),
                        new PointF(20 * s, 8 * s),
                        new PointF(9 * s, 19 * s),
                        new PointF(4.5f * s, 19.5f * s),
                        new PointF(5 * s, 15 * s)
                    });
                    break;

                case AppIconType.Delete:
                    g.DrawLine(pen, 5 * s, 6.5f * s, 19 * s, 6.5f * s);
                    g.DrawRectangle(pen, 9 * s, 4 * s, 6 * s, 2.5f * s);
                    g.DrawRectangle(pen, 6.5f * s, 6.5f * s, 11 * s, 13.5f * s);
                    g.DrawLine(pen, 10 * s, 10 * s, 10 * s, 16.5f * s);
                    g.DrawLine(pen, 14 * s, 10 * s, 14 * s, 16.5f * s);
                    break;

                case AppIconType.Search:
                    g.DrawEllipse(pen, 4.5f * s, 4.5f * s, 11 * s, 11 * s);
                    g.DrawLine(pen, 14 * s, 14 * s, 19.5f * s, 19.5f * s);
                    break;

                case AppIconType.Refresh:
                    g.DrawArc(pen, 5 * s, 5 * s, 14 * s, 14 * s, 35, 290);
                    g.DrawLine(pen, 16 * s, 4.5f * s, 18.5f * s, 8 * s);
                    g.DrawLine(pen, 15 * s, 8.5f * s, 18.5f * s, 8 * s);
                    break;

                case AppIconType.Toggle:
                    g.DrawRectangle(pen, 3.5f * s, 7.5f * s, 17 * s, 9 * s);
                    g.FillEllipse(brush, 12.5f * s, 9.2f * s, 5.6f * s, 5.6f * s);
                    break;

                case AppIconType.Check:
                    g.DrawLines(pen, new[]
                    {
                        new PointF(5 * s, 12.5f * s),
                        new PointF(10 * s, 17.5f * s),
                        new PointF(19.5f * s, 6.5f * s)
                    });
                    break;

                case AppIconType.Print:
                    g.DrawRectangle(pen, 6.5f * s, 4 * s, 11 * s, 5 * s);
                    g.DrawRectangle(pen, 4 * s, 9 * s, 16 * s, 7 * s);
                    g.DrawRectangle(pen, 6.5f * s, 13.5f * s, 11 * s, 6.5f * s);
                    break;

                case AppIconType.Clear:
                    g.DrawLine(pen, 6 * s, 6 * s, 18 * s, 18 * s);
                    g.DrawLine(pen, 18 * s, 6 * s, 6 * s, 18 * s);
                    break;
            }

            return bmp;
        }
    }
}
