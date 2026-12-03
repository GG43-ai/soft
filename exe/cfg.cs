using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace SO2Link;

public class Weapon { public string id { get; set; } = ""; public string skin { get; set; } = "";
    public string rarity { get; set; } = ""; public int stattrak { get; set; }
    public List<string> stickers { get; set; } = new(); public string charm { get; set; } = ""; }

public class AdbCfg { public string host { get; set; } = "127.0.0.1"; public int port { get; set; } = 5555;
    public string package { get; set; } = "com.axlebolt.standoff2";
    public string remote { get; set; } = "/sdcard/so2tool/config.json"; }

public class Esp { public bool box { get; set; } public bool corners { get; set; } public bool skeleton { get; set; }
    public bool hp { get; set; } public bool dist { get; set; } public bool name { get; set; }
    public int maxDist { get; set; } = 2500; public int fov { get; set; } = 360; }

public class Visual { public int thick { get; set; } = 1; public int fill { get; set; } = 40;
    public bool smooth { get; set; } public bool xray { get; set; } }

public class Cfg
{
    public AdbCfg adb { get; set; } = new();
    public List<Weapon> weapons { get; set; } = new();
    public Esp esp { get; set; } = new();
    public Visual visual { get; set; } = new();

    static readonly JsonSerializerOptions O = new() { WriteIndented = true };

    public static Cfg Load(string path)
    {
        if (!File.Exists(path)) return new Cfg();
        return JsonSerializer.Deserialize<Cfg>(File.ReadAllText(path), O) ?? new Cfg();
    }

    public void Save(string path) => File.WriteAllText(path, JsonSerializer.Serialize(this, O));

    public string Serial() => $"{adb.host}:{adb.port}";
}
