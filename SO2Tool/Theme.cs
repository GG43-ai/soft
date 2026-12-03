using System.Drawing;

namespace SO2Tool
{
    static class Theme
    {
        public static readonly Color Bg = Color.FromArgb(18, 20, 25);
        public static readonly Color Panel = Color.FromArgb(24, 27, 33);
        public static readonly Color Card = Color.FromArgb(29, 33, 40);
        public static readonly Color Line = Color.FromArgb(46, 51, 61);
        public static readonly Color Text = Color.FromArgb(232, 237, 244);
        public static readonly Color Dim = Color.FromArgb(138, 147, 161);
        public static readonly Color Accent = Color.FromArgb(108, 156, 255);
        public static readonly Color Ok = Color.FromArgb(110, 194, 78);
        public static readonly Color Bad = Color.FromArgb(225, 75, 75);

        public static readonly Font Font = new Font("Segoe UI", 9f);
        public static readonly Font Title = new Font("Segoe UI Semibold", 10f);
        public static readonly Font Logo = new Font("Segoe UI", 22f, FontStyle.Italic | FontStyle.Bold);
    }
}
