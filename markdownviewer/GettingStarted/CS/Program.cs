using System;
using System.IO;
#if NETCORE
using System.Runtime.Versioning;
#endif
using System.Windows.Forms;

namespace GettingStarted
{
#if NETCORE
    [SupportedOSPlatform("windows")]
#endif
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1()); 
        }
    }
}
