using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace WacOSLauncher
{
    internal static class Program
    {
        private static Mutex _uiMutex;

        public static EventWaitHandle ActivateEvent;

        [DllImport("kernel32.dll")]
        private static extern bool AttachConsole(int processId);

        [STAThread]
        private static int Main(string[] args)
        {
            AppDomain.CurrentDomain.UnhandledException += delegate(object s, UnhandledExceptionEventArgs e)
            {
                try { Log.Write(Strings.F("log.unhandled", e.ExceptionObject)); }
                catch { }
            };

            Config.Load();
            Theme.Set(Config.Dark);
            Strings.Current = Config.Language;

            string mode = "gui";
            string outFile = null;
            bool force = false;

            for (int i = 0; i < args.Length; i++)
            {
                string a = args[i].ToLowerInvariant();
                if (a == "--start") mode = "start";
                else if (a == "--stop") mode = "stop";
                else if (a == "--restart") mode = "restart";
                else if (a == "--status") mode = "status";
                else if (a == "--gui") mode = "gui";
                else if (a == "--force") force = true;
                else if (a == "--out" && i + 1 < args.Length) outFile = args[++i];
            }

            if (mode == "gui")
            {
                try
                {
                    ActivateEvent = new EventWaitHandle(false, EventResetMode.AutoReset, "Local\\WacOSLauncher.Activate.v11");
                }
                catch { }

                bool created = false;
                _uiMutex = new Mutex(true, "Local\\WacOSLauncher.Interface.v11", out created);
                if (!created)
                {
                    if (ActivateEvent != null) ActivateEvent.Set();
                    return 0;
                }

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                try
                {
                    Application.Run(new LauncherForm());
                }
                catch (Exception ex)
                {
                    Log.Write(Strings.F("log.uiException", ex));
                }
                finally
                {
                    try { _uiMutex.ReleaseMutex(); }
                    catch { }
                }
                return 0;
            }

            return RunCli(mode, outFile, force);
        }

        private static int RunCli(string mode, string outFile, bool force)
        {
            StringBuilder sb = new StringBuilder();
            int code = 0;
            string error = null;

            if (mode == "status")
            {
                ShellInfo si = ShellManager.Scan();
                sb.AppendLine("state=" + (!si.Available ? "missing" : (si.Running ? "running" : "stopped")));
                sb.AppendLine("installed=" + (si.Installed ? "1" : "0"));
                sb.AppendLine("pid=" + si.MainPid);
                sb.AppendLine("instances=" + si.Instances);
                sb.AppendLine("mains=" + si.Mains);
                sb.AppendLine("version=" + si.Version);
                sb.AppendLine("shell=" + si.ShellPath);
                if (!si.Available)
                {
                    code = 2;
                    error = Strings.T("msg.missingShellShort");
                }
            }
            else if (mode == "start")
            {
                bool ok = ShellManager.Start(out error);
                ShellInfo si = ShellManager.Scan();
                sb.AppendLine("state=" + (si.Running ? "running" : "stopped"));
                sb.AppendLine("pid=" + si.MainPid);
                if (!ok)
                {
                    code = 4;
                    sb.AppendLine("error=" + Clean(error));
                }
            }
            else if (mode == "stop")
            {
                bool ok = ShellManager.Stop(force ? 0 : 25000, force, out error);
                if (!ok)
                {
                    code = 3;
                    sb.AppendLine("error=" + Clean(error));
                }
                else sb.AppendLine("state=stopped");
            }
            else if (mode == "restart")
            {
                bool ok = ShellManager.Restart(force, out error);
                if (!ok)
                {
                    code = 4;
                    sb.AppendLine("error=" + Clean(error));
                }
                else
                {
                    ShellInfo si = ShellManager.Scan();
                    sb.AppendLine("state=" + (si.Running ? "running" : "stopped"));
                    sb.AppendLine("pid=" + si.MainPid);
                }
            }
            else
            {
                code = 5;
                error = Strings.T("msg.unknownArg");
            }

            string line = Strings.F("log.cliDone", mode, code);
            if (error != null) line += " | " + error;
            Log.Write(line);

            if (outFile != null)
            {
                try
                {
                    FileInfo fi = new FileInfo(outFile);
                    if (fi.Directory != null && !fi.Directory.Exists) fi.Directory.Create();
                    File.WriteAllText(outFile, sb.ToString(), Encoding.UTF8);
                }
                catch { }
            }
            else
            {
                try
                {
                    AttachConsole(-1);
                    Console.WriteLine(sb.ToString());
                }
                catch { }
            }
            return code;
        }

        private static string Clean(string s)
        {
            if (s == null) return "";
            return s.Replace("\r", " ").Replace("\n", " ");
        }
    }
}
