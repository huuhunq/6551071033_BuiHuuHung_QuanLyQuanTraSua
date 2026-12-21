using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace QuanLyQuanTraSua.Helpers
{
    /// <summary>
    /// Các hàm hỗ trợ bo góc, tạo kiểu card, button và DataGridView đồng bộ cho BoBaFlow.
    /// Chỉ áp dụng Region/Paint ở runtime để không ảnh hưởng Windows Forms Designer.
    /// </summary>
    public static class UiHelper
    {
        public static bool IsDesignMode()
        {
            return LicenseManager.UsageMode == LicenseUsageMode.Designtime;
        }

        /// <summary>
        /// Tạo GraphicsPath hình chữ nhật bo góc.
        /// </summary>
        public static GraphicsPath CreateRoundedPath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int diameter = radius * 2;
            if (diameter <= 0 || rect.Width <= 0 || rect.Height <= 0)
            {
                path.AddRectangle(rect);
                return path;
            }

            if (diameter > rect.Width) diameter = rect.Width;
            if (diameter > rect.Height) diameter = rect.Height;

            Rectangle arc = new Rectangle(rect.Location, new Size(diameter, diameter));

            // Góc trên-trái
            path.AddArc(arc, 180, 90);
            // Góc trên-phải
            arc.X = rect.Right - diameter;
            path.AddArc(arc, 270, 90);
            // Góc dưới-phải
            arc.Y = rect.Bottom - diameter;
            path.AddArc(arc, 0, 90);
            // Góc dưới-trái
            arc.X = rect.Left;
            path.AddArc(arc, 90, 90);

            path.CloseFigure();
            return path;
        }

        /// <summary>
        /// Bo góc cho bất kỳ Control nào (Panel, Button, ...) và tự cập nhật khi đổi kích thước.
        /// </summary>
        public static void ApplyRoundedCorners(Control control, int radius = 12)
        {
            if (IsDesignMode() || control == null) return;

            void UpdateRegion()
            {
                if (control.Width <= 0 || control.Height <= 0) return;
                Rectangle rect = new Rectangle(0, 0, control.Width, control.Height);
                using GraphicsPath path = CreateRoundedPath(rect, radius);
                control.Region?.Dispose();
                control.Region = new Region(path);
            }

            UpdateRegion();
            control.SizeChanged += (s, e) => UpdateRegion();
        }

        /// <summary>
        /// Tạo kiểu Panel dạng Card trắng bo góc có viền nhẹ.
        /// </summary>
        public static void StyleCard(Panel panel, int radius = 14, Color? borderColor = null)
        {
            if (IsDesignMode() || panel == null) return;

            Color border = borderColor ?? ThemeColors.BorderLight;
            ApplyRoundedCorners(panel, radius);

            panel.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                Rectangle rect = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);
                using GraphicsPath path = CreateRoundedPath(rect, radius);
                using Pen pen = new Pen(border, 1.2f);
                e.Graphics.DrawPath(pen, path);
            };
        }

        /// <summary>
        /// Tạo kiểu Button bo góc hiện đại.
        /// </summary>
        public static void StyleButton(Button button, Color backColor, Color foreColor, int radius = 10, Color? borderColor = null)
        {
            if (IsDesignMode() || button == null) return;

            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = backColor;
            button.ForeColor = foreColor;
            button.Cursor = Cursors.Hand;
            ApplyRoundedCorners(button, radius);

            if (borderColor.HasValue)
            {
                button.Paint += (s, e) =>
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    Rectangle rect = new Rectangle(0, 0, button.Width - 1, button.Height - 1);
                    using GraphicsPath path = CreateRoundedPath(rect, radius);
                    using Pen pen = new Pen(borderColor.Value, 1.2f);
                    e.Graphics.DrawPath(pen, path);
                };
            }
        }

        /// <summary>
        /// Cấu hình giao diện DataGridView hiện đại, rõ ràng, dễ đọc.
        /// </summary>
        public static void StyleDataGridView(DataGridView dgv)
        {
            if (dgv == null) return;

            dgv.BackgroundColor = ThemeColors.WhiteCard;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = ThemeColors.BorderLight;
            dgv.EnableHeadersVisualStyles = false;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.ReadOnly = true;
            dgv.MultiSelect = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.RowHeadersVisible = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Header tím pastel nhạt
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersHeight = 40;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = ThemeColors.LavenderSoft;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = ThemeColors.PrimaryPurpleDeep;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);

            // Dòng dữ liệu
            dgv.RowTemplate.Height = 38;
            dgv.DefaultCellStyle.BackColor = ThemeColors.WhiteCard;
            dgv.DefaultCellStyle.ForeColor = ThemeColors.TextPrimary;
            dgv.DefaultCellStyle.Font = ThemeColors.FontRegular;
            dgv.DefaultCellStyle.SelectionBackColor = ThemeColors.LavenderSoft;
            dgv.DefaultCellStyle.SelectionForeColor = ThemeColors.PrimaryPurpleDeep;
            dgv.DefaultCellStyle.Padding = new Padding(8, 4, 8, 4);

            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(252, 250, 247);
        }

        /// <summary>
        /// Vẽ biểu đồ cột doanh thu dùng chung cho Dashboard và Thống kê.
        /// </summary>
        public static void DrawBarChart(Graphics g, Size canvasSize, string[] labels, decimal[] values, string emptyMessage)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int left = 58;
            int right = canvasSize.Width - 20;
            int top = 28;
            int bottom = canvasSize.Height - 38;

            if (right <= left + 40 || bottom <= top + 40) return;

            using Pen gridPen = new Pen(ThemeColors.BorderLight, 1f) { DashStyle = DashStyle.Dot };
            using Pen axisPen = new Pen(Color.FromArgb(203, 213, 225), 1.4f);
            using SolidBrush labelBrush = new SolidBrush(ThemeColors.TextSecondary);
            using SolidBrush valueBrush = new SolidBrush(ThemeColors.PrimaryPurpleDeep);
            using Font labelFont = new Font("Segoe UI", 8.5F);
            using Font valueFont = new Font("Segoe UI", 8F, FontStyle.Bold);
            using StringFormat centerFmt = new StringFormat { Alignment = StringAlignment.Center };
            using StringFormat rightFmt = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };

            decimal maxVal = 0;
            foreach (decimal val in values)
            {
                if (val > maxVal) maxVal = val;
            }

            int gridSteps = 4;
            for (int i = 0; i <= gridSteps; i++)
            {
                int y = bottom - (bottom - top) * i / gridSteps;
                g.DrawLine(i == 0 ? axisPen : gridPen, left, y, right, y);

                if (maxVal > 0)
                {
                    decimal tickVal = maxVal * i / gridSteps;
                    g.DrawString(FormatCompactCurrency(tickVal), labelFont, labelBrush, left - 8, y, rightFmt);
                }
            }

            g.DrawLine(axisPen, left, top, left, bottom);

            int count = Math.Min(labels.Length, values.Length);
            if (count == 0) return;

            float slotWidth = (float)(right - left) / count;
            float barWidth = Math.Min(38f, slotWidth * 0.52f);

            using SolidBrush barBrush = new SolidBrush(ThemeColors.PrimaryPurple);

            for (int i = 0; i < count; i++)
            {
                float centerX = left + slotWidth * i + slotWidth / 2f;
                g.DrawString(labels[i], labelFont, labelBrush, centerX, bottom + 10, centerFmt);

                if (maxVal > 0 && values[i] > 0)
                {
                    float ratio = (float)(values[i] / maxVal);
                    float barHeight = Math.Max(6f, (bottom - top) * ratio);
                    RectangleF barRect = new RectangleF(centerX - barWidth / 2f, bottom - barHeight, barWidth, barHeight);
                    using GraphicsPath barPath = CreateRoundedPath(Rectangle.Round(barRect), 6);
                    g.FillPath(barBrush, barPath);

                    g.DrawString(
                        FormatCompactCurrency(values[i]),
                        valueFont,
                        valueBrush,
                        centerX,
                        barRect.Top - 16,
                        centerFmt
                    );
                }
            }

            if (maxVal == 0)
            {
                using Font emptyFont = new Font("Segoe UI", 9.5F, FontStyle.Italic);
                g.DrawString(
                    emptyMessage,
                    emptyFont,
                    labelBrush,
                    (left + right) / 2f,
                    (top + bottom) / 2f - 10,
                    centerFmt
                );
            }
        }

        private static string FormatCompactCurrency(decimal amount)
        {
            if (amount >= 1_000_000m)
                return $"{amount / 1_000_000m:0.#}M";
            if (amount >= 1_000m)
                return $"{amount / 1_000m:0.#}k";
            return $"{amount:N0}";
        }
    }
}
