using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace WacOSLauncher
{
    internal sealed class SwitchControl : Control
    {
        private bool _checked;
        private bool _hover;

        public event EventHandler CheckedChanged;

        public bool Checked
        {
            get { return _checked; }
            set
            {
                if (_checked == value) return;
                _checked = value;
                Invalidate();
                EventHandler handler = CheckedChanged;
                if (handler != null) handler(this, EventArgs.Empty);
            }
        }

        public SwitchControl()
        {
            Size = new Size(46, 26);
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            TabStop = true;
            AccessibleRole = AccessibleRole.CheckButton;
            Cursor = Cursors.Hand;
            BackColor = Theme.P.Card;
        }

        protected override AccessibleObject CreateAccessibilityInstance()
        {
            return new SwitchAccessibleObject(this);
        }

        private sealed class SwitchAccessibleObject : Control.ControlAccessibleObject
        {
            internal SwitchAccessibleObject(SwitchControl owner) : base(owner) { }

            public override string Name
            {
                get
                {
                    string name = Owner.AccessibleName;
                    return string.IsNullOrEmpty(name) ? "Auto-restart" : name;
                }
                set { Owner.AccessibleName = value; }
            }

            public override AccessibleRole Role
            {
                get { return AccessibleRole.CheckButton; }
            }

            public override AccessibleStates State
            {
                get
                {
                    AccessibleStates state = base.State;
                    if (((SwitchControl)Owner).Checked) state |= AccessibleStates.Checked;
                    return state;
                }
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Palette p = Theme.P;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int trackY = (Height - 22) / 2;
            Rectangle track = new Rectangle(1, trackY, 44, 22);
            Color trackColor;
            Color trackBorder;
            Color knobColor;
            if (!Enabled)
            {
                trackColor = p.ButtonDisabled;
                trackBorder = p.TextMuted;
                knobColor = p.TextMuted;
            }
            else if (_checked)
            {
                trackColor = _hover ? p.AccentHover : p.Accent;
                trackBorder = p.Accent;
                knobColor = p.AccentText;
            }
            else
            {
                trackColor = p.Card;
                trackBorder = p.ButtonBorder;
                knobColor = p.Text;
            }

            using (GraphicsPath path = Gfx.Round(track, 11))
            {
                using (SolidBrush brush = new SolidBrush(trackColor))
                {
                    g.FillPath(brush, path);
                }
                using (Pen pen = new Pen(trackBorder, 1F))
                {
                    g.DrawPath(pen, path);
                }
            }

            int knobX = _checked ? track.Right - 19 : track.X + 3;
            using (SolidBrush knob = new SolidBrush(knobColor))
            {
                g.FillEllipse(knob, knobX, trackY + 3, 16, 16);
            }

            if (Focused)
            {
                using (Pen focus = new Pen(p.Text))
                {
                    using (GraphicsPath focusPath = Gfx.Round(new Rectangle(0, 0, Width - 1, Height - 1), 8))
                    {
                        g.DrawPath(focus, focusPath);
                    }
                }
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
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (Enabled && e.Button == MouseButtons.Left && ClientRectangle.Contains(e.Location))
            {
                Checked = !Checked;
            }
            base.OnMouseUp(e);
        }

        protected override void OnKeyUp(KeyEventArgs e)
        {
            if (Enabled && (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter))
            {
                Checked = !Checked;
                e.Handled = true;
                return;
            }
            base.OnKeyUp(e);
        }
    }

}
