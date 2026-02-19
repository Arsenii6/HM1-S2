using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace HM1_S2
{
    public partial class Form1 : Form
    {
        private List<Book> books = new List<Book>();
        private List<Author> authors = new List<Author>();
        private List<Genre> genres = new List<Genre>();

        public Form1()
        {
            InitializeComponent();

            LoadData();
            FillFilters();
            RefreshGrid();

            dataGridViewBooks.SelectionChanged += DataGridViewBooks_SelectionChanged;
            buttonApplyFilter.Click += ButtonApplyFilter_Click;
            buttonResetFilter.Click += ButtonResetFilter_Click;

            добавитьToolStripMenuItem.Click += ДобавитьToolStripMenuItem_Click;
            изменитьToolStripMenuItem.Click += ИзменитьToolStripMenuItem_Click;
            удалитьToolStripMenuItem.Click += УдалитьToolStripMenuItem_Click;
            обновитьСписокToolStripMenuItem.Click += (s, e) => RefreshGrid();
            выходToolStripMenuItem.Click += (s, e) => Close();
        }

        private void LoadData()
        {
            foreach (var line in File.ReadAllLines("Authors.txt"))
            {
                var parts = line.Split('.');
                authors.Add(new Author
                {
                    Id = int.Parse(parts[0]),
                    Name = parts[1].Trim()
                });
            }

            foreach (var line in File.ReadAllLines("Genres.txt"))
            {
                var parts = line.Split('.');
                genres.Add(new Genre
                {
                    Id = int.Parse(parts[0]),
                    Name = parts[1].Trim()
                });
            }

            foreach (var line in File.ReadAllLines("Books.txt"))
            {
                var parts = line.Split(',');

                var book = new Book
                {
                    Id = int.Parse(parts[0].Split('.')[0]),
                    Title = parts[0].Substring(parts[0].IndexOf('.') + 1).Trim(),
                    AuthorId = int.Parse(parts[1]),
                    GenreId = int.Parse(parts[2]),
                    HasDiscount = bool.Parse(parts[3])
                };

                book.AuthorName = authors.First(a => a.Id == book.AuthorId).Name;
                book.GenreName = genres.First(g => g.Id == book.GenreId).Name;

                books.Add(book);
            }
        }

        private void FillFilters()
        {
            comboBoxAuthorFilter.Items.Add("Все");
            comboBoxAuthorFilter.Items.AddRange(authors.Select(a => a.Name).ToArray());
            comboBoxAuthorFilter.SelectedIndex = 0;

            comboBoxGenreFilter.Items.Add("Все");
            comboBoxGenreFilter.Items.AddRange(genres.Select(g => g.Name).ToArray());
            comboBoxGenreFilter.SelectedIndex = 0;
        }

        private void RefreshGrid(List<Book> filtered = null)
        {
            dataGridViewBooks.DataSource = null;
            dataGridViewBooks.DataSource = filtered ?? books;

            dataGridViewBooks.Columns["AuthorId"].Visible = false;
            dataGridViewBooks.Columns["GenreId"].Visible = false;
            dataGridViewBooks.Columns["AuthorName"].Visible = false;
            dataGridViewBooks.Columns["GenreName"].Visible = false;
        }

        private void DataGridViewBooks_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewBooks.CurrentRow == null) return;

            var book = (Book)dataGridViewBooks.CurrentRow.DataBoundItem;

            textBoxTitle.Text = book.Title;
            textBoxAuthor.Text = book.AuthorName;
            radioButtonHasDiscount.Checked = book.HasDiscount;
        }

        private void ButtonApplyFilter_Click(object sender, EventArgs e)
        {
            var filtered = books.AsEnumerable();

            if (comboBoxAuthorFilter.SelectedIndex > 0)
                filtered = filtered.Where(b => b.AuthorName == comboBoxAuthorFilter.Text);
            if (comboBoxGenreFilter.SelectedIndex > 0)
                filtered = filtered.Where(b => b.GenreName == comboBoxGenreFilter.Text);

            RefreshGrid(filtered.ToList());
        }

        private void ButtonResetFilter_Click(object sender, EventArgs e)
        {
            comboBoxAuthorFilter.SelectedIndex = 0;
            comboBoxGenreFilter.SelectedIndex = 0;
            RefreshGrid();
        }

        private void ДобавитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = new BookForm(authors, genres, null);

            if (form.ShowDialog() == DialogResult.OK)
            {
                form.Book.Id = books.Max(b => b.Id) + 1;
                books.Add(form.Book);
                RefreshGrid();
            }
        }

        private void ИзменитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridViewBooks.CurrentRow == null) return;

            var selectedBook = (Book)dataGridViewBooks.CurrentRow.DataBoundItem;

            var form = new BookForm(authors, genres, selectedBook);

            if (form.ShowDialog() == DialogResult.OK)
            {
                RefreshGrid();
            }
        }

        private void УдалитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridViewBooks.CurrentRow == null) return;

            var book = (Book)dataGridViewBooks.CurrentRow.DataBoundItem;

            books.Remove(book);
            RefreshGrid();
        }
    }
}