using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace WacOSLauncher
{
    internal sealed class LogView : Control
    {
        private const int LineHeight = 16;
        private const int PadX = 14;
        private const int PadY = 8;
        private readonly Font _font = new Font("Cascadia Mono", 9F);
        private readonly List<string> _lines = new List<string>();
        private readonly List<string> _display = new List<string>();
        private Lang _lang = Strings.Current;
        private int _scroll;
        private int _stampWidth;
        private GraphicsPath _cardPath;
        private int _cardPathWidth;
        private int _cardPathHeight;

        public LogView()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Theme.P.LogBg;
            TabStop = false;
            AccessibleRole = AccessibleRole.Grouping;
        }

        public void SetLines(IEnumerable<string> lines)
        {
            _lines.Clear();
            if (lines != null)
            {
                foreach (string line in lines)
                {
                    if (line != null && line.Length > 0) _lines.Add(line);
                }
            }
            if (_lines.Count > 200) _lines.RemoveRange(0, _lines.Count - 200);
            RebuildDisplay();
            _scroll = 0;
            Invalidate();
        }

        public void Append(string line)
        {
            if (line == null) return;
            _lines.Add(line);
            _display.Add(LogText.LocalizeLine(line, _lang));
            if (_lines.Count > 200)
            {
                _lines.RemoveAt(0);
                _display.RemoveAt(0);
            }
            _scroll = 0;
            Invalidate();
        }

        public void SetLanguage(Lang lang)
        {
            if (_lang == lang) return;
            _lang = lang;
            RebuildDisplay();
            Invalidate();
        }

        private void RebuildDisplay()
        {
            _display.Clear();
            for (int i = 0; i < _lines.Count; i++)
            {
                _display.Add(LogText.LocalizeLine(_lines[i], _lang));
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Palette p = Theme.P;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            GraphicsPath path = GetCardPath(rect);
            using (SolidBrush brush = new SolidBrush(p.LogBg))
            {
                g.FillPath(brush, path);
            }
            using (Pen pen = new Pen(p.CardBorder))
            {
                g.DrawPath(pen, path);
            }

            int visible = Math.Max(1, (Height - PadY * 2) / LineHeight);
            int total = _lines.Count;
            int maxScroll = Math.Max(0, total - visible);
            if (_scroll > maxScroll) _scroll = maxScroll;
            int end = total - _scroll;
            int start = Math.Max(0, end - visible);
            int textWidth = Width - PadX * 2 - 8;

            for (int i = start; i < end; i++)
            {
                int y = PadY + (i - start) * LineHeight;
                Rectangle lineRect = new Rectangle(PadX, y, textWidth, LineHeight);
                DrawLogLine(g, _display[i], lineRect, p);
            }

            if (total > visible)
            {
                int trackHeight = Height - PadY * 2;
                int thumbHeight = Math.Max(18, trackHeight * visible / total);
                int range = trackHeight - thumbHeight;
                int thumbY = PadY + (maxScroll == 0 ? 0 : range * (maxScroll - _scroll) / maxScroll);
                Rectangle thumb = new Rectangle(Width - 9, thumbY, 3, thumbHeight);
                using (GraphicsPath thumbPath = Gfx.Round(thumb, 1))
                using (SolidBrush thumbBrush = new SolidBrush(Gfx.Alpha(p.LogText, 110)))
                {
                    g.FillPath(thumbBrush, thumbPath);
                }
            }
        }

        private void DrawLogLine(Graphics g, string line, Rectangle rect, Palette p)
        {
            TextFormatFlags flags = TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                                    TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix |
                                    TextFormatFlags.SingleLine;
            int split = line == null ? -1 : line.IndexOf("  ", StringComparison.Ordinal);
            if (split <= 0 || split + 2 >= line.Length)
            {
                TextRenderer.DrawText(g, line ?? "", _font, rect, p.LogText, flags);
                return;
            }

            string stamp = line.Substring(0, split);
            string message = line.Substring(split + 2);
            if (stamp.Length > 8)
            {
                TextRenderer.DrawText(g, line, _font, rect, p.LogText, flags);
                return;
            }

            int stampWidth = StampWidth(g);
            if (stampWidth >= rect.Width - 8)
            {
                TextRenderer.DrawText(g, line, _font, rect, p.LogText, flags);
                return;
            }

            Rectangle stampRect = new Rectangle(rect.X, rect.Y, stampWidth, rect.Height);
            TextRenderer.DrawText(g, stamp + "  ", _font, stampRect, Gfx.Alpha(p.LogText, 152),
                flags | TextFormatFlags.NoPadding);

            int dividerX = rect.X + stampWidth - 4;
            using (Pen divider = new Pen(Gfx.Alpha(p.LogText, 72), 1F))
            {
                g.DrawLine(divider, dividerX, rect.Y + 2, dividerX, rect.Bottom - 2);
            }

            int messageX = rect.X + stampWidth + 3;
            Rectangle messageRect = new Rectangle(messageX, rect.Y, rect.Right - messageX, rect.Height);
            TextRenderer.DrawText(g, message, _font, messageRect, p.LogText, flags);
        }

        private int StampWidth(Graphics g)
        {
            if (_stampWidth <= 0)
            {
                _stampWidth = TextRenderer.MeasureText(g, "00:00:00  ", _font,
                    new Size(1000, 1000),
                    TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine).Width;
            }
            return _stampWidth;
        }

        private GraphicsPath GetCardPath(Rectangle rect)
        {
            if (_cardPath == null || _cardPathWidth != rect.Width || _cardPathHeight != rect.Height)
            {
                if (_cardPath != null) _cardPath.Dispose();
                _cardPath = Gfx.Round(rect, 12);
                _cardPathWidth = rect.Width;
                _cardPathHeight = rect.Height;
            }
            return _cardPath;
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            Focus();
            base.OnMouseDown(e);
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            int visible = Math.Max(1, (Height - PadY * 2) / LineHeight);
            int maxScroll = Math.Max(0, _lines.Count - visible);
            _scroll += e.Delta > 0 ? 3 : -3;
            if (_scroll < 0) _scroll = 0;
            if (_scroll > maxScroll) _scroll = maxScroll;
            Invalidate();
            base.OnMouseWheel(e);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _font.Dispose();
                if (_cardPath != null) _cardPath.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
