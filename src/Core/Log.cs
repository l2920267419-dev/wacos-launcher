using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Management;
using System.Text;
using System.Threading;
using Microsoft.Win32;
using System.Windows.Forms;

namespace WacOSLauncher
{
    internal static class Log
    {
        private static readonly object Sync = new object();
        public static event Action<string> Line;

        public static void Write(string message)
        {
            string stamp = DateTime.Now.ToString("HH:mm:ss");
            string fileStamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            try
            {
                lock (Sync)
                {
                    Directory.CreateDirectory(Env.DataDir);
                    FileInfo fi = new FileInfo(Env.LogFile);
                    if (fi.Exists && fi.Length > 2L * 1024 * 1024)
                    {
                        string old = Env.LogFile + ".old";
                        try
                        {
                            if (File.Exists(old)) File.Delete(old);
                            File.Move(Env.LogFile, old);
                        }
                        catch { }
                    }
                    File.AppendAllText(Env.LogFile, fileStamp + "  " + message + "\r\n", Encoding.UTF8);
                }
            }
            catch { }

            Action<string> handler = Line;
            if (handler != null)
            {
                try { handler(stamp + "  " + message); }
                catch { }
            }
        }
    }
}
