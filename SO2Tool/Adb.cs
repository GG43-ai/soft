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
                p.WaitForExit(10000);
                return o.Trim();
            }
            catch (Exception e) { return "ERR: " + e.Message; }
        }

        public static bool Device(string host, int port) =>
            Run("-s " + host + ":" + port + " shell echo ok").Contains("ok");
    }
}
