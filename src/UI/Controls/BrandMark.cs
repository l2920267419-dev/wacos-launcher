using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace WacOSLauncher
{
    internal sealed class BrandMark : Control
    {
        private GraphicsPath _outerPath;
        private GraphicsPath _markPath;
        private int _pathWidth;
        private int _pathHeight;
        private Image _logo;

        public BrandMark()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Theme.P.Bg;
            TabStop = false;
            AccessibleRole = AccessibleRole.Graphic;
            AccessibleName = "WacOS Launcher mark";
            try
            {
                using (Stream stream = typeof(BrandMark).Assembly.GetManifestResourceStream("WacOSLogoMark.png"))
                {
                    if (stream != null) _logo = Image.FromStream(stream);
                }
            }
            catch
            {
                _logo = null;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Palette p = Theme.P;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using (SolidBrush tile = new SolidBrush(p.Text))
            {
                g.FillPath(tile, GetOuterPath(rect));
            }

            if (_logo != null)
            {
                float logoSize = Width * 0.74F;
                float logoX = (Width - logoSize) / 2F;
                float logoY = (Height - logoSize) / 2F;
                g.InterpolationMode = InterpolationMode.NearestNeighbor;
                g.PixelOffsetMode = PixelOffsetMode.Half;
                g.DrawImage(_logo, logoX, logoY, logoSize, logoSize);
                return;
            }

            using (Pen letter = new Pen(p.Bg, Math.Max(2.2F, Width * 0.065F)))
            {
                letter.StartCap = LineCap.Round;
                letter.EndCap = LineCap.Round;
                letter.LineJoin = LineJoin.Round;
                g.DrawPath(letter, GetMarkPath(rect));
            }
        }

        private GraphicsPath GetOuterPath(Rectangle rect)
        {
            if (_outerPath == null || _pathWidth != rect.Width || _pathHeight != rect.Height)
            {
                if (_outerPath != null) _outerPath.Dispose();
                if (_markPath != null) _markPath.Dispose();
                _outerPath = Gfx.Round(rect, 12);
                _markPath = BuildMarkPath(rect);
                _pathWidth = rect.Width;
                _pathHeight = rect.Height;
            }
            return _outerPath;
        }

        private GraphicsPath GetMarkPath(Rectangle rect)
        {
            if (_markPath == null) GetOuterPath(rect);
            return _markPath;
        }

        private static GraphicsPath BuildMarkPath(Rectangle rect)
        {
            float x = rect.X;
            float y = rect.Y;
            float w = rect.Width;
            float h = rect.Height;
            PointF[] points = new PointF[]
            {
                new PointF(x + w * 0.24F, y + h * 0.28F),
                new PointF(x + w * 0.36F, y + h * 0.72F),
                new PointF(x + w * 0.50F, y + h * 0.46F),
                new PointF(x + w * 0.64F, y + h * 0.72F),
                new PointF(x + w * 0.76F, y + h * 0.28F)
            };
            GraphicsPath path = new GraphicsPath();
            path.AddLines(points);
            return path;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (_outerPath != null) _outerPath.Dispose();
                if (_markPath != null) _markPath.Dispose();
                if (_logo != null) _logo.Dispose();
            }
            base.Dispose(disposing);
        }
    }

}
