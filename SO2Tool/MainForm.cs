using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace SO2Tool
{
    public class MainForm : Form
    {
        Cfg cfg = Cfg.Load();
        Panel side, content, preview, footer;
        Label statusDot, statusText, clock;
        ComboBox profile;
        System.Windows.Forms.Timer tick;
        string dev => cfg.Host + ":" + cfg.Port;

        public MainForm()
        {
            string local = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "adb", "adb.exe");
            if (File.Exists(local)) Adb.Path = local;
            Res.Load();

            Text = "SO2 Tool";
            ClientSize = new Size(1060, 640);
            MinimumSize = new Size(1020, 620);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Theme.Bg;
            ForeColor = Theme.Text;
            Font = Theme.Font;
            DoubleBuffered = true;

            BuildSide();
            BuildFooter();

            preview = new Panel { Dock = DockStyle.Right, Width = 240, BackColor = Theme.Panel, Padding = new Padding(14) };
            preview.Paint += DrawPreview;

            content = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Bg, Padding = new Padding(20, 16, 20, 16), AutoScroll = true };

            Controls.Add(content);
            Controls.Add(preview);
            Controls.Add(side);
            Controls.Add(footer);

            ShowPage("visuals");

            tick = new System.Windows.Forms.Timer { Interval = 5000 };
            tick.Tick += (s, e) => { Ping(); UpdateClock(); };
            tick.Start();
            UpdateClock();
            Ping();
        }

        // ---------- боковое меню ----------
        void BuildSide()
        {
            side = new Panel { Dock = DockStyle.Left, Width = 190, BackColor = Theme.Panel };
            var logo = new Label
            {
                Text = "SO2",
                Font = Theme.Logo,
                ForeColor = Theme.Accent,
                AutoSize = true,
                Location = new Point(18, 16)
            };
            side.Controls.Add(logo);
            side.Controls.Add(new Label
            {
                Text = "Tool",
                Font = Theme.Title,
                ForeColor = Theme.Dim,
                AutoSize = true,
                Location = new Point(104, 34)
            });
            var line = new Panel { BackColor = Theme.Line, Height = 1, Width = 154, Location = new Point(18, 68) };
            side.Controls.Add(line);

            string[] pages = { "aim", "visuals", "misc", "configs", "settings" };
            int y = 84;
            foreach (var p in pages)
            {
                var b = new Button
                {
                    Text = p,
                    FlatStyle = FlatStyle.Flat,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Location = new Point(14, y),
                    Size = new Size(162, 34),
                    BackColor = Theme.Panel,
                    ForeColor = Theme.Text,
                    Font = new Font("Segoe UI", 10f),
                    Cursor = Cursors.Hand,
                    Tag = p
                };
                b.FlatAppearance.BorderSize = 0;
                b.Click += (s, e) => ShowPage(p);
                side.Controls.Add(b);
                y += 40;
            }
        }

        // ---------- нижняя полоса ----------
        // ---------- нижняя полоса ----------
        void BuildFooter()
        {
            footer = new Panel { Dock = DockStyle.Bottom, Height = 38, BackColor = Theme.Panel, Padding = new Padding(12, 0, 12, 0) };

            statusDot = new Label
            {
                Text = "●",
                ForeColor = Theme.Bad,
                AutoSize = true,
                Location = new Point(12, 11),
                Font = new Font("Segoe UI", 9f)
            };
            statusText = new Label
            {
                Text = "ADB: нет связи",
                ForeColor = Theme.Dim,
                AutoSize = true,
                Location = new Point(30, 12)
            };
            clock = new Label
            {
                Text = "--:--:--",
                ForeColor = Theme.Dim,
                AutoSize = true,
                Anchor = AnchorStyles.Right,
                TextAlign = ContentAlignment.MiddleRight
            };

            profile = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDown,
                BackColor = Theme.Card,
                ForeColor = Theme.Text,
                FlatStyle = FlatStyle.Flat,
                Width = 130,
                Location = new Point(250, 7)
            };
            profile.Items.Add("default");
            try
            {
                foreach (var f in Directory.GetFiles(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "profiles"), "*.json"))
                    profile.Items.Add(Path.GetFileNameWithoutExtension(f));
            }
            catch { }
            profile.Text = cfg.Profile;

            var port = new TextBox
            {
                Text = cfg.Port.ToString(),
                BackColor = Theme.Card,
                ForeColor = Theme.Text,
                BorderStyle = BorderStyle.FixedSingle,
                Width = 62,
                Location = new Point(392, 8)
            };
            port.TextChanged += (s, e) =>
            {
                if (int.TryParse(port.Text, out int p))
                    cfg.Port = p;
            };

            var connect = FBtn("Подключить", 460, (s, e) =>
            {
                Log(Adb.Connect(cfg.Host, cfg.Port));
                Ping();
            });
            var inject = FBtn("Инжект", 556, (s, e) =>
            {
                cfg.Save(profile.Text);
                Log("профиль сохранён: " + profile.Text);
                Log(Adb.Run("-s " + dev + " shell am force-stop " + cfg.Package));
                Log(Adb.Run("-s " + dev + " shell am start -n " + cfg.Package + "/com.unity3d.player.UnityPlayerActivity"));
            });
            var save = FBtn("Сохранить", 636, (s, e) =>
            {
                cfg.Profile = profile.Text;
                cfg.Save();
                Log("настройки сохранены");
            });

            footer.Controls.AddRange(new Control[] { statusDot, statusText, profile, port, connect, inject, save, clock });
            footer.Resize += (s, e) => clock.Location = new Point(footer.Width - clock.Width - 12, 12);
        }

        Button FBtn(string t, int x, EventHandler h)
        {
            var b = new Button
            {
                Text = t,
                FlatStyle = FlatStyle.Flat,
                BackColor = Theme.Card,
                ForeColor = Theme.Text,
                Size = new Size(88, 26),
                Location = new Point(x, 6),
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderColor = Theme.Line;
            b.Click += h;
            return b;
        }

        void UpdateClock() => clock.Text = DateTime.Now.ToString("HH:mm:ss");

        void Ping()
        {
            bool ok = Adb.Device(dev);
            statusDot.ForeColor = ok ? Theme.Ok : Theme.Bad;
            statusText.Text = ok ? "ADB: подключено " + dev : "ADB: нет связи";
        }

        void Log(string s)
        {
            if (content.Controls["log"] is TextBox tb)
                tb.AppendText(s + Environment.NewLine);
        }

        // ---------- страницы ----------
        void ShowPage(string key)
        {
            foreach (Control c in side.Controls)
                if (c is Button b && b.Tag is string t)
                    b.BackColor = t == key ? Theme.Card : Theme.Panel;

            content.Controls.Clear();
            content.Controls.Add(new Label
            {
                Text = key,
                Font = new Font("Segoe UI Semibold", 16f),
                ForeColor = Theme.Text,
                AutoSize = true,
                Location = new Point(4, 0)
            });

            int y = 48;
            switch (key)
            {
                case "aim": PageAim(ref y); break;
                case "visuals": PageVisuals(ref y); break;
                case "misc": PageMisc(ref y); break;
                case "configs": PageConfigs(ref y); break;
                case "settings": PageSettings(ref y); break;
            }
        }

        Toggle Tog(bool val, int x, int y, Action<bool> set)
        {
            var t = new Toggle { Location = new Point(x, y), Checked = val };
            t.Changed += (s, e) => set(t.Checked);
            content.Controls.Add(t);
            return t;
        }

        Slider Sld(int val, int min, int max, int x, int y, int w, Action<int> set)
        {
            var s = new Slider { Location = new Point(x, y), Width = w, Min = min, Max = max, Value = val };
            s.Changed += (e, a) => set((int)s.Value);
            content.Controls.Add(s);
            return s;
        }

        void Line(int y)
        {
            content.Controls.Add(new Panel { BackColor = Theme.Line, Height = 1, Left = 4, Width = content.Width - 40, Top = y, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right });
        }

        void PageAim(ref int y)
        {
            content.Controls.Add(Ui.Head("aimbot", 4, y)); y += 24;
            content.Controls.Add(Ui.Row("Enable", 4, y, 200));
            Tog(cfg.AimEnable, 360, y, v => cfg.AimEnable = v); y += 32;
            content.Controls.Add(Ui.Row("Smooth", 4, y, 200));
            var v = new Label { Text = cfg.Smooth.ToString(), Left = 360, Top = y + 2, AutoSize = true, ForeColor = Theme.Dim };
            Sld(cfg.Smooth, 1, 20, 4, y + 24, 350, n => { cfg.Smooth = n; v.Text = n.ToString(); });
            content.Controls.Add(v); y += 56;
            content.Controls.Add(Ui.Row("FOV", 4, y, 200));
            Sld(cfg.AimFov, 10, 360, 4, y + 24, 350, n => cfg.AimFov = n); y += 56;
            content.Controls.Add(Ui.Row("Silent", 4, y, 200));
            Tog(cfg.Silent, 360, y, b => cfg.Silent = b); y += 32;
            content.Controls.Add(Ui.Row("Recoil control", 4, y, 200));
            Tog(cfg.Recoil, 360, y, b => cfg.Recoil = b); y += 32;
            content.Controls.Add(Ui.Row("Bone", 4, y, 200));
            var bone = new ComboBox { Left = 300, Top = y - 2, Width = 120, DropDownStyle = ComboBoxStyle.DropDownList, BackColor = Theme.Card, ForeColor = Theme.Text, FlatStyle = FlatStyle.Flat };
            bone.Items.AddRange(new object[] { "Head", "Neck", "Chest", "Nearest" });
            bone.SelectedItem = cfg.Bone ?? "Head";
            bone.SelectedIndexChanged += (s, e) => cfg.Bone = bone.SelectedItem.ToString();
            content.Controls.Add(bone); y += 40;
        }

        void PageVisuals(ref int y)
        {
            content.Controls.Add(new Label { Text = "esp", ForeColor = Theme.Dim, AutoSize = true, Left = 4, Top = y }); y += 22;
            content.Controls.Add(Ui.Row("Enable Esp", 4, y, 200));
            Tog(cfg.EspEnable, 360, y, b => cfg.EspEnable = b); y += 32;
            content.Controls.Add(new Label { Text = "box", ForeColor = Theme.Dim, AutoSize = true, Left = 4, Top = y }); y += 22;
            content.Controls.Add(Ui.Row("Box", 4, y, 200));
            Tog(cfg.Box, 360, y, b => cfg.Box = b); y += 32;
            content.Controls.Add(Ui.Row("Enemy Visible", 4, y, 200));
            var vis = new ColorBox { Left = 320, Top = y, Value = Color.FromArgb(cfg.VisColor) };
            vis.Changed += (s, e) => cfg.VisColor = vis.Value.ToArgb();
            content.Controls.Add(vis);
            var hid = new ColorBox { Left = 370, Top = y, Value = Color.FromArgb(cfg.HideColor) };
            hid.Changed += (s, e) => cfg.HideColor = hid.Value.ToArgb();
            content.Controls.Add(hid);
            Tog(cfg.EnemyVisible, 420, y, b => { cfg.EnemyVisible = b; if (b) hid.HideBox(); });
            y += 32;
            content.Controls.Add(Ui.Row("Type", 4, y, 200));
            var type = new ComboBox { Left = 240, Top = y - 2, Width = 150, DropDownStyle = ComboBoxStyle.DropDownList, BackColor = Theme.Card, ForeColor = Theme.Text, FlatStyle = FlatStyle.Flat };
            type.Items.AddRange(new object[] { "Full", "Corner", "3D" });
            type.SelectedItem = cfg.BoxType;
            type.SelectedIndexChanged += (s, e) => cfg.BoxType = type.SelectedItem.ToString();
            content.Controls.Add(type); y += 36;
            content.Controls.Add(Ui.Row("Thickness", 4, y, 200));
            var tv = new Label { Text = cfg.Thickness.ToString(), Left = 360, Top = y + 2, AutoSize = true, ForeColor = Theme.Dim };
            Sld(cfg.Thickness, 1, 5, 4, y + 24, 300, n => { cfg.Thickness = n; tv.Text = n.ToString(); });
            content.Controls.Add(tv); y += 52;
            content.Controls.Add(Ui.Row("Rounding", 4, y, 200));
            var rv = new Label { Text = cfg.Rounding.ToString(), Left = 360, Top = y + 2, AutoSize = true, ForeColor = Theme.Dim };
            Sld(cfg.Rounding, 0, 20, 4, y + 24, 300, n => { cfg.Rounding = n; rv.Text = n.ToString(); });
            content.Controls.Add(rv); y += 52;
            foreach (var pair in new (string, bool, Action<bool>)[]
            {
                ("Fill", cfg.Fill, b => cfg.Fill = b),
                ("Glow", cfg.Glow, b => cfg.Glow = b),
                ("Gradient", cfg.Gradient, b => cfg.Gradient = b),
                ("Skeleton", cfg.Skeleton, b => cfg.Skeleton = b),
                ("HP", cfg.Hp, b => cfg.Hp = b),
                ("Distance", cfg.Dist, b => cfg.Dist = b),
                ("Names", cfg.Names, b => cfg.Names = b)
            })
            {
                content.Controls.Add(Ui.Row(pair.Item1, 4, y, 200));
                Tog(pair.Item2, 360, y, pair.Item3); y += 32;
            }
        }

        void PageMisc(ref int y)
        {
            content.Controls.Add(Ui.Row("Third Person", 4, y, 200));
            Tog(cfg.ThirdPerson, 360, y, b => cfg.ThirdPerson = b); y += 32;
            content.Controls.Add(Ui.Row("Backtrack", 4, y, 200));
            var bt = new Label { Text = cfg.Backtrack + " ms", Left = 300, Top = y + 2, AutoSize = true, ForeColor = Theme.Dim };
            Sld(cfg.Backtrack, 0, 200, 4, y + 24, 300, n => { cfg.Backtrack = n; bt.Text = n + " ms"; });
            content.Controls.Add(bt); y += 52;
            content.Controls.Add(Ui.Row("Chams", 4, y, 200));
            Tog(cfg.Chams, 360, y, b => cfg.Chams = b); y += 32;
            content.Controls.Add(Ui.Row("Max Distance", 4, y, 200));
            var md = new Label { Text = cfg.MaxDist.ToString(), Left = 300, Top = y + 2, AutoSize = true, ForeColor = Theme.Dim };
            Sld(cfg.MaxDist, 100, 4300, 4, y + 24, 300, n => { cfg.MaxDist = n; md.Text = n.ToString(); });
            content.Controls.Add(md); y += 52;
        }

        void PageConfigs(ref int y)
        {
            content.Controls.Add(Ui.Row("Профиль", 4, y, 200));
            var name = new TextBox { Left = 240, Top = y - 2, Width = 180, Text = "default", BackColor = Theme.Card, ForeColor = Theme.Text, BorderStyle = BorderStyle.FixedSingle };
            content.Controls.Add(name); y += 36;

            content.Controls.Add(new Button { Text = "Загрузить", Left = 4, Top = y, Width = 120, Height = 28, FlatStyle = FlatStyle.Flat, BackColor = Theme.Card, ForeColor = Theme.Text });
            ((Button)content.Controls[content.Controls.Count - 1]).Click += (s, e) =>
            {
                try
                {
                    cfg = Cfg.FromText(File.ReadAllText(Cfg.PathFor(name.Text)));
                    ShowPage("visuals");
                    Log("загружен профиль: " + name.Text);
                }
                catch (Exception ex) { Log("ошибка: " + ex.Message); }
            };
            content.Controls.Add(new Button { Text = "Сохранить", Left = 132, Top = y, Width = 120, Height = 28, FlatStyle = FlatStyle.Flat, BackColor = Theme.Card, ForeColor = Theme.Text });
            ((Button)content.Controls[content.Controls.Count - 1]).Click += (s, e) =>
            {
                cfg.Save(name.Text);
                Log("сохранён профиль: " + name.Text);
            };
            y += 40;
            content.Controls.Add(new Button { Text = "Тянуть список скинов", Left = 4, Top = y, Width = 248, Height = 28, FlatStyle = FlatStyle.Flat, BackColor = Theme.Card, ForeColor = Theme.Text });
            ((Button)content.Controls[content.Controls.Count - 1]).Click += (s, e) =>
            {
                Log(Res.Pull(dev, cfg.Package));
                Log("скинов в базе: " + Res.Items.Count);
            };
            y += 40;
            content.Controls.Add(new TextBox
            {
                Name = "log",
                Left = 4,
                Top = y,
                Width = content.Width - 40,
                Height = 140,
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                ReadOnly = true,
                BackColor = Theme.Card,
                ForeColor = Theme.Dim,
                BorderStyle = BorderStyle.FixedSingle,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            });
        }

        void PageSettings(ref int y)
        {
            content.Controls.Add(Ui.Row("Host", 4, y, 200));
            var host = new TextBox { Left = 200, Top = y - 2, Width = 180, Text = cfg.Host, BackColor = Theme.Card, ForeColor = Theme.Text, BorderStyle = BorderStyle.FixedSingle };
            host.TextChanged += (s, e) => cfg.Host = host.Text;
            content.Controls.Add(host); y += 34;
            content.Controls.Add(Ui.Row("Порт", 4, y, 200));
            var port = new TextBox { Left = 200, Top = y - 2, Width = 100, Text = cfg.Port.ToString(), BackColor = Theme.Card, ForeColor = Theme.Text, BorderStyle = BorderStyle.FixedSingle };
            port.TextChanged += (s, e) => { if (int.TryParse(port.Text, out int p)) cfg.Port = p; };
            content.Controls.Add(port); y += 34;
            content.Controls.Add(Ui.Row("Пакет", 4, y, 200));
            var pkg = new TextBox { Left = 200, Top = y - 2, Width = 260, Text = cfg.Package, BackColor = Theme.Card, ForeColor = Theme.Text, BorderStyle = BorderStyle.FixedSingle };
            pkg.TextChanged += (s, e) => cfg.Package = pkg.Text;
            content.Controls.Add(pkg); y += 34;
            content.Controls.Add(Ui.Row("FOV экрана", 4, y, 200));
            Sld(cfg.Fov, 60, 360, 4, y + 24, 300, n => cfg.Fov = n); y += 54;
        }

        // ---------- превью ----------
        void DrawPreview(object s, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int w = preview.Width - 28, h = 300, top = 24;
            var r = new Rectangle(14, top, w, h);
            using (var p = new Pen(Theme.Line)) g.DrawRectangle(p, r);

            int cx = r.X + r.Width / 2;
            using var body = new Pen(cfg.VisColor == 0 ? Theme.Ok : Color.FromArgb(cfg.VisColor), 2);
            g.DrawEllipse(body, cx - 14, r.Y + 30, 28, 28);
            g.DrawLine(body, cx, r.Y + 58, cx, r.Y + 150);
            g.DrawLine(body, cx - 34, r.Y + 85, cx + 34, r.Y + 85);
            g.DrawLine(body, cx, r.Y + 150, cx - 24, r.Y + 215);
            g.DrawLine(body, cx, r.Y + 150, cx + 24, r.Y + 215);

            using var dim = new SolidBrush(Theme.Dim);
            g.DrawString("Player", Theme.Font, dim, cx - 18, r.Y + 6);
            g.DrawString(Res.Items.Count > 0 ? Res.Items[0] : "—", Theme.Font, dim, cx - 26, r.Bottom + 10);
            g.DrawString(cfg.MaxDist + " m", Theme.Font, dim, cx - 26, r.Bottom + 28);
        }
    }
}
