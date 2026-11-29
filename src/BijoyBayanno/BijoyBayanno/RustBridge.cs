using System;
using System.Runtime.InteropServices;
using System.Text;

namespace BijoyBayanno;

// P/Invoke bridge to the small Rust DLL used for two self-contained parts:
// XML layout parsing and Juk dictionary lookup.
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
    private static extern void rs_drag(IntPtr hwnd);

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
            char[] chars = new char[n];
            for (int i = 0; i < n; i++) chars[i] = (char)Marshal.ReadInt16(pOut, i * 2);
            value = new string(chars);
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
        char[] q = (que ?? "").ToCharArray();
        char[] a = (add ?? "").ToCharArray();
        IntPtr pq = Marshal.AllocHGlobal(Math.Max(2, q.Length * 2));
        IntPtr pa = Marshal.AllocHGlobal(Math.Max(2, a.Length * 2));
        IntPtr po = Marshal.AllocHGlobal(64);
        try
        {
            for (int i = 0; i < q.Length; i++) Marshal.WriteInt16(pq, i * 2, (short)q[i]);
            for (int i = 0; i < a.Length; i++) Marshal.WriteInt16(pa, i * 2, (short)a[i]);
            int n = rs_reque(pq, q.Length, pa, a.Length, po, 32);
            if (n <= 0) return que;
            char[] result = new char[n];
            for (int i = 0; i < n; i++) result[i] = (char)Marshal.ReadInt16(po, i * 2);
            return new string(result);
        }
        finally
        {
            Marshal.FreeHGlobal(pq); Marshal.FreeHGlobal(pa); Marshal.FreeHGlobal(po);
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
        if (string.IsNullOrEmpty(text)) return;
        char[] chars = text.ToCharArray();
        IntPtr buffer = Marshal.AllocHGlobal(chars.Length * 2);
        try
        {
            for (int i = 0; i < chars.Length; i++) Marshal.WriteInt16(buffer, i * 2, (short)chars[i]);
            rs_send_text(buffer, chars.Length);
        }
        finally { Marshal.FreeHGlobal(buffer); }
    }

    public static bool ShortcutMatch(string blob, int vk, bool ctrl, bool alt, bool shift, out int id)
    {
        return rs_shortcut_match(blob ?? "", vk, ctrl ? 1 : 0, alt ? 1 : 0, shift ? 1 : 0, out id) != 0;
    }

    public static void Drag(IntPtr hwnd)
    {
        rs_drag(hwnd);
    }
}