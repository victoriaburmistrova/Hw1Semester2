using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Bookstore
{
    public partial class Form2 : Form
    {
        public List<Author> Authors { get; set; }
        public List<Genre> Genres { get; set; }

        public Book CurrentBook { get; set; }

        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            if (Authors == null || Genres == null)
                return;
            comboBoxAuthor2.DataSource = Authors;
            comboBoxAuthor2.DisplayMember = "Name";

            comboBoxGenre2.DataSource = Genres;
            comboBoxGenre2.DisplayMember = "Name";

            if (CurrentBook != null)
            {
                textTitle2.Text = CurrentBook.Title;
                comboBoxAuthor2.SelectedItem = Authors.Find(a => a.Id == CurrentBook.Author.Id);
                comboBoxGenre2.SelectedItem = Genres.Find(g => g.Id == CurrentBook.Genre.Id);
                radioButtonYes2.Checked = CurrentBook.HasDiscount;
                radioButtonNo2.Checked = !CurrentBook.HasDiscount;
            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (CurrentBook == null)
                CurrentBook = new Book();
            if (comboBoxAuthor2.SelectedItem == null || comboBoxGenre2.SelectedItem == null)
            {
                MessageBox.Show("Выберите автора и жанр!");
                return;
            }

            CurrentBook.Title = textTitle2.Text;
            CurrentBook.Author = comboBoxAuthor2.SelectedItem as Author;
            CurrentBook.Genre = comboBoxGenre2.SelectedItem as Genre;
            CurrentBook.HasDiscount = radioButtonYes2.Checked;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
