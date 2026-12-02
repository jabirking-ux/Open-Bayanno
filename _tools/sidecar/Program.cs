using System;
using System.IO;
using System.IO.Compression;
using System.Text;

// Build-time tool: packs raw .resources files into the resources.bin sidecar.
// See SidecarResourceManager.cs for the on-disk format specification.
internal static class Program
{
    private const uint Magic = 0x52534242; // "BBSR"
    private const uint Version = 1;

    private static int Main(string[] args)
    {
        if (args.Length < 2)
        {
            Console.Error.WriteLine("usage: MakeSidecar <output resources.bin> <input.resources>...");
            return 2;
        }

        string output = Path.GetFullPath(args[0]);
        string[] inputs = new string[args.Length - 1];
        Array.Copy(args, 1, inputs, 0, inputs.Length);

        string dir = Path.GetDirectoryName(output);
        if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);

        using (var fs = new FileStream(output, FileMode.Create, FileAccess.Write, FileShare.None))
        using (var bw = new BinaryWriter(fs))
        {
            bw.Write(Magic);
            bw.Write(Version);
            bw.Write((uint)inputs.Length);

            foreach (string input in inputs)
            {
                // The logical manifest name the runtime will ask for, e.g. BijoyBayanno.frmMain.resources
                string name = Path.GetFileName(input);
                byte[] raw = File.ReadAllBytes(input);
                byte[] compressed;
                using (var ms = new MemoryStream())
                {
                    using (var ds = new DeflateStream(ms, CompressionLevel.Optimal, leaveOpen: true))
                        ds.Write(raw, 0, raw.Length);
                    compressed = ms.ToArray();
                }

                byte[] nameBytes = Encoding.UTF8.GetBytes(name);
                if (nameBytes.Length > ushort.MaxValue)
                    throw new InvalidOperationException("Resource name too long: " + name);

                bw.Write((ushort)nameBytes.Length);
                bw.Write(nameBytes);
                bw.Write(compressed.Length);
                bw.Write(compressed);
                bw.Write(raw.Length);

                Console.WriteLine("  {0,-46} {1,8} -> {2,8}", name, raw.Length, compressed.Length);
            }
        }

        Console.WriteLine("WROTE {0} ({1} bytes)", output, new FileInfo(output).Length);
        return 0;
    }
}
