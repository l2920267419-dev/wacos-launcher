using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace WacOSLauncher
{
    internal sealed class StatusCard : Control
    {
        private readonly Font _titleFont = new Font("Segoe UI", 22F, FontStyle.Bold);
        private readonly Font _detailFont = new Font("Segoe UI", 10.5F);
        private readonly Font _metaFont = new Font("Cascadia Mono", 9F);
        private readonly Font _chipFont = new Font("Segoe UI", 9F, FontStyle.Bold);

        public string Title = "";
        public string Detail = "";
        public string Meta = "";
        public string Chip = "";
        public StatusTone Tone = StatusTone.Muted;

        private string _measuredChip;
        private int _measuredChipWidth;
        private GraphicsPath _cardPath;
        private int _cardPathWidth;
        private int _cardPathHeight;

        public StatusCard()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Theme.P.Card;
            AccessibleRole = AccessibleRole.Grouping;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Palette p = Theme.P;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            GraphicsPath path = GetCardPath(rect);
            using (SolidBrush brush = new SolidBrush(p.Card))
            {
                g.FillPath(brush, path);
            }
            using (Pen pen = new Pen(p.CardBorder, Tone == StatusTone.Warning ? 1.6F : 1F))
            {
                g.DrawPath(pen, path);
            }

            Color ink = Tone == StatusTone.Muted ? p.TextMuted : p.Text;
            Color titleColor = Tone == StatusTone.Muted ? p.TextSecondary : p.Text;
            int splitX = Width - 176;

            using (Pen divider = new Pen(Gfx.Alpha(p.Text, 28), 1F))
            {
                g.DrawLine(divider, splitX, 24, splitX, Height - 24);
            }

            int centerX = Width - 88;
            int centerY = Height / 2 + 4;
            if (Tone == StatusTone.Running)
            {
                using (Pen halo = new Pen(Gfx.Alpha(ink, 70), 1.4F))
                {
                    g.DrawEllipse(halo, centerX - 30, centerY - 30, 60, 60);
                }
                using (Pen orbit = new Pen(Gfx.Alpha(ink, 120), 1F))
                {
                    g.DrawEllipse(orbit, centerX - 23, centerY - 23, 46, 46);
                }
                using (SolidBrush dot = new SolidBrush(ink))
                {
                    g.FillEllipse(dot, centerX - 6, centerY - 6, 12, 12);
                    g.FillEllipse(dot, centerX + 20, centerY - 23, 4, 4);
                }
            }
            else if (Tone == StatusTone.Warning)
            {
                using (Pen halo = new Pen(Gfx.Alpha(ink, 70), 1.4F))
                {
                    g.DrawEllipse(halo, centerX - 30, centerY - 30, 60, 60);
                }
                using (Pen ring = new Pen(ink, 2F))
                {
                    g.DrawEllipse(ring, centerX - 18, centerY - 18, 36, 36);
                }
                using (SolidBrush mark = new SolidBrush(ink))
                {
                    g.FillRectangle(mark, centerX - 1, centerY - 9, 2, 10);
                    g.FillEllipse(mark, centerX - 2, centerY + 5, 4, 4);
                }
            }
            else if (Tone == StatusTone.Danger)
            {
                using (Pen halo = new Pen(Gfx.Alpha(ink, 70), 1.4F))
                {
                    g.DrawEllipse(halo, centerX - 30, centerY - 30, 60, 60);
                }
                using (Pen ring = new Pen(ink, 2F))
                {
                    g.DrawEllipse(ring, centerX - 18, centerY - 18, 36, 36);
                }
                using (Pen slash = new Pen(ink, 2.6F))
                {
                    g.DrawLine(slash, centerX - 10, centerY + 10, centerX + 10, centerY - 10);
                }
            }
            else
            {
                using (Pen halo = new Pen(Gfx.Alpha(ink, 55), 1.2F))
                {
                    g.DrawEllipse(halo, centerX - 28, centerY - 28, 56, 56);
                }
                using (Pen orbit = new Pen(Gfx.Alpha(ink, 110), 1F))
                {
                    g.DrawEllipse(orbit, centerX - 18, centerY - 18, 36, 36);
                }
                using (SolidBrush dot = new SolidBrush(ink))
                {
                    g.FillEllipse(dot, centerX - 5, centerY - 5, 10, 10);
                }
            }

            int chipWidth = 0;
            int chipX = 0;
            if (Chip.Length > 0)
            {
                if (_measuredChip != Chip)
                {
                    Size chipSize = TextRenderer.MeasureText(g, Chip, _chipFont, new Size(1000, 100), TextFormatFlags.NoPadding);
                    _measuredChip = Chip;
                    _measuredChipWidth = chipSize.Width + 24;
                }
                chipWidth = _measuredChipWidth;
                chipX = Width - 26 - chipWidth;
                Rectangle chipRect = new Rectangle(chipX, 20, chipWidth, 26);
                using (GraphicsPath chipPath = Gfx.Round(chipRect, 13))
                {
                    using (SolidBrush chipBg = new SolidBrush(p.Text))
                    {
                        g.FillPath(chipBg, chipPath);
                    }
                }
                Rectangle chipText = new Rectangle(chipX, 20, chipWidth, 26);
                TextRenderer.DrawText(g, Chip, _chipFont, chipText, p.Card,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                    TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
            }

            int titleRight = splitX - 14;
            Rectangle titleRect = new Rectangle(34, 30, titleRight - 34, 36);
            TextRenderer.DrawText(g, Title, _titleFont, titleRect, titleColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);

            Rectangle detailRect = new Rectangle(34, 78, titleRight - 34, 20);
            TextRenderer.DrawText(g, Detail, _detailFont, detailRect, p.TextSecondary,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);

            Rectangle metaRect = new Rectangle(34, 108, titleRight - 34, 18);
            using (Pen metaRule = new Pen(Gfx.Alpha(p.Text, 22), 1F))
            {
                g.DrawLine(metaRule, 34, 101, titleRight, 101);
            }
            TextRenderer.DrawText(g, Meta, _metaFont, metaRect, p.TextMuted,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
        }

        private GraphicsPath GetCardPath(Rectangle rect)
        {
            if (_cardPath == null || _cardPathWidth != rect.Width || _cardPathHeight != rect.Height)
            {
                if (_cardPath != null) _cardPath.Dispose();
                _cardPath = Gfx.Round(rect, 18);
                _cardPathWidth = rect.Width;
                _cardPathHeight = rect.Height;
            }
            return _cardPath;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _titleFont.Dispose();
                _detailFont.Dispose();
                _metaFont.Dispose();
                _chipFont.Dispose();
                if (_cardPath != null) _cardPath.Dispose();
            }
            base.Dispose(disposing);
        }
    }

}
