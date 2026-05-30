using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LibraryMS.Data;
using LibraryMS.Helpers;
using LibraryMS.Models;

namespace LibraryMS.Forms
{
    public class MembersPage : UserControl
    {
        private DataGridView _grid;
        private StyledTextBox _search;

        public MembersPage() { BackColor = Color.Transparent; Build(); }

        private void Build()
        {
            var toolbar = new Panel { Location = new Point(0, 0), Width = 900, Height = 50, BackColor = Color.Transparent };

            _search = new StyledTextBox { Location = new Point(0, 4), Width = 260, PlaceholderText = "🔍  Search members..." };
            _search.InnerBox.TextChanged += (s, e) => RefreshGrid(_search.Text);

            var btnAdd  = new StyledButton { Text = "➕  Add Member", Location = new Point(278, 6),  Width = 140, Height = 38 };
            btnAdd.Click += (s, e) => ShowMemberDialog(null);
            var btnEdit = new StyledButton { Text = "✏  Edit",        Location = new Point(432, 6),  Width = 110, Height = 38, NormalColor = Theme.Warning };
            btnEdit.HoverColor = Color.FromArgb(230, 160, 40);
            btnEdit.Click += (s, e) => EditSelected();
            var btnDel  = new StyledButton { Text = "🗑  Delete",      Location = new Point(558, 6),  Width = 110, Height = 38, NormalColor = Theme.Danger };
            btnDel.HoverColor = Color.FromArgb(230, 70, 90);
            btnDel.Click += (s, e) => DeleteSelected();

            toolbar.Controls.AddRange(new Control[] { _search, btnAdd, btnEdit, btnDel });

            _grid = MakeGrid();
            _grid.Location = new Point(0, 58);
            _grid.Size     = new Size(920, 540);

            Controls.AddRange(new Control[] { toolbar, _grid });
            RefreshGrid("");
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
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(6,0,0,0);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(50, 130, 70, 200);
            dgv.DefaultCellStyle.SelectionForeColor = Theme.TextDark;
            dgv.DefaultCellStyle.Padding = new Padding(4, 0, 0, 0);
            dgv.RowTemplate.Height = 36;

            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "MemberId", HeaderText = "ID",       FillWeight = 50  });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Name",     HeaderText = "Name",     FillWeight = 200 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Email",    HeaderText = "Email",    FillWeight = 200 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Phone",    HeaderText = "Phone",    FillWeight = 130 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Joined",   HeaderText = "Joined",   FillWeight = 100 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Status",   HeaderText = "Status",   FillWeight = 80  });
            return dgv;
        }

        private void RefreshGrid(string filter)
        {
            _grid.Rows.Clear();
            var list = DataStore.Members.Where(m =>
                string.IsNullOrEmpty(filter) ||
                m.Name.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                m.Email.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                m.Phone.Contains(filter, StringComparison.OrdinalIgnoreCase)).ToList();

            foreach (var m in list)
            {
                int r = _grid.Rows.Add(m.MemberId, m.Name, m.Email, m.Phone, m.JoinDate.ToShortDateString(), m.IsActive ? "Active" : "Inactive");
                _grid.Rows[r].DefaultCellStyle.BackColor = r % 2 == 1 ? Theme.TableRowAlt : Theme.CardBg;
                var cell = _grid.Rows[r].Cells["Status"];
                cell.Style.ForeColor = m.IsActive ? Theme.Success : Theme.Danger;
                cell.Style.Font = Theme.FontSubheading;
            }
        }

        private void EditSelected()
        {
            if (_grid.SelectedRows.Count == 0) return;
            int id = (int)_grid.SelectedRows[0].Cells["MemberId"].Value;
            ShowMemberDialog(DataStore.Members.FirstOrDefault(m => m.MemberId == id));
        }

        private void DeleteSelected()
        {
            if (_grid.SelectedRows.Count == 0) return;
            int id = (int)_grid.SelectedRows[0].Cells["MemberId"].Value;
            if (MessageBox.Show("Remove this member?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            { DataStore.DeleteMember(id); RefreshGrid(_search.Text); }
        }

        private void ShowMemberDialog(Member existing)
        {
            var dlg = new MemberDialog(existing);
            if (dlg.ShowDialog() == DialogResult.OK) RefreshGrid(_search.Text);
        }
    }

    public class MemberDialog : Form
    {
        private StyledTextBox _name, _email, _phone;
        private CheckBox _active;
        private readonly Member _member;

        public MemberDialog(Member member)
        {
            _member = member;
            Text = member == null ? "Add Member" : "Edit Member";
            Size = new Size(420, 400);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = Theme.Background;
            Build();
        }

        private void Build()
        {
            var lbl = new Label { Text = _member == null ? "👤  New Member" : "✏  Edit Member", Font = Theme.FontHeading, ForeColor = Theme.AccentDark, AutoSize = true, Location = new Point(30, 20) };

            _name  = MakeField("Name",  30,  60, _member?.Name);
            _email = MakeField("Email", 30, 130, _member?.Email);
            _phone = MakeField("Phone", 30, 200, _member?.Phone);

            _active = new CheckBox { Text = "Active Member", Font = Theme.FontBody, ForeColor = Theme.TextDark, AutoSize = true, Location = new Point(32, 278), Checked = _member?.IsActive ?? true };

            var btnSave = new StyledButton { Text = "💾  Save", Location = new Point(30, 314), Width = 140, Height = 44 };
            btnSave.Click += Save_Click;
            var btnCancel = new StyledButton { Text = "Cancel", Location = new Point(188, 314), Width = 100, Height = 44, NormalColor = Theme.TextMuted };
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            Controls.AddRange(new Control[] { lbl, _active, btnSave, btnCancel });
        }

        private StyledTextBox MakeField(string label, int x, int y, string value)
        {
            Controls.Add(new Label { Text = label, Font = Theme.FontSubheading, ForeColor = Theme.TextDark, AutoSize = true, Location = new Point(x, y) });
            var tb = new StyledTextBox { Location = new Point(x, y + 24), Width = 340, Text = value ?? "" };
            Controls.Add(tb);
            return tb;
        }

        private void Save_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_name.Text)) { MessageBox.Show("Name is required."); return; }
            if (_member == null)
                DataStore.AddMember(new Member { Name = _name.Text, Email = _email.Text, Phone = _phone.Text, JoinDate = DateTime.Today, IsActive = _active.Checked });
            else
            { _member.Name = _name.Text; _member.Email = _email.Text; _member.Phone = _phone.Text; _member.IsActive = _active.Checked; DataStore.UpdateMember(_member); }
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
