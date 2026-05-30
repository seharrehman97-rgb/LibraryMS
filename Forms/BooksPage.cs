using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LibraryMS.Data;
using LibraryMS.Helpers;
using LibraryMS.Models;

namespace LibraryMS.Forms
{
    public class BooksPage : UserControl
    {
        private DataGridView _grid;
        private StyledTextBox _search;

        public BooksPage() { BackColor = Color.Transparent; Build(); }

        private void Build()
        {
            // ── Toolbar ──────────────────────────────────────────────
            var toolbar = new Panel { Location = new Point(0,0), Width = 900, Height = 50, BackColor = Color.Transparent };

            _search = new StyledTextBox { Location = new Point(0, 4), Width = 280, PlaceholderText = "🔍  Search by title / author / ISBN..." };
            _search.InnerBox.TextChanged += (s, e) => RefreshGrid(_search.Text);

            var btnAdd = new StyledButton { Text = "➕  Add Book", Location = new Point(300, 6), Width = 130, Height = 38 };
            btnAdd.Click += (s, e) => ShowBookDialog(null);

            var btnEdit = new StyledButton { Text = "✏  Edit", Location = new Point(445, 6), Width = 110, Height = 38, NormalColor = Theme.Warning };
            btnEdit.HoverColor = Color.FromArgb(230, 160, 40);
            btnEdit.Click += (s, e) => EditSelected();

            var btnDel = new StyledButton { Text = "🗑  Delete", Location = new Point(570, 6), Width = 110, Height = 38, NormalColor = Theme.Danger };
            btnDel.HoverColor = Color.FromArgb(230, 70, 90);
            btnDel.Click += (s, e) => DeleteSelected();

            toolbar.Controls.AddRange(new Control[] { _search, btnAdd, btnEdit, btnDel });

            // ── Grid ─────────────────────────────────────────────────
            _grid = MakeGrid();
            _grid.Location = new Point(0, 58);
            _grid.Size     = new Size(950, 540);

            Controls.AddRange(new Control[] { toolbar, _grid });
            RefreshGrid("");
        }

        private DataGridView MakeGrid()
        {
            var dgv = new DataGridView
            {
                BorderStyle = BorderStyle.None, BackgroundColor = Theme.CardBg,
                GridColor = Theme.TableHeader, RowHeadersVisible = false,
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                Font = Theme.FontBody, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 38
            };
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Theme.TableHeader;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Theme.TextDark;
            dgv.ColumnHeadersDefaultCellStyle.Font = Theme.FontSubheading;
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 0, 0);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(50, 130, 70, 200);
            dgv.DefaultCellStyle.SelectionForeColor = Theme.TextDark;
            dgv.DefaultCellStyle.Padding = new Padding(4, 0, 0, 0);
            dgv.RowTemplate.Height = 36;

            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "BookId", HeaderText = "ID",        FillWeight = 40  });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Title",  HeaderText = "Title",     FillWeight = 220 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Author", HeaderText = "Author",    FillWeight = 160 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "ISBN",   HeaderText = "ISBN",      FillWeight = 130 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Genre",  HeaderText = "Genre",     FillWeight = 100 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Total",  HeaderText = "Total",     FillWeight = 60  });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Avail",  HeaderText = "Available", FillWeight = 70  });
            return dgv;
        }

        private void RefreshGrid(string filter)
        {
            _grid.Rows.Clear();
            var books = DataStore.Books.Where(b =>
                string.IsNullOrEmpty(filter) ||
                b.Title.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                b.Author.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
                b.ISBN.Contains(filter, StringComparison.OrdinalIgnoreCase)).ToList();

            foreach (var b in books)
            {
                int r = _grid.Rows.Add(b.BookId, b.Title, b.Author, b.ISBN, b.Genre, b.TotalCopies, b.AvailableCopies);
                _grid.Rows[r].DefaultCellStyle.BackColor = r % 2 == 1 ? Theme.TableRowAlt : Theme.CardBg;
                var cell = _grid.Rows[r].Cells["Avail"];
                cell.Style.ForeColor = b.AvailableCopies == 0 ? Theme.Danger : Theme.Success;
                cell.Style.Font = Theme.FontSubheading;
            }
        }

        private void EditSelected()
        {
            if (_grid.SelectedRows.Count == 0) return;
            int id = (int)_grid.SelectedRows[0].Cells["BookId"].Value;
            var book = DataStore.Books.FirstOrDefault(b => b.BookId == id);
            if (book != null) ShowBookDialog(book);
        }

        private void DeleteSelected()
        {
            if (_grid.SelectedRows.Count == 0) return;
            int id = (int)_grid.SelectedRows[0].Cells["BookId"].Value;
            if (MessageBox.Show("Delete this book?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                DataStore.DeleteBook(id);
                RefreshGrid(_search.Text);
            }
        }

        private void ShowBookDialog(Book existing)
        {
            var dlg = new BookDialog(existing);
            if (dlg.ShowDialog() == DialogResult.OK) RefreshGrid(_search.Text);
        }
    }

    // ── Add/Edit Book Dialog ─────────────────────────────────────────
    public class BookDialog : Form
    {
        private StyledTextBox _title, _author, _isbn, _genre, _copies, _year, _publisher;
        private readonly Book _book;

        public BookDialog(Book book)
        {
            _book           = book;
            Text            = book == null ? "Add New Book" : "Edit Book";
            Size            = new Size(480, 540);
            StartPosition   = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox     = false;
            BackColor       = Theme.Background;
            Build();
        }

        private void Build()
        {
            var pnl = new Panel { Dock = DockStyle.Fill, Padding = new Padding(30) };

            var lblTitle = new Label { Text = _book == null ? "📖  New Book" : "✏  Edit Book", Font = Theme.FontHeading, ForeColor = Theme.AccentDark, AutoSize = true, Location = new Point(30, 20) };

            _title     = MakeField("Title",     30,  60, _book?.Title);
            _author    = MakeField("Author",    30, 120, _book?.Author);
            _isbn      = MakeField("ISBN",      30, 180, _book?.ISBN);
            _genre     = MakeField("Genre",     30, 240, _book?.Genre);
            _copies    = MakeField("Copies",   250, 180, _book?.TotalCopies.ToString());
            _year      = MakeField("Year",     250, 240, _book?.PublishedYear.ToString());
            _publisher = MakeField("Publisher", 30, 300, _book?.Publisher);

            var btnSave = new StyledButton { Text = "💾  Save", Location = new Point(30, 400), Width = 160, Height = 44 };
            btnSave.Click += Save_Click;
            var btnCancel = new StyledButton { Text = "Cancel", Location = new Point(210, 400), Width = 100, Height = 44, NormalColor = Theme.TextMuted };
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            Controls.AddRange(new Control[] { lblTitle, btnSave, btnCancel });
        }

        private StyledTextBox MakeField(string label, int x, int y, string value)
        {
            Controls.Add(new Label { Text = label, Font = Theme.FontSubheading, ForeColor = Theme.TextDark, AutoSize = true, Location = new Point(x, y) });
            var tb = new StyledTextBox { Location = new Point(x, y + 22), Width = 180, Text = value ?? "" };
            Controls.Add(tb);
            return tb;
        }

        private void Save_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_title.Text) || string.IsNullOrWhiteSpace(_author.Text))
            { MessageBox.Show("Title and Author are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            int.TryParse(_copies.Text, out int copies);
            int.TryParse(_year.Text,   out int year);
            copies = copies < 1 ? 1 : copies;

            if (_book == null)
            {
                DataStore.AddBook(new Book { Title = _title.Text, Author = _author.Text, ISBN = _isbn.Text, Genre = _genre.Text, TotalCopies = copies, AvailableCopies = copies, PublishedYear = year, Publisher = _publisher.Text });
            }
            else
            {
                _book.Title = _title.Text; _book.Author = _author.Text; _book.ISBN = _isbn.Text;
                _book.Genre = _genre.Text; _book.TotalCopies = copies; _book.PublishedYear = year; _book.Publisher = _publisher.Text;
                DataStore.UpdateBook(_book);
            }
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
