using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace WacOSLauncher
{
    internal sealed class LauncherForm : Form
    {
        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);

        private const int DwmaUseImmersiveDarkMode = 20;
        private const int DwmaBorderColor = 34;
        private const int DwmaCaptionColor = 35;
        private const int DwmaTextColor = 36;
        private const int DwmaWindowCornerPreference = 33;

        private Label _title;
        private Label _kicker;
        private Label _statusLabel;
        private Label _controlLabel;
        private BrandMark _brand;
        private Label _autoLabel;
        private Label _autoSub;
        private Label _logTitle;
        private Label _footer;
        private Label _version;
        private LinkLabel _logLink;

        private StatusCard _status;
        private CardPanel _controlCard;
        private RoundedButton _btnStart;
        private RoundedButton _btnRestart;
        private RoundedButton _btnStop;
        private RoundedButton _btnSettings;
        private RoundedButton _btnInstall;
        private RoundedButton _btnFix;
        private RoundedButton _themeBtn;
        private RoundedButton _langBtn;

        private SwitchControl _swAuto;
        private CardPanel _logCard;
        private LogView _log;
        private ToolTip _tips;

        private System.Windows.Forms.Timer _timer;
        private System.Windows.Forms.Timer _retryTimer;

        private bool _busy;
        private string _busyKey;
        private bool _stopping;
        private int _scanning;
        private int _lastPid;
        private DateTime _lastStart = DateTime.MinValue;
        private Process _watched;
        private int _lastExitCode = -1;
        private bool _hasExitCode;
        private readonly System.Collections.Generic.List<DateTime> _restarts =
            new System.Collections.Generic.List<DateTime>();
        private bool _autoRestart;
        private ShellInfo _info;
        private DateTime _duplicateSince = DateTime.MinValue;
        private Thread _activateThread;
        private volatile bool _closing;
        private bool _focusPending = true;

        public LauncherForm()
        {
            Text = Strings.T("app.title");
            ClientSize = new Size(720, 720);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Theme.P.Bg;
            Font = new Font("Segoe UI", 9F);
            DoubleBuffered = true;
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); }
            catch { }

            BuildUi();
            _autoRestart = Config.AutoRestart;

            _timer = new System.Windows.Forms.Timer();
            _timer.Interval = 2000;
            _timer.Tick += delegate { RefreshAsync(); };

            _retryTimer = new System.Windows.Forms.Timer();
            _retryTimer.Interval = 3000;
            _retryTimer.Tick += OnRetryTick;

            Log.Line += OnLogLine;
            ApplyTheme();
            ApplyLanguage();
            LoadRecentLog(8);
            SetCheckingState();

            Log.Write(Strings.F("log.appOpen", Env.AppVersion));
            _timer.Start();
            StartActivationThread();
        }

        // ---------- 界面搭建 ----------

        private void BuildUi()
        {
            SuspendLayout();

            _brand = new BrandMark();
            _brand.Location = new Point(40, 28);
            _brand.Size = new Size(46, 46);
            Controls.Add(_brand);

            _kicker = NewLabel("", new Point(98, 22), 8.75F, FontStyle.Bold, Theme.P.TextMuted);
            Controls.Add(_kicker);

            _title = NewLabel("", new Point(96, 36), 30F, FontStyle.Bold, Theme.P.Text);
            _title.Font = new Font("Bahnschrift", 30F, FontStyle.Bold);
            Controls.Add(_title);

            _themeBtn = new RoundedButton();
            _themeBtn.Text = "";
            _themeBtn.IconKind = Theme.IsDark ? IconKind.Sun : IconKind.Moon;
            _themeBtn.IconSize = 18F;
            _themeBtn.Location = new Point(592, 32);
            _themeBtn.Size = new Size(40, 40);
            _themeBtn.Radius = 12;
            _themeBtn.Click += OnThemeClick;
            _themeBtn.TabIndex = 0;
            Controls.Add(_themeBtn);

            _langBtn = new RoundedButton();
            _langBtn.Text = "EN";
            _langBtn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _langBtn.Location = new Point(640, 32);
            _langBtn.Size = new Size(40, 40);
            _langBtn.Radius = 12;
            _langBtn.Click += OnLanguageClick;
            _langBtn.TabIndex = 1;
            Controls.Add(_langBtn);

            _statusLabel = NewLabel("", new Point(40, 112), 9F, FontStyle.Bold, Theme.P.TextMuted);
            Controls.Add(_statusLabel);

            _status = new StatusCard();
            _status.Location = new Point(40, 132);
            _status.Size = new Size(640, 156);
            _status.TabStop = false;
            Controls.Add(_status);

            _controlCard = new CardPanel();
            _controlCard.Location = new Point(40, 336);
            _controlCard.Size = new Size(640, 164);
            _controlCard.Radius = 14;
            _controlCard.TabStop = false;
            _controlCard.AccessibleRole = AccessibleRole.Grouping;
            _controlCard.AccessibleName = Strings.T("section.control");
            Controls.Add(_controlCard);

            _controlLabel = NewLabel("", new Point(40, 314), 9F, FontStyle.Bold, Theme.P.TextMuted);
            Controls.Add(_controlLabel);

            _btnStart = NewButton("", 52, 348, 288, 52, 11.5F, FontStyle.Bold, true);
            _btnStart.IconKind = IconKind.Play;
            _btnStart.IconSize = 18F;
            _btnStart.TabIndex = 2;
            _btnStart.Click += OnStartClick;
            Controls.Add(_btnStart);

            _btnRestart = NewButton("", 348, 348, 136, 52, 10.5F, FontStyle.Bold, false);
            _btnRestart.IconKind = IconKind.Refresh;
            _btnRestart.IconSize = 18F;
            _btnRestart.TabIndex = 3;
            _btnRestart.Click += OnRestartClick;
            Controls.Add(_btnRestart);

            _btnStop = NewButton("", 492, 348, 176, 52, 10.5F, FontStyle.Regular, false);
            _btnStop.IconKind = IconKind.Power;
            _btnStop.IconSize = 18F;
            _btnStop.TabIndex = 4;
            _btnStop.Click += OnStopClick;
            Controls.Add(_btnStop);

            _btnSettings = NewButton("", 52, 408, 200, 40, 9.5F, FontStyle.Regular, false);
            _btnSettings.IconKind = IconKind.Sliders;
            _btnSettings.IconSize = 16F;
            _btnSettings.TabIndex = 5;
            _btnSettings.Click += OnSettingsClick;
            Controls.Add(_btnSettings);

            _btnInstall = NewButton("", 260, 408, 200, 40, 9.5F, FontStyle.Regular, false);
            _btnInstall.IconKind = IconKind.Download;
            _btnInstall.IconSize = 16F;
            _btnInstall.TabIndex = 6;
            _btnInstall.Click += OnInstallClick;
            Controls.Add(_btnInstall);

            _btnFix = NewButton("", 468, 408, 200, 40, 9.5F, FontStyle.Regular, false);
            _btnFix.IconKind = IconKind.Duplicates;
            _btnFix.IconSize = 16F;
            _btnFix.TabIndex = 7;
            _btnFix.Click += OnFixClick;
            Controls.Add(_btnFix);

            _swAuto = new SwitchControl();
            _swAuto.Location = new Point(52, 459);
            _swAuto.Size = new Size(46, 26);
            _swAuto.Checked = Config.AutoRestart;
            _swAuto.CheckedChanged += OnAutoChanged;
            _swAuto.TabIndex = 8;
            Controls.Add(_swAuto);

            _autoLabel = NewLabel("", new Point(110, 457), 10F, FontStyle.Regular, Theme.P.Text);
            _autoLabel.Cursor = Cursors.Hand;

            _autoSub = new Label();
            _autoSub.AutoSize = false;
            _autoSub.Location = new Point(484, 460);
            _autoSub.Size = new Size(184, 20);
            _autoSub.TextAlign = ContentAlignment.MiddleRight;
            _autoSub.BackColor = Color.Transparent;
            _autoSub.Font = new Font("Segoe UI", 9F);
            _autoSub.ForeColor = Theme.P.TextMuted;
            Controls.Add(_autoSub);

            _autoLabel.Click += delegate { _swAuto.Checked = !_swAuto.Checked; };
            Controls.Add(_autoLabel);

            _logTitle = NewLabel("", new Point(40, 516), 10F, FontStyle.Bold, Theme.P.Text);
            Controls.Add(_logTitle);

            _logLink = new LinkLabel();
            _logLink.AutoSize = false;
            _logLink.Location = new Point(528, 512);
            _logLink.Size = new Size(152, 22);
            _logLink.TextAlign = ContentAlignment.MiddleRight;
            _logLink.BackColor = Color.Transparent;
            _logLink.Font = new Font("Segoe UI", 9.5F);
            _logLink.LinkBehavior = LinkBehavior.AlwaysUnderline;
            _logLink.TabStop = true;
            _logLink.TabIndex = 9;
            _logLink.LinkClicked += delegate { OnOpenLog(null, EventArgs.Empty); };
            Controls.Add(_logLink);

            _logCard = new CardPanel();
            _logCard.Location = new Point(40, 540);
            _logCard.Size = new Size(640, 124);
            _logCard.Radius = 12;
            _logCard.Borderless = true;
            Controls.Add(_logCard);

            _log = new LogView();
            _log.Location = new Point(0, 0);
            _log.Size = new Size(640, 124);
            _logCard.Controls.Add(_log);

            _footer = new Label();
            _footer.Location = new Point(40, 674);
            _footer.Size = new Size(500, 18);
            _footer.AutoEllipsis = true;
            _footer.BackColor = Color.Transparent;
            _footer.Font = new Font("Segoe UI", 9F);
            _footer.ForeColor = Theme.P.TextMuted;
            Controls.Add(_footer);

            _version = new Label();
            _version.Location = new Point(600, 674);
            _version.Size = new Size(80, 18);
            _version.AutoSize = false;
            _version.TextAlign = ContentAlignment.MiddleRight;
            _version.BackColor = Color.Transparent;
            _version.Font = new Font("Segoe UI", 9F);
            _version.ForeColor = Theme.P.TextMuted;
            Controls.Add(_version);

            _tips = new ToolTip();

            // 控制面板只做背景，必须放到最底层，避免盖住按钮和开关。
            _controlCard.SendToBack();

            ResumeLayout(false);
            PerformLayout();
        }

        private Label NewLabel(string text, Point location, float size, FontStyle style, Color color)
        {
            Label l = new Label();
            l.Text = text;
            l.Location = location;
            l.AutoSize = true;
            l.BackColor = Color.Transparent;
            l.Font = new Font("Segoe UI", size, style);
            l.ForeColor = color;
            return l;
        }

        private RoundedButton NewButton(string text, int x, int y, int w, int h, float size, FontStyle style, bool accent)
        {
            RoundedButton b = new RoundedButton();
            b.Text = text;
            b.Location = new Point(x, y);
            b.Size = new Size(w, h);
            b.Font = new Font("Segoe UI", size, style);
            b.Accent = accent;
            b.Radius = accent ? 14 : 10;
            return b;
        }

        // ---------- 主题 / 语言 ----------

        private void ApplyTheme()
        {
            Palette p = Theme.P;
            BackColor = p.Bg;

            // 控件全部使用实色背景，避免透明控件反复向父窗体取背景造成闪烁
            _title.BackColor = p.Bg;
            _title.ForeColor = p.Text;
            _kicker.BackColor = p.Bg;
            _kicker.ForeColor = p.TextMuted;
            _brand.BackColor = p.Bg;
            _statusLabel.BackColor = p.Bg;
            _statusLabel.ForeColor = p.TextMuted;
            _controlLabel.BackColor = p.Bg;
            _controlLabel.ForeColor = p.TextMuted;
            _controlCard.BackColor = p.Card;
            _controlCard.Invalidate();
            _autoLabel.BackColor = p.Card;
            _autoLabel.ForeColor = p.Text;
            _autoSub.BackColor = p.Card;
            _autoSub.ForeColor = p.TextMuted;
            _logTitle.BackColor = p.Bg;
            _logTitle.ForeColor = p.Text;
            _footer.BackColor = p.Bg;
            _footer.ForeColor = p.TextMuted;
            _version.BackColor = p.Bg;
            _version.ForeColor = p.TextMuted;
            _logLink.BackColor = p.Bg;
            _logLink.LinkColor = p.Link;
            _logLink.ActiveLinkColor = p.LinkHover;
            _logLink.VisitedLinkColor = p.Link;
            _logLink.DisabledLinkColor = p.TextMuted;

            _status.BackColor = p.Card;
            _btnStart.BackColor = p.Card;
            _btnRestart.BackColor = p.Card;
            _btnStop.BackColor = p.Card;
            _btnSettings.BackColor = p.Card;
            _btnInstall.BackColor = p.Card;
            _btnFix.BackColor = p.Card;
            _themeBtn.BackColor = p.Card;
            _langBtn.BackColor = p.Card;
            _swAuto.BackColor = p.Card;
            _logCard.BackColor = p.Card;
            _log.BackColor = p.LogBg;

            _themeBtn.IconKind = Theme.IsDark ? IconKind.Sun : IconKind.Moon;
            SetTitleBarColors();
            Invalidate(true);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Palette p = Theme.P;
            Graphics g = e.Graphics;
            g.Clear(p.Bg);

            int w = ClientSize.Width;
            using (Pen rule = new Pen(Gfx.Alpha(p.Hairline, 190), 1F))
            {
                g.DrawLine(rule, 40, 100, w - 40, 100);
                g.DrawLine(rule, 40, 644, w - 40, 644);
            }
        }

        private void SetTitleBarColors()
        {
            if (!IsHandleCreated) return;
            Palette p = Theme.P;
            try
            {
                int dark = Theme.IsDark ? 1 : 0;
                DwmSetWindowAttribute(Handle, DwmaUseImmersiveDarkMode, ref dark, 4);
                DwmSetWindowAttribute(Handle, 19, ref dark, 4);
            }
            catch { }
            try
            {
                int border = ColorRef(p.CardBorder);
                DwmSetWindowAttribute(Handle, DwmaBorderColor, ref border, 4);
                int caption = ColorRef(p.Bg);
                DwmSetWindowAttribute(Handle, DwmaCaptionColor, ref caption, 4);
                int text = ColorRef(p.Text);
                DwmSetWindowAttribute(Handle, DwmaTextColor, ref text, 4);
            }
            catch { }
            try
            {
                int corner = 2;
                DwmSetWindowAttribute(Handle, DwmaWindowCornerPreference, ref corner, 4);
            }
            catch { }
        }

        private static int ColorRef(Color c)
        {
            return c.R | (c.G << 8) | (c.B << 16);
        }

        private void ApplyLanguage()
        {
            Lang lang = Strings.Current;
            Text = Strings.T("app.title");
            _title.Text = Strings.T("app.wordmark");
            _kicker.Text = Strings.T("app.kicker");
            _statusLabel.Text = Strings.T("section.status");
            _controlLabel.Text = Strings.T("section.control");
            _btnStart.Text = Strings.T("btn.start");
            _btnRestart.Text = Strings.T("btn.restart");
            _btnStop.Text = Strings.T("btn.stop");
            _btnSettings.Text = Strings.T("btn.settings");
            _btnInstall.Text = Strings.T("btn.install");
            _btnFix.Text = Strings.T("btn.fix");
            _autoLabel.Text = Strings.T("auto.label");
            _autoSub.Text = Strings.T("auto.sub");
            _logTitle.Text = Strings.T("section.log");
            _logLink.Text = Strings.T("btn.log");
            _logLink.LinkArea = new LinkArea(0, _logLink.Text.Length);
            _footer.Text = Strings.T("footer.hint");
            _version.Text = Strings.F("footer.version", Env.AppVersion);
            _langBtn.Text = lang == Lang.Zh ? "EN" : "中";

            AccessibleName = Text;
            AccessibleDescription = Strings.T("footer.hint");
            _controlCard.AccessibleName = Strings.T("section.control");
            _brand.AccessibleName = Strings.T("app.wordmark");
            _themeBtn.AccessibleName = Strings.T("a11y.theme");
            _langBtn.AccessibleName = Strings.T("a11y.lang");
            _btnStart.AccessibleName = _btnStart.Text;
            _btnRestart.AccessibleName = _btnRestart.Text;
            _btnStop.AccessibleName = _btnStop.Text;
            _btnSettings.AccessibleName = _btnSettings.Text;
            _btnInstall.AccessibleName = _btnInstall.Text;
            _btnFix.AccessibleName = _btnFix.Text;
            _swAuto.AccessibleName = Strings.T("auto.label");
            _logLink.AccessibleName = _logLink.Text;
            if (_log != null)
            {
                _log.AccessibleName = Strings.T("log.title");
                _log.SetLanguage(lang);
            }

            ApplyTooltips();

            _btnSettings.Invalidate();
            _btnInstall.Invalidate();
            _btnFix.Invalidate();
            _title.Invalidate();
            _kicker.Invalidate();
            _statusLabel.Invalidate();
            _controlLabel.Invalidate();
            _autoLabel.Invalidate();
            _autoSub.Invalidate();
            _logTitle.Invalidate();
            _logLink.Invalidate();
            _version.Invalidate();

            if (_info != null && !_busy) Apply(_info);
            else if (_busy)
            {
                if (_busyKey != null) SetStatusPlaceholder(_busyKey);
            }
            else SetCheckingState();
        }

        private void ApplyTooltips()
        {
            _tips.SetToolTip(_btnStart, Strings.T("tip.start"));
            _tips.SetToolTip(_btnRestart, Strings.T("tip.restart"));
            _tips.SetToolTip(_btnStop, Strings.T("tip.stop"));
            _tips.SetToolTip(_btnFix, Strings.T("tip.fix"));
            _tips.SetToolTip(_btnSettings, Strings.T("tip.settings"));
            _tips.SetToolTip(_logLink, Strings.F("tip.log", Env.LogFile));
            _tips.SetToolTip(_btnInstall, Strings.T("tip.install"));
            _tips.SetToolTip(_themeBtn, Strings.T("app.theme.tip"));
            _tips.SetToolTip(_langBtn, Strings.T("app.lang.tip"));
        }

        private void OnThemeClick(object sender, EventArgs e)
        {
            ToggleTheme();
        }

        internal void ToggleTheme()
        {
            Theme.Set(!Theme.IsDark);
            Config.Dark = Theme.IsDark;
            Config.Save();
            ApplyTheme();
            _themeBtn.IconKind = Theme.IsDark ? IconKind.Sun : IconKind.Moon;
            _themeBtn.Invalidate();
        }

        private void OnLanguageClick(object sender, EventArgs e)
        {
            ToggleLanguage();
        }

        internal void ToggleLanguage()
        {
            Strings.Current = Strings.Current == Lang.Zh ? Lang.En : Lang.Zh;
            Config.Language = Strings.Current;
            Config.Save();
            ApplyLanguage();
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == 0x8001)
            {
                ToggleTheme();
                return;
            }
            if (m.Msg == 0x8002)
            {
                ToggleLanguage();
                return;
            }
            base.WndProc(ref m);
        }

        private void OnAutoChanged(object sender, EventArgs e)
        {
            _autoRestart = _swAuto.Checked;
            Config.AutoRestart = _autoRestart;
            Config.Save();
        }

        // ---------- 状态刷新 ----------

        private void SetCheckingState()
        {
            SetStatusPlaceholder("status.checking");
            SetButtonsEnabled(false);
        }

        private void SetStatusPlaceholder(string key)
        {
            _status.Title = Strings.T(key);
            _status.Detail = "";
            _status.Meta = "";
            _status.Chip = "";
            _status.Tone = StatusTone.Muted;
            UpdateStatusAccessibility();
            _status.Invalidate();
        }

        private void UpdateStatusAccessibility()
        {
            _status.AccessibleName = _status.Title;
            string description = _status.Detail ?? "";
            if (_status.Meta != null && _status.Meta.Length > 0)
                description += (description.Length > 0 ? " · " : "") + _status.Meta;
            if (_status.Chip != null && _status.Chip.Length > 0)
                description += (description.Length > 0 ? " · " : "") + _status.Chip;
            _status.AccessibleDescription = description;
        }

        private void SetButtonsEnabled(bool enabled)
        {
            _btnStart.Enabled = enabled;
            _btnRestart.Enabled = enabled;
            _btnStop.Enabled = enabled;
            _btnSettings.Enabled = enabled;
            _btnInstall.Enabled = enabled;
            _btnFix.Enabled = enabled;
            _logLink.Enabled = enabled;
            _swAuto.Enabled = enabled;
        }

        private void SetStatus(string title, string detail, string meta, string chip, StatusTone tone)
        {
            if (_status.Title == title && _status.Detail == detail && _status.Meta == meta &&
                _status.Chip == chip && _status.Tone == tone)
            {
                return;
            }
            _status.Title = title;
            _status.Detail = detail;
            _status.Meta = meta;
            _status.Chip = chip;
            _status.Tone = tone;
            UpdateStatusAccessibility();
            _status.Invalidate();
        }

        private void FocusPrimary()
        {
            if (_closing || !Visible) return;
            if (_btnRestart.Enabled) _btnRestart.Focus();
            else if (_btnStart.Enabled) _btnStart.Focus();
            else if (_btnSettings.Enabled) _btnSettings.Focus();
            else _themeBtn.Focus();
        }

        private void RefreshAsync()
        {
            if (Interlocked.Exchange(ref _scanning, 1) == 1) return;
            ThreadPool.QueueUserWorkItem(delegate
            {
                ShellInfo si = null;
                try { si = ShellManager.Scan(); }
                catch { }
                try
                {
                    BeginInvoke((Action)delegate
                    {
                        try
                        {
                            if (si != null) Apply(si);
                        }
                        finally { Interlocked.Exchange(ref _scanning, 0); }
                    });
                }
                catch
                {
                    Interlocked.Exchange(ref _scanning, 0);
                }
            });
        }

        private void Apply(ShellInfo si)
        {
            _info = si;
            _autoRestart = _swAuto.Checked;
            bool duplicateNow = si.Running && si.Mains > 1;
            if (duplicateNow)
            {
                if (_duplicateSince == DateTime.MinValue) _duplicateSince = DateTime.UtcNow;
            }
            else
            {
                _duplicateSince = DateTime.MinValue;
            }
            bool duplicated = duplicateNow &&
                (DateTime.UtcNow - _duplicateSince).TotalSeconds >= 3;

            string title;
            string detail;
            string chip;
            StatusTone tone;

            if (!si.Available)
            {
                title = Strings.T("status.missing");
                detail = Strings.T("detail.missing");
                tone = StatusTone.Danger;
                chip = Strings.T("chip.missing");
            }
            else if (duplicated)
            {
                title = Strings.T("status.duplicate");
                detail = Strings.F("detail.duplicate", si.Mains, si.MainPid, FormatUptime(si.MainStart));
                tone = StatusTone.Warning;
                chip = Strings.T("chip.fix");
            }
            else if (si.Running)
            {
                title = Strings.T("status.running");
                detail = Strings.F(
                    si.Instances > 1 ? "detail.running.helper" : "detail.running",
                    si.MainPid, FormatUptime(si.MainStart));
                tone = StatusTone.Running;
                chip = Strings.T("chip.live");
            }
            else
            {
                title = Strings.T("status.stopped");
                detail = Strings.T(si.Installed ? "detail.stopped" : "detail.notInstalled");
                tone = StatusTone.Muted;
                chip = Strings.T("chip.stopped");
            }

            string where = si.Installed
                ? Env.InstalledDir
                : (si.ShellPath.Length > 0 ? Path.GetDirectoryName(si.ShellPath) : "");
            string whereShort = Env.Shorten(where);
            string meta = si.Version.Length > 0
                ? Strings.F("meta.version", si.Version, whereShort)
                : whereShort;

            if (!_busy) SetStatus(title, detail, meta, chip, tone);

            _btnStart.Enabled = !_busy && si.Available && !si.Running;
            _btnRestart.Enabled = !_busy && si.Running;
            _btnStop.Enabled = !_busy && si.Running;
            _btnSettings.Enabled = !_busy && si.SettingsAvailable;
            _logLink.Enabled = !_busy;
            _btnInstall.Enabled = !_busy && si.SetupAvailable;
            _btnFix.Enabled = !_busy && duplicated;
            _btnFix.Warning = duplicated;
            _swAuto.Enabled = !_busy;

            bool accentStart = !si.Running;
            if (_btnStart.Accent != accentStart)
            {
                _btnStart.Accent = accentStart;
                _btnStart.Invalidate();
            }
            if (_btnRestart.Accent != si.Running)
            {
                _btnRestart.Accent = si.Running;
                _btnRestart.Invalidate();
            }

            UpdateWatchdog(si);

            if (_focusPending && !_busy)
            {
                _focusPending = false;
                try { BeginInvoke(new Action(FocusPrimary)); }
                catch { }
            }
        }

        private void SetBusy(bool busy, string key)
        {
            _busy = busy;
            _busyKey = busy ? key : null;
            if (busy)
            {
                SetStatusPlaceholder(key);
                SetButtonsEnabled(false);
            }
            else
            {
                RefreshAsync();
            }
        }

        private void Run(string busyKey, Func<string> work)
        {
            if (_busy) return;
            SetBusy(true, busyKey);
            ThreadPool.QueueUserWorkItem(delegate
            {
                string error = null;
                try { error = work(); }
                catch (Exception ex) { error = Strings.F("msg.startFailed", ex.Message); }
                try
                {
                    BeginInvoke((Action)delegate
                    {
                        SetBusy(false, null);
                        if (error != null)
                        {
                            Log.Write(Strings.F("log.error", error));
                            MessageBox.Show(this, error, Strings.T("app.title"),
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    });
                }
                catch { }
            });
        }

        private static string FormatUptime(DateTime start)
        {
            if (start == DateTime.MinValue) return "—";
            return Strings.Duration(DateTime.Now - start);
        }

        // ---------- 守护 ----------

        private void UpdateWatchdog(ShellInfo si)
        {
            if (si.Running)
            {
                if (_lastPid != si.MainPid)
                {
                    if (_lastPid != 0 && !_busy)
                    {
                        Log.Write(Strings.F("log.newInstance", si.MainPid));
                    }
                    _lastPid = si.MainPid;
                    _lastStart = si.MainStart;
                    Attach(si.MainPid);
                }
                return;
            }

            if (_lastPid == 0) return;

            DateTime start = _lastStart;
            int pid = _lastPid;
            int exitCode = _lastExitCode;
            bool hasCode = _hasExitCode;

            _lastPid = 0;
            _lastStart = DateTime.MinValue;
            _lastExitCode = -1;
            _hasExitCode = false;
            Detach();

            TimeSpan uptime = (start == DateTime.MinValue) ? TimeSpan.MaxValue : (DateTime.Now - start);
            bool unexpected;
            if (hasCode) unexpected = exitCode != 0 || uptime.TotalSeconds < 20.0;
            else unexpected = uptime != TimeSpan.MaxValue && uptime.TotalMinutes < 10.0;

            string message = Strings.F("log.exitBase", pid);
            if (hasCode) message += Strings.F("log.exitCode", exitCode);
            if (uptime != TimeSpan.MaxValue) message += Strings.F("log.exitRan", Strings.Duration(uptime));
            Log.Write(message);

            if (_stopping) return;
            if (!unexpected || !_autoRestart) return;

            if (!CanRestartMore())
            {
                Log.Write(Strings.T("log.autoLimit"));
                return;
            }

            Log.Write(Strings.T("log.autoRestart"));
            _retryTimer.Stop();
            _retryTimer.Start();
        }

        private bool CanRestartMore()
        {
            DateTime now = DateTime.Now;
            for (int i = _restarts.Count - 1; i >= 0; i--)
            {
                if ((now - _restarts[i]).TotalMinutes > 10) _restarts.RemoveAt(i);
            }
            return _restarts.Count < 3;
        }

        private void OnRetryTick(object sender, EventArgs e)
        {
            _retryTimer.Stop();
            if (_busy)
            {
                _retryTimer.Start();
                return;
            }
            Run("busy.autoRestart", delegate
            {
                _stopping = false;
                _restarts.Add(DateTime.Now);
                string err = null;
                bool ok = ShellManager.Start(out err);
                return ok ? null : err;
            });
        }

        private void Attach(int pid)
        {
            Detach();
            try
            {
                Process p = Process.GetProcessById(pid);
                p.EnableRaisingEvents = true;
                p.Exited += OnWatchedExited;
                _watched = p;
                _hasExitCode = false;
            }
            catch { }
        }

        private void Detach()
        {
            if (_watched == null) return;
            try { _watched.EnableRaisingEvents = false; }
            catch { }
            try { _watched.Exited -= OnWatchedExited; }
            catch { }
            try { _watched.Dispose(); }
            catch { }
            _watched = null;
        }

        private void OnWatchedExited(object sender, EventArgs e)
        {
            try
            {
                Process p = (Process)sender;
                _lastExitCode = p.ExitCode;
                _hasExitCode = true;
            }
            catch { }
        }

        // ---------- 按钮 ----------

        private void OnStartClick(object sender, EventArgs e)
        {
            if (!_info.Available) return;
            _stopping = false;
            Run("busy.starting", delegate
            {
                string err = null;
                bool ok = ShellManager.Start(out err);
                return ok ? null : err;
            });
        }

        private void OnRestartClick(object sender, EventArgs e)
        {
            Run("busy.restarting", delegate
            {
                _stopping = true;
                string err = null;
                bool ok = ShellManager.Restart(false, out err);
                _stopping = false;
                return ok ? null : err;
            });
        }

        private void OnStopClick(object sender, EventArgs e)
        {
            Run("busy.stopping", delegate
            {
                _stopping = true;
                string err = null;
                bool ok = ShellManager.Stop(25000, false, out err);
                _stopping = false;
                return ok ? null : err;
            });
        }

        private void OnFixClick(object sender, EventArgs e)
        {
            if (MessageBox.Show(this, Strings.T("msg.fixConfirm"), Strings.T("msg.fixTitle"),
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            Run("busy.fixing", delegate
            {
                _stopping = true;
                string err = null;
                bool ok = ShellManager.FixDuplicates(out err);
                _stopping = false;
                return ok ? null : err;
            });
        }

        private void OnSettingsClick(object sender, EventArgs e)
        {
            string exe = Env.FindSettingsExe();
            if (exe == null)
            {
                MessageBox.Show(this, Strings.T("msg.settingsMissing"), Strings.T("app.title"),
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = exe;
                psi.WorkingDirectory = Path.GetDirectoryName(exe);
                psi.UseShellExecute = true;
                Process.Start(psi);
                Log.Write(Strings.T("log.openSettings"));
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, Strings.F("msg.settingsFailed", ex.Message), Strings.T("app.title"),
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void OnInstallClick(object sender, EventArgs e)
        {
            string setup = Env.FindSetup();
            if (setup == null)
            {
                MessageBox.Show(this, Strings.T("msg.setupMissing"), Strings.T("app.title"),
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = setup;
                psi.WorkingDirectory = Path.GetDirectoryName(setup);
                psi.UseShellExecute = true;
                Process.Start(psi);
                Log.Write(Strings.F("log.openSetup", setup));
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, Strings.F("msg.setupFailed", ex.Message), Strings.T("app.title"),
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void OnOpenLog(object sender, EventArgs e)
        {
            try
            {
                Directory.CreateDirectory(Env.DataDir);
                if (!File.Exists(Env.LogFile))
                {
                    File.WriteAllText(Env.LogFile, Strings.T("app.title") + "\r\n", Encoding.UTF8);
                }
                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = Env.LogFile;
                psi.UseShellExecute = true;
                Process.Start(psi);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, Strings.F("msg.logFailed", ex.Message), Strings.T("app.title"),
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LoadRecentLog(int maxLines)
        {
            try
            {
                if (!File.Exists(Env.LogFile)) return;
                string[] lines = File.ReadAllLines(Env.LogFile);
                int start = Math.Max(0, lines.Length - maxLines);
                List<string> recent = new List<string>();
                for (int i = start; i < lines.Length; i++)
                {
                    string line = NormalizeLogLine(lines[i]);
                    if (line.Length == 0) continue;
                    recent.Add(line);
                }
                _log.SetLines(recent);
            }
            catch { }
        }

        // 日志文件带日期，窗口里统一缩短为 HH:mm:ss，时间戳列更整齐
        private static string NormalizeLogLine(string line)
        {
            if (string.IsNullOrEmpty(line)) return "";
            string value = line.TrimEnd();
            if (value.Length >= 19 &&
                value[4] == '-' && value[7] == '-' && value[10] == ' ' &&
                value[13] == ':' && value[16] == ':')
            {
                return value.Substring(11);
            }
            return value;
        }

        private void OnLogLine(string line)
        {
            if (InvokeRequired)
            {
                try { BeginInvoke(new Action<string>(OnLogLine), line); }
                catch { }
                return;
            }
            try
            {
                _log.Append(line);
            }
            catch { }
        }

        // ---------- 单实例激活 ----------

        private void StartActivationThread()
        {
            _activateThread = new Thread(new ThreadStart(delegate
            {
                while (!_closing)
                {
                    try
                    {
                        if (Program.ActivateEvent == null || !Program.ActivateEvent.WaitOne(1000)) continue;
                        if (_closing) return;
                        try { BeginInvoke(new Action(ActivateWindow)); }
                        catch { return; }
                    }
                    catch { return; }
                }
            }));
            _activateThread.IsBackground = true;
            _activateThread.Start();
        }

        private void ActivateWindow()
        {
            if (WindowState == FormWindowState.Minimized) WindowState = FormWindowState.Normal;
            Show();
            Activate();
            BringToFront();
        }

        // ---------- 生命周期 ----------

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                Log.Line -= OnLogLine;
                if (_timer != null)
                {
                    _timer.Stop();
                    _timer.Dispose();
                    _timer = null;
                }
                if (_retryTimer != null)
                {
                    _retryTimer.Stop();
                    _retryTimer.Dispose();
                    _retryTimer = null;
                }
                if (_tips != null)
                {
                    _tips.Dispose();
                    _tips = null;
                }
            }
            base.Dispose(disposing);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            SetTitleBarColors();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            RefreshAsync();
            if (_btnStart.Enabled) _btnStart.Focus();
            else if (_btnRestart.Enabled) _btnRestart.Focus();
            else if (_btnSettings.Enabled) _btnSettings.Focus();
            else _themeBtn.Focus();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (_busy && e.CloseReason == CloseReason.UserClosing)
            {
                string question = Strings.Current == Lang.Zh
                    ? "正在执行操作，仍要关闭启动器吗？\r\n（已经启动的 WacOS 不会受影响）"
                    : "An operation is running. Close the launcher anyway?\r\n(WacOS itself is not affected)";
                if (MessageBox.Show(this, question, Strings.T("app.title"),
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    e.Cancel = true;
                    return;
                }
            }

            _closing = true;
            if (Program.ActivateEvent != null) Program.ActivateEvent.Set();
            _timer.Stop();
            _retryTimer.Stop();
            Log.Line -= OnLogLine;
            Detach();
            Log.Write(Strings.T("log.appClose"));
            base.OnFormClosing(e);
        }
    }
}
