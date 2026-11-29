using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;

class DumpOpCodes
{
    static int Main(string[] args)
    {
        StringBuilder sb = new StringBuilder();
        sb.Append("{\n");
        List<string> items = new List<string>();
        foreach (FieldInfo f in typeof(OpCodes).GetFields(BindingFlags.Public | BindingFlags.Static))
        {
            if (f.FieldType != typeof(OpCode)) continue;
            OpCode op = (OpCode)f.GetValue(null);
            int v = op.Value;
            string hex = v < 0 ? (v & 0xFFFF).ToString("X4") : v.ToString("X2");
            items.Add("  \"" + hex + "\": {\"name\":\"" + op.Name + "\",\"operand\":\"" + op.OperandType + "\",\"size\":" + op.Size + "}");
        }
        sb.Append(string.Join(",\n", items.ToArray()));
        sb.Append("\n}\n");
        File.WriteAllText(args[0], sb.ToString());
        Console.WriteLine("wrote " + items.Count + " opcodes");
        return 0;
    }
}
