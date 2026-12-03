using System;
using System.Drawing;
using System.IO;
using System.Text.Json;

namespace SO2Tool
{
    public class Cfg
    {
        public string Host { get; set; } = "127.0.0.1";
        public int Port { get; set; } = 5555;
        public string Package { get; set; } = "com.axlebolt.standoff2";
        public string Profile { get; set; } = "default";
        public bool AutoConnect { get; set; }

        public bool AimEnable { get; set; }
        public bool AimSmooth { get; set; } = true;
        public int AimFov { get; set; } = 60;
        public int Smooth { get; set; } = 5;
        public bool Silent { get; set; }
        public string Bone { get; set; } = "Head";
        public bool Recoil { get; set; }

        public bool ThirdPerson { get; set; }
        public int Backtrack { get; set; }
        public bool EspEnable { get; set; } = true;
        public bool Box { get; set; } = true;
        public bool EnemyVisible { get; set; } = true;
        public string BoxType { get; set; } = "Full";
        public int Thickness { get; set; } = 1;
        public int Rounding { get; set; }
        public bool Fill { get; set; }
        public bool Glow { get; set; }
        public bool Gradient { get; set; }

        public bool Skeleton { get; set; } = true;
        public bool Hp { get; set; } = true;
        public bool Dist { get; set; } = true;
        public bool Names { get; set; } = true;
        public bool Chams { get; set; }
        public int MaxDist { get; set; } = 2500;
        public int Fov { get; set; } = 360;

        public int VisColor { get; set; } = Color.FromArgb(110, 194, 78).ToArgb();
        public int HideColor { get; set; } = Color.FromArgb(225, 75, 75).ToArgb();

        static string Root => AppDomain.CurrentDomain.BaseDirectory;

        public static string PathFor(string profile) =>
            Path.Combine(Root, "profiles", profile + ".json");

        public static Cfg Load()
        {
            string f = Path.Combine(Root, "config.json");
            try
            {
                if (File.Exists(f)) return JsonSerializer.Deserialize<Cfg>(File.ReadAllText(f)) ?? new Cfg();
            }
            catch { }
            return new Cfg();
        }

        public void Save(string name = null)
        {
            try
            {
                string dir = Path.Combine(Root, "profiles");
                Directory.CreateDirectory(dir);
                File.WriteAllText(PathFor(name ?? Profile), Dump());
            }
            catch { }
        }

        public string Dump() => JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });

        public static Cfg FromText(string text) =>
            JsonSerializer.Deserialize<Cfg>(text) ?? new Cfg();
    }
}
