using System;
using System.Runtime.InteropServices;
using System.Text;

namespace BijoyBayanno;

// P/Invoke bridge to the small Rust DLL. Besides XML layout parsing and Juk
// lookup it now owns the whole conversion state machine (queue, delay, slot
// selection, shortcut evaluation) and the foreground watcher.
internal static class RustBridge
{
    private const string Dll = "bijoy_bridge.dll";

    [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
    private static extern int rs_parse_layout([MarshalAs(UnmanagedType.LPStr)] string path, IntPtr buffer, int capacity);

    [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
    private static extern int rs_juk_get(IntPtr blob, IntPtr key, int keyLength, IntPtr output, int capacity);

    [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
    private static extern int rs_send_unicode(short scan, int keyUp);

    [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
    private static extern int rs_reque(IntPtr que, int queLength, IntPtr add, int addLength, IntPtr output, int capacity);

    [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
    private static extern int rs_encrypt([MarshalAs(UnmanagedType.LPStr)] string input, IntPtr output, int capacity);

    [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
    private static extern int rs_define_key([MarshalAs(UnmanagedType.LPStr)] string input);

    [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
    private static extern int rs_send_text(IntPtr text, int length);

    [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
    private static extern int rs_shortcut_match([MarshalAs(UnmanagedType.LPStr)] string blob, int vk, int ctrl, int alt, int shift, out int id);

    [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
    private static extern int rs_shortcut_match_ex([MarshalAs(UnmanagedType.LPStr)] string blob, int vk, int ctrl, int alt, int shift, int selectedIndex, out int id, out int toggle);

    [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
    private static extern int rs_convert_call(int vk, int shift, int ctrl, int alt,
        [MarshalAs(UnmanagedType.LPStr)] string blob, IntPtr que, int queLength, int selectedIndex,
        IntPtr output, int capacity, IntPtr newQue, int queCapacity);

    // New single-call hook path. outBuffer holds two NUL-terminated UTF-16
    // strings: the queue, then the UI-only op string ("" or "S<id><toggle>").
    // Return: 1 = key consumed, 0 = pass through, <0 = failure.
    [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
    private static extern int rs_process_key(int vk, int shift, int ctrl, int alt,
        [MarshalAs(UnmanagedType.LPStr)] string blob, IntPtr que, int queLength, int selectedIndex,
        IntPtr outBuffer, int capacity);

    [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
    private static extern int rs_delay_key_get();
    [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
    private static extern void rs_delay_key_set(int value);
    [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
    private static extern int rs_delay_timer_get();
    [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
    private static extern void rs_delay_timer_set(int value);
    [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
    private static extern int rs_delay_out_get(IntPtr output, int capacity);
    [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
    private static extern void rs_delay_out_set(IntPtr text, int length);
    [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
    private static extern int rs_last_delay_out_get(IntPtr output, int capacity);
    [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
    private static extern void rs_last_delay_out_set(IntPtr text, int length);

    [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
    private static extern int rs_install_foreground_watcher();
    [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
    private static extern int rs_remove_foreground_watcher();
    [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
    private static extern IntPtr rs_take_foreground_hwnd();

    [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
    private static extern void rs_drag(IntPtr hwnd);

    private static IntPtr AllocUtf16(string value, out int length)
    {
        length = string.IsNullOrEmpty(value) ? 0 : value.Length;
        IntPtr p = Marshal.AllocHGlobal(Math.Max(2, length * 2));
        for (int i = 0; i < length; i++) Marshal.WriteInt16(p, i * 2, (short)value[i]);
        return p;
    }

    private static string ReadUtf16(IntPtr buffer, int length)
    {
        if (length <= 0) return "";
        char[] chars = new char[length];
        for (int i = 0; i < length; i++) chars[i] = (char)Marshal.ReadInt16(buffer, i * 2);
        return new string(chars);
    }

    // Reads a NUL-terminated UTF-16 buffer written by the bridge.
    private static string ReadTerminatedUtf16(IntPtr buffer, int capacity)
    {
        int n = 0;
        while (n < capacity && Marshal.ReadInt16(buffer, n * 2) != 0) n++;
        return ReadUtf16(buffer, n);
    }

    [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
    private static extern int rs_theme_resolve(int mode, int systemLight);

    [DllImport(Dll, CallingConvention = CallingConvention.Cdecl)]
    private static extern uint rs_theme_color(int slot, int dark);

    public static int ThemeResolve(int mode, bool systemLight) { return rs_theme_resolve(mode, systemLight ? 1 : 0); }
    public static System.Drawing.Color ThemeColor(int slot, bool dark) { uint v = rs_theme_color(slot, dark ? 1 : 0); return System.Drawing.Color.FromArgb((int)((v >> 16) & 0xFF), (int)((v >> 8) & 0xFF), (int)(v & 0xFF)); }

    public static string Unhex(string hex)
    {
        StringBuilder sb = new StringBuilder();
        int i = 0;
        while (i + 4 <= hex.Length)
        {
            sb.Append((char)Convert.ToInt32(hex.Substring(i, 4), 16));
            i += 4;
        }
        return sb.ToString();
    }

    public static string Hex(string text)
    {
        StringBuilder sb = new StringBuilder();
        foreach (char c in text ?? "") sb.Append(((int)c).ToString("X4"));
        return sb.ToString();
    }

    public static string ParseLayout(string path)
    {
        int capacity = 4 * 1024 * 1024;
        IntPtr buffer = Marshal.AllocHGlobal(capacity);
        try
        {
            int written = rs_parse_layout(path, buffer, capacity);
            if (written <= 0) return null;
            byte[] bytes = new byte[written];
            Marshal.Copy(buffer, bytes, 0, written);
            return Encoding.ASCII.GetString(bytes);
        }
        finally
        {
            Marshal.FreeHGlobal(buffer);
        }
    }

    public static bool JukGet(string blob, string key, out string value)
    {
        value = null;
        if (string.IsNullOrEmpty(blob) || string.IsNullOrEmpty(key)) return false;
        byte[] blobBytes = Encoding.UTF8.GetBytes(blob + "\0");
        IntPtr pBlob = Marshal.AllocHGlobal(blobBytes.Length);
        IntPtr pKey = Marshal.AllocHGlobal(key.Length * 2);
        IntPtr pOut = Marshal.AllocHGlobal(4096);
        try
        {
            Marshal.Copy(blobBytes, 0, pBlob, blobBytes.Length);
            for (int i = 0; i < key.Length; i++) Marshal.WriteInt16(pKey, i * 2, (short)key[i]);
            int n = rs_juk_get(pBlob, pKey, key.Length, pOut, 2048);
            if (n <= 0) return false;
            value = ReadUtf16(pOut, n);
            return true;
        }
        finally
        {
            Marshal.FreeHGlobal(pBlob);
            Marshal.FreeHGlobal(pKey);
            Marshal.FreeHGlobal(pOut);
        }
    }

    public static void SendUnicode(short code, bool keyUp)
    {
        rs_send_unicode(code, keyUp ? 1 : 0);
    }

    public static string ReQue(string que, string add)
    {
        int qLen, aLen;
        IntPtr pq = AllocUtf16(que ?? "", out qLen);
        IntPtr pa = AllocUtf16(add ?? "", out aLen);
        IntPtr po = Marshal.AllocHGlobal(64);
        try
        {
            int n = rs_reque(pq, qLen, pa, aLen, po, 32);
            if (n <= 0) return que;
            return ReadUtf16(po, n);
        }
        finally
        {
            Marshal.FreeHGlobal(pq);
            Marshal.FreeHGlobal(pa);
            Marshal.FreeHGlobal(po);
        }
    }

    public static string Encrypt(string value)
    {
        IntPtr buffer = Marshal.AllocHGlobal(1024);
        try
        {
            int n = rs_encrypt(value ?? "", buffer, 1024);
            if (n <= 0) return "";
            byte[] bytes = new byte[n];
            Marshal.Copy(buffer, bytes, 0, n);
            return Encoding.ASCII.GetString(bytes);
        }
        finally { Marshal.FreeHGlobal(buffer); }
    }

    public static int DefineKey(string key)
    {
        return rs_define_key(key ?? "");
    }

    public static void SendText(string text)
    {
        int length;
        IntPtr buffer = AllocUtf16(text ?? "", out length);
        try { if (length > 0) rs_send_text(buffer, length); }
        finally { Marshal.FreeHGlobal(buffer); }
    }

    public static bool ShortcutMatch(string blob, int vk, bool ctrl, bool alt, bool shift, out int id)
    {
        return rs_shortcut_match(blob ?? "", vk, ctrl ? 1 : 0, alt ? 1 : 0, shift ? 1 : 0, out id) != 0;
    }

    public static bool ShortcutMatchEx(string blob, int vk, bool ctrl, bool alt, bool shift, int selectedIndex, out int id, out bool toggle)
    {
        int t;
        bool hit = rs_shortcut_match_ex(blob ?? "", vk, ctrl ? 1 : 0, alt ? 1 : 0, shift ? 1 : 0, selectedIndex, out id, out t) != 0;
        toggle = t != 0;
        return hit;
    }

    // Single conversion call: Rust returns an op stream plus the updated queue.
    public static string ConvertCall(int vk, bool shift, bool ctrl, bool alt, string blob, string queue, int selectedIndex, out string newQueue)
    {
        int qLen;
        IntPtr pq = AllocUtf16(queue ?? "", out qLen);
        IntPtr po = Marshal.AllocHGlobal(8192 * 2);
        IntPtr pqo = Marshal.AllocHGlobal(64 * 2);
        try
        {
            int n = rs_convert_call(vk, shift ? 1 : 0, ctrl ? 1 : 0, alt ? 1 : 0,
                blob ?? "", pq, qLen, selectedIndex, po, 8192, pqo, 32);
            if (n < 0) { newQueue = queue; return ""; }
            newQueue = ReadTerminatedUtf16(pqo, 32);
            return ReadUtf16(po, n);
        }
        finally
        {
            Marshal.FreeHGlobal(pq);
            Marshal.FreeHGlobal(po);
            Marshal.FreeHGlobal(pqo);
        }
    }


    // One call per key stroke: Rust converts, updates queue/delay state and
    // injects text/VK/backspaces. Returns handled; uiOps is the only payload
    // left for the WinForms layer (S<id><toggle> for a layout shortcut).
    public static bool ProcessKey(int vk, bool shift, bool ctrl, bool alt, string blob, string queue,
        int selectedIndex, out string newQueue, out string uiOps)
    {
        int qLen;
        IntPtr pq = AllocUtf16(queue ?? "", out qLen);
        const int Capacity = 64; // queue (<=20) + NUL + UI op + NUL
        IntPtr pOut = Marshal.AllocHGlobal(Capacity * 2);
        try
        {
            int handled = rs_process_key(vk, shift ? 1 : 0, ctrl ? 1 : 0, alt ? 1 : 0,
                blob ?? "", pq, qLen, selectedIndex, pOut, Capacity);
            if (handled < 0)
            {
                newQueue = queue;
                uiOps = "";
                return false;
            }
            newQueue = ReadTerminatedUtf16(pOut, Capacity);
            int offset = newQueue.Length + 1;
            uiOps = offset < Capacity ? ReadTerminatedUtf16(IntPtr.Add(pOut, offset * 2), Capacity - offset) : "";
            return handled != 0;
        }
        finally
        {
            Marshal.FreeHGlobal(pq);
            Marshal.FreeHGlobal(pOut);
        }
    }

    // Delay state now lives in Rust.
    public static bool DelayKey
    {
        get { return rs_delay_key_get() != 0; }
        set { rs_delay_key_set(value ? 1 : 0); }
    }

    public static int DelayTimer
    {
        get { return rs_delay_timer_get(); }
        set { rs_delay_timer_set(value); }
    }

    public static string DelayOut
    {
        get
        {
            IntPtr p = Marshal.AllocHGlobal(4096 * 2);
            try { Marshal.WriteInt16(p, 0, 0); rs_delay_out_get(p, 4096); return ReadTerminatedUtf16(p, 4096); }
            finally { Marshal.FreeHGlobal(p); }
        }
        set
        {
            int len;
            IntPtr p = AllocUtf16(value ?? "", out len);
            try { rs_delay_out_set(p, len); }
            finally { Marshal.FreeHGlobal(p); }
        }
    }

    public static string LastDelayOut
    {
        get
        {
            IntPtr p = Marshal.AllocHGlobal(4096 * 2);
            try { Marshal.WriteInt16(p, 0, 0); rs_last_delay_out_get(p, 4096); return ReadTerminatedUtf16(p, 4096); }
            finally { Marshal.FreeHGlobal(p); }
        }
        set
        {
            int len;
            IntPtr p = AllocUtf16(value ?? "", out len);
            try { rs_last_delay_out_set(p, len); }
            finally { Marshal.FreeHGlobal(p); }
        }
    }

    public static bool InstallForegroundWatcher()
    {
        return rs_install_foreground_watcher() != 0;
    }

    public static void RemoveForegroundWatcher()
    {
        rs_remove_foreground_watcher();
    }

    public static IntPtr TakeForegroundHwnd()
    {
        return rs_take_foreground_hwnd();
    }

    public static void Drag(IntPtr hwnd)
    {
        rs_drag(hwnd);
    }
}
