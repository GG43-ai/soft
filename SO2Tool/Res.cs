using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace SO2Tool
{
    static class Res
    {
        static List<string> items = new List<string>
        {
            "AKR", "M4A1-S", "AWM", "M110", "FAMAS",
            "Karambit", "Butterfly", "M9 Bayonet",
            "CT_Default", "T_Default"
        };

        public static List<string> Items => items;

        public static void Load()
        {
            try
            {
                string f = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "items.json");
                if (!File.Exists(f)) return;
                var list = JsonSerializer.Deserialize<List<string>>(File.ReadAllText(f));
                if (list == null || list.Count == 0) return;
                items.Clear();
                foreach (var s in list)
                    if (!string.IsNullOrWhiteSpace(s)) items.Add(s);
            }
            catch { }
        }

        public static string Pull(string dev, string pkg)
        {
            var sb = new System.Text.StringBuilder();
            string tmp = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tmp");
            Directory.CreateDirectory(tmp);

            string pathOut = Adb.Run("-s " + dev + " shell pm path " + pkg);
            var m = Regex.Match(pathOut, @"package:(.+)");
            if (!m.Success) return "пакет не найден: " + pathOut;
            string apk = m.Groups[1].Value.Trim();

            Adb.Run("-s " + dev + " pull \"" + apk + "\" \"" + Path.Combine(tmp, "base.apk") + "\"");
            sb.AppendLine("APK: " + apk);

            try
            {
                using var z = ZipFile.OpenRead(Path.Combine(tmp, "base.apk"));
                foreach (var e in z.Entries)
                {
                    if (!Regex.IsMatch(e.FullName, @"assets/.*\.(json|txt|bytes)$")) continue;
                    string outPath = Path.Combine(tmp, e.FullName.Replace('/', '_'));
                    try { e.ExtractToFile(outPath, true); } catch { }
                }
            }
            catch (Exception ex) { return "ошибка распаковки: " + ex.Message; }

            var found = new HashSet<string>();
            foreach (var f in Directory.GetFiles(tmp))
            {
                string t;
                try { t = File.ReadAllText(f); } catch { continue; }
                foreach (Match m2 in Regex.Matches(t, "\"(skin|name)\"\\s*:\\s*\"([^\"]{2,40})\""))
                    found.Add(m2.Groups[2].Value);
            }

            if (found.Count > 0)
            {
                items.Clear();
                items.AddRange(found);
                File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "items.json"),
                    JsonSerializer.Serialize(items, new JsonSerializerOptions { WriteIndented = true }));
            }

            sb.AppendLine("найдено: " + found.Count);
            return sb.ToString();
        }
    }
}
