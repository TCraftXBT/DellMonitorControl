using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace DellMonitorControl
{
    internal static class Theme
    {
        public static readonly Color BgWindow = Color.FromArgb(22, 24, 29);
        public static readonly Color BgCard = Color.FromArgb(31, 34, 42);
        public static readonly Color BgCardBorder = Color.FromArgb(46, 51, 64);
        public static readonly Color BgInput = Color.FromArgb(26, 29, 36);
        public static readonly Color BgButton = Color.FromArgb(42, 46, 57);
        public static readonly Color BgButtonHover = Color.FromArgb(54, 60, 74);
        public static readonly Color BgButtonActive = Color.FromArgb(0, 120, 212);
        public static readonly Color BgButtonActiveHover = Color.FromArgb(26, 136, 224);
        public static readonly Color BgDanger = Color.FromArgb(62, 35, 40);
        public static readonly Color BgDangerHover = Color.FromArgb(88, 44, 52);
        public static readonly Color BgBadge = Color.FromArgb(38, 48, 66);

        public static readonly Color TextPrimary = Color.FromArgb(243, 244, 246);
        public static readonly Color TextSecondary = Color.FromArgb(156, 163, 175);
        public static readonly Color TextMuted = Color.FromArgb(107, 114, 128);
        public static readonly Color AccentCyan = Color.FromArgb(56, 189, 248);
        public static readonly Color AccentSuccess = Color.FromArgb(74, 222, 128);
        public static readonly Color AccentWarning = Color.FromArgb(251, 191, 36);
        public static readonly Color AccentError = Color.FromArgb(248, 113, 113);

        public static Font CreateFont(float size, FontStyle style)
        {
            return new Font("Microsoft YaHei UI", size, style, GraphicsUnit.Point);
        }
    }

    internal static class DarkTitleBar
    {
        public static void Apply(IntPtr hwnd)
        {
            if (hwnd == IntPtr.Zero) return;
            try
            {
                int useDark = 1;
                if (NativeMethods.DwmSetWindowAttribute(hwnd, NativeMethods.DWMWA_USE_IMMERSIVE_DARK_MODE, ref useDark, sizeof(int)) != 0)
                {
                    NativeMethods.DwmSetWindowAttribute(hwnd, NativeMethods.DWMWA_USE_IMMERSIVE_DARK_MODE_BEFORE_20H1, ref useDark, sizeof(int));
                }
            }
            catch
            {
            }
        }
    }

    internal static class GraphicsHelper
    {
        public static GraphicsPath CreateRoundedRect(Rectangle bounds, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int diameter = radius * 2;
            if (diameter <= 0)
            {
                path.AddRectangle(bounds);
                return path;
            }
            if (diameter > bounds.Width) diameter = bounds.Width;
            if (diameter > bounds.Height) diameter = bounds.Height;

            Rectangle arc = new Rectangle(bounds.Location, new Size(diameter, diameter));
            path.AddArc(arc, 180, 90);
            arc.X = bounds.Right - diameter;
            path.AddArc(arc, 270, 90);
            arc.Y = bounds.Bottom - diameter;
            path.AddArc(arc, 0, 90);
            arc.X = bounds.Left;
            path.AddArc(arc, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    internal class RoundedPanel : Panel
    {
        public int CornerRadius;
        public Color CardBackColor;
        public Color BorderColor;

        public RoundedPanel()
        {
            CornerRadius = 10;
            CardBackColor = Theme.BgCard;
            BorderColor = Theme.BgCardBorder;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Color.Transparent;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Color parentBg = Parent != null ? Parent.BackColor : Theme.BgWindow;
            using (SolidBrush br = new SolidBrush(parentBg))
            {
                e.Graphics.FillRectangle(br, ClientRectangle);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            if (rect.Width <= 2 || rect.Height <= 2) return;

            using (GraphicsPath path = GraphicsHelper.CreateRoundedRect(rect, CornerRadius))
            {
                using (SolidBrush fill = new SolidBrush(CardBackColor))
                {
                    e.Graphics.FillPath(fill, path);
                }
                using (Pen border = new Pen(BorderColor, 1f))
                {
                    e.Graphics.DrawPath(border, path);
                }
            }
        }
    }

    internal class PillButton : Control
    {
        private bool _isHovered;
        private bool _isPressed;
        private bool _isSelected;
        private bool _isAccent;
        private bool _isDanger;
        private string _subText;

        public int CornerRadius;

        public bool IsSelected
        {
            get { return _isSelected; }
            set
            {
                if (_isSelected != value)
                {
                    _isSelected = value;
                    Invalidate();
                }
            }
        }

        public bool IsAccent
        {
            get { return _isAccent; }
            set
            {
                if (_isAccent != value)
                {
                    _isAccent = value;
                    Invalidate();
                }
            }
        }

        public bool IsDanger
        {
            get { return _isDanger; }
            set
            {
                if (_isDanger != value)
                {
                    _isDanger = value;
                    Invalidate();
                }
            }
        }

        public string SubText
        {
            get { return _subText; }
            set
            {
                _subText = value ?? string.Empty;
                Invalidate();
            }
        }

        public PillButton()
        {
            CornerRadius = 7;
            _subText = string.Empty;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            Cursor = Cursors.Hand;
            Font = Theme.CreateFont(9.5f, FontStyle.Regular);
            ForeColor = Theme.TextPrimary;
            Size = new Size(128, 38);
            Margin = new Padding(0, 0, 8, 8);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _isHovered = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _isHovered = false;
            _isPressed = false;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left)
            {
                _isPressed = true;
                Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            _isPressed = false;
            Invalidate();
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            Cursor = Enabled ? Cursors.Hand : Cursors.Default;
            Invalidate();
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Color parentBg = Theme.BgCard;
            if (Parent != null)
            {
                if (Parent is RoundedPanel)
                {
                    parentBg = ((RoundedPanel)Parent).CardBackColor;
                }
                else if (Parent.BackColor != Color.Transparent)
                {
                    parentBg = Parent.BackColor;
                }
                else if (Parent.Parent is RoundedPanel)
                {
                    parentBg = ((RoundedPanel)Parent.Parent).CardBackColor;
                }
                else if (Parent.Parent != null)
                {
                    parentBg = Parent.Parent.BackColor;
                }
            }
            using (SolidBrush br = new SolidBrush(parentBg))
            {
                e.Graphics.FillRectangle(br, ClientRectangle);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            if (rect.Width <= 2 || rect.Height <= 2) return;

            Color bg;
            Color border;
            Color fg = Theme.TextPrimary;
            Color subFg = Theme.TextSecondary;

            if (!Enabled)
            {
                bg = Color.FromArgb(32, 35, 43);
                border = Color.FromArgb(44, 48, 58);
                fg = Theme.TextMuted;
                subFg = Theme.TextMuted;
            }
            else if (_isSelected || _isAccent)
            {
                bg = _isHovered ? Theme.BgButtonActiveHover : Theme.BgButtonActive;
                border = _isPressed ? Color.FromArgb(96, 180, 255) : Color.FromArgb(56, 155, 235);
                fg = Color.White;
                subFg = Color.FromArgb(215, 236, 255);
            }
            else if (_isDanger)
            {
                bg = _isHovered ? Theme.BgDangerHover : Theme.BgDanger;
                border = Color.FromArgb(115, 55, 65);
                fg = Color.FromArgb(254, 202, 202);
            }
            else
            {
                bg = _isPressed ? Color.FromArgb(62, 68, 84) : (_isHovered ? Theme.BgButtonHover : Theme.BgButton);
                border = _isHovered ? Color.FromArgb(74, 82, 100) : Color.FromArgb(56, 62, 76);
            }

            using (GraphicsPath path = GraphicsHelper.CreateRoundedRect(rect, CornerRadius))
            {
                using (SolidBrush fill = new SolidBrush(bg))
                {
                    e.Graphics.FillPath(fill, path);
                }
                using (Pen pen = new Pen(border, 1f))
                {
                    e.Graphics.DrawPath(pen, path);
                }
            }

            if (string.IsNullOrEmpty(_subText))
            {
                TextRenderer.DrawText(
                    e.Graphics,
                    Text,
                    Font,
                    ClientRectangle,
                    fg,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            }
            else
            {
                Rectangle topRect = new Rectangle(6, 4, Width - 12, (Height / 2) - 1);
                Rectangle botRect = new Rectangle(6, (Height / 2) - 2, Width - 12, (Height / 2) - 2);
                TextRenderer.DrawText(
                    e.Graphics,
                    Text,
                    Font,
                    topRect,
                    fg,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.Bottom | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
                using (Font subFont = Theme.CreateFont(7.8f, FontStyle.Regular))
                {
                    TextRenderer.DrawText(
                        e.Graphics,
                        _subText,
                        subFont,
                        botRect,
                        subFg,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.Top | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
                }
            }
        }
    }

    internal static class IconGenerator
    {
        public static Icon CreateMonitorIcon()
        {
            using (Bitmap bmp = new Bitmap(32, 32))
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                // Monitor bezel
                using (GraphicsPath frame = GraphicsHelper.CreateRoundedRect(new Rectangle(2, 4, 28, 19), 3))
                using (SolidBrush bezelBrush = new SolidBrush(Color.FromArgb(24, 28, 36)))
                using (Pen bezelPen = new Pen(Color.FromArgb(56, 189, 248), 2f))
                {
                    g.FillPath(bezelBrush, frame);
                    g.DrawPath(bezelPen, frame);
                }

                // Left PBP split pane (Dell blue)
                using (SolidBrush leftPane = new SolidBrush(Color.FromArgb(0, 120, 212)))
                {
                    g.FillRectangle(leftPane, 5, 7, 10, 13);
                }

                // Right PBP split pane (cyan accent)
                using (SolidBrush rightPane = new SolidBrush(Color.FromArgb(56, 189, 248)))
                {
                    g.FillRectangle(rightPane, 17, 7, 10, 13);
                }

                // Stand neck & base
                using (SolidBrush standBrush = new SolidBrush(Color.FromArgb(148, 163, 184)))
                {
                    g.FillRectangle(standBrush, 14, 23, 4, 4);
                    g.FillRectangle(standBrush, 9, 27, 14, 2);
                }

                IntPtr hIcon = bmp.GetHicon();
                try
                {
                    using (Icon temp = Icon.FromHandle(hIcon))
                    {
                        return (Icon)temp.Clone();
                    }
                }
                finally
                {
                    NativeMethods.DestroyIcon(hIcon);
                }
            }
        }
    }
}
