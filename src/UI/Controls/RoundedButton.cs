using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace WacOSLauncher
{
    internal sealed class RoundedButton : Control
    {
        private bool _hover;
        private bool _down;
        private IconKind _iconKind = IconKind.None;
        private float _iconSize = 12F;
        private float _iconGap = 8F;
        private GraphicsPath _roundPath;
        private int _roundWidth;
        private int _roundHeight;
        private int _roundRadius;
        private bool _metricsReady;
        private string _measuredText;
        private Font _measuredFont;
        private int _measuredTextWidth;

        public bool Accent { get; set; }
        public bool Warning { get; set; }
        public bool Borderless { get; set; }

        public string DebugState
        {
            get
            {
                return "enabled=" + Enabled + " accent=" + Accent + " warning=" + Warning +
                       " hover=" + _hover + " down=" + _down + " focus=" + Focused;
            }
        }

        private int _radius = 12;
        public int Radius
        {
            get { return _radius; }
            set
            {
                if (_radius == value) return;
                _radius = value;
                DisposeRoundPath();
                Invalidate();
            }
        }

        public IconKind IconKind
        {
            get { return _iconKind; }
            set
            {
                if (_iconKind == value) return;
                _iconKind = value;
                Invalidate();
            }
        }

        public float IconSize
        {
            get { return _iconSize; }
            set
            {
                if (Math.Abs(_iconSize - value) < 0.01F) return;
                _iconSize = value;
                Invalidate();
            }
        }

        public float IconGap
        {
            get { return _iconGap; }
            set
            {
                if (Math.Abs(_iconGap - value) < 0.01F) return;
                _iconGap = value;
                Invalidate();
            }
        }

        public RoundedButton()
        {
            Radius = 12;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.Selectable, true);
            // Control 默认会在 OnMouseUp 之后再次触发 Click；这里统一由 RoundedButton
            // 自己触发，避免一次单击被切换两次（主题/语言表现为“点了没反应”）。
            SetStyle(ControlStyles.StandardClick | ControlStyles.StandardDoubleClick, false);
            TabStop = true;
            AccessibleRole = AccessibleRole.PushButton;
            Cursor = Cursors.Hand;
            Font = new Font("Segoe UI", 10.5F);
            BackColor = Theme.P.Card;
        }

        protected override AccessibleObject CreateAccessibilityInstance()
        {
            return new RoundedButtonAccessibleObject(this);
        }

        private sealed class RoundedButtonAccessibleObject : Control.ControlAccessibleObject
        {
            internal RoundedButtonAccessibleObject(RoundedButton owner) : base(owner) { }

            public override string Name
            {
                get
                {
                    string name = Owner.AccessibleName;
                    return string.IsNullOrEmpty(name) ? Owner.Text : name;
                }
                set { Owner.AccessibleName = value; }
            }

            public override AccessibleRole Role
            {
                get { return AccessibleRole.PushButton; }
            }
        }

        private void EnsureMetrics(Graphics g)
        {
            if (_metricsReady && _measuredText == Text && ReferenceEquals(_measuredFont, Font)) return;

            TextFormatFlags flags = TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine |
                                    TextFormatFlags.NoPadding;
            if (!string.IsNullOrEmpty(Text))
            {
                Size textSize = TextRenderer.MeasureText(g, Text, Font,
                    new Size(1000, 1000), flags);
                _measuredTextWidth = textSize.Width;
            }
            else
            {
                _measuredTextWidth = 0;
            }

            _measuredText = Text;
            _measuredFont = Font;
            _metricsReady = true;
        }

        private GraphicsPath GetRoundPath(Rectangle rect)
        {
            if (_roundPath == null || _roundWidth != rect.Width ||
                _roundHeight != rect.Height || _roundRadius != Radius)
            {
                DisposeRoundPath();
                _roundPath = Gfx.Round(rect, Radius);
                _roundWidth = rect.Width;
                _roundHeight = rect.Height;
                _roundRadius = Radius;
            }
            return _roundPath;
        }

        private void DisposeRoundPath()
        {
            if (_roundPath != null)
            {
                _roundPath.Dispose();
                _roundPath = null;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Palette p = Theme.P;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            Color fill;
            Color border;
            Color text;
            bool inverted = false;

            if (!Enabled)
            {
                fill = p.ButtonDisabled;
                border = p.CardBorder;
                text = p.TextMuted;
            }
            else if (Accent)
            {
                fill = _down ? p.AccentDown : (_hover ? p.AccentHover : p.Accent);
                border = fill;
                text = p.AccentText;
            }
            else if (Warning)
            {
                inverted = _hover || _down;
                fill = inverted ? p.Text : p.Card;
                border = p.Text;
                text = inverted ? p.Card : p.Text;
            }
            else
            {
                inverted = _hover || _down;
                fill = inverted ? p.Text : p.Button;
                border = inverted ? p.Text : p.ButtonBorder;
                text = inverted ? p.Card : p.Text;
            }

            GraphicsPath path = GetRoundPath(rect);
            using (SolidBrush brush = new SolidBrush(fill))
            {
                g.FillPath(brush, path);
            }

            if (!Borderless || !Enabled)
            {
                float borderWidth = Warning && Enabled ? 1.6F : 1F;
                using (Pen pen = new Pen(border, borderWidth))
                {
                    g.DrawPath(pen, path);
                }
            }

            if (Focused && Enabled)
            {
                Color ring = Accent ? p.AccentText : (inverted ? p.Card : p.Text);
                using (Pen pen = new Pen(ring, 2F))
                {
                    Rectangle focusRect = new Rectangle(rect.X + 2, rect.Y + 2, rect.Width - 4, rect.Height - 4);
                    using (GraphicsPath focusPath = Gfx.Round(focusRect, Math.Max(2, Radius - 2)))
                    {
                        g.DrawPath(pen, focusPath);
                    }
                }
            }

            DrawContent(g, rect, text);
        }

        private void DrawContent(Graphics g, Rectangle rect, Color color)
        {
            TextFormatFlags flags = TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine;
            EnsureMetrics(g);

            bool hasIcon = IconKind != IconKind.None;
            bool hasText = !string.IsNullOrEmpty(Text);
            int iconPx = hasIcon ? (int)Math.Round(IconSize) : 0;
            int gap = hasIcon && hasText ? (int)Math.Round(IconGap) : 0;
            int total = iconPx + gap + _measuredTextWidth;
            int x = rect.X + (rect.Width - total) / 2;

            if (hasIcon)
            {
                float iconStroke = Math.Max(1.4F, iconPx * 0.10F);
                RectangleF iconRect = new RectangleF(
                    x,
                    rect.Y + (rect.Height - iconPx) / 2F,
                    iconPx,
                    iconPx);
                VectorIcons.Draw(g, IconKind, iconRect, color, iconStroke);
                x += iconPx + gap;
            }

            if (hasText)
            {
                Rectangle textRect = new Rectangle(x, rect.Y, rect.Right - x, rect.Height);
                TextRenderer.DrawText(g, Text, Font, textRect, color,
                    flags | TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            }
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            _hover = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _hover = false;
            _down = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && Enabled)
            {
                _down = true;
                Invalidate();
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            bool pressed = _down;
            _down = false;
            Invalidate();
            if (pressed && Enabled && ClientRectangle.Contains(e.Location))
            {
                base.OnClick(EventArgs.Empty);
            }
            base.OnMouseUp(e);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (Enabled && (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter))
            {
                _down = true;
                Invalidate();
                e.Handled = true;
                return;
            }
            base.OnKeyDown(e);
        }

        protected override void OnKeyUp(KeyEventArgs e)
        {
            if (_down && (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter))
            {
                _down = false;
                Invalidate();
                base.OnClick(EventArgs.Empty);
                e.Handled = true;
                return;
            }
            base.OnKeyUp(e);
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            _hover = false;
            _down = false;
            Invalidate();
            base.OnEnabledChanged(e);
        }

        protected override void OnGotFocus(EventArgs e)
        {
            Invalidate();
            base.OnGotFocus(e);
        }

        protected override void OnLostFocus(EventArgs e)
        {
            Invalidate();
            base.OnLostFocus(e);
        }

        protected override void OnTextChanged(EventArgs e)
        {
            _metricsReady = false;
            Invalidate();
            base.OnTextChanged(e);
        }

        protected override void OnFontChanged(EventArgs e)
        {
            _metricsReady = false;
            Invalidate();
            base.OnFontChanged(e);
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            DisposeRoundPath();
            base.OnSizeChanged(e);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                DisposeRoundPath();
            }
            base.Dispose(disposing);
        }
    }

}
