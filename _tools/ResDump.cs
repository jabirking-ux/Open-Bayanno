// Read-only .resources decoder. Does NOT load or execute BijoyBayanno.exe.
// Uses System.Resources.ResourceReader on extracted .resources blobs only.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Resources;
using System.Text;

class ResDump
{
    static string OutDir;
    static int Main(string[] args)
    {
        if (args.Length < 2) { Console.WriteLine("usage: ResDump <resources-dir> <output-dir>"); return 2; }
        string dir = args[0]; OutDir = args[1];
        Directory.CreateDirectory(OutDir);
        foreach (string file in Directory.GetFiles(dir, "*.resources"))
        {
            Console.WriteLine("=== FILE " + Path.GetFileName(file) + " ===");
            try
            {
                using (ResourceReader rr = new ResourceReader(file))
                {
                    foreach (DictionaryEntry de in rr)
                    {
                        Console.WriteLine("--- ENTRY key=\"" + de.Key + "\" type=" + (de.Value == null ? "null" : de.Value.GetType().FullName));
                        Dump(de.Value, 0, Path.GetFileNameWithoutExtension(file) + "_" + Sanitize(de.Key.ToString()));
                    }
                }
            }
            catch (Exception e) { Console.WriteLine("!!! ERROR " + e.GetType().FullName + ": " + e.Message); }
        }
        return 0;
    }

    static string Sanitize(string s)
    {
        StringBuilder b = new StringBuilder();
        foreach (char c in s) b.Append(Char.IsLetterOrDigit(c) || c == '.' || c == '_' || c == '-' ? c : '_');
        return b.ToString();
    }

    static void Dump(object o, int depth, string tag)
    {
        if (o == null) { Console.WriteLine(Pad(depth) + "null"); return; }
        if (depth > 8) { Console.WriteLine(Pad(depth) + "<depth limit>"); return; }
        Type t = o.GetType();
        if (o is string) { Console.WriteLine(Pad(depth) + "string: " + Quote((string)o)); return; }
        if (o is byte[])
        {
            byte[] b = (byte[])o;
            Console.WriteLine(Pad(depth) + "byte[] len=" + b.Length + " first16=" + Hex(b, 16));
            TrySaveImage(b, tag);
            string p = Path.Combine(OutDir, tag + ".bin");
            File.WriteAllBytes(p, b);
            Console.WriteLine(Pad(depth) + "saved: " + p);
            return;
        }
        if (o is Array)
        {
            Array a = (Array)o;
            Console.WriteLine(Pad(depth) + "array " + t.FullName + " len=" + a.Length);
            for (int i = 0; i < a.Length; i++) Dump(a.GetValue(i), depth + 1, tag + "_i" + i);
            return;
        }
        if (o is IDictionary)
        {
            IDictionary d = (IDictionary)o;
            Console.WriteLine(Pad(depth) + "IDictionary " + t.FullName + " count=" + d.Count);
            foreach (DictionaryEntry e in d)
            {
                Console.WriteLine(Pad(depth + 1) + "key type=" + (e.Key == null ? "null" : e.Key.GetType().FullName) + " value=\"" + Emit(e.Key) + "\"");
                Dump(e.Value, depth + 2, tag + "_k" + Sanitize(Emit(e.Key)));
            }
            return;
        }
        if (o is DictionaryEntry)
        {
            DictionaryEntry e = (DictionaryEntry)o;
            Console.WriteLine(Pad(depth) + "DictionaryEntry key=\"" + Emit(e.Key) + "\"");
            Dump(e.Value, depth + 1, tag + "_de");
            return;
        }
        if (o is Image || o is Icon)
        {
            Size imgSize = (o is Icon) ? ((Icon)o).Size : ((Image)o).Size;
            Console.WriteLine(Pad(depth) + "image/icon " + t.FullName + " " + Emit(o) + " prop Size={Width=" + imgSize.Width + ", Height=" + imgSize.Height + "}");
            try
            {
                string ext;
                byte[] bytes;
                using (MemoryStream ms = new MemoryStream())
                {
                    if (o is Icon) { ((Icon)o).Save(ms); ext = "ico"; }
                    else
                    {
                        Image img = (Image)o;
                        Guid g = img.RawFormat.Guid;
                        if (g == System.Drawing.Imaging.ImageFormat.Png.Guid) ext = "png";
                        else if (g == System.Drawing.Imaging.ImageFormat.Bmp.Guid) ext = "bmp";
                        else if (g == System.Drawing.Imaging.ImageFormat.Jpeg.Guid) ext = "jpg";
                        else if (g == System.Drawing.Imaging.ImageFormat.Gif.Guid) ext = "gif";
                        else ext = "img";
                        img.Save(ms, img.RawFormat);
                    }
                    bytes = ms.ToArray();
                }
                FieldInfo idf = t.GetField("iconData", BindingFlags.NonPublic | BindingFlags.Instance);
                if (idf != null && idf.GetValue(o) is byte[]) bytes = (byte[])idf.GetValue(o);
                string p = Path.Combine(OutDir, tag + "." + ext);
                File.WriteAllBytes(p, bytes);
                Console.WriteLine(Pad(depth) + "IMAGE-> " + p + " len=" + bytes.Length + " sha256=" + Sha256(bytes));
            }
            catch (Exception e) { Console.WriteLine(Pad(depth) + "IMAGE SAVE ERROR " + e.Message); }
            return;
        }
        Console.WriteLine(Pad(depth) + "object " + t.FullName + " ToString=\"" + Emit(o) + "\"");
        if (t.IsValueType || t.FullName.StartsWith("System.Drawing") || t.FullName.StartsWith("System.Windows.Forms"))
        {
            try
            {
                foreach (FieldInfo f in t.GetFields(BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic))
                    Console.WriteLine(Pad(depth + 1) + "field " + f.Name + "=" + Emit(f.GetValue(o)));
                foreach (PropertyInfo p in t.GetProperties(BindingFlags.Public | BindingFlags.Instance))
                {
                    try { Console.WriteLine(Pad(depth + 1) + "prop " + p.Name + "=" + Emit(p.GetValue(o, null))); }
                    catch { }
                }
            }
            catch { }
        }
    }

    static void TrySaveImage(byte[] b, string tag)
    {
        string ext = null;
        if (b.Length > 8 && b[0] == 0x89 && b[1] == 0x50 && b[2] == 0x4E && b[3] == 0x47) ext = "png";
        else if (b.Length > 2 && b[0] == 0xFF && b[1] == 0xD8) ext = "jpg";
        else if (b.Length > 2 && b[0] == 0x42 && b[1] == 0x4D) ext = "bmp";
        else if (b.Length > 4 && b[0] == 0x00 && b[1] == 0x00 && b[2] == 0x01 && b[3] == 0x00) ext = "ico";
        else if (b.Length > 6 && b[0] == 0x47 && b[1] == 0x49 && b[2] == 0x46) ext = "gif";
        if (ext == null) return;
        string p = Path.Combine(OutDir, tag + "." + ext);
        File.WriteAllBytes(p, b);
        Console.WriteLine("        IMAGE-> " + p);
    }

    static string Emit(object o)
    {
        if (o == null) return "null";
        if (o is string) return Quote((string)o);
        if (o is byte[]) return "byte[" + ((byte[])o).Length + "]";
        return o.ToString();
    }

    static string Quote(string s)
    {
        StringBuilder b = new StringBuilder();
        foreach (char c in s)
        {
            if (c == '\\') b.Append("\\\\");
            else if (c == '"') b.Append("\\\"");
            else if (c == '\r') b.Append("\\r");
            else if (c == '\n') b.Append("\\n");
            else if (c < 32 || c > 126) b.Append("\\u" + ((int)c).ToString("X4"));
            else b.Append(c);
        }
        return b.ToString();
    }

    static string Hex(byte[] b, int n)
    {
        StringBuilder s = new StringBuilder();
        for (int i = 0; i < Math.Min(n, b.Length); i++) s.Append(b[i].ToString("X2"));
        return s.ToString();
    }

    static string Sha256(byte[] b)
    {
        using (System.Security.Cryptography.SHA256 s = System.Security.Cryptography.SHA256.Create())
            return BitConverter.ToString(s.ComputeHash(b)).Replace("-", "").ToLowerInvariant();
    }

    static string Pad(int d) { return new string(' ', d * 2); }
}
