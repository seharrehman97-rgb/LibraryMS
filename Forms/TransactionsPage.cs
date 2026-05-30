using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LibraryMS.Data;
using LibraryMS.Helpers;

namespace LibraryMS.Forms
{
    public class TransactionsPage : UserControl
    {
        private DataGridView _grid;
        private ComboBox _cboFilter;

        public TransactionsPage() { BackColor = Color.Transparent; Build(); }

        private void Build()
        {
            DataStore.RefreshOverdueStatus();

            var toolbar = new Panel { Location = new Point(0, 0), Width = 960, Height = 50, BackColor = Color.Transparent };
            var lblFilter = new Label { Text = "Filter:", Font = Theme.FontSubheading, ForeColor = Theme.TextDark, AutoSize = true, Location = new Point(0, 14) };
            _cboFilter = new ComboBox
            {
                Location = new Point(50, 10), Width = 160, Font = Theme.FontBody,
                DropDownStyle = ComboBoxStyle.DropDownList, BackColor = Theme.InputBg, ForeColor = Theme.TextDark
            };
            _cboFilter.Items.AddRange(new[] { "All", "Issued", "Returned", "Overdue" });
            _cboFilter.SelectedIndex = 0;
            _cboFilter.SelectedIndexChanged += (s, e) => RefreshGrid();

            var lblTotal = new Label { Text = $"Total: {DataStore.Transactions.Count}", Font = Theme.FontBody, ForeColor = Theme.TextMuted, AutoSize = true, Location = new Point(228, 14) };
            var lblFines = new Label { Text = $"Outstanding fines: Rs. {DataStore.Transactions.Where(t => t.Status != "Returned").Sum(t => t.FineAmount):0.00}", Font = Theme.FontBody, ForeColor = Theme.Danger, AutoSize = true, Location = new Point(340, 14) };
            toolbar.Controls.AddRange(new Control[] { lblFilter, _cboFilter, lblTotal, lblFines });

            _grid = MakeGrid();
            _grid.Location = new Point(0, 58);
            _grid.Size     = new Size(960, 540);

            Controls.AddRange(new Control[] { toolbar, _grid });
            RefreshGrid();
        }

        private DataGridView MakeGrid()
        {
            var dgv = new DataGridView
            {
                BorderStyle = BorderStyle.None, BackgroundColor = Theme.CardBg, GridColor = Theme.TableHeader,
                RowHeadersVisible = false, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                Font = Theme.FontBody, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing, ColumnHeadersHeight = 38
            };
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Theme.TableHeader;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Theme.TextDark;
            dgv.ColumnHeadersDefaultCellStyle.Font = Theme.FontSubheading;
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 0, 0);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(50, 130, 70, 200);
            dgv.DefaultCellStyle.SelectionForeColor = Theme.TextDark;
            dgv.DefaultCellStyle.Padding = new Padding(4, 0, 0, 0);
            dgv.RowTemplate.Height = 36;

            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "TransId",    HeaderText = "#",         FillWeight = 40  });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Book",       HeaderText = "Book",      FillWeight = 220 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Member",     HeaderText = "Member",    FillWeight = 160 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Issued",     HeaderText = "Issued",    FillWeight = 90  });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Due",        HeaderText = "Due",       FillWeight = 90  });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Returned",   HeaderText = "Returned",  FillWeight = 90  });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Status",     HeaderText = "Status",    FillWeight = 80  });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Fine",       HeaderText = "Fine (Rs)", FillWeight = 80  });
            return dgv;
        }

        private void RefreshGrid()
        {
            _grid.Rows.Clear();
            var filter = _cboFilter.SelectedItem?.ToString();
            var list = DataStore.Transactions
                .Where(t => filter == "All" || t.Status == filter)
                .OrderByDescending(t => t.IssueDate).ToList();

            foreach (var t in list)
            {
                int r = _grid.Rows.Add(t.TransId, t.BookTitle, t.MemberName,
                    t.IssueDate.ToShortDateString(), t.DueDate.ToShortDateString(),
                    t.ReturnDate?.ToShortDateString() ?? "—",
                    t.Status, t.FineAmount > 0 ? $"Rs. {t.FineAmount:0.00}" : "—");

                _grid.Rows[r].DefaultCellStyle.BackColor = r % 2 == 1 ? Theme.TableRowAlt : Theme.CardBg;
                var sc = _grid.Rows[r].Cells["Status"];
                sc.Style.ForeColor = t.Status switch { "Returned" => Theme.Success, "Overdue" => Theme.Danger, _ => Theme.Warning };
                sc.Style.Font = Theme.FontSubheading;
                if (t.FineAmount > 0) _grid.Rows[r].Cells["Fine"].Style.ForeColor = Theme.Danger;
            }
        }
    }
}
