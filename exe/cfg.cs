using System.Text.Json;

namespace SO2Tool
{
    public class Weapon
    {
        public string id { get; set; } = "";
        public string skin { get; set; } = "";
        public string rarity { get; set; } = "";
        public int stattrak { get; set; }
        public List<string> stickers { get; set; } = new();
        public string charm { get; set; } = "";
    }

    public class Esp
    {
        public bool box { get; set; } = true;
        public bool corners { get; set; }
        public bool skeleton { get; set; }
        public bool hp { get; set; }
        public bool dist { get; set; }
        public bool name { get; set; }
        public int maxDist { get; set; } = 2500;
        public int fov { get; set; } = 360;
    }

    public class Visual
    {
        public int thick { get; set; } = 1;
        public int fill { get; set; } = 40;
        public bool smooth { get; set; } = true;
        public bool xray { get; set; } = true;
    }

    public class Cfg
    {
        public List<Weapon> weapons { get; set; } = new();
        public Esp esp { get; set; } = new();
        public Visual visual { get; set; } = new();

        public static Cfg Load(string path)
        {
            if (!File.Exists(path)) return new Cfg();
            return JsonSerializer.Deserialize<Cfg>(File.ReadAllText(path)) ?? new Cfg();
        }
    }
}
