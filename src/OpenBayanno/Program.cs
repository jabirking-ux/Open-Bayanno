using System;
using System.Windows.Forms;

namespace OpenBayanno
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            // High-DPI mode is disabled deliberately: the original is a
            // .NET Framework 4.5 WinForms app with DPI-unaware layout.
            ApplicationConfiguration.Initialize();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Forms.FrmMain());
        }
    }
}
