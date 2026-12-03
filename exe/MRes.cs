using System.Runtime.InteropServices;
using System.Text;

namespace SO2Tool
{
    public static class MRes
    {
        public const int PROCESS_ALL = 0x1F0FFF;

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern IntPtr OpenProcess(int acc, bool inh, int pid);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool ReadProcessMemory(IntPtr h, IntPtr addr,
            byte[] buf, int size, out IntPtr read);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool WriteProcessMemory(IntPtr h, IntPtr addr,
            byte[] buf, int size, out IntPtr written);

        [DllImport("kernel32.dll")]
        public static extern bool CloseHandle(IntPtr h);

        public static IntPtr H;
        public static int Pid;

        public static bool Attach(string exe)
        {
            var p = System.Diagnostics.Process.GetProcessesByName(exe);
            if (p.Length == 0) return false;
            Pid = p[0].Id;
            H = OpenProcess(PROCESS_ALL, false, Pid);
            return H != IntPtr.Zero;
        }

        public static bool Read(IntPtr addr, byte[] buf)
            => ReadProcessMemory(H, addr, buf, buf.Length, out _);

        public static T Read<T>(IntPtr addr) where T : struct
        {
            int n = Marshal.SizeOf<T>();
            var b = new byte[n];
            if (!Read(addr, b)) return default;
            return MemoryMarshal.Read<T>(b);
        }

        public static bool Write<T>(IntPtr addr, T val) where T : struct
        {
            int n = Marshal.SizeOf<T>();
            var b = new byte[n];
            MemoryMarshal.Write(b, ref val);
            return WriteProcessMemory(H, addr, b, n, out _);
        }

        public static IntPtr Base(string module)
        {
            var p = System.Diagnostics.Process.GetProcessById(Pid);
            foreach (System.Diagnostics.ProcessModule m in p.Modules)
                if (m.ModuleName.Equals(module, StringComparison.OrdinalIgnoreCase))
                    return m.BaseAddress;
            return IntPtr.Zero;
        }

        // Поиск сигнатуры в диапазоне, возвращает первый адрес
        public static IntPtr Scan(IntPtr start, int len, string sig)
        {
            var pat = sig.Split(' ').Select(s => s == "??" ? -1 : Convert.ToInt32(s, 16)).ToArray();
            var buf = new byte[len];
            if (!Read(start, buf)) return IntPtr.Zero;
            for (int i = 0; i <= len - pat.Length; i++)
            {
                bool ok = true;
                for (int j = 0; j < pat.Length; j++)
                    if (pat[j] != -1 && buf[i + j] != pat[j]) { ok = false; break; }
                if (ok) return (IntPtr)(start.ToInt64() + i);
            }
            return IntPtr.Zero;
        }

        public static string ReadStr(IntPtr addr, int max = 32)
        {
            var b = new byte[max];
            if (!Read(addr, b)) return "";
            int l = Array.IndexOf(b, (byte)0);
            return Encoding.UTF8.GetString(b, 0, l < 0 ? max : l);
        }
    }
}
