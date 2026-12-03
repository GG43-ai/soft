using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace SO2Tool
{
    public class MainForm : Form
    {
        Cfg cfg;
        Panel side, host, bottom, right;
        Page[] pages;
        Button[] nav;
        Label state, dot, fps, clock;
        Timer clockTimer;
        Preview preview;
        int page;
        int frames;

        public MainForm()
        {
            string local = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "adb", "adb.exe");
            if (File.Exists(local)) Adb.Path = local;

            cfg = Cfg.Load();

            Text = "Aphelium";
            ClientSize = new Size(980, 620);
            MinimumSize = new Size(880, 540);
            BackColor = Ui.Bg;
            ForeColor = Ui.Text;
            Font = new Font("Segoe UI", 9);
            StartPosition = FormStartPosition.CenterScreen;
            KeyPreview = true;

            BuildBottom();
            BuildSide();
            BuildRight();
            BuildHost();

            FormClosing += (s, e) => cfg.Save();
            clockTimer = new Timer { Interval = 1000 };
            clockTimer.Tick += (s, e) => { clock.Text = DateTime.Now.ToString("HH:mm:ss"); fps.Text = Frames() + " FPS"; };
            clockTimer.Start();
            SetPage(1);
        }

        string Frames()
        {
            string v = frames.ToString();
            frames = 0;
            return v;
        }

        void BuildBottom()
        {
            bottom = new Panel { Dock = DockStyle.Bottom, Height = 30, BackColor = Color.FromArgb(22, 25, 30) };
            bottom.Paint += (s, e) =>
            {
                e.Graphics.DrawLine(new Pen(Ui.Line), 0, 0, bottom.Width, 0);
                frames++;
            };

            dot = new Label { Text = "●", ForeColor = Ui.Mute, AutoSize = true, Location = new Point(12, 7) };
            state = new Label { Text = "ADB: не подключено", ForeColor = Ui.Mute, AutoSize = true, Location = new Point(26, 7) };

            var port = new Label { Text = cfg.Host + ":" + cfg.Port, ForeColor = Ui.Mute, AutoSize = true, Location = new Point(160, 7) };

            var conn = Small("Подключить", 240);
            conn.Click += (s, e) =>
            {
                Adb.Run("kill-server");
                Adb.Run("start-server");
                string r = Adb.Run("connect " + cfg.Host + ":" + cfg.Port);
                if (r.Contains("connected")) { dot.ForeColor = Color.FromArgb(110, 194, 78); state.Text = "ADB: подключено"; }
                else { dot.ForeColor = Color.FromArgb(225, 75, 75); state.Text = "ADB: ошибка"; }
            };

            var inj = Small("Инжект", 330);
            inj.Click += (s, e) =>
            {
                string r = Adb.Run("-s " + cfg.Host + ":" + cfg.Port + " shell monkey -p " + cfg.Package + " -c android.intent.category.LAUNCHER 1");
                state.Text = r.Length == 0 ? "Инжект: запуск" : "Инжект: ошибка";
            };

            var save = Small("Сохранить", 410);
            save.Click += (s, e) => { cfg.Save(); state.Text = "Конфиг сохранён"; };

            var prof = new Label { Text = "профиль: " + cfg.Profile, ForeColor = Ui.Mute, AutoSize = true, Location = new Point(500, 7) };

            fps = new Label { ForeColor = Ui.Mute, AutoSize = true, Location = new Point(bottom.Width - 130, 7), Anchor = AnchorStyles.Top | AnchorStyles.Right };
            clock = new Label { ForeColor = Ui.Mute, AutoSize = true, Location = new Point(bottom.Width - 74, 7), Anchor = AnchorStyles.Top | AnchorStyles.Right };
            clock.Text = DateTime.Now.ToString("HH:mm:ss");

            bottom.Controls.AddRange(new Control[] { dot, state, port, conn, inj, save, prof, fps, clock });
            Controls.Add(bottom);
        }

        Button Small(string t, int x)
        {
            var b = new Button
            {
                Text = t,
                Location = new Point(x, 4),
                Height = 22,
                Width = 82,
                FlatStyle = FlatStyle.Flat,
                BackColor = Ui.Row,
                ForeColor = Ui.Text,
                Font = new Font("Segoe UI", 8)
            };
            b.FlatAppearance.BorderColor = Ui.Line;
            return b;
        }

        void BuildSide()
        {
            side = new Panel { Dock = DockStyle.Left, Width = 176, BackColor = Color.FromArgb(16, 19, 23) };
            side.Paint += (s, e) => e.Graphics.DrawLine(new Pen(Ui.Line), side.Width - 1, 0, side.Width - 1, side.Height);

            var logo = new Label
            {
                Text = "Aphelium",
                Font = new Font("Segoe UI", 17, FontStyle.Bold | FontStyle.Italic),
                ForeColor = Ui.Text,
                AutoSize = true,
                Location = new Point(18, 18)
            };

            var line = new Panel { BackColor = Ui.Line, Height = 1, Width = 128, Location = new Point(18, 56) };

            side.Controls.Add(logo);
            side.Controls.Add(line);

            string[] names = { "aim", "visuals", "misc", "configs", "settings" };
            nav = new Button[names.Length];

            for (int i = 0; i < names.Length; i++)
            {
                int k = i;
                var b = new Button
                {
                    Text = names[i],
                    Location = new Point(12, 74 + i * 38),
                    Width = 150,
                    Height = 32,
                    FlatStyle = FlatStyle.Flat,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Padding = new Padding(12, 0, 0, 0),
                    BackColor = Color.FromArgb(16, 19, 23),
                    ForeColor = Ui.Text,
                    Font = new Font("Segoe UI", 10)
                };
                b.FlatAppearance.BorderSize = 0;
                b.FlatAppearance.MouseOverBackColor = Color.FromArgb(28, 33, 40);
                b.Click += (s, e) => SetPage(k);
                nav[i] = b;
                side.Controls.Add(b);
            }

            Controls.Add(side);
        }

        void BuildRight()
        {
            right = new Panel { Dock = DockStyle.Right, Width = 232, BackColor = Ui.Card, Padding = new Padding(12) };
            preview = new Preview { Dock = DockStyle.Fill };
            right.Controls.Add(preview);
            Controls.Add(right);
        }

        void BuildHost()
        {
            host = new Panel { Dock = DockStyle.Fill, BackColor = Ui.Bg, Padding = new Padding(12) };
            pages = new Page[5];

            var aim = new Page();
            aim.Head("aimbot");
            aim.Switch("Enable Aimbot", cfg.AimEnable, v => cfg.AimEnable = v);
            aim.Slide("Smooth", cfg.AimSmooth, 1, 30, "", v => cfg.AimSmooth = (int)v);
            aim.Pick("Bone", new[] { "Head", "Neck", "Chest", "Pelvis" }, cfg.Bone, v => cfg.Bone = v);
            aim.Slide("FOV", cfg.AimFov, 1, 360, "%", v => cfg.AimFov = (int)v);
            aim.Switch("Silent", cfg.Silent, v => cfg.Silent = v);
            aim.Switch("Visibility check", true, v => { });
            aim.Gap();

            var vis = new Page();
            vis.Switch("Third Person", cfg.ThirdPerson, v => cfg.ThirdPerson = v);
            vis.Slide("Backtrack", cfg.Backtrack, 0, 200, " ms", v => cfg.Backtrack = (int)v);
            vis.Gap();
            vis.Head("esp");
            vis.Switch("Enable Esp", cfg.EspEnable, v => cfg.EspEnable = v);
            vis.Head("box");
            vis.Switch("Box", cfg.Box, v => { cfg.Box = v; preview.Box = v; preview.Invalidate(); });
            vis.Colorr("Enemy Visible", cfg.VisColor, cfg.HideColor, (a, b) => { cfg.VisColor = a; cfg.HideColor = b; });
            vis.Pick("Type", new[] { "Full", "Corner", "3D" }, cfg.BoxType, v => cfg.BoxType = v);
            vis.Slide("Thickness", cfg.Thickness, 0.5f, 5, "", v => cfg.Thickness = v);
            vis.Slide("Rounding", cfg.Rounding, 0, 20, "", v => cfg.Rounding = (int)v);
            vis.Switch("Fill", cfg.Fill, v => cfg.Fill = v);
            vis.Switch("Glow", cfg.Glow, v => cfg.Glow = v);
            vis.Switch("Gradient", cfg.Gradient, v => cfg.Gradient = v);
            vis.Gap();
            var pb = vis.Btn("Players", 120); pb.Left = 16; pb.Top = vis.Controls[vis.Controls.Count - 1].Top + 16; vis.Controls.Add(pb);
            var wb = vis.Btn("World", 120);
            var cb = vis.Btn("Chams", 120);

            var misc = new Page();
            misc.Head("player");
            misc.Switch("Skeleton", cfg.Skeleton, v => { cfg.Skeleton = v; preview.Skeleton = v; preview.Invalidate(); });
            misc.Switch("Health", cfg.Hp, v => cfg.Hp = v);
            misc.Switch("Distance", cfg.Dist, v => cfg.Dist = v);
            misc.Switch("Names", cfg.Names, v => cfg.Names = v);
            misc.Slide("Max distance", cfg.MaxDist, 200, 4300, "", v => cfg.MaxDist = (int)v);
            misc.Slide("FOV", cfg.Fov, 60, 360, "%", v => cfg.Fov = (int)v);

            var conf = new Page();
            conf.Head("конфиги");
            conf.Row("Профиль", new Label { Text = cfg.Profile, AutoSize = true, ForeColor = Ui.Text });
            var s1 = conf.Btn("Сохранить профиль");
            var s2 = conf.Btn("Загрузить профиль");
            var s3 = conf.Btn("Сбросить настройки");
            s3.Click += (s, e) => { cfg = new Cfg(); cfg.Save(); state.Text = "Сброшено (перезапусти)"; };
            s1.Click += (s, e) => cfg.Save();
            s2.Click += (s, e) => { cfg = Cfg.Load(); state.Text = "Загружено"; };

            var set = new Page();
            set.Head("подключение");
            set.Row("Host", new TextBox { Text = cfg.Host, Width = 160, BackColor = Ui.Row, ForeColor = Ui.Text, BorderStyle = BorderStyle.FixedSingle });
            var pt = new TextBox { Text = cfg.Port.ToString(), Width = 80, BackColor = Ui.Row, ForeColor = Ui.Text, BorderStyle = BorderStyle.FixedSingle };
            set.Row("Port", pt);
            var pk = new TextBox { Text = cfg.Package, Width = 260, BackColor = Ui.Row, ForeColor = Ui.Text, BorderStyle = BorderStyle.FixedSingle };
            set.Row("Package", pk);
            var ap = set.Btn("Применить");
            ap.Click += (s, e) =>
            {
                cfg.Host = ((TextBox)set.Controls[1]).Text;
                cfg.Port = int.TryParse(pt.Text, out int p) ? p : 5555;
                cfg.Package = pk.Text;
                state.Text = "Настройки применены";
            };

            pages[0] = aim; pages[1] = vis; pages[2] = misc; pages[3] = conf; pages[4] = set;
            foreach (var p in pages) host.Controls.Add(p);
            Controls.Add(host);
        }

        void SetPage(int i)
        {
            page = i;
            for (int k = 0; k < pages.Length; k++)
            {
                pages[k].Visible = k == i;
                nav[k].BackColor = k == i ? Color.FromArgb(30, 36, 44) : Color.FromArgb(16, 19, 23);
                nav[k].ForeColor = k == i ? Ui.Acc : Ui.Text;
            }
        }
    }
}
