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
        private static string _installCache = "";
        private static DateTime _installCacheAt = DateTime.MinValue;
        private const int PathCacheSeconds = 20;

        public const string AppVersion = "1.4.10";
        public const string ShellExeName = "WacOSShell.exe";
        private const string ShellRelativePath = "bin\\" + ShellExeName;

        public static string ExeDir
        {
            get { return Path.GetDirectoryName(Application.ExecutablePath); }
        }

        public static string LocalAppData
        {
            get { return Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData); }
        }

        public static string DefaultInstalledDir
        {
            get { return Path.Combine(LocalAppData, "Programs\\WacOS"); }
        }

        // WacOS 可能装在 %LOCALAPPDATA%、D:\WacOS 或其他自定义目录。
        // 依次查环境变量、卸载注册表、启动器相对目录和默认目录，避免把安装位置写死。
        public static string InstalledDir
        {
            get { return ResolveInstallDir() ?? DefaultInstalledDir; }
        }

        public static string InstalledShell
        {
            get
            {
                string dir = ResolveInstallDir();
                if (dir == null) return "";
                return Path.Combine(dir, ShellRelativePath);
            }
        }

        public static bool IsInstalled
        {
            get { return ResolveInstallDir() != null; }
        }

        public static string ResolveInstallDir()
        {
            lock (PathCacheSync)
            {
                if ((DateTime.UtcNow - _installCacheAt).TotalSeconds < PathCacheSeconds)
                {
                    if (_installCache.Length == 0) return null;
                    if (HasShell(_installCache)) return _installCache;
                }

                string found = FindInstallDirCore();
                _installCache = found ?? "";
                _installCacheAt = DateTime.UtcNow;
                return found;
            }
        }

        private static string FindInstallDirCore()
        {
            string[] envNames = new string[] { "WACOS_HOME", "WACOS_INSTALL_DIR", "WACOS_DIR" };
            foreach (string name in envNames)
            {
                string dir = Environment.GetEnvironmentVariable(name);
                string normalized = NormalizeInstallDir(dir);
                if (normalized != null) return normalized;
            }

            string registered = FindInstallDirInRegistry();
            if (registered != null) return registered;

            string exeDir = ExeDir;
            string[] relative = new string[]
            {
                exeDir,
                Path.Combine(exeDir, ".."),
                Path.Combine(exeDir, "..", "..")
            };
            foreach (string dir in relative)
            {
                string normalized = NormalizeInstallDir(dir);
                if (normalized != null) return normalized;
            }

            string def = NormalizeInstallDir(DefaultInstalledDir);
            if (def != null) return def;
            return null;
        }

        private static string FindInstallDirInRegistry()
        {
            string[] subKeys = new string[]
            {
                @"Software\Microsoft\Windows\CurrentVersion\Uninstall\WacOS",
                @"Software\Microsoft\Windows\CurrentVersion\Uninstall\WacOS_is1",
                @"Software\WacOS"
            };

            RegistryKey[] roots;
            try
            {
                roots = new RegistryKey[]
                {
                    Registry.CurrentUser,
                    RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64),
                    RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32)
                };
            }
            catch
            {
                roots = new RegistryKey[] { Registry.CurrentUser };
            }

            foreach (RegistryKey root in roots)
            {
                if (root == null) continue;
                foreach (string subKey in subKeys)
                {
                    try
                    {
                        using (RegistryKey key = root.OpenSubKey(subKey))
                        {
                            if (key == null) continue;
                            string value = key.GetValue("InstallLocation") as string;
                            if (value != null) value = Environment.ExpandEnvironmentVariables(value);
                            string normalized = NormalizeInstallDir(value);
                            if (normalized != null) return normalized;
                        }
                    }
                    catch { }
                }
            }
            return null;
        }

        private static string NormalizeInstallDir(string dir)
        {
            if (string.IsNullOrEmpty(dir)) return null;
            try
            {
                string full = Path.GetFullPath(dir.Trim().Trim('"'));
                return HasShell(full) ? full : null;
            }
            catch
            {
                return null;
            }
        }

        private static bool HasShell(string dir)
        {
            if (string.IsNullOrEmpty(dir)) return false;
            try { return File.Exists(Path.Combine(dir, ShellRelativePath)); }
            catch { return false; }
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
                string installDir = ResolveInstallDir();
                if (installDir != null) found = Path.Combine(installDir, ShellRelativePath);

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
