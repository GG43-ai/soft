using System;
using System.Diagnostics;

namespace SO2Tool
{
    static class Adb
    {
        public static string Path = "adb";

        public static string Run(string args)
        {
            try
            {
                var psi = new ProcessStartInfo(Path, args)
                {
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };
                using var p = Process.Start(psi);
                string o = p.StandardOutput.ReadToEnd() + p.StandardError.ReadToEnd();
                if (!p.WaitForExit(12000)) { try { p.Kill(); } catch { } }
                return o.Trim();
            }
            catch (Exception e) { return "ERR: " + e.Message; }
        }

        public static bool Device(string dev) => Run("-s " + dev + " shell echo ok").Contains("ok");

        public static string Connect(string host, int port)
        {
            Run("kill-server");
            Run("start-server");
            return Run("connect " + host + ":" + port);
        }
    }
}
