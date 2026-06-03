using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using LibraryMS.Data;
using LibraryMS.Helpers;
using LibraryMS.Models;

namespace LibraryMS.Forms
{
    [cite_start]// Main container shell handling user session tracking and page routing 
    public class MainForm : Form
    {
        private Panel _sidebar, _contentArea;
        private Label _lblCurrentPage;
        private readonly User _currentUser;
        private Button _activeBtn;

        public MainForm(User user)
        {
            _currentUser = user;
            Text = $"Library Management System  —  {user.Username} ({user.Role})";
            Size = new Size(1180, 720);
            MinimumSize = new Size(1000, 650);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Theme.Background;
            FormBorderStyle = FormBorderStyle.Sizable;

            [cite_start]// Business Rule: Update compliance and loan state globally before building the workspace 
            DataStore.RefreshOverdueStatus();

            BuildLayout();
            ShowPage(new DashboardPage(), "🏠  Dashboard");
        }

        [cite_start]// Method Purpose: Synthesizes main structure frame boundaries (Sidebar Navigation, Header, Viewport) 
        private void BuildLayout()
        {
            // ── Sidebar ─────────────────────────────────────────────
            _sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 220,
                BackColor = Theme.SidebarBg
            };

            // Logo area
            var pnlLogo = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = Color.FromArgb(40, 15, 70) };
            var lblLogo = new Label
            {
                Text = "📚 Library MS",
                Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlLogo.Controls.Add(lblLogo);

            var pnlUser = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Color.FromArgb(50, 255, 255, 255) };
            var lblUser = new Label
            {
                Text = $"👤  {_currentUser.Username}  ({_currentUser.Role})",
                Font = Theme.FontSidebar,
                ForeColor = Color.FromArgb(210, 255, 255, 255),
                AutoSize = false,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlUser.Controls.Add(lblUser);

            var pnlNav = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Padding = new Padding(10, 10, 10, 0) };
            var navFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                BackColor = Color.Transparent
            };

            navFlow.Controls.Add(NavBtn("🏠  Dashboard", () => ShowPage(new DashboardPage(), "🏠  Dashboard")));
            navFlow.Controls.Add(NavBtn("📖  Books", () => ShowPage(new BooksPage(), "📖  Books")));
            navFlow.Controls.Add(NavBtn("👥  Members", () => ShowPage(new MembersPage(), "👥  Members")));
            navFlow.Controls.Add(NavBtn("🔄  Issue / Return", () => ShowPage(new IssuePage(), "🔄  Issue & Return")));
            navFlow.Controls.Add(NavBtn("📋  Transactions", () => ShowPage(new TransactionsPage(), "📋  Transactions")));

            pnlNav.Controls.Add(navFlow);

            var pnlLogout = new Panel { Dock = DockStyle.Bottom, Height = 60, BackColor = Color.FromArgb(40, 15, 70) };
            var btnLogout = new Button
            {
                Text = "🚪  Logout",
                Dock = DockStyle.Fill,
                FlatStyle = FlatStyle.Flat,
                Font = Theme.FontSidebar,
                ForeColor = Color.FromArgb(200, 255, 255, 255),
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Click += (s, e) => { Close(); };
            pnlLogout.Controls.Add(btnLogout);

            _sidebar.Controls.Add(pnlNav);
            _sidebar.Controls.Add(pnlUser);
            _sidebar.Controls.Add(pnlLogo);
            _sidebar.Controls.Add(pnlLogout);

            // ── Top bar ─────────────────────────────────────────────
            var topBar = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Color.White };
            topBar.Paint += (s, e) =>
            {
                e.Graphics.DrawLine(new Pen(Theme.CardShadow, 1), 0, topBar.Height - 1, topBar.Width, topBar.Height - 1);
            };
            _lblCurrentPage = new Label
            {
                Font = Theme.FontHeading,
                ForeColor = Theme.TextDark,
                AutoSize = true,
                Location = new Point(20, 16)
            };
            var lblDate = new Label
            {
                Text = DateTime.Now.ToString("dddd, dd MMM yyyy"),
                Font = Theme.FontBody,
                ForeColor = Theme.TextMuted,
                AutoSize = true,
                Anchor = AnchorStyles.Right | AnchorStyles.Top
            };
            topBar.Resize += (s, e) => lblDate.Location = new Point(topBar.Width - lblDate.Width - 20, 18);
            topBar.Controls.AddRange(new Control[] { _lblCurrentPage, lblDate });

            // ── Content ─────────────────────────────────────────────
            _contentArea = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.Background,
                Padding = new Padding(24)
            };

            Controls.Add(_contentArea);
            Controls.Add(topBar);
            Controls.Add(_sidebar);
        }

        [cite_start]// Factory Method: Instantiates standardized navigation items injected with modular routing hooks 
        private Button NavBtn(string text, Action onClick)
        {
            var btn = new Button
            {
                Text = text,
                Width = 196,
                Height = 44,
                FlatStyle = FlatStyle.Flat,
                Font = Theme.FontSidebar,
                ForeColor = Color.FromArgb(210, 255, 255, 255),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(14, 0, 0, 0),
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 3, 0, 3)
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Theme.SidebarHover;
            btn.FlatAppearance.MouseDownBackColor = Theme.AccentDark;

            btn.Click += (s, e) =>
            {
                [cite_start]// UI State Update: Toggles background color states to dynamically signal active view context 
                if (_activeBtn != null) _activeBtn.BackColor = Color.Transparent;
                btn.BackColor = Theme.SidebarHover;
                _activeBtn = btn;
                onClick();
            };
            return btn;
        }

        [cite_start]// Architectural Router: Flushes viewport memory buffers and dynamically hot-swaps active User Controls 
        public void ShowPage(Control page, string title)
        {
            _lblCurrentPage.Text = title;
            _contentArea.Controls.Clear();
            page.Dock = DockStyle.Fill;
            _contentArea.Controls.Add(page);
        }
    }
}