using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using LibraryMS.Data;
using LibraryMS.Helpers;

namespace LibraryMS.Forms
{
    public class LoginForm : Form
    {
        private StyledTextBox _txtUser, _txtPass;
        private StyledButton  _btnLogin;
        private Label _lblError;

        public LoginForm()
        {
            Text            = "Library MS — Login";
            Size            = new Size(900, 600);
            StartPosition   = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox     = false;
            BackColor       = Theme.Background;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            BuildUI();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Left decorative panel
            using var lgb = new LinearGradientBrush(
                new Rectangle(0, 0, 420, Height),
                Color.FromArgb(58, 30, 90), Color.FromArgb(120, 60, 190), 135f);
            g.FillRectangle(lgb, 0, 0, 420, Height);

            // Decorative circles
            using var circBrush = new SolidBrush(Color.FromArgb(30, 255, 255, 255));
            g.FillEllipse(circBrush, -60, -60, 250, 250);
            g.FillEllipse(circBrush, 200, 350, 300, 300);
            g.FillEllipse(circBrush, 50, 200, 120, 120);

            // Book emoji big
            g.DrawString("📚", new Font("Segoe UI Emoji", 72f), Brushes.White, 120f, 80f);
        }

        private void BuildUI()
        {
            // Left side labels
            var lblTagline = new Label
            {
                Text      = "Welcome Back!",
                Font      = new Font("Segoe UI", 24f, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize  = true,
                BackColor = Color.Transparent,
                Location  = new Point(60, 310)
            };
            var lblSub = new Label
            {
                Text      = "Sign in to manage your library",
                Font      = Theme.FontBody,
                ForeColor = Color.FromArgb(200, 255, 255, 255),
                AutoSize  = true,
                Location  = new Point(60, 355)
            };

            // Right panel
            var pnlRight = new Panel
            {
                Location  = new Point(420, 0),
                Size      = new Size(480, Height),
                BackColor = Theme.Background
            };

            var lblTitle = new Label
            {
                Text      = "📖  Library MS",
                Font      = new Font("Segoe UI", 20f, FontStyle.Bold),
                ForeColor = Theme.AccentDark,
                AutoSize  = true,
                Location  = new Point(80, 70)
            };
            var lblLogin = new Label
            {
                Text      = "Login to your account",
                Font      = Theme.FontSubheading,
                ForeColor = Theme.TextMuted,
                AutoSize  = true,
                Location  = new Point(80, 115)
            };

            var lblU = MakeLabel("Username", 80, 170);
            _txtUser = new StyledTextBox { Location = new Point(80, 195), Width = 300, PlaceholderText = "Enter username" };

            var lblP = MakeLabel("Password", 80, 255);
            _txtPass = new StyledTextBox { Location = new Point(80, 280), Width = 300, PlaceholderText = "Enter password", UseSystemPasswordChar = true };

            _lblError = new Label
            {
                Text      = "",
                ForeColor = Theme.Danger,
                Font      = Theme.FontSmall,
                AutoSize  = true,
                Location  = new Point(80, 334)
            };

            _btnLogin = new StyledButton
            {
                Text     = "Login  →",
                Location = new Point(80, 360),
                Width    = 300, Height = 46
            };
            _btnLogin.Click += BtnLogin_Click;

            var lblHint = new Label
            {
                Text      = "Demo: admin / admin123   |   staff / staff123",
                Font      = Theme.FontSmall,
                ForeColor = Theme.TextMuted,
                AutoSize  = true,
                Location  = new Point(80, 420)
            };

            pnlRight.Controls.AddRange(new Control[] { lblTitle, lblLogin, lblU, _txtUser, lblP, _txtPass, _lblError, _btnLogin, lblHint });
            Controls.AddRange(new Control[] { lblTagline, lblSub, pnlRight });

            // Enter key
            AcceptButton = _btnLogin;
        }

        private Label MakeLabel(string text, int x, int y) => new Label
        {
            Text      = text,
            Font      = Theme.FontSubheading,
            ForeColor = Theme.TextDark,
            AutoSize  = true,
            Location  = new Point(x, y)
        };

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            var user = DataStore.Authenticate(_txtUser.Text.Trim(), _txtPass.Text);
            if (user == null)
            {
                _lblError.Text = "⚠  Invalid username or password.";
                return;
            }
            Hide();
            new MainForm(user).ShowDialog();
            Close();
        }
    }
}
