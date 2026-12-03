using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SO2Tool
{
    class Toggle : Control
    {
        bool on;
        public bool Checked
        {
            get => on;
            set { on = value; Invalidate(); Changed?.Invoke(this, EventArgs.Empty); }
        }
        public event EventHandler Changed;

        public Toggle()
        {
            Size = new Size(42, 22);
            Cursor = Cursors.Hand;
            DoubleBuffered = true;
        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            Checked = !on;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var r = new Rectangle(0, 0, Width - 1, Height - 1);
            using (var back = new SolidBrush(on ? Theme.Accent : Theme.Line))
                Fill(g, r, Height / 2, back);
            int d = Height - 6;
            int x = on ? Width - d - 3 : 3;
            using (var knob = new SolidBrush(Color.White))
                g.FillEllipse(knob, x, 3, d, d);
        }

        static void Fill(Graphics g, Rectangle r, int rad, Brush b)
        {
            using var p = new GraphicsPath();
            int d = rad * 2;
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            g.FillPath(b, p);
        }
    }

    class Slider : Control
    {
        float val = 1f, min = 0f, max = 10f;
        public float Value
        {
            get => val;
            set { val = Math.Max(min, Math.Min(max, value)); Invalidate(); Changed?.Invoke(this, EventArgs.Empty); }
        }
        public float Min { get => min; set { min = value; Invalidate(); } }
        public float Max { get => max; set { max = value; Invalidate(); } }
        public event EventHandler Changed;

        public Slider()
        {
            Height = 20;
            Cursor = Cursors.Hand;
            DoubleBuffered = true;
        }

        protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); Set(e.X); }
        protected override void OnMouseMove(MouseEventArgs e) { base.OnMouseMove(e); if (e.Button == MouseButtons.Left) Set(e.X); }

        void Set(int x)
        {
            float t = (float)x / Math.Max(1, Width - 12);
            Value = min + t * (max - min);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int cy = Height / 2;
            using (var b = new SolidBrush(Theme.Line))
                g.FillRectangle(b, 0, cy - 1, Width, 3);
            float t = (val - min) / Math.Max(0.0001f, max - min);
            int px = (int)(t * (Width - 12)) + 6;
            using (var b = new SolidBrush(Theme.Accent))
                g.FillRectangle(b, 0, cy - 1, px, 3);
            using (var b = new SolidBrush(Color.White))
                g.FillEllipse(b, px - 5, cy - 6, 11, 11);
        }
    }

    class ColorBox : Control
    {
        Color col;
        public Color Value
        {
            get => col;
            set { col = value; Invalidate(); Changed?.Invoke(this, EventArgs.Empty); }
        }
        public event EventHandler Changed;

        public ColorBox()
        {
            Size = new Size(44, 22);
            Cursor = Cursors.Hand;
            DoubleBuffered = true;
        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            using var d = new ColorDialog { Color = col, FullOpen = true };
            if (d.ShowDialog() == DialogResult.OK) Value = d.Color;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var r = new Rectangle(0, 0, Width - 1, Height - 1);
            using var b = new SolidBrush(col);
            g.FillRectangle(b, r);
            using var p = new Pen(Theme.Line);
            g.DrawRectangle(p, r);
        }

        public void HideBox() => Visible = false;
    }

    static class Ui
    {
        public static Label Head(string t, int x, int y)
        {
            return new Label
            {
                Text = t,
                Location = new Point(x, y),
                AutoSize = true,
                Font = Theme.Title,
                ForeColor = Theme.Dim
            };
        }

        public static Label Row(string t, int x, int y, int w)
        {
            return new Label
            {
                Text = t,
                Location = new Point(x, y + 3),
                Size = new Size(w, 20),
                ForeColor = Theme.Text,
                AutoEllipsis = true
            };
        }

        public static void Card(Control c)
        {
            c.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                var r = new Rectangle(0, 0, c.Width - 1, c.Height - 1);
                using var p = new Pen(Theme.Line);
                using var b = new SolidBrush(Theme.Card);
                g.FillRectangle(b, r);
                g.DrawRectangle(p, r);
            };
        }
    }
}
