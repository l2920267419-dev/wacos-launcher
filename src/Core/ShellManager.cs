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
    internal static class ShellManager
    {
        private static readonly object ScanSync = new object();
        private static ShellInfo _scanCache;
        private static string _scanCacheKey = "";
        private static DateTime _scanCacheAt = DateTime.MinValue;
        private const int ScanCacheSeconds = 6;

        private static string ProcName
        {
            get { return Env.ProcName; }
        }

        private static bool IsSameShell(Process process, string shellPath)
        {
            if (string.IsNullOrEmpty(shellPath))
            {
                return true;
            }

            try
            {
                string running = process.MainModule.FileName;
                return string.Equals(
                    Path.GetFullPath(running),
                    Path.GetFullPath(shellPath),
                    StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                // 权限不足时无法读取路径；保留进程，避免把正在运行的 Shell 误报为已停止。
                return true;
            }
        }

        private static bool AnyRunning()
        {
            string shellPath = Env.ResolveShell();
            Process[] list = Process.GetProcessesByName(ProcName);
            bool any = false;
            foreach (Process p in list)
            {
                try
                {
                    if (IsSameShell(p, shellPath)) any = true;
                }
                finally
                {
                    p.Dispose();
                }
            }
            return any;
        }

        public static ShellInfo Scan()
        {
            lock (ScanSync)
            {
                try { return ScanLocked(); }
                catch { return _scanCache ?? new ShellInfo(); }
            }
        }

        private static ShellInfo ScanLocked()
        {
            string path = Env.ResolveShell();
            bool installed = Env.IsInstalled || Env.TestTarget != null;
            string proc = ProcName;
            Process[] all = null;
            Process[] list = null;
            try
            {
                all = Process.GetProcessesByName(proc);
                if (all != null)
                {
                    List<Process> keep = new List<Process>(all.Length);
                    foreach (Process p in all)
                    {
                        if (IsSameShell(p, path)) keep.Add(p);
                        else
                        {
                            try { p.Dispose(); } catch { }
                        }
                    }
                    list = keep.ToArray();
                }
            }
            catch { }
            int count = list == null ? 0 : list.Length;

            int visibleMains = 0;
            int visibleMainPid = 0;
            DateTime visibleMainStart = DateTime.MinValue;
            int firstPid = 0;
            DateTime firstStart = DateTime.MinValue;
            StringBuilder key = new StringBuilder();
            key.Append(path == null ? "" : path).Append('|')
               .Append(installed ? '1' : '0').Append('|').Append(count);

            try
            {
                if (list != null)
                {
                    List<int> ids = new List<int>(count);
                    foreach (Process p in list)
                    {
                        try { ids.Add(p.Id); } catch { }
                    }
                    ids.Sort();
                    foreach (int id in ids)
                    {
                        key.Append('|').Append(id);
                    }
                }

                string cacheKey = key.ToString();
                if (_scanCache != null && _scanCacheKey == cacheKey &&
                    (DateTime.UtcNow - _scanCacheAt).TotalSeconds < ScanCacheSeconds)
                {
                    return _scanCache;
                }

                // 只有进程集合变化或缓存到期时才读取启动时间和窗口句柄；平时每 2 秒仅做一次轻量枚举
                if (list != null)
                {
                    foreach (Process p in list)
                    {
                        long ticks = 0;
                        try { ticks = p.StartTime.Ticks; } catch { }
                        DateTime started = ticks > 0 ? new DateTime(ticks) : DateTime.MinValue;

                        if (firstPid == 0 ||
                            (started != DateTime.MinValue && (firstStart == DateTime.MinValue || started < firstStart)))
                        {
                            firstPid = p.Id;
                            firstStart = started;
                        }

                        bool hasWindow = false;
                        try { hasWindow = p.MainWindowHandle != IntPtr.Zero; } catch { }
                        if (hasWindow)
                        {
                            visibleMains++;
                            if (visibleMainPid == 0 ||
                                (started != DateTime.MinValue && (visibleMainStart == DateTime.MinValue || started < visibleMainStart)))
                            {
                                visibleMainPid = p.Id;
                                visibleMainStart = started;
                            }
                        }
                    }
                }

                ShellInfo si = BuildBase(path, installed);
                if (count == 0)
                {
                    SaveCache(si, cacheKey);
                    return si;
                }

                si.Instances = count;
                if (visibleMains > 0)
                {
                    // 主进程会创建 WacOS 窗口；桌面守护进程没有主窗口，不需要再查 WMI
                    si.Mains = visibleMains;
                    si.Running = true;
                    si.MainPid = visibleMainPid;
                    si.MainStart = visibleMainStart;
                }
                else
                {
                    int wmiMains = 0;
                    int wmiHelpers = 0;
                    int wmiPid = 0;
                    DateTime wmiStart = DateTime.MinValue;
                    if (TryClassifyByCommandLine(proc, ref wmiMains, ref wmiHelpers, ref wmiPid, ref wmiStart))
                    {
                        si.Mains = wmiMains;
                        si.Instances = wmiMains + wmiHelpers;
                        if (wmiMains > 0)
                        {
                            si.Running = true;
                            si.MainPid = wmiPid;
                            si.MainStart = wmiStart;
                        }
                    }
                    else
                    {
                        // 窗口句柄和 WMI 都不可用时保持旧行为：按进程数兜底
                        si.Mains = count;
                        si.Instances = count;
                        si.Running = true;
                        si.MainPid = firstPid;
                        si.MainStart = firstStart;
                    }
                }

                SaveCache(si, cacheKey);
                return si;
            }
            finally
            {
                if (list != null)
                {
                    foreach (Process p in list)
                    {
                        try { p.Dispose(); } catch { }
                    }
                }
            }
        }

        private static ShellInfo BuildBase(string path, bool installed)
        {
            ShellInfo si = new ShellInfo();
            si.ShellPath = path ?? "";
            si.Available = path != null;
            si.Installed = installed;
            if (path != null)
            {
                si.Version = Env.ReadShellVersion(path);
                si.SettingsAvailable = Env.FindSettingsExe() != null;
            }
            si.SetupAvailable = Env.FindSetup() != null;
            return si;
        }

        private static void SaveCache(ShellInfo si, string key)
        {
            _scanCache = si;
            _scanCacheKey = key;
            _scanCacheAt = DateTime.UtcNow;
        }

        private static bool TryClassifyByCommandLine(string procName, ref int mains, ref int helpers, ref int mainPid, ref DateTime mainStart)
        {
            try
            {
                string query = "SELECT ProcessId, CreationDate, CommandLine FROM Win32_Process WHERE Name='" + procName + ".exe'";
                using (ManagementObjectSearcher searcher = new ManagementObjectSearcher(query))
                {
                    using (ManagementObjectCollection items = searcher.Get())
                    {
                        foreach (ManagementObject item in items)
                        {
                            try
                            {
                                uint pid = Convert.ToUInt32(item["ProcessId"]);
                                string cmd = (item["CommandLine"] as string) ?? "";
                                DateTime started = ManagementDateTimeConverter.ToDateTime((string)item["CreationDate"]);
                                bool transient = Contains(cmd, "--sair") || Contains(cmd, "--aplicar-cursor") || Contains(cmd, "--desfazer-janelas");
                                if (transient) continue;

                                if (Contains(cmd, "--mesa-vigia"))
                                {
                                    helpers++;
                                    continue;
                                }

                                mains++;
                                if (mainPid == 0 || (started != DateTime.MinValue && started < mainStart))
                                {
                                    mainPid = (int)pid;
                                    mainStart = started;
                                }
                            }
                            catch { }
                        }
                    }
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        private static void EnsureLauncherDefaults(ShellInfo si)
        {
            try
            {
                string shellDir = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "Shell");
                Directory.CreateDirectory(shellDir);
                string settings = Path.Combine(shellDir, "ajustes.txt");

                if (!File.Exists(settings))
                {
                    File.WriteAllText(
                        settings,
                        "explorer=nao\r\nfinder_padrao=1\r\nidioma=zh\r\n",
                        new UTF8Encoding(false));
                }
                else
                {
                    bool hasLanguage = false;
                    foreach (string line in File.ReadAllLines(settings))
                    {
                        if (line.TrimStart().StartsWith("idioma=", StringComparison.OrdinalIgnoreCase))
                        {
                            hasLanguage = true;
                            break;
                        }
                    }

                    if (!hasLanguage)
                    {
                        string existing = File.ReadAllText(settings);
                        string separator = existing.Length > 0 && !existing.EndsWith("\n") ? "\r\n" : "";
                        File.AppendAllText(settings, separator + "idioma=zh\r\n", new UTF8Encoding(false));
                    }
                }
            }
            catch
            {
                // Settings are optional; never block starting the shell.
            }

            try
            {
                if (string.IsNullOrEmpty(si.ShellPath))
                {
                    return;
                }

                string root = Path.GetDirectoryName(Path.GetDirectoryName(si.ShellPath));
                if (string.IsNullOrEmpty(root))
                {
                    return;
                }

                string guard = Path.Combine(root, "tools", "WacOSGuard.exe");
                if (!File.Exists(guard))
                {
                    return;
                }

                if (Process.GetProcessesByName("WacOSGuard").Length > 0)
                {
                    return;
                }

                ProcessStartInfo guardStart = new ProcessStartInfo();
                guardStart.FileName = guard;
                guardStart.WorkingDirectory = Path.GetDirectoryName(guard);
                guardStart.UseShellExecute = true;
                guardStart.WindowStyle = ProcessWindowStyle.Hidden;
                Process.Start(guardStart);
            }
            catch
            {
                // The shell still works without the optional guard.
            }
        }

        public static bool Start(out string error)
        {
            error = null;
            ShellInfo si = Scan();
            if (!si.Available)
            {
                error = Strings.T("msg.noShell");
                return false;
            }
            if (si.Running)
            {
                EnsureLauncherDefaults(si);
                return true;
            }

            Mutex gate = null;
            bool held = false;
            try
            {
                gate = new Mutex(false, "Local\\WacOSLauncher.StartGate");
                try
                {
                    held = gate.WaitOne(20000);
                }
                catch (AbandonedMutexException)
                {
                    held = true;
                }
                if (!held)
                {
                    error = Strings.T("msg.startBusy");
                    return false;
                }

                si = Scan();
                if (si.Running)
                {
                    EnsureLauncherDefaults(si);
                    return true;
                }

                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = si.ShellPath;
                psi.WorkingDirectory = Path.GetDirectoryName(si.ShellPath);
                psi.UseShellExecute = true;
                psi.WindowStyle = ProcessWindowStyle.Normal;

                EnsureLauncherDefaults(si);
                Process.Start(psi);

                DateTime deadline = DateTime.Now.AddSeconds(12);
                while (DateTime.Now < deadline)
                {
                    Thread.Sleep(300);
                    if (!AnyRunning()) continue;
                    ShellInfo now = Scan();
                    if (now.Running)
                    {
                        Log.Write(Strings.F("log.startOk", now.MainPid));
                        return true;
                    }
                }

                error = Strings.T("msg.startTimeout");
                return false;
            }
            catch (Exception ex)
            {
                error = Strings.F("msg.startFailed", ex.Message);
                return false;
            }
            finally
            {
                if (gate != null)
                {
                    if (held)
                    {
                        try { gate.ReleaseMutex(); }
                        catch { }
                    }
                    gate.Dispose();
                }
            }
        }

        public static bool Stop(int timeoutMs, bool force, out string error)
        {
            return Stop(timeoutMs, force, true, out error);
        }

        public static bool Stop(int timeoutMs, bool force, bool forceOnTimeout, out string error)
        {
            error = null;
            ShellInfo si = Scan();
            // Scan 依赖窗口/WMI 识别主进程；僵尸进程可能被当成辅助进程。
            // 只要进程表里还有 WacOSShell，就不能直接判定为已停止。
            if (!si.Running && !AnyRunning()) return true;

            if (force) return KillAll(out error);

            try
            {
                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = si.ShellPath;
                psi.WorkingDirectory = Path.GetDirectoryName(si.ShellPath);
                psi.Arguments = "--sair";
                psi.UseShellExecute = true;
                Process.Start(psi);
            }
            catch (Exception ex)
            {
                error = Strings.F("msg.stopFailed", ex.Message);
                return false;
            }

            DateTime deadline = DateTime.Now.AddMilliseconds(timeoutMs);
            int tick = 0;
            while (DateTime.Now < deadline)
            {
                Thread.Sleep(500);
                if (!AnyRunning())
                {
                    Log.Write(Strings.T("log.stopOk"));
                    return true;
                }
                tick++;
                if (tick % 6 == 0 && !AnyRunning())
                {
                    Log.Write(Strings.T("log.stopOk"));
                    return true;
                }
            }

            if (!AnyRunning())
            {
                Log.Write(Strings.T("log.stopOk"));
                return true;
            }

            // WacOSShell 有时已经完成桌面恢复，但主进程仍卡在退出流程里。
            // 正常退出失败后自动强制结束，避免把用户卡在“没有按时退出”的提示框里。
            if (forceOnTimeout)
            {
                Log.Write(Strings.F("log.stopForceFallback", Math.Max(1, timeoutMs / 1000)));
                if (KillAll(out error))
                {
                    Log.Write(Strings.T("log.stopForced"));
                    return true;
                }
                if (error == null) error = Strings.T("msg.forceRest");
                return false;
            }

            error = Strings.T("msg.stopTimeout");
            return false;
        }

        public static bool Restart(bool force, out string error)
        {
            error = null;
            string stopError = null;
            if (!Stop(15000, force, out stopError))
            {
                error = stopError;
                return false;
            }
            Thread.Sleep(1200);
            return Start(out error);
        }

        // 只保留一个 WacOS 主实例：先正常退出，必要时强制结束，再启动一个
        public static bool FixDuplicates(out string error)
        {
            error = null;
            ShellInfo si = Scan();
            if (si.Mains <= 1)
            {
                if (si.Running)
                {
                    EnsureLauncherDefaults(si);
                    return true;
                }
                return Start(out error);
            }

            Log.Write(Strings.F("log.fixBegin", si.Mains));
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = si.ShellPath;
                psi.WorkingDirectory = Path.GetDirectoryName(si.ShellPath);
                psi.Arguments = "--sair";
                psi.UseShellExecute = true;
                Process.Start(psi);
            }
            catch (Exception ex)
            {
                Log.Write(Strings.F("log.fixQuitFail", ex.Message));
            }

            DateTime deadline = DateTime.Now.AddSeconds(25);
            while (DateTime.Now < deadline && Scan().Mains > 0)
            {
                Thread.Sleep(500);
            }

            if (Scan().Mains > 0)
            {
                Log.Write(Strings.T("log.fixForce"));
                string killError = null;
                KillAll(out killError);
                if (killError != null) Log.Write(Strings.F("log.forceDetail", killError));
            }

            Thread.Sleep(1500);
            bool ok = Start(out error);
            if (ok) Log.Write(Strings.T("log.fixDone"));
            else if (error != null) error = error + Strings.T("msg.fixSuffix");
            return ok;
        }

        private static bool KillAll(out string error)
        {
            error = null;
            int killed = 0;
            foreach (Process p in Process.GetProcessesByName(ProcName))
            {
                try
                {
                    p.Kill();
                    killed++;
                }
                catch (Exception ex)
                {
                    error = Strings.F("msg.forceFailed", ex.Message);
                }
                finally
                {
                    p.Dispose();
                }
            }
            Thread.Sleep(1200);
            if (AnyRunning())
            {
                if (error == null) error = Strings.T("msg.forceRest");
                return false;
            }
            Log.Write(Strings.F("log.forceKilled", killed));
            return true;
        }

        private static bool Contains(string text, string token)
        {
            return text.IndexOf(token, StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}
