using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace SO2Link;

public class MainForm : Form
{
    readonly TextBox port = new("5555");
    readonly ComboBox dev = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 320 };
    readonly RichTextBox log = new() { Dock = DockStyle.Fill, ReadOnly = true, BackColor = Color.FromArgb(21,24,29), ForeColor = Color.Gainsboro };
    string adb = "adb";
    Cfg cfg = new();

    public MainForm()
    {
        Text = "SO2 Link"; Width = 720; Height = 520; BackColor = Color.FromArgb(29,34,42);
        var top = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 84, Padding = new(8) };
        var l1 = new Label { Text = "Порт ADB:", ForeColor = Color.Gainsboro, AutoSize = true, Margin = new(0,8,0,0) };
        port.Width = 70;
        var bConn = Btn("Подключить", Connect);
        var bDev = Btn("Устройства", () => Run($"{adb} devices"));
        var bPush = Btn("Отправить профиль", Push);
        var bPlay = Btn("Запустить игру", () => Run($"{adb} -s {Ser()} shell monkey -p {cfg.adb.package} 1"));
        dev.Width = 240;
        top.Controls.AddRange(new Control[] { l1, port, bConn, bDev, dev, bPush, bPlay });
        Controls.Add(log); Controls.Add(top);

        var adbPath = Path.Combine(AppContext.BaseDirectory, "adb.exe");
        if (File.Exists(adbPath)) adb = $"\"{adbPath}\"";
        cfg = Cfg.Load(Path.Combine(AppContext.BaseDirectory, "config.json"));
        port.Text = cfg.adb.port.ToString();
        Say("Готов. Включи отладку по ADB в BlueStacks и жми «Подключить».");
    }

    Button Btn(string t, Action a) { var b = new Button { Text = t, AutoSize = true, Margin = new(4,2,4,2) }; b.Click += (_, _) => a(); return b; }
    string Ser() => $"{(dev.SelectedItem?.ToString() ?? cfg.Serial())}";

    void Say(string s) => log.AppendText($"[{DateTime.Now:HH:mm:ss}] {s}\n");

    void Run(string args)
    {
        try
        {
            var psi = new ProcessStartInfo(adb, args) { RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false, CreateNoWindow = true };
            using var p = Process.Start(psi)!;
            var o = p.StandardOutput.ReadToEnd() + p.StandardError.ReadToEnd();
            p.WaitForExit();
            Say($"$ {args}\n{o.Trim()}");
            if (args.Contains("devices"))
            {
                dev.Items.Clear();
                foreach (var line in o.Split('\n'))
                {
                    var t = line.Trim();
                    if (t.Length > 8 && t.Contains('\t')) dev.Items.Add(t.Split('\t')[0]);
                }
                if (dev.Items.Count > 0) dev.SelectedIndex = 0;
            }
        }
        catch (Exception e) { Say("Ошибка ADB: " + e.Message + "\nПоложи adb.exe рядом с программой."); }
    }

    void Connect()
    {
        cfg.adb.port = int.TryParse(port.Text, out var p) ? p : 5555;
        Run($"{adb} kill-server"); Run($"{adb} start-server");
        Run($"{adb} connect 127.0.0.1:{cfg.adb.port}");
        if (dev.Items.Count > 0) Run($"{adb} -s {Ser()} shell getprop ro.product.model");
    }

    void Push()
    {
        var local = Path.Combine(AppContext.BaseDirectory, "config.json");
        if (!File.Exists(local)) { Say("Нет config.json рядом с exe — сначала экспортируй его с сайта."); return; }
        var c = Cfg.Load(local);
        Say($"Профиль: {c.weapons.Count} позиций оружия.");
        Run($"{adb} -s {Ser()} shell mkdir -p /sdcard/so2tool");
        Run($"{adb} -s {Ser()} push \"{local}\" {c.adb.remote}");
        Run($"{adb} -s {Ser()} shell ls -l /sdcard/so2tool");
        Say("Профиль в устройстве. Дальше применяем скины по offsets в MRes.cs.");
    }

    [STAThread] static void Main() => Application.Run(new MainForm());
}
