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
    internal sealed class ShellInfo
    {
        public bool Available;
        public bool Installed;
        public bool Running;
        public int MainPid;
        public DateTime MainStart = DateTime.MinValue;
        public int Instances;
        public int Mains;
        public string Version = "";
        public string ShellPath = "";
        public bool SettingsAvailable;
        public bool SetupAvailable;
    }
}
