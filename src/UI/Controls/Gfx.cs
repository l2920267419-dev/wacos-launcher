using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace WacOSLauncher
{
    internal enum StatusTone
    {
        Running,
        Warning,
        Danger,
        Muted
    }

    internal static class Gfx
    {
        public static GraphicsPath Round(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = radius * 2;
            if (d > rect.Width) d = rect.Width;
            if (d > rect.Height) d = rect.Height;
            if (d < 2) d = 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static Color Alpha(Color c, int alpha)
        {
            if (alpha < 0) alpha = 0;
            if (alpha > 255) alpha = 255;
            return Color.FromArgb(alpha, c.R, c.G, c.B);
        }
    }

    internal enum IconKind
    {
        None,
        Play,
        Refresh,
        Power,
        Sliders,
        Download,
        Duplicates,
        Sun,
        Moon
    }

    // 自绘线性图标：统一 16px 网格、圆头线帽、1.6–1.8px 描边，替代字体图标
    internal static class VectorIcons
    {
        public static void Draw(Graphics g, IconKind kind, RectangleF box, Color color, float stroke)
        {
            if (kind == IconKind.None) return;
            float x = box.X;
            float y = box.Y;
            float s = Math.Min(box.Width, box.Height);

            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (Pen pen = new Pen(color, stroke))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                pen.LineJoin = LineJoin.Round;
                using (SolidBrush brush = new SolidBrush(color))
                {
                    switch (kind)
                    {
                        case IconKind.Play:
                            DrawPlay(g, pen, x, y, s);
                            break;
                        case IconKind.Refresh:
                            DrawRefresh(g, pen, brush, x, y, s);
                            break;
                        case IconKind.Power:
                            DrawPower(g, pen, x, y, s);
                            break;
                        case IconKind.Sliders:
                            DrawSliders(g, pen, brush, x, y, s);
                            break;
                        case IconKind.Download:
                            DrawDownload(g, pen, x, y, s);
                            break;
                        case IconKind.Duplicates:
                            DrawDuplicates(g, pen, x, y, s);
                            break;
                        case IconKind.Sun:
                            DrawSun(g, pen, x, y, s);
                            break;
                        case IconKind.Moon:
                            DrawMoon(g, brush, x, y, s);
                            break;
                    }
                }
            }
        }

        private static void DrawPlay(Graphics g, Pen pen, float x, float y, float s)
        {
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddPolygon(new PointF[]
                {
                    new PointF(x + s * 0.24F, y + s * 0.17F),
                    new PointF(x + s * 0.24F, y + s * 0.83F),
                    new PointF(x + s * 0.80F, y + s * 0.50F)
                });
                g.DrawPath(pen, path);
            }
        }

        private static void DrawRefresh(Graphics g, Pen pen, SolidBrush brush, float x, float y, float s)
        {
            float cx = x + s * 0.5F;
            float cy = y + s * 0.5F;
            float r = s * 0.37F;
            g.DrawArc(pen, cx - r, cy - r, r * 2F, r * 2F, 30F, 300F);
            DrawArrowhead(g, brush, cx, cy, r, 330F, s * 0.28F);
        }

        private static void DrawArrowhead(Graphics g, SolidBrush brush, float cx, float cy, float r, float angle, float length)
        {
            float rad = angle * (float)Math.PI / 180F;
            PointF anchor = new PointF(cx + r * (float)Math.Cos(rad), cy + r * (float)Math.Sin(rad));
            float tangent = (angle + 90F) * (float)Math.PI / 180F;
            PointF dir = new PointF((float)Math.Cos(tangent), (float)Math.Sin(tangent));
            PointF tip = new PointF(anchor.X + dir.X * length, anchor.Y + dir.Y * length);
            PointF perp = new PointF(-dir.Y, dir.X);
            PointF side1 = new PointF(anchor.X + perp.X * length * 0.62F, anchor.Y + perp.Y * length * 0.62F);
            PointF side2 = new PointF(anchor.X - perp.X * length * 0.62F, anchor.Y - perp.Y * length * 0.62F);
            g.FillPolygon(brush, new PointF[] { tip, side1, side2 });
        }

        private static void DrawPower(Graphics g, Pen pen, float x, float y, float s)
        {
            float cx = x + s * 0.5F;
            float cy = y + s * 0.55F;
            float r = s * 0.37F;
            g.DrawArc(pen, cx - r, cy - r, r * 2F, r * 2F, 300F, 300F);
            g.DrawLine(pen, cx, y + s * 0.06F, cx, cy - s * 0.08F);
        }

        private static void DrawSliders(Graphics g, Pen pen, SolidBrush brush, float x, float y, float s)
        {
            float left = x + s * 0.14F;
            float right = x + s * 0.86F;
            float[] ys = { y + s * 0.22F, y + s * 0.50F, y + s * 0.78F };
            float[] knobs = { x + s * 0.38F, x + s * 0.64F, x + s * 0.36F };
            float kr = s * 0.085F;
            for (int i = 0; i < 3; i++)
            {
                g.DrawLine(pen, left, ys[i], right, ys[i]);
                g.FillEllipse(brush, knobs[i] - kr, ys[i] - kr, kr * 2F, kr * 2F);
            }
        }

        private static void DrawDownload(Graphics g, Pen pen, float x, float y, float s)
        {
            float cx = x + s * 0.5F;
            g.DrawLine(pen, cx, y + s * 0.08F, cx, y + s * 0.62F);
            g.DrawLine(pen, x + s * 0.32F, y + s * 0.44F, cx, y + s * 0.62F);
            g.DrawLine(pen, x + s * 0.68F, y + s * 0.44F, cx, y + s * 0.62F);
            g.DrawLine(pen, x + s * 0.14F, y + s * 0.86F, x + s * 0.86F, y + s * 0.86F);
        }

        private static void DrawDuplicates(Graphics g, Pen pen, float x, float y, float s)
        {
            Rectangle back = new Rectangle(
                (int)Math.Round(x + s * 0.06F),
                (int)Math.Round(y + s * 0.08F),
                (int)Math.Round(s * 0.56F),
                (int)Math.Round(s * 0.56F));
            Rectangle front = new Rectangle(
                (int)Math.Round(x + s * 0.38F),
                (int)Math.Round(y + s * 0.36F),
                (int)Math.Round(s * 0.56F),
                (int)Math.Round(s * 0.56F));
            using (GraphicsPath backPath = Gfx.Round(back, 2))
            using (GraphicsPath frontPath = Gfx.Round(front, 2))
            {
                g.DrawPath(pen, backPath);
                g.DrawPath(pen, frontPath);
            }
        }

        private static void DrawSun(Graphics g, Pen pen, float x, float y, float s)
        {
            float cx = x + s * 0.5F;
            float cy = y + s * 0.5F;
            float r = s * 0.17F;
            g.DrawEllipse(pen, cx - r, cy - r, r * 2F, r * 2F);
            for (int i = 0; i < 8; i++)
            {
                float angle = i * 45F * (float)Math.PI / 180F;
                float cos = (float)Math.Cos(angle);
                float sin = (float)Math.Sin(angle);
                g.DrawLine(pen,
                    cx + cos * s * 0.28F, cy + sin * s * 0.28F,
                    cx + cos * s * 0.46F, cy + sin * s * 0.46F);
            }
        }

        private static void DrawMoon(Graphics g, SolidBrush brush, float x, float y, float s)
        {
            float cx = x + s * 0.50F;
            float cy = y + s * 0.50F;
            float r = s * 0.38F;
            using (GraphicsPath outer = new GraphicsPath())
            using (GraphicsPath inner = new GraphicsPath())
            {
                outer.AddEllipse(cx - r, cy - r, r * 2F, r * 2F);
                inner.AddEllipse(cx - r * 0.52F, cy - r * 1.00F, r * 2F, r * 2F);
                using (Region region = new Region(outer))
                {
                    region.Exclude(inner);
                    g.FillRegion(brush, region);
                }
            }
            g.FillEllipse(brush, x + s * 0.80F, y + s * 0.12F, s * 0.09F, s * 0.09F);
        }
    }

}
