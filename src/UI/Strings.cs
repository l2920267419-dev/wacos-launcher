using System;
using System.Collections.Generic;

namespace WacOSLauncher
{
    internal enum Lang
    {
        Zh,
        En
    }

    internal static class Strings
    {
        public static Lang Current = Lang.Zh;

        private static readonly Dictionary<string, string[]> Map = new Dictionary<string, string[]>();

        static Strings()
        {
            // 标题与通用
            Add("app.title", "WacOS 启动器", "WacOS Launcher");
            Add("app.wordmark", "WacOS", "WacOS");
            Add("app.kicker", "桌面启动器", "DESKTOP LAUNCHER");
            Add("section.status", "01 / 状态", "01 / STATUS");
            Add("section.control", "02 / 控制", "02 / CONTROL");
            Add("section.log", "03 / 运行日志", "03 / ACTIVITY");
            Add("app.theme.tip", "切换深色 / 浅色", "Toggle dark / light");
            Add("app.lang.tip", "切换 English", "Switch to 中文");

            // 无障碍名称（屏幕阅读器）
            Add("a11y.theme", "切换主题", "Toggle theme");
            Add("a11y.lang", "切换语言", "Switch language");

            // 按钮
            Add("btn.start", "启动 WacOS", "Start WacOS");
            Add("btn.restart", "重启", "Restart");
            Add("btn.stop", "退出 WacOS", "Quit WacOS");
            Add("btn.settings", "系统设置", "Settings");
            Add("btn.log", "打开日志", "Open Log");
            Add("btn.install", "安装 / 修复", "Install / Repair");
            Add("btn.fix", "修复重复实例", "Fix duplicates");

            // 状态
            Add("status.checking", "正在检查…", "Checking…");
            Add("status.running", "WacOS 正在运行", "WacOS is running");
            Add("status.duplicate", "WacOS 有重复实例", "WacOS has duplicates");
            Add("status.stopped", "WacOS 未运行", "WacOS is not running");
            Add("status.missing", "没有找到 WacOS", "WacOS not found");

            Add("detail.running", "PID {0} · 已运行 {1}", "PID {0} · up {1}");
            Add("detail.running.helper", "PID {0} · 已运行 {1} · 含桌面守护进程", "PID {0} · up {1} · desktop helper active");
            Add("detail.duplicate", "主实例 {0} 个 · PID {1} · 已运行 {2}", "{0} main instances · PID {1} · up {2}");
            Add("detail.stopped", "已安装，随时可以启动", "Installed and ready to start");
            Add("detail.notInstalled", "使用安装包内的程序（尚未安装到系统）", "Running from the package (not installed system-wide)");
            Add("detail.missing", "请把启动器放回 WacOS 文件夹，或先运行 WacOSSetup.exe 安装", "Put this launcher back in the WacOS folder, or run WacOSSetup.exe first");

            Add("meta.version", "版本 {0}  ·  {1}", "Version {0}  ·  {1}");

            Add("auto.label", "意外退出后自动重启", "Auto-restart after a crash");
            Add("auto.sub", "10 分钟内 · 最多 3 次", "Max 3 restarts · 10 minutes");
            Add("log.title", "运行日志", "Activity log");
            Add("chip.fix", "建议修复", "Fix now");
            Add("chip.live", "运行中", "RUNNING");
            Add("chip.stopped", "已停止", "STOPPED");
            Add("chip.missing", "未找到", "NOT FOUND");
            Add("footer.hint", "关闭窗口只会关掉启动器，不会关掉 WacOS", "Closing this window keeps WacOS running");
            Add("footer.version", "v{0}", "v{0}");
            Add("footer", "启动器 v{0} · 关闭窗口只会关掉启动器，不会关掉 WacOS", "Launcher v{0} · closing this window keeps WacOS running");

            // 提示
            Add("tip.start", "启动 WacOS；如果已经有实例在运行，不会重复启动", "Start WacOS; won't launch a duplicate if one is already running");
            Add("tip.restart", "重启 WacOS，桌面会短暂恢复", "Restart WacOS; the desktop returns briefly");
            Add("tip.stop", "正常退出 WacOS，并把 Windows 任务栏/桌面恢复原样", "Quit WacOS gracefully and restore the Windows taskbar/desktop");
            Add("tip.fix", "检测到多个 WacOS 主实例时使用：只保留一个，修复菜单栏/程序坞重叠", "When several WacOS instances exist: keep only one to fix overlapping menu bars/docks");
            Add("tip.settings", "打开 WacOS 的系统设置", "Open WacOS Settings");
            Add("tip.install", "打开安装 / 修复程序", "Open the installer / repair tool");
            Add("tip.log", "打开启动器日志：{0}", "Open launcher log: {0}");

            // 忙碌
            Add("busy.checking", "正在检查…", "Checking…");
            Add("busy.starting", "正在启动 WacOS…", "Starting WacOS…");
            Add("busy.restarting", "正在重启 WacOS…", "Restarting WacOS…");
            Add("busy.stopping", "正在退出 WacOS，恢复 Windows 桌面…", "Quitting WacOS and restoring the desktop…");
            Add("busy.fixing", "正在清理重复实例…", "Cleaning up duplicates…");
            Add("busy.autoRestart", "正在自动重启 WacOS…", "Auto-restarting WacOS…");

            // 消息框
            Add("msg.alreadyOpen", "WacOS 启动器已经打开了。", "WacOS Launcher is already running.");
            Add("msg.noShell", "没有找到 WacOSShell.exe。请把启动器放回 WacOS 文件夹，或先运行 WacOSSetup.exe 完成安装。",
                "WacOSShell.exe was not found. Put the launcher back in the WacOS folder, or run WacOSSetup.exe first.");
            Add("msg.startTimeout", "WacOS 启动后没能停留（12 秒内退出）。常见原因：杀毒软件拦截、系统版本低于 Windows 11 22H2、安装文件不完整。",
                "WacOS exited within 12 seconds. Common causes: antivirus blocking, Windows older than 11 22H2, or incomplete files.");
            Add("msg.startFailed", "启动失败：{0}", "Could not start: {0}");
            Add("msg.startBusy", "另一个启动操作还在进行，请稍等几秒再试。", "Another start is already in progress; try again in a few seconds.");
            Add("msg.stopFailed", "无法请求 WacOS 退出：{0}", "Could not ask WacOS to quit: {0}");
            Add("msg.stopTimeout", "WacOS 没有按时退出。请按 Ctrl+Alt+Shift+F12 手动退出；如果桌面卡住，可按 Ctrl+Alt+Shift+F11 恢复。",
                "WacOS did not quit in time. Press Ctrl+Alt+Shift+F12 to quit manually; if the desktop is stuck, press Ctrl+Alt+Shift+F11.");
            Add("msg.fixTitle", "修复重复实例", "Fix duplicates");
            Add("msg.fixConfirm", "修复会把当前所有 WacOS 实例正常关闭后再启动一个，桌面会闪烁几秒，正在运行的其他程序不受影响。\r\n\r\n继续吗？",
                "Fix will close all WacOS instances and start a single one. The desktop will flicker for a few seconds; other apps are not affected.\r\n\r\nContinue?");
            Add("msg.fixSuffix", "（如果桌面异常，按 Ctrl+Alt+Shift+F11 恢复 Windows 桌面）",
                "(If the desktop looks wrong, press Ctrl+Alt+Shift+F11 to restore it)");
            Add("msg.settingsMissing", "没有找到 WacOSSettings.exe。", "WacOSSettings.exe was not found.");
            Add("msg.setupMissing", "没有找到 WacOSSetup.exe。请从 WacOS 的发布页重新下载完整安装包，把启动器放进解压后的文件夹里。",
                "WacOSSetup.exe was not found. Download the full WacOS package and place this launcher inside the extracted folder.");
            Add("msg.settingsFailed", "打开系统设置失败：{0}", "Could not open Settings: {0}");
            Add("msg.setupFailed", "打开安装程序失败：{0}", "Could not open the installer: {0}");
            Add("msg.logFailed", "打开日志失败：{0}", "Could not open the log: {0}");
            Add("msg.unknownArg", "未知参数", "Unknown argument");
            Add("msg.missingShellShort", "未找到 WacOSShell.exe", "WacOSShell.exe not found");
            Add("msg.forceRest", "强制结束后仍有进程在运行。", "Some processes are still running after force quit.");
            Add("msg.forceFailed", "强制结束失败：{0}", "Force quit failed: {0}");

            // 日志
            Add("log.appOpen", "启动器已打开（v{0}）", "Launcher started (v{0})");
            Add("log.appClose", "启动器已退出（WacOS 保持运行）", "Launcher closed (WacOS keeps running)");
            Add("log.startOk", "启动成功：WacOS 正在运行（PID {0}）", "Started: WacOS is running (PID {0})");
            Add("log.exitBase", "WacOS 已退出（PID {0}）", "WacOS exited (PID {0})");
            Add("log.exitCode", "，退出码 {0}", ", exit code {0}");
            Add("log.exitRan", "，运行 {0}", ", ran {0}");
            Add("log.autoRestart", "检测到意外退出，3 秒后自动重启", "Unexpected exit detected; restarting in 3 seconds");
            Add("log.autoLimit", "10 分钟内自动重启已达 3 次，已停止守护。请检查系统日志或重新安装 WacOS。",
                "Auto-restart reached 3 times in 10 minutes; supervision paused. Check the system log or reinstall WacOS.");
            Add("log.newInstance", "检测到新的 WacOS 进程（PID {0}），已接管守护", "New WacOS process detected (PID {0}); now supervising");
            Add("log.stopOk", "WacOS 已退出，Windows 桌面已恢复。", "WacOS quit; the Windows desktop is restored.");
            Add("log.stopForceFallback", "WacOS 未在 {0} 秒内退出，改为强制结束。", "WacOS did not quit within {0} seconds; forcing it to stop.");
            Add("log.stopForced", "WacOS 已强制结束。若桌面未恢复，请按 Ctrl+Alt+Shift+F11。", "WacOS was force-closed. If the desktop is not restored, press Ctrl+Alt+Shift+F11.");
            Add("log.forceKilled", "已强制结束 {0} 个进程。", "Force-closed {0} process(es).");
            Add("log.fixBegin", "开始修复重复实例（主实例 {0} 个）", "Fixing duplicates ({0} main instances)");
            Add("log.fixQuitFail", "请求 WacOS 退出失败：{0}", "Could not ask WacOS to quit: {0}");
            Add("log.fixForce", "正常退出未完成，改为强制结束全部 WacOS 进程", "Graceful quit incomplete; force-closing all WacOS processes");
            Add("log.fixDone", "重复实例已清理，现在只剩一个 WacOS 在运行", "Duplicates cleared; a single WacOS instance is running");
            Add("log.error", "错误：{0}", "Error: {0}");
            Add("log.openSettings", "打开系统设置", "Opening Settings");
            Add("log.openSetup", "打开安装程序：{0}", "Opening installer: {0}");
            Add("log.cliDone", "命令行模式 {0} 结束，退出码 {1}", "CLI mode {0} finished, exit code {1}");
            Add("log.forceDetail", "强制结束：{0}", "Force quit: {0}");
            Add("log.unhandled", "未处理异常：{0}", "Unhandled exception: {0}");
            Add("log.uiException", "界面异常：{0}", "UI exception: {0}");

            // 时长
            Add("dur.d", "{0} 天 {1} 小时", "{0} d {1} h");
            Add("dur.h", "{0} 小时 {1} 分", "{0} h {1} m");
            Add("dur.m", "{0} 分 {1} 秒", "{0} m {1} s");
            Add("dur.s", "{0} 秒", "{0} s");
        }

        private static void Add(string key, string zh, string en)
        {
            Map[key] = new string[] { zh, en };
        }

        public static string T(string key)
        {
            string[] entry = Map[key];
            if (entry == null) return key;
            return entry[Current == Lang.Zh ? 0 : 1];
        }

        // 日志本地化需要拿到两种语言的模板，而不是已经格式化后的正文
        public static string Template(string key, Lang lang)
        {
            string[] entry = Map[key];
            if (entry == null) return null;
            return entry[lang == Lang.Zh ? 0 : 1];
        }

        public static string F(string key, params object[] args)
        {
            return string.Format(T(key), args);
        }

        public static string Duration(TimeSpan span)
        {
            if (span.TotalSeconds < 0) return "—";
            int days = span.Days;
            int hours = span.Hours;
            int minutes = span.Minutes;
            int seconds = span.Seconds;
            if (days > 0) return F("dur.d", days, hours);
            if (hours > 0) return F("dur.h", hours, minutes);
            if (minutes > 0) return F("dur.m", minutes, seconds);
            return F("dur.s", seconds);
        }
    }
}
