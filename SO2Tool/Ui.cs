using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SO2Tool
{
    static class Ui
    {
        public static Color Bg = Color.FromArgb(13, 15, 18);
        public static Color Card = Color.FromArgb(18, 21, 26);
        public static Color Row = Color.FromArgb(24, 28, 34);
        public static Color Line = Color.FromArgb(38, 44, 53);
        public static Color Text = Color.FromArgb(232, 237, 244);
        public static Color Mute = Color.FromArgb(122, 132, 146);
        public static Color Acc = Color.FromArgb(78, 163, 255);

        public static GraphicsPath Round(Rectangle r, int rad)
        {
            var p = new GraphicsPath();
            int d = rad * 2;
            if (d <= 0) { p.AddRectangle(r); return p; }
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        public static Color Blend(Color a, Color b, float k) => Color.FromArgb(
            (int)(a.R + (b.R - a.R) * k),
            (int)(a.G + (b.G - a.G) * k),
            (int)(a.B + (b.B - a.B) * k));
    }

    public class Toggle : Control
    {
        bool on;
        float k;
        readonly Timer t;

        public event EventHandler Changed;

        public bool On
        {
            get => on;
            set { if (on == value) return; on = value; t.Start(); Invalidate(); }
        }

        public Toggle()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            Size = new Size(42, 22);
            Cursor = Cursors.Hand;
            t = new Timer { Interval = 15 };
            t.Tick += (s, e) =>
            {
                k += on ? 0.14f : -0.14f;
                if ((on && k >= 1) || (!on && k <= 0)) { k = on ? 1 : 0; t.Stop(); }
                Invalidate();
            };
        }

        protected override void OnClick(EventArgs e)
        {
            On = !On;
            Changed?.Invoke(this, EventArgs.Empty);
            base.OnClick(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var path = Ui.Round(new Rectangle(0, 0, Width - 1, Height - 1), Height / 2))
            using (var b = new SolidBrush(Ui.Blend(Color.FromArgb(48, 54, 64), Ui.Acc, k)))
                g.FillPath(b, path);
            int d = Height - 4;
            g.FillEllipse(Brushes.White, 2 + k * (Width - d - 4), 2, d, d);
        }
    }

    public class Slider : Control
    {
        float val, min, max = 100;
        bool drag;

        public event EventHandler Changed;

        public float Value
        {
            get => val;
            set { val = Math.Max(min, Math.Min(max, value)); Invalidate(); }
        }
        public float Min { get => min; set { min = value; Invalidate(); } }
        public float Max { get => max; set { max = value; Invalidate(); } }
        public string Suffix { get; set; } = "";

        public Slider()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            Height = 22;
            Width = 260;
            Cursor = Cursors.Hand;
        }

        int Track => Width - 44;
        float Pct => max > min ? (val - min) / (max - min) : 0;

        void Apply(int x)
        {
            float p = Math.Max(0, Math.Min(1, (x - 6) / (float)Track));
            Value = min + p * (max - min);
            Changed?.Invoke(this, EventArgs.Empty);
        }

        protected override void OnMouseDown(MouseEventArgs e) { drag = true; Apply(e.X); }
        protected override void OnMouseUp(MouseEventArgs e) { drag = false; }
        protected override void OnMouseMove(MouseEventArgs e) { if (drag) Apply(e.X); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int y = Height / 2;
            g.FillRectangle(new SolidBrush(Ui.Line), 6, y - 1, Track, 2);
            g.FillRectangle(new SolidBrush(Ui.Acc), 6, y - 1, (int)(Track * Pct), 2);
            int x = 6 + (int)(Track * Pct);
            g.FillEllipse(Brushes.White, x - 4, y - 4, 8, 8);
            string s = (Suffix == "%" ? Math.Round(Pct * 100) : Math.Round(val)) + Suffix;
            TextRenderer.DrawText(g, s, Font, new Point(Width - 40, y - 8), Ui.Text);
        }
    }

    public class Choice : Control
    {
        public string[] Items = new string[0];
        int idx;

        public event EventHandler Changed;

        public int Index { get => idx; set { idx = Math.Max(0, Math.Min(Items.Length - 1, value)); Invalidate(); } }
        public string Selected => Items.Length == 0 ? "" : Items[idx];

        public Choice()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            Size = new Size(180, 26);
            Cursor = Cursors.Hand;
        }

        protected override void OnClick(EventArgs e)
        {
            if (Items.Length == 0) return;
            idx = (idx + 1) % Items.Length;
            Invalidate();
            Changed?.Invoke(this, EventArgs.Empty);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var p = Ui.Round(new Rectangle(0, 0, Width - 1, Height - 1), 6))
            {
                g.FillPath(new SolidBrush(Ui.Row), p);
                g.DrawPath(new Pen(Ui.Line), p);
            }
            TextRenderer.DrawText(g, Selected, Font, new Point(9, 6), Ui.Text);
            TextRenderer.DrawText(g, "▾", Font, new Point(Width - 18, 6), Ui.Mute);
        }
    }

    public class ColorBox : Control
    {
        public int Vis = unchecked((int)0xFF6EC24E);
        public int Hide = unchecked((int)0xFFE14B4B);

        public ColorBox()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint, true);
            Size = new Size(46, 20);
            Cursor = Cursors.Hand;
        }

        protected override void OnClick(EventArgs e)
        {
            using var d = new ColorDialog { FullOpen = true };
            if (d.ShowDialog() == DialogResult.OK)
            {
                Vis = d.Color.ToArgb();
                Hide = Color.FromArgb(255, 255 - d.Color.R, 255 - d.Color.G, 255 - d.Color.B).ToArgb();
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(Vis)), 0, 0, Width / 2 - 1, Height);
            e.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(Hide)), Width / 2 + 1, 0, Width / 2 - 1, Height);
        }
    }

    public class Preview : Control
    {
        public bool Skeleton { get; set; } = true;
        public bool Box { get; set; } = true;
        public string Weapon { get; set; } = "M4A1-S";

        public Preview()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            BackColor = Ui.Card;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var p = Ui.Round(new Rectangle(0, 0, Width - 1, Height - 1), 10))
            {
                g.FillPath(new SolidBrush(Ui.Card), p);
                g.DrawPath(new Pen(Ui.Line), p);
            }

            int bw = (int)(Width * 0.55), bh = (int)(Height * 0.5);
            int bx = (Width - bw) / 2, by = (int)(Height * 0.16);

            TextRenderer.DrawText(g, "Player", Font, new Point(Width / 2 - 22, by - 20), Ui.Mute);

            if (Box)
                g.DrawRectangle(new Pen(Color.FromArgb(0xB0, 255, 255, 255)), bx, by, bw, bh);

            int cx = bx + bw / 2;
            if (Skeleton)
            {
                var pen = new Pen(Color.White, 1.2f);
                int headY = by + 14, neck = by + 26, hips = by + (int)(bh * 0.5);
                g.DrawEllipse(pen, cx - 6, headY - 8, 12, 12);
                g.DrawLine(pen, cx, neck, cx, hips);
                g.DrawLine(pen, cx, neck + 4, cx - 14, neck + 26);
                g.DrawLine(pen, cx, neck + 4, cx + 14, neck + 26);
                g.DrawLine(pen, cx, hips, cx - 12, by + bh - 4);
                g.DrawLine(pen, cx, hips, cx + 12, by + bh - 4);
                g.DrawLine(new Pen(Color.FromArgb(255, 110, 194, 78), 1.2f), bx, by, bx + 6, by + 6);
            }

            g.DrawLine(new Pen(Color.FromArgb(200, 230, 235, 242)), cx + 14, neck + 26, cx + 40, neck + 34);

            TextRenderer.DrawText(g, Weapon, Font, new Point(Width / 2 - 20, by + bh + 6), Ui.Text);
            TextRenderer.DrawText(g, "14m", Font, new Point(Width / 2 - 8, by + bh + 22), Ui.Mute);
        }
    }
}
