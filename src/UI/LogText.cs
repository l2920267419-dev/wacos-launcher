using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace WacOSLauncher
{
    /// <summary>
    /// 把已经写入的日志正文按当前界面语言重新呈现。
    /// 原始行始终保留在 LogView 中，因此来回切换语言不会丢失历史。
    /// </summary>
    internal static class LogText
    {
        private sealed class Rule
        {
            private readonly Regex _regex;
            private readonly string _target;
            private readonly int _argCount;

            public Rule(string source, string target)
            {
                _target = target;
                _argCount = 0;
                StringBuilder pattern = new StringBuilder("^");
                int pos = 0;
                foreach (Match m in Regex.Matches(source, @"\{(\d+)\}"))
                {
                    pattern.Append(Regex.Escape(source.Substring(pos, m.Index - pos)));
                    int index = int.Parse(m.Groups[1].Value);
                    pattern.Append("(?<p").Append(index).Append(">.*?)");
                    if (index + 1 > _argCount) _argCount = index + 1;
                    pos = m.Index + m.Length;
                }
                pattern.Append(Regex.Escape(source.Substring(pos))).Append("$");
                _regex = new Regex(pattern.ToString(), RegexOptions.Singleline | RegexOptions.CultureInvariant);
            }

            public bool TryApply(string input, out string output)
            {
                Match m = _regex.Match(input);
                if (!m.Success)
                {
                    output = null;
                    return false;
                }

                object[] args = new object[_argCount];
                for (int i = 0; i < _argCount; i++)
                {
                    Group group = m.Groups["p" + i];
                    args[i] = group.Success ? group.Value : "";
                }
                output = string.Format(_target, args);
                return true;
            }
        }

        private static readonly List<Rule> ZhToEn = new List<Rule>();
        private static readonly List<Rule> EnToZh = new List<Rule>();

        private static readonly Regex ZhExit = new Regex(
            @"^WacOS 已退出（PID (?<pid>\d+)）(?<rest>.*)$",
            RegexOptions.Singleline | RegexOptions.CultureInvariant);
        private static readonly Regex EnExit = new Regex(
            @"^WacOS exited \(PID (?<pid>\d+)\)(?<rest>.*)$",
            RegexOptions.Singleline | RegexOptions.CultureInvariant);

        private static readonly Regex ZhCli = new Regex(
            @"^命令行模式 (?<mode>.+) 结束，退出码 (?<code>-?\d+)(?: \| (?<err>.*))?$",
            RegexOptions.Singleline | RegexOptions.CultureInvariant);
        private static readonly Regex EnCli = new Regex(
            @"^CLI mode (?<mode>.+) finished, exit code (?<code>-?\d+)(?: \| (?<err>.*))?$",
            RegexOptions.Singleline | RegexOptions.CultureInvariant);

        private static readonly Regex ZhDurD = new Regex(@"^(\d+) 天 (\d+) 小时$", RegexOptions.CultureInvariant);
        private static readonly Regex ZhDurH = new Regex(@"^(\d+) 小时 (\d+) 分$", RegexOptions.CultureInvariant);
        private static readonly Regex ZhDurM = new Regex(@"^(\d+) 分 (\d+) 秒$", RegexOptions.CultureInvariant);
        private static readonly Regex ZhDurS = new Regex(@"^(\d+) 秒$", RegexOptions.CultureInvariant);
        private static readonly Regex EnDurD = new Regex(@"^(\d+) d (\d+) h$", RegexOptions.CultureInvariant);
        private static readonly Regex EnDurH = new Regex(@"^(\d+) h (\d+) m$", RegexOptions.CultureInvariant);
        private static readonly Regex EnDurM = new Regex(@"^(\d+) m (\d+) s$", RegexOptions.CultureInvariant);
        private static readonly Regex EnDurS = new Regex(@"^(\d+) s$", RegexOptions.CultureInvariant);

        static LogText()
        {
            AddPair("log.appOpen");
            AddPair("log.appClose");
            AddPair("log.startOk");
            AddPair("log.autoRestart");
            AddPair("log.autoLimit");
            AddPair("log.newInstance");
            AddPair("log.stopOk");
            AddPair("log.forceKilled");
            AddPair("log.fixBegin");
            AddPair("log.fixQuitFail");
            AddPair("log.fixForce");
            AddPair("log.fixDone");
            AddPair("log.error");
            AddPair("log.openSettings");
            AddPair("log.openSetup");
            AddPair("log.forceDetail");
            AddPair("log.unhandled");
            AddPair("log.uiException");
        }

        private static void AddPair(string key)
        {
            string zh = Strings.Template(key, Lang.Zh);
            string en = Strings.Template(key, Lang.En);
            if (zh == null || en == null) return;
            ZhToEn.Add(new Rule(zh, en));
            EnToZh.Add(new Rule(en, zh));
        }

        public static string LocalizeLine(string line, Lang lang)
        {
            if (string.IsNullOrEmpty(line)) return line;

            int messageStart = 0;
            if (line.Length > 10 &&
                line[2] == ':' && line[5] == ':' &&
                line[8] == ' ' && line[9] == ' ')
            {
                messageStart = 10;
            }
            else if (line.Length > 21 &&
                line[4] == '-' && line[7] == '-' &&
                line[10] == ' ' && line[13] == ':' &&
                line[16] == ':' && line[19] == ' ' &&
                line[20] == ' ')
            {
                messageStart = 21;
            }

            if (messageStart <= 0) return LocalizeMessage(line, lang);
            return line.Substring(0, messageStart) + LocalizeMessage(line.Substring(messageStart), lang);
        }

        public static string LocalizeMessage(string message, Lang lang)
        {
            if (string.IsNullOrEmpty(message)) return message;

            if (lang == Lang.En)
            {
                string translated;
                if (TryExitToEn(message, out translated)) return translated;
                if (TryCliToEn(message, out translated)) return translated;
                for (int i = 0; i < ZhToEn.Count; i++)
                {
                    if (ZhToEn[i].TryApply(message, out translated)) return translated;
                }
            }
            else
            {
                string translated;
                if (TryExitToZh(message, out translated)) return translated;
                if (TryCliToZh(message, out translated)) return translated;
                for (int i = 0; i < EnToZh.Count; i++)
                {
                    if (EnToZh[i].TryApply(message, out translated)) return translated;
                }
            }

            return message;
        }

        private static bool TryExitToEn(string message, out string output)
        {
            Match m = ZhExit.Match(message);
            if (!m.Success)
            {
                output = null;
                return false;
            }

            string pid = m.Groups["pid"].Value;
            string rest = m.Groups["rest"].Value;
            string code = ExtractClause(rest, "，退出码 ");
            string run = ExtractClause(rest, "，运行 ");

            StringBuilder sb = new StringBuilder("WacOS exited (PID ").Append(pid).Append(")");
            if (code != null) sb.Append(", exit code ").Append(code);
            if (run != null) sb.Append(", ran ").Append(DurationToEn(run));
            output = sb.ToString();
            return true;
        }

        private static bool TryExitToZh(string message, out string output)
        {
            Match m = EnExit.Match(message);
            if (!m.Success)
            {
                output = null;
                return false;
            }

            string pid = m.Groups["pid"].Value;
            string rest = m.Groups["rest"].Value;
            string code = ExtractClause(rest, ", exit code ");
            string run = ExtractClause(rest, ", ran ");

            StringBuilder sb = new StringBuilder("WacOS 已退出（PID ").Append(pid).Append("）");
            if (code != null) sb.Append("，退出码 ").Append(code);
            if (run != null) sb.Append("，运行 ").Append(DurationToZh(run));
            output = sb.ToString();
            return true;
        }

        private static bool TryCliToEn(string message, out string output)
        {
            Match m = ZhCli.Match(message);
            if (!m.Success)
            {
                output = null;
                return false;
            }

            StringBuilder sb = new StringBuilder("CLI mode ")
                .Append(m.Groups["mode"].Value)
                .Append(" finished, exit code ")
                .Append(m.Groups["code"].Value);
            if (m.Groups["err"].Success)
                sb.Append(" | ").Append(m.Groups["err"].Value);
            output = sb.ToString();
            return true;
        }

        private static bool TryCliToZh(string message, out string output)
        {
            Match m = EnCli.Match(message);
            if (!m.Success)
            {
                output = null;
                return false;
            }

            StringBuilder sb = new StringBuilder("命令行模式 ")
                .Append(m.Groups["mode"].Value)
                .Append(" 结束，退出码 ")
                .Append(m.Groups["code"].Value);
            if (m.Groups["err"].Success)
                sb.Append(" | ").Append(m.Groups["err"].Value);
            output = sb.ToString();
            return true;
        }

        private static string ExtractClause(string text, string prefix)
        {
            int start = text.IndexOf(prefix, StringComparison.Ordinal);
            if (start < 0) return null;
            start += prefix.Length;
            int end = text.IndexOf('，', start);
            if (end < 0) end = text.IndexOf(", ", start, StringComparison.Ordinal);
            if (end < 0) end = text.Length;
            return text.Substring(start, end - start).Trim();
        }

        private static string DurationToEn(string value)
        {
            string text = value.Trim();
            Match m = ZhDurD.Match(text);
            if (m.Success) return m.Groups[1].Value + " d " + m.Groups[2].Value + " h";
            m = ZhDurH.Match(text);
            if (m.Success) return m.Groups[1].Value + " h " + m.Groups[2].Value + " m";
            m = ZhDurM.Match(text);
            if (m.Success) return m.Groups[1].Value + " m " + m.Groups[2].Value + " s";
            m = ZhDurS.Match(text);
            if (m.Success) return m.Groups[1].Value + " s";
            return text;
        }

        private static string DurationToZh(string value)
        {
            string text = value.Trim();
            Match m = EnDurD.Match(text);
            if (m.Success) return m.Groups[1].Value + " 天 " + m.Groups[2].Value + " 小时";
            m = EnDurH.Match(text);
            if (m.Success) return m.Groups[1].Value + " 小时 " + m.Groups[2].Value + " 分";
            m = EnDurM.Match(text);
            if (m.Success) return m.Groups[1].Value + " 分 " + m.Groups[2].Value + " 秒";
            m = EnDurS.Match(text);
            if (m.Success) return m.Groups[1].Value + " 秒";
            return text;
        }
    }
}
