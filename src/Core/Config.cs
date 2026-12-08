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
    internal static class Config
    {
        public static bool AutoRestart = true;
        public static bool Dark;
        public static Lang Language = Lang.Zh;

        public static void Load()
        {
            AutoRestart = true;
            Dark = SystemPrefersDark();
            // Simplified Chinese is the product default. An explicit lang= setting
            // in the launcher config still wins, so English remains available.
            Language = Lang.Zh;

            try
            {
                if (!File.Exists(Env.ConfigFile)) return;
                foreach (string raw in File.ReadAllLines(Env.ConfigFile, Encoding.UTF8))
                {
                    string line = raw.Trim();
                    if (line.Length == 0 || line.StartsWith("#", StringComparison.Ordinal)) continue;
                    int eq = line.IndexOf('=');
                    if (eq < 1) continue;
                    string key = line.Substring(0, eq).Trim().ToLowerInvariant();
                    string val = line.Substring(eq + 1).Trim().ToLowerInvariant();

                    if (key == "autorestart") AutoRestart = val == "1" || val == "true";
                    else if (key == "theme") Dark = val == "dark" || val == "1";
                    else if (key == "lang" || key == "language") Language = val.StartsWith("en") ? Lang.En : Lang.Zh;
                }
            }
            catch { }
        }

        public static void Save()
        {
            try
            {
                Directory.CreateDirectory(Env.DataDir);
                string text = "autoRestart=" + (AutoRestart ? "1" : "0") + "\r\n" +
                              "theme=" + (Dark ? "dark" : "light") + "\r\n" +
                              "lang=" + (Language == Lang.En ? "en" : "zh") + "\r\n";
                File.WriteAllText(Env.ConfigFile, text, Encoding.UTF8);
            }
            catch { }
        }

        private static bool SystemPrefersDark()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(
                    @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"))
                {
                    if (key == null) return false;
                    object v = key.GetValue("AppsUseLightTheme");
                    if (v is int) return ((int)v) == 0;
                }
            }
            catch { }
            return false;
        }

        private static Lang SystemLanguage()
        {
            try
            {
                if (CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "zh") return Lang.Zh;
            }
            catch { }
            return Lang.En;
        }
    }
}
