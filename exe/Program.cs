using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace SO2Tool
{
    public class Overlay : Form
    {
        // ← OFFSET: править под версию. Базовый адрес клиента и цепочка сущностей
        const int OFF_LOCAL_PTR = 0x0;     // ← OFFSET
        const int OFF_ENTITY_LIST = 0x0;   // ← OFFSET
        const int ENT_POS = 0x0;           // ← OFFSET
        const int ENT_HP = 0x0;            // ← OFFSET
        const int ENT_TEAM = 0x0;          // ← OFFSET
        const int ENT_STEP = 0x0;          // ← OFFSET

        [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h, IntPtr i, int x, int y, int cx, int cy, uint f);
        static readonly IntPtr TOP = new(-1);

        Cfg cfg;
        readonly string cfgPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config.json");

        public Overlay()
        {
            FormBorderStyle = FormBorderStyle.None;
            WindowState = FormWindowState.Maximized;
            TopMost = true;
            BackColor = Color.Black;
            TransparencyKey = Color.Black;
            ShowInTaskbar = false;
            SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            LoadCfg();
            var w = new FileSystemWatcher(Path.GetDirectoryName(cfgPath)!) { Filter = "config.json" };
            w.Changed += (_, _) => { Thread.Sleep(150); LoadCfg(); };
            w.EnableRaisingEvents = true;
            Attach();
            new System.Windows.Forms.Timer { Interval = 16, Enabled = true }.Tick += (_, _) => Invalidate();
        }

        void LoadCfg()
        {
            try { cfg = Cfg.Load(cfgPath); if (InvokeRequired) Invoke(() => Text = "SO2Tool"); else Text = "SO2Tool"; }
            catch { cfg = new Cfg(); }
        }

        async void Attach()
        {
            while (!MRes.Attach("HD-Player"))
            {
                await Task.Delay(3000);
                if (!Visible) return;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (cfg == null || MRes.H == IntPtr.Zero) return;
            var gfx = e.Graphics;
            gfx.SmoothingMode = cfg.visual.smooth ? SmoothingMode.AntiAlias : SmoothingMode.None;
            int th = Math.Clamp(cfg.visual.thick, 1, 6);
            var pen = new Pen(Color.Lime, th);

            try
            {
                var baseAddr = MRes.Base("HD-Player");
                if (baseAddr == IntPtr.Zero) return;
                var local = MRes.Read<IntPtr>(baseAddr + OFF_LOCAL_PTR);
                if (local == IntPtr.Zero) return;
                var lp = MRes.Read<Vec2>(local + ENT_POS);
                var list = MRes.Read<IntPtr>(baseAddr + OFF_ENTITY_LIST);
                if (list == IntPtr.Zero) return;

                int cx = ClientSize.Width / 2, cy = ClientSize.Height / 2;

                for (int i = 0; i < 96; i++)
                {
                    var ent = MRes.Read<IntPtr>(list + i * ENT_STEP);
                    if (ent == IntPtr.Zero || ent == local) continue;
                    var pos = MRes.Read<Vec2>(ent + ENT_POS);
                    int hp = MRes.Read<int>(ent + ENT_HP);
                    if (hp <= 0 || hp > 1000) continue;

                    float d = (float)Math.Sqrt(Math.Pow(pos.x - lp.x, 2) + Math.Pow(pos.y - lp.y, 2));
                    if (d > cfg.esp.maxDist) continue;

                    int sx = cx + (int)((pos.x - lp.x) * 3);
                    int sy = cy - (int)((pos.y - lp.y) * 3);

                    if (cfg.esp.box)
                        gfx.DrawRectangle(pen, sx - 22, sy - 46, 44, 92);
                    if (cfg.esp.hp)
                        gfx.FillRectangle(Brushes.Red, sx - 26, sy - 46,
                            4, (int)(92f * Math.Min(hp, 100) / 100));
                    if (cfg.esp.dist)
                        gfx.DrawString($"{d:0}m", SystemFonts.DefaultFont, Brushes.White, sx + 24, sy);
                    if (cfg.esp.name)
                        gfx.DrawString("bot", SystemFonts.DefaultFont, Brushes.White, sx - 8, sy - 58);
                }
            }
            catch { }
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct Vec2 { public float x, y; }

    static class Start
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.Run(new Overlay());
        }
    }
}
