using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Resources;
using System.Text;
using System.Windows.Forms;

namespace BijoyBayanno;

/// <summary>
/// Drop-in replacement for ResourceManager / ComponentResourceManager that reads the nine
/// .resources blobs from a compressed sidecar file instead of the assembly manifest. This
/// keeps every image/icon byte-identical while taking ~800 KB out of the EXE.
///
/// resources.bin format (little-endian, no padding):
///   header:  4-byte magic "BBSR" (0x52534242)
///            UInt32 version = 1
///            UInt32 entryCount
///   entries: per entry
///            UInt16 nameLength
///            UTF-8 name bytes - the logical manifest name, e.g. "BijoyBayanno.frmMain.resources"
///            Int32  compressedLength
///            compressedLength bytes - raw DEFLATE stream (System.IO.Compression.DeflateStream)
///            Int32  rawLength - length of the original .resources file
///
/// A ResourceReader is opened over each decompressed blob and values are deserialized by
/// the framework exactly as they were for embedded resources, so System.Drawing.Bitmap /
/// System.Drawing.Icon objects (and therefore the UI) are unchanged.
/// </summary>
public sealed class SidecarResourceManager : ResourceManager
{
    private const string SidecarFileName = "resources.bin";
    private const uint Magic = 0x52534242; // "BBSR"
    private const uint Version = 1;

    private static readonly object SyncLock = new object();
    private static Dictionary<string, byte[]> entries;
    private static string loadedPath;

    public SidecarResourceManager(Type type)
        : base(type.FullName, type.Assembly)
    {
    }

    public SidecarResourceManager(string baseName, Assembly assembly)
        : base(baseName, assembly)
    {
    }

    // NOTE: ResourceManager.GetObject(string) / GetString(string) do not delegate to the
    // culture-aware virtual overload in .NET Framework, so both overloads must be overridden.
    public override object GetObject(string name)
    {
        return ReadResource(BaseName, name);
    }

    public override object GetObject(string name, CultureInfo culture)
    {
        return ReadResource(BaseName, name);
    }

    public override string GetString(string name)
    {
        return ReadResource(BaseName, name) as string;
    }

    public override string GetString(string name, CultureInfo culture)
    {
        return ReadResource(BaseName, name) as string;
    }

    private static object ReadResource(string baseName, string key)
    {
        if (string.IsNullOrEmpty(key)) return null;

        Dictionary<string, byte[]> blobs = Entries; // forces load, throws a clear error if unavailable
        string logicalName = baseName;
        if (!blobs.ContainsKey(logicalName)) logicalName = baseName + ".resources";
        if (!blobs.TryGetValue(logicalName, out byte[] raw)) return null;

        // A fresh reader per lookup matches ResourceManager semantics (each call gets its own
        // Bitmap/Icon instance, so callers that dispose an image cannot poison later lookups).
        using (var stream = new MemoryStream(raw, false))
        using (var reader = new ResourceReader(stream))
        {
            System.Collections.IDictionaryEnumerator e = reader.GetEnumerator();
            while (e.MoveNext())
            {
                if (string.Equals(e.Key as string, key, StringComparison.Ordinal))
                    return e.Value;
            }
        }
        return null;
    }

    private static Dictionary<string, byte[]> Entries
    {
        get
        {
            lock (SyncLock)
            {
                if (entries == null) entries = Load();
                return entries;
            }
        }
    }

    private static string ResolveSidecarPath()
    {
        string startup = null;
        try { startup = Application.StartupPath; } catch { /* fall through to base directory */ }
        if (string.IsNullOrEmpty(startup)) startup = AppDomain.CurrentDomain.BaseDirectory;

        string path = Path.Combine(startup, SidecarFileName);
        if (File.Exists(path)) return path;

        string fallback = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, SidecarFileName);
        if (File.Exists(fallback)) return fallback;

        throw new InvalidOperationException(
            "Required resource sidecar '" + SidecarFileName + "' was not found next to the application (looked in '" +
            path + "' and '" + fallback + "'. Restore resources.bin from the build output.");
    }

    private static Dictionary<string, byte[]> Load()
    {
        string path = ResolveSidecarPath();
        try
        {
            var result = new Dictionary<string, byte[]>(StringComparer.Ordinal);
            using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
            using (var br = new BinaryReader(fs))
            {
                if (br.ReadUInt32() != Magic)
                    throw new InvalidDataException("bad magic");
                if (br.ReadUInt32() != Version)
                    throw new InvalidDataException("unsupported version");
                uint count = br.ReadUInt32();
                if (count == 0 || count > 4096)
                    throw new InvalidDataException("bad entry count " + count);

                for (uint i = 0; i < count; i++)
                {
                    int nameLen = br.ReadUInt16();
                    if (nameLen == 0 || nameLen > 1024)
                        throw new InvalidDataException("bad name length at entry " + i);
                    string name = Encoding.UTF8.GetString(br.ReadBytes(nameLen));

                    int compressedLength = br.ReadInt32();
                    if (compressedLength < 0 || compressedLength > fs.Length - fs.Position - sizeof(int))
                        throw new InvalidDataException("bad compressed length for entry '" + name + "'");
                    byte[] compressed = br.ReadBytes(compressedLength);
                    int rawLength = br.ReadInt32();
                    if (rawLength < 0)
                        throw new InvalidDataException("bad raw length for entry '" + name + "'");

                    var raw = new byte[rawLength];
                    using (var ds = new DeflateStream(new MemoryStream(compressed, false), CompressionMode.Decompress))
                    {
                        int total = 0;
                        while (total < rawLength)
                        {
                            int n = ds.Read(raw, total, rawLength - total);
                            if (n <= 0) throw new InvalidDataException("short deflate stream for entry '" + name + "'");
                            total += n;
                        }
                    }
                    result[name] = raw;
                }
            }
            loadedPath = path;
            return result;
        }
        catch (Exception ex) when (!(ex is InvalidOperationException))
        {
            throw new InvalidOperationException(
                "Failed to load resource sidecar '" + path + "' (" + ex.Message + "). Rebuild the application with _tools/build-clone.ps1.", ex);
        }
    }

    /// <summary>Path of the sidecar actually loaded, for diagnostics.</summary>
    public static string LoadedPath { get { return loadedPath; } }
}
