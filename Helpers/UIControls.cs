using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using LibraryMS.Helpers;

namespace LibraryMS.Helpers
{
    // ─── Rounded Panel ────────────────────────────────────────────────
    public class RoundedPanel : Panel
    {
        public int Radius { get; set; } = 16;
        public Color ShadowColor { get; set; } = Color.FromArgb(30, 0, 0, 0);
        public bool ShowShadow { get; set; } = true;

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(2, 2, Width - 5, Height - 5);
            if (ShowShadow)
            {
                using var shadowBrush = new SolidBrush(ShadowColor);
                var shadowRect = new Rectangle(4, 4, Width - 5, Height - 5);
                FillRoundedRect(e.Graphics, shadowBrush, shadowRect, Radius);
            }
            using var brush = new SolidBrush(BackColor);
            FillRoundedRect(e.Graphics, brush, rect, Radius);
            base.OnPaint(e);
        }

        private void FillRoundedRect(Graphics g, Brush b, Rectangle r, int rad)
        {
            using var path = GetRoundedPath(r, rad);
            g.FillPath(b, path);
        }

        public static GraphicsPath GetRoundedPath(Rectangle r, int rad)
        {
            var path = new GraphicsPath();
            path.AddArc(r.X, r.Y, rad, rad, 180, 90);
            path.AddArc(r.Right - rad, r.Y, rad, rad, 270, 90);
            path.AddArc(r.Right - rad, r.Bottom - rad, rad, rad, 0, 90);
            path.AddArc(r.X, r.Bottom - rad, rad, rad, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    // ─── Styled Button ────────────────────────────────────────────────
    public class StyledButton : Button
    {
        public Color NormalColor  { get; set; } = Theme.AccentDark;
        public Color HoverColor   { get; set; } = Theme.Accent;
        public Color PressedColor { get; set; } = Color.FromArgb(100, 50, 180);
        public int   Radius       { get; set; } = 10;

        private bool _hover, _pressed;

        public StyledButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            ForeColor = Color.White;
            Font = Theme.FontButton;
            Cursor = Cursors.Hand;
            FlatAppearance.MouseOverBackColor = Color.Transparent;
            FlatAppearance.MouseDownBackColor = Color.Transparent;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true;  Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e)  { _pressed = true;  Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs mevent) { _pressed = false; Invalidate(); base.OnMouseUp(mevent); }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var color = _pressed ? PressedColor : _hover ? HoverColor : NormalColor;
            var rect  = new Rectangle(0, 0, Width - 1, Height - 1);
            using var path = RoundedPanel.GetRoundedPath(rect, Radius);
            using var brush = new SolidBrush(color);
            e.Graphics.FillPath(brush, path);
            var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            e.Graphics.DrawString(Text, Font, Brushes.White, new RectangleF(0, 0, Width, Height), sf);
        }
    }

    // ─── Styled TextBox ───────────────────────────────────────────────
    public class StyledTextBox : Panel
    {
        public TextBox InnerBox { get; }
        private bool _focused;

        public new string Text { get => InnerBox.Text; set => InnerBox.Text = value; }
        public string PlaceholderText { get => InnerBox.PlaceholderText; set => InnerBox.PlaceholderText = value; }
        public bool   UseSystemPasswordChar { get => InnerBox.UseSystemPasswordChar; set => InnerBox.UseSystemPasswordChar = value; }

        public StyledTextBox()
        {
            Height = 42;
            BackColor = Theme.InputBg;
            Padding = new Padding(10, 0, 10, 0);

            InnerBox = new TextBox
            {
                BorderStyle = BorderStyle.None,
                Font        = Theme.FontInput,
                ForeColor   = Theme.TextDark,
                BackColor   = Theme.InputBg,
                Dock        = DockStyle.None,
                Width       = Width - 24
            };
            InnerBox.Top  = (Height - InnerBox.Height) / 2;
            InnerBox.Left = 12;

            InnerBox.Enter += (s, e) => { _focused = true;  Invalidate(); };
            InnerBox.Leave += (s, e) => { _focused = false; Invalidate(); };
            InnerBox.SizeChanged += (s, e) => InnerBox.Top = (Height - InnerBox.Height) / 2;

            Controls.Add(InnerBox);
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            Resize += (s, e) => { InnerBox.Width = Width - 24; InnerBox.Top = (Height - InnerBox.Height) / 2; };
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using var bgBrush = new SolidBrush(Theme.InputBg);
            using var path = RoundedPanel.GetRoundedPath(rect, 10);
            e.Graphics.FillPath(bgBrush, path);
            var borderColor = _focused ? Theme.AccentDark : Theme.InputBorder;
            using var pen = new Pen(borderColor, _focused ? 2f : 1.5f);
            e.Graphics.DrawPath(pen, path);
        }
    }

    // ─── Stat Card ───────────────────────────────────────────────────
    public class StatCard : RoundedPanel
    {
        private readonly Label _numLabel, _titleLabel, _iconLabel;

        public StatCard(string icon, string title, string value, Color accent)
        {
            Width  = 180; Height = 100;
            BackColor  = Theme.CardBg;
            ShadowColor = Color.FromArgb(20, 130, 70, 200);
            Radius = 18;
            Padding = new Padding(14);

            _iconLabel = new Label
            {
                Text = icon, Font = new Font("Segoe UI Emoji", 20f),
                ForeColor = accent, AutoSize = true, Location = new Point(14, 12)
            };
            _numLabel = new Label
            {
                Text = value, Font = Theme.FontBig,
                ForeColor = Theme.TextDark, AutoSize = true, Location = new Point(14, 42)
            };
            _titleLabel = new Label
            {
                Text = title, Font = Theme.FontSmall,
                ForeColor = Theme.TextMuted, AutoSize = true, Location = new Point(16, 76)
            };

            Controls.AddRange(new Control[] { _iconLabel, _numLabel, _titleLabel });
        }

        public void UpdateValue(string v) => _numLabel.Text = v;
    }
}
