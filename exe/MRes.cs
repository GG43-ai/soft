using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace SO2Link;

// Читалка памяти процесса игры (BlueStacks + Standoff 2, Unity il2cpp).
public static class MRes
{
    [DllImport("kernel32.dll")] static extern IntPtr OpenProcess(uint a, bool i, int p);
    [DllImport("kernel32.dll")] static extern bool ReadProcessMemory(IntPtr h, IntPtr a, byte[] b, int s, out int r);
    [DllImport("kernel32.dll")] static extern bool CloseHandle(IntPtr h);

    public static IntPtr Attach(string proc)
    {
        var p = Process.GetProcessesByName(proc);
        if (p.Length == 0) return IntPtr.Zero;
        return OpenProcess(0x10 | 0x400, false, p[0].Id); // ← VM_READ | QUERY
    }

    public static void Detach(IntPtr h) { if (h != IntPtr.Zero) CloseHandle(h); }

    public static T Read<T>(IntPtr h, IntPtr addr) where T : struct
    {
        int sz = Marshal.SizeOf<T>();
        var buf = new byte[sz];
        if (!ReadProcessMemory(h, addr, buf, sz, out int r) || r != sz) return default;
        var gc = GCHandle.Alloc(buf, GCHandleType.Pinned);
        try { return Marshal.PtrToStructure<T>(gc.AddrOfPinnedObject()); }
        finally { gc.Free(); }
    }

    // Поиск массива байт в регионе — для пересчёта offsets
    public static List<IntPtr> Scan(IntPtr h, IntPtr start, int size, byte[] pattern)
    {
        var res = new List<IntPtr>();
        var buf = new byte[size];
        if (!ReadProcessMemory(h, start, buf, size, out int r)) return res;
        for (int i = 0; i <= r - pattern.Length; i++)
        {
            bool ok = true;
            for (int j = 0; j < pattern.Length; j++) if (buf[i + j] != pattern[j]) { ok = false; break; }
            if (ok) res.Add(start + i);
        }
        return res;
    }

    public static string ReadStr(IntPtr h, IntPtr addr, int len)
    {
        var buf = new byte[len];
        ReadProcessMemory(h, addr, buf, len, out int r);
        return System.Text.Encoding.UTF8.GetString(buf, 0, r).TrimEnd('\0');
    }
}

// Адреса ниже — Unity il2cpp. Значения меняются с патчем игры.
public static class Offs
{
    public const string Proc = "HD-Player";   // ← OFFSET: имя процесса BlueStacks (или BlueStacksApp)
    public static IntPtr LocalPlayer = 0x0;   // ← OFFSET: статик-указатель локального игрока
    public static IntPtr EntList     = 0x0;   // ← OFFSET: база списка сущностей
    public static int    EntStride   = 0x8;   // ← OFFSET: шаг списка
    public static int    EntCount    = 0x0;   // ← OFFSET: количество
    public static int    Hp          = 0x0;   // ← OFFSET
    public static int    Team        = 0x0;   // ← OFFSET
    public static int    Pos         = 0x0;   // ← OFFSET Vector3
    public static int    Name        = 0x0;   // ← OFFSET string
    public static int    Weapon      = 0x0;   // ← OFFSET текущее оружие
    public static int    SkinId      = 0x0;   // ← OFFSET id скина
}
