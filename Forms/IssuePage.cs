using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LibraryMS.Data;
using LibraryMS.Helpers;

namespace LibraryMS.Forms
{
    public class IssuePage : UserControl
    {
        public IssuePage() { BackColor = Color.Transparent; Build(); }

        private void Build()
        {
            var lblTitle = new Label { Text = "Issue or Return a Book", Font = Theme.FontHeading, ForeColor = Theme.TextDark, AutoSize = true, Location = new Point(0, 0) };

            // ── Issue Card ───────────────────────────────────────────
            var issueCard = new RoundedPanel { Location = new Point(0, 44), Size = new Size(420, 340), BackColor = Theme.CardBg, Radius = 18 };
            issueCard.ShadowColor = Color.FromArgb(18, 130, 70, 200);

            var lblIH   = new Label { Text = "📤  Issue Book", Font = Theme.FontSubheading, ForeColor = Theme.AccentDark, AutoSize = true, Location = new Point(24, 20) };
            var lblBid  = new Label { Text = "Book ID",        Font = Theme.FontBody,        ForeColor = Theme.TextMuted,  AutoSize = true, Location = new Point(24, 54) };
            var txtBid  = new StyledTextBox { Location = new Point(24, 74), Width = 360, PlaceholderText = "Enter Book ID" };
            var lblMid  = new Label { Text = "Member ID",      Font = Theme.FontBody,        ForeColor = Theme.TextMuted,  AutoSize = true, Location = new Point(24, 128) };
            var txtMid  = new StyledTextBox { Location = new Point(24, 148), Width = 360, PlaceholderText = "Enter Member ID" };
            var lblMsg  = new Label { Text = "", Font = Theme.FontSmall, ForeColor = Theme.Danger, AutoSize = true, Location = new Point(24, 202) };
            var btnIssue= new StyledButton { Text = "Issue Book  →", Location = new Point(24, 226), Width = 180, Height = 44 };

            btnIssue.Click += (s, e) =>
            {
                lblMsg.ForeColor = Theme.Danger;
                if (!int.TryParse(txtBid.Text, out int bid) || !int.TryParse(txtMid.Text, out int mid))
                { lblMsg.Text = "⚠ Please enter valid numeric IDs."; return; }
                if (DataStore.IssueBook(bid, mid, out string error))
                { lblMsg.ForeColor = Theme.Success; lblMsg.Text = "✅ Book issued successfully! Due in 14 days."; txtBid.Text = ""; txtMid.Text = ""; }
                else lblMsg.Text = "⚠ " + error;
            };

            issueCard.Controls.AddRange(new Control[] { lblIH, lblBid, txtBid, lblMid, txtMid, lblMsg, btnIssue });

            // ── Hint: available books ────────────────────────────────
            var lblBooksHint = new Label { Text = "📚  Available Books:", Font = Theme.FontSubheading, ForeColor = Theme.TextDark, AutoSize = true, Location = new Point(0, 400) };
            var bookList = new ListBox { Location = new Point(0, 428), Size = new Size(420, 160), Font = Theme.FontBody, ForeColor = Theme.TextDark, BackColor = Theme.CardBg, BorderStyle = BorderStyle.FixedSingle };
            foreach (var b in DataStore.Books.Where(b => b.AvailableCopies > 0))
                bookList.Items.Add($"ID {b.BookId}  |  {b.Title}  ({b.AvailableCopies} available)");

            // ── Return Card ──────────────────────────────────────────
            var retCard = new RoundedPanel { Location = new Point(460, 44), Size = new Size(400, 280), BackColor = Theme.CardBg, Radius = 18 };
            retCard.ShadowColor = Color.FromArgb(18, 130, 70, 200);

            var lblRH   = new Label { Text = "📥  Return Book",  Font = Theme.FontSubheading, ForeColor = Theme.Success, AutoSize = true, Location = new Point(24, 20) };
            var lblTid  = new Label { Text = "Transaction ID",   Font = Theme.FontBody,       ForeColor = Theme.TextMuted, AutoSize = true, Location = new Point(24, 54) };
            var txtTid  = new StyledTextBox { Location = new Point(24, 74), Width = 350, PlaceholderText = "Enter Transaction ID" };
            var lblRMsg = new Label { Text = "", Font = Theme.FontSmall, ForeColor = Theme.Danger, AutoSize = true, Location = new Point(24, 126) };
            var btnRet  = new StyledButton { Text = "Return Book  ✓", Location = new Point(24, 150), Width = 180, Height = 44, NormalColor = Theme.Success };
            btnRet.HoverColor = Color.FromArgb(60, 170, 110);

            btnRet.Click += (s, e) =>
            {
                lblRMsg.ForeColor = Theme.Danger;
                if (!int.TryParse(txtTid.Text, out int tid))
                { lblRMsg.Text = "⚠ Please enter a valid transaction ID."; return; }
                if (DataStore.ReturnBook(tid, out string error))
                {
                    var t = DataStore.Transactions.FirstOrDefault(x => x.TransId == tid);
                    lblRMsg.ForeColor = Theme.Success;
                    lblRMsg.Text = t?.FineAmount > 0
                        ? $"✅ Returned! Fine: Rs. {t.FineAmount:0.00}"
                        : "✅ Book returned successfully. No fine.";
                    txtTid.Text = "";
                }
                else lblRMsg.Text = "⚠ " + error;
            };

            retCard.Controls.AddRange(new Control[] { lblRH, lblTid, txtTid, lblRMsg, btnRet });

            // ── Active Transactions list ─────────────────────────────
            var lblActiveH = new Label { Text = "🔄  Active Transactions:", Font = Theme.FontSubheading, ForeColor = Theme.TextDark, AutoSize = true, Location = new Point(460, 340) };
            var activeList = new ListBox { Location = new Point(460, 368), Size = new Size(400, 220), Font = Theme.FontBody, ForeColor = Theme.TextDark, BackColor = Theme.CardBg, BorderStyle = BorderStyle.FixedSingle };
            foreach (var t in DataStore.Transactions.Where(t => t.Status != "Returned"))
                activeList.Items.Add($"#{t.TransId}  {t.BookTitle}  →  {t.MemberName}  [{t.Status}]");

            Controls.AddRange(new Control[] { lblTitle, issueCard, lblBooksHint, bookList, retCard, lblActiveH, activeList });
        }
    }
}
