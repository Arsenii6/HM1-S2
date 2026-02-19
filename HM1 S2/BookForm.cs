using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace HM1_S2
{
    public partial class BookForm : Form
    {
        public Book Book { get; private set; }

        private List<Author> authors;
        private List<Genre> genres;

        public BookForm(List<Author> authorsList, List<Genre> genresList, Book book)
        {
            InitializeComponent();

            authors = authorsList;
            genres = genresList;

            comboBoxAuthor.DataSource = authors;
            comboBoxAuthor.DisplayMember = "Name";

            comboBoxGenre.DataSource = genres;
            comboBoxGenre.DisplayMember = "Name";

            if (book != null)
            {
                Book = book;
                textBoxTitle.Text = book.Title;
                comboBoxAuthor.SelectedItem = authors.First(a => a.Id == book.AuthorId);
                comboBoxGenre.SelectedItem = genres.First(g => g.Id == book.GenreId);
                radioButtonYes.Checked = book.HasDiscount;
                radioButtonNo.Checked = !book.HasDiscount;
            }
            else
            {
                Book = new Book();
                radioButtonNo.Checked = true;
            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            Book.Title = textBoxTitle.Text;
            Book.AuthorId = ((Author)comboBoxAuthor.SelectedItem).Id;
            Book.AuthorName = ((Author)comboBoxAuthor.SelectedItem).Name;
            Book.GenreId = ((Genre)comboBoxGenre.SelectedItem).Id;
            Book.GenreName = ((Genre)comboBoxGenre.SelectedItem).Name;
            Book.HasDiscount = radioButtonYes.Checked;

            DialogResult = DialogResult.OK;
            Close();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}