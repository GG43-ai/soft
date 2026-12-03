using System.Drawing;
using System.Windows.Forms;

namespace SO2Tool
{
    public class Page : Panel
    {
        const int W = 520;
        int y = 12;

        public Page()
        {
            Dock = DockStyle.Fill;
            BackColor = Ui.Card;
            AutoScroll = true;
        }

        public void Head(string t)
        {
            Controls.Add(new Label
            {
                Text = t,
                ForeColor = Ui.Mute,
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(16, y)
            });
            y += 20;
        }

        public void Row(string text, Control c, int h = 30)
        {
            Controls.Add(new Label
            {
                Text = text,
                ForeColor = Ui.Text,
                AutoSize = true,
                Location = new Point(16, y + 4)
            });
            c.Location = new Point(W - 16 - c.Width, y);
            c.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Controls.Add(c);
            y += h;
        }

        public Toggle Switch(string text, bool val, System.Action<bool> set)
        {
            var t = new Toggle { On = val };
            t.Changed += (s, e) => set(t.On);
            Row(text, t);
            return t;
        }

        public Slider Slide(string text, float val, float min, float max, string suffix, System.Action<float> set)
        {
            var s = new Slider { Value = val, Min = min, Max = max, Suffix = suffix };
            s.Changed += (o, e) => set(s.Value);
            Row(text, s);
            return s;
        }

        public Choice Pick(string text, string[] items, string cur, System.Action<string> set)
        {
            var c = new Choice { Items = items };
            c.Index = System.Array.IndexOf(items, cur);
            if (c.Index < 0) c.Index = 0;
            c.Changed += (s, e) => set(c.Selected);
            Row(text, c);
            return c;
        }

        public ColorBox Colorr(string text, int vis, int hide, System.Action<int, int> set)
        {
            var c = new ColorBox { Vis = vis, Hide = hide };
            Row(text, c);
            c.Click += (s, e) => set(c.Vis, c.Hide);
            return c;
        }

        public Button Btn(string text, int w = 96)
        {
            var b = new Button
            {
                Text = text,
                Width = w,
                Height = 28,
                FlatStyle = FlatStyle.Flat,
                BackColor = Ui.Row,
                ForeColor = Ui.Text
            };
            b.FlatAppearance.BorderColor = Ui.Line;
            return b;
        }

        public void Gap() => y += 8;
    }
}
