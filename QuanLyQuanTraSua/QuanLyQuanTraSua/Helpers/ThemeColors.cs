using System.Drawing;

namespace QuanLyQuanTraSua.Helpers
{
    /// <summary>
    /// Bảng màu và font chữ chuẩn cho toàn bộ ứng dụng BoBaFlow.
    /// Tông chủ đạo: tím pastel (#A78BFA), trắng và màu kem.
    /// </summary>
    public static class ThemeColors
    {
        // Màu chủ đạo
        public static readonly Color PrimaryPurple = Color.FromArgb(167, 139, 250);      // #A78BFA
        public static readonly Color PrimaryPurpleDark = Color.FromArgb(124, 58, 237);   // #7C3AED
        public static readonly Color PrimaryPurpleDeep = Color.FromArgb(91, 33, 182);    // #5B21B6
        public static readonly Color PrimaryPurpleHover = Color.FromArgb(148, 116, 246); // Tím đậm nhẹ khi hover
        public static readonly Color LavenderSoft = Color.FromArgb(243, 238, 255);       // #F3EEFF

        // Màu nền & bề mặt
        public static readonly Color CreamBackground = Color.FromArgb(250, 247, 242);    // #FAF7F2 - Nền kem dịu mắt
        public static readonly Color CreamWarm = Color.FromArgb(245, 239, 230);          // #F5EFE6 - Nền header phụ
        public static readonly Color WhiteCard = Color.White;                            // #FFFFFF - Nền card/panel
        public static readonly Color BorderLight = Color.FromArgb(232, 226, 217);        // Viền kem nhạt
        public static readonly Color BorderPurple = Color.FromArgb(221, 214, 254);       // Viền tím nhạt

        // Màu chữ
        public static readonly Color TextPrimary = Color.FromArgb(31, 41, 55);           // #1F2937
        public static readonly Color TextSecondary = Color.FromArgb(107, 114, 128);      // #6B7280
        public static readonly Color TextOnPurple = Color.White;

        // Màu trạng thái
        public static readonly Color Success = Color.FromArgb(16, 185, 129);             // #10B981
        public static readonly Color SuccessSoft = Color.FromArgb(209, 250, 229);
        public static readonly Color Warning = Color.FromArgb(245, 158, 11);             // #F59E0B
        public static readonly Color WarningSoft = Color.FromArgb(254, 243, 199);
        public static readonly Color Danger = Color.FromArgb(239, 68, 68);               // #EF4444
        public static readonly Color DangerSoft = Color.FromArgb(254, 226, 226);

        // Font chữ chuẩn
        public static readonly Font FontTitle = new Font("Segoe UI", 16F, FontStyle.Bold);
        public static readonly Font FontSubtitle = new Font("Segoe UI", 11F, FontStyle.Bold);
        public static readonly Font FontRegular = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        public static readonly Font FontBold = new Font("Segoe UI", 9.5F, FontStyle.Bold);
    }
}
