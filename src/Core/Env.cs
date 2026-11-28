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
    internal static class Env
    {
        private static readonly object PathCacheSync = new object();
        private static string _shellCache = "";
        private static DateTime _shellCacheAt = DateTime.MinValue;
        private static string _settingsCache = "";
        private static DateTime _settingsCacheAt = DateTime.MinValue;
        private static string _setupCache = "";
        private static DateTime _setupCacheAt = DateTime.MinValue;
        private static string _versionCache = "";
        private static string _versionCachePath = "";
        private static DateTime _versionCacheAt = DateTime.MinValue;
        private const int PathCacheSeconds = 20;

        public const string AppVersion = "1.4.8";
        public const string ShellExeName = "WacOSShell.exe";

        public static string ExeDir
        {
            get { return Path.GetDirectoryName(Application.ExecutablePath); }
        }

        public static string LocalAppData
        {
            get { return Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData); }
        }

        public static string InstalledDir
        {
            get { return Path.Combine(LocalAppData, "Programs\\WacOS"); }
        }

        public static string InstalledShell
        {
            get { return Path.Combine(InstalledDir, "bin\\" + ShellExeName); }
        }

        public static string DataDir
        {
            get { return Path.Combine(LocalAppData, "WacOSLauncher"); }
        }

        public static string LogFile
        {
            get { return Path.Combine(DataDir, "launcher.log"); }
        }

        public static string ConfigFile
        {
            get { return Path.Combine(DataDir, "config.ini"); }
        }

        public static string TestTarget
        {
            get
            {
                string v = Environment.GetEnvironmentVariable("WACOS_LAUNCHER_TEST_TARGET");
                if (string.IsNullOrEmpty(v)) return null;
                return v;
            }
        }

        // 要启动的 WacOSShell.exe：优先系统里已安装的正式副本，其次启动器旁边的安装包
        public static string ResolveShell()
        {
            string target = TestTarget;
            if (target != null && File.Exists(target)) return target;

            lock (PathCacheSync)
            {
                if ((DateTime.UtcNow - _shellCacheAt).TotalSeconds < PathCacheSeconds)
                {
                    if (_shellCache.Length == 0) return null;
                    if (File.Exists(_shellCache)) return _shellCache;
                }

                string found = null;
                if (File.Exists(InstalledShell)) found = InstalledShell;
                else
                {
                    string[] candidates = new string[]
                    {
                        Path.Combine(ExeDir, "bin\\" + ShellExeName),
                        Path.Combine(ExeDir, "..\\bin\\" + ShellExeName),
                        Path.Combine(ExeDir, "..\\..\\bin\\" + ShellExeName)
                    };
                    foreach (string c in candidates)
                    {
                        if (File.Exists(c)) { found = Path.GetFullPath(c); break; }
                    }
                }

                _shellCache = found ?? "";
                _shellCacheAt = DateTime.UtcNow;
                return found;
            }
        }

        public static string ProcName
        {
            get
            {
                string shell = ResolveShell();
                if (shell == null) return Path.GetFileNameWithoutExtension(ShellExeName);
                return Path.GetFileNameWithoutExtension(shell);
            }
        }

        public static string FindSettingsExe()
        {
            lock (PathCacheSync)
            {
                if ((DateTime.UtcNow - _settingsCacheAt).TotalSeconds < PathCacheSeconds)
                {
                    if (_settingsCache.Length == 0) return null;
                    if (File.Exists(_settingsCache)) return _settingsCache;
                }

                string shell = ResolveShell();
                string found = null;
                if (shell != null)
                {
                    string exe = Path.Combine(Path.GetDirectoryName(shell), "WacOSSettings.exe");
                    if (File.Exists(exe)) found = exe;
                }
                _settingsCache = found ?? "";
                _settingsCacheAt = DateTime.UtcNow;
                return found;
            }
        }

        public static string FindSetup()
        {
            lock (PathCacheSync)
            {
                if ((DateTime.UtcNow - _setupCacheAt).TotalSeconds < PathCacheSeconds)
                {
                    if (_setupCache.Length == 0) return null;
                    if (File.Exists(_setupCache)) return _setupCache;
                }

                string[] candidates = new string[]
                {
                    Path.Combine(ExeDir, "WacOSSetup.exe"),
                    Path.Combine(ExeDir, "..\\WacOSSetup.exe"),
                    Path.Combine(InstalledDir, "WacOSSetup.exe")
                };
                string found = null;
                foreach (string c in candidates)
                {
                    if (File.Exists(c)) { found = Path.GetFullPath(c); break; }
                }
                _setupCache = found ?? "";
                _setupCacheAt = DateTime.UtcNow;
                return found;
            }
        }

        public static string ReadShellVersion(string shellPath)
        {
            if (string.IsNullOrEmpty(shellPath)) return "";
            lock (PathCacheSync)
            {
                if (_versionCachePath == shellPath &&
                    (DateTime.UtcNow - _versionCacheAt).TotalSeconds < PathCacheSeconds)
                {
                    return _versionCache;
                }

                string version = ReadShellVersionCore(shellPath);
                _versionCachePath = shellPath;
                _versionCache = version;
                _versionCacheAt = DateTime.UtcNow;
                return version;
            }
        }

        private static string ReadShellVersionCore(string shellPath)
        {
            try
            {
                string file = Path.Combine(Path.GetDirectoryName(shellPath), "versao.txt");
                if (!File.Exists(file)) return "";
                using (StreamReader sr = new StreamReader(file, Encoding.UTF8))
                {
                    string line = sr.ReadLine();
                    return line == null ? "" : line.Trim();
                }
            }
            catch
            {
                return "";
            }
        }

        public static string Shorten(string path)
        {
            if (path == null) return "";
            string local = LocalAppData;
            if (local.Length > 0 && path.StartsWith(local, StringComparison.OrdinalIgnoreCase))
            {
                return "%LOCALAPPDATA%" + path.Substring(local.Length);
            }
            return path;
        }
    }
}
