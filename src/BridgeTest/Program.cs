using System;
using System.Runtime.InteropServices;
using System.Text;
static class T {
 [DllImport("bijoy_bridge.dll", CallingConvention=CallingConvention.Cdecl)]
 static extern int rs_encrypt([MarshalAs(UnmanagedType.LPStr)] string input, IntPtr outBuf, int cap);
 [DllImport("bijoy_bridge.dll", CallingConvention=CallingConvention.Cdecl)]
 static extern int rs_define_key([MarshalAs(UnmanagedType.LPStr)] string input);
 [DllImport("bijoy_bridge.dll", CallingConvention=CallingConvention.Cdecl)]
 static extern int rs_reque(IntPtr que,int qlen,IntPtr add,int alen,IntPtr outBuf,int cap);
 static string ToStr(IntPtr p,int n){var b=new byte[n];Marshal.Copy(p,b,0,n);return Encoding.ASCII.GetString(b);}
 static void Main(){
  IntPtr o=Marshal.AllocHGlobal(1024);
  int n=rs_encrypt("MJ52GT22R88TS93FBB15",o,1024); Console.WriteLine("ENCRYPT="+ToStr(o,n));
  Console.WriteLine("F5="+rs_define_key("F5")+" F12="+rs_define_key("F12")+" BAD="+rs_define_key("X"));
  string q="12345678901234567890", a="XY"; var qb=Encoding.Unicode.GetBytes(q); var ab=Encoding.Unicode.GetBytes(a);
  IntPtr pq=Marshal.AllocHGlobal(qb.Length),pa=Marshal.AllocHGlobal(ab.Length),po=Marshal.AllocHGlobal(64);
  Marshal.Copy(qb,0,pq,qb.Length);Marshal.Copy(ab,0,pa,ab.Length);
  int m=rs_reque(pq,q.Length,pa,a.Length,po,32); var chars=new char[m];
  for(int i=0;i<m;i++)chars[i]=(char)Marshal.ReadInt16(po,i*2); Console.WriteLine("REQUE="+new string(chars));
 }
}