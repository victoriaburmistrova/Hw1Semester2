using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
namespace Bookstore
{
    public partial class Form1 : Form
    {
        List<Book> books = new List<Book>();
        List<Author> authors = new List<Author>();
        List<Genre> genres = new List<Genre>();

        public Form1()
        {
            InitializeComponent();
            
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            authors = new List<Author>();
            genres = new List<Genre>();
            books = new List<Book>();

            // ---------- АВТОРЫ ----------
            string[] authorLines = File.ReadAllLines(@"C:\Users\vlapt\source\repos\homework1\Bookstore\bin\Debug\Authors.txt");
            foreach (string authorLine in authorLines)
            {
                string[] authorParts = authorLine.Split(new char[] { '.' }, 2);


                int authorId = int.Parse(authorParts[0]);
                string authorName = authorParts[1].Trim();

                Author author = new Author();
                author.Id = authorId;
                author.Name = authorName;

                authors.Add(author);
            }

            // ---------- ЖАНРЫ ----------
            string[] genreLines = File.ReadAllLines(@"C:\Users\vlapt\source\repos\homework1\Bookstore\bin\Debug\Genres.txt");
            foreach (string genreLine in genreLines)
            {
                string[] genreParts = genreLine.Split(new char[] { '.' }, 2);


                int genreId = int.Parse(genreParts[0]);
                string genreName = genreParts[1].Trim();

                Genre genre = new Genre();
                genre.Id = genreId;
                genre.Name = genreName;

                genres.Add(genre);
            }

            // ---------- КНИГИ ----------
            string[] bookLines = File.ReadAllLines(@"C:\Users\vlapt\source\repos\homework1\Bookstore\bin\Debug\Books.txt");
            foreach (string bookLine in bookLines)
            {
                string[] bookParts = bookLine.Split(',');
                string[] idAndTitleParts = bookParts[0].Split(new char[] { '.' }, 2);

                int bookId = int.Parse(idAndTitleParts[0]);
                string bookTitle = idAndTitleParts[1].Trim();
                int authorIdFromFile = int.Parse(bookParts[1]);
                int genreIdFromFile = int.Parse(bookParts[2]);
                bool hasDiscount = bool.Parse(bookParts[3]);

                Author selectedAuthor = null;
                foreach (Author currentAuthor in authors)
                {
                    if (currentAuthor.Id == authorIdFromFile)
                    {
                        selectedAuthor = currentAuthor;
                        break;
                    }
                }

                Genre selectedGenre = null;
                foreach (Genre currentGenre in genres)
                {
                    if (currentGenre.Id == genreIdFromFile)
                    {
                        selectedGenre = currentGenre;
                        break;
                    }
                }

                Book book = new Book();
                book.Id = bookId;
                book.Title = bookTitle;
                book.Author = selectedAuthor;
                book.Genre = selectedGenre;
                book.HasDiscount = hasDiscount;

                books.Add(book);
            }

            dataGridViewBooks.DataSource = books;
            comboBoxAuthor.DataSource = authors;
            comboBoxAuthor.DisplayMember = "Name";

            comboBoxGenre.DataSource = genres;
            comboBoxGenre.DisplayMember = "Name";
        }
        private void ClearFields()
        {
            textTitle.Clear();
            comboBoxAuthor.SelectedIndex = -1;
            comboBoxGenre.SelectedIndex = -1;
            radioButtonYes.Checked = false;
            radioButtonNo.Checked = false;
        }
        private void dataGridViewBooks_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewBooks.CurrentRow == null)
            {
                ClearFields();
                return;
            }

            if (dataGridViewBooks.CurrentRow.Index < 0 ||
                dataGridViewBooks.CurrentRow.Index >= books.Count)
            {
                ClearFields();
                return;
            }

            Book book = dataGridViewBooks.CurrentRow.DataBoundItem as Book;

            if (book == null)
            {
                ClearFields();
                return;
            }

            textTitle.Text = book.Title;

            foreach (Author author in authors)
            {
                if (book.Author != null && author.Id == book.Author.Id)
                {
                    comboBoxAuthor.SelectedItem = author;
                    break;
                }
            }

            foreach (Genre genre in genres)
            {
                if (book.Genre != null && genre.Id == book.Genre.Id)
                {
                    comboBoxGenre.SelectedItem = genre;
                    break;
                }
            }

            radioButtonYes.Checked = book.HasDiscount;
            radioButtonNo.Checked = !book.HasDiscount;
        }
        private void добавитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form2 form = new Form2();
            form.Authors = authors;
            form.Genres = genres;
            if (form.ShowDialog() == DialogResult.OK)
            {
                int newId = books.Count > 0 ? books.Max(b => b.Id) + 1 : 1;
                form.CurrentBook.Id = newId;

                books.Add(form.CurrentBook);

                dataGridViewBooks.DataSource = null;
                dataGridViewBooks.DataSource = books;
            }

        }
        private void изменитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridViewBooks.CurrentRow?.DataBoundItem is Book book)
            {
                Form2 form = new Form2();
                form.CurrentBook = book;       
                form.Authors = authors;       
                form.Genres = genres;      

                if (form.ShowDialog() == DialogResult.OK)
                {
                    dataGridViewBooks.Refresh(); 
                }
            }
        }
        private void удалитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridViewBooks.CurrentRow?.DataBoundItem is Book book)
            {
                books.Remove(book);

                dataGridViewBooks.DataSource = null;
                dataGridViewBooks.DataSource = books;

                if (books.Count == 0)
                    ClearFields();
            }
        }   
    }
}
