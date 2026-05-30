using System;
using System.Drawing;
using System.Windows.Forms;
using LibraryMS.Data;
using LibraryMS.Helpers;

namespace LibraryMS.Forms
{
    public class DashboardPage : UserControl
    {
        public DashboardPage()
        {
            BackColor  = Color.Transparent;
            AutoScroll = true;
            Build();
        }

        private void Build()
        {
            DataStore.RefreshOverdueStatus();

            // ── Greeting ─────────────────────────────────────────────
            var lblHi = new Label
            {
                Text      = $"Good {Greeting()}, Librarian! 👋",
                Font      = new Font("Segoe UI", 18f, FontStyle.Bold),
                ForeColor = Theme.TextDark,
                AutoSize  = true,
                Location  = new Point(0, 0)
            };
            var lblSub = new Label
            {
                Text      = "Here's what's happening in your library today.",
                Font      = Theme.FontBody,
                ForeColor = Theme.TextMuted,
                AutoSize  = true,
                Location  = new Point(2, 34)
            };

            // ── Stat Cards ───────────────────────────────────────────
            var cards = new FlowLayoutPanel
            {
                Location       = new Point(0, 80),
                Width          = 780,
                Height         = 120,
                FlowDirection  = FlowDirection.LeftToRight,
                WrapContents   = false,
                BackColor      = Color.Transparent
            };

            cards.Controls.Add(new StatCard("📚", "Total Books",    DataStore.TotalBooks.ToString(),   Theme.AccentDark) { Margin = new Padding(0,0,16,0) });
            cards.Controls.Add(new StatCard("👥", "Members",        DataStore.TotalMembers.ToString(), Theme.Success)    { Margin = new Padding(0,0,16,0) });
            cards.Controls.Add(new StatCard("🔄", "Books Issued",   DataStore.BooksIssued.ToString(),  Theme.Warning)    { Margin = new Padding(0,0,16,0) });
            cards.Controls.Add(new StatCard("⚠",  "Overdue",        DataStore.OverdueCount.ToString(), Theme.Danger)     { Margin = new Padding(0,0,16,0) });

            // ── Recent Transactions ──────────────────────────────────
            var lblRecent = new Label
            {
                Text      = "Recent Transactions",
                Font      = Theme.FontHeading,
                ForeColor = Theme.TextDark,
                AutoSize  = true,
                Location  = new Point(0, 220)
            };

            var grid = BuildGrid();
            grid.Location = new Point(0, 256);
            grid.Size     = new Size(820, 300);

            Controls.AddRange(new Control[] { lblHi, lblSub, cards, lblRecent, grid });
        }

        private DataGridView BuildGrid()
        {
            var dgv = new DataGridView
            {
                BorderStyle             = BorderStyle.None,
                BackgroundColor         = Theme.CardBg,
                GridColor               = Theme.TableHeader,
                RowHeadersVisible       = false,
                AllowUserToAddRows      = false,
                AllowUserToDeleteRows   = false,
                ReadOnly                = true,
                SelectionMode           = DataGridViewSelectionMode.FullRowSelect,
                CellBorderStyle         = DataGridViewCellBorderStyle.SingleHorizontal,
                Font                    = Theme.FontBody,
                AutoSizeColumnsMode     = DataGridViewAutoSizeColumnsMode.Fill,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight     = 38
            };
            dgv.ColumnHeadersDefaultCellStyle.BackColor  = Theme.TableHeader;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor  = Theme.TextDark;
            dgv.ColumnHeadersDefaultCellStyle.Font       = Theme.FontSubheading;
            dgv.ColumnHeadersDefaultCellStyle.Padding    = new Padding(6, 0, 0, 0);
            dgv.DefaultCellStyle.SelectionBackColor      = Color.FromArgb(50, 130, 70, 200);
            dgv.DefaultCellStyle.SelectionForeColor      = Theme.TextDark;
            dgv.DefaultCellStyle.Padding                 = new Padding(4, 0, 0, 0);
            dgv.RowTemplate.Height                       = 36;

            dgv.Columns.Add("Trans",   "Trans #");
            dgv.Columns.Add("Book",    "Book Title");
            dgv.Columns.Add("Member",  "Member");
            dgv.Columns.Add("Issued",  "Issue Date");
            dgv.Columns.Add("Due",     "Due Date");
            dgv.Columns.Add("Status",  "Status");

            foreach (var t in DataStore.Transactions)
            {
                int r = dgv.Rows.Add(t.TransId, t.BookTitle, t.MemberName,
                    t.IssueDate.ToShortDateString(), t.DueDate.ToShortDateString(), t.Status);
                var cell = dgv.Rows[r].Cells["Status"];
                cell.Style.ForeColor = t.Status switch
                {
                    "Returned" => Theme.Success,
                    "Overdue"  => Theme.Danger,
                    _          => Theme.Warning
                };
                cell.Style.Font = Theme.FontSubheading;
                // Alternate rows
                if (r % 2 == 1) dgv.Rows[r].DefaultCellStyle.BackColor = Theme.TableRowAlt;
            }
            return dgv;
        }

        private static string Greeting()
        {
            var h = DateTime.Now.Hour;
            return h < 12 ? "Morning" : h < 17 ? "Afternoon" : "Evening";
        }
    }
}
