using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace WacOSLauncher
{
    internal sealed class CardPanel : Panel
    {
        public int Radius = 12;
        public bool Borderless;
        private GraphicsPath _path;
        private int _pathWidth;
        private int _pathHeight;
        private int _pathRadius;

        public CardPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Theme.P.Card;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Palette p = Theme.P;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            GraphicsPath path = GetPath(rect);
            using (SolidBrush brush = new SolidBrush(p.Card))
            {
                g.FillPath(brush, path);
            }
            if (!Borderless)
            {
                using (Pen pen = new Pen(p.CardBorder))
                {
                    g.DrawPath(pen, path);
                }
            }
        }

        private GraphicsPath GetPath(Rectangle rect)
        {
            if (_path == null || _pathWidth != rect.Width ||
                _pathHeight != rect.Height || _pathRadius != Radius)
            {
                if (_path != null) _path.Dispose();
                _path = Gfx.Round(rect, Radius);
                _pathWidth = rect.Width;
                _pathHeight = rect.Height;
                _pathRadius = Radius;
            }
            return _path;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _path != null) _path.Dispose();
            base.Dispose(disposing);
        }
    }

}
