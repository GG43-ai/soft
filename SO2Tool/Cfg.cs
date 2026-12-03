using System;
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

        public bool AimEnable { get; set; }
        public int AimSmooth { get; set; } = 5;
        public int AimFov { get; set; } = 60;
        public bool Silent { get; set; }
        public string Bone { get; set; } = "Head";

        public bool ThirdPerson { get; set; }
        public int Backtrack { get; set; }
        public bool EspEnable { get; set; } = true;
        public bool Box { get; set; } = true;
        public bool EnemyVisible { get; set; } = true;
        public string BoxType { get; set; } = "Full";
        public float Thickness { get; set; } = 1f;
        public int Rounding { get; set; }
        public bool Fill { get; set; }
        public bool Glow { get; set; }
        public bool Gradient { get; set; }

        public bool Skeleton { get; set; } = true;
        public bool Hp { get; set; } = true;
        public bool Dist { get; set; } = true;
        public bool Names { get; set; } = true;
        public int MaxDist { get; set; } = 2500;
        public int Fov { get; set; } = 360;

        public int VisColor { get; set; } = unchecked((int)0xFF6EC24E);
        public int HideColor { get; set; } = unchecked((int)0xFFE14B4B);

        static string FilePath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config.json");

        public static Cfg Load()
        {
            try
            {
                if (File.Exists(FilePath))
                    return JsonSerializer.Deserialize<Cfg>(File.ReadAllText(FilePath)) ?? new Cfg();
            }
            catch { }
            return new Cfg();
        }

        public void Save()
        {
            try
            {
                File.WriteAllText(FilePath, JsonSerializer.Serialize(this,
                    new JsonSerializerOptions { WriteIndented = true }));
            }
            catch { }
        }
    }
}
