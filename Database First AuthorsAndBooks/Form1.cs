using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Database_First_AuthorsAndBooks
{
    public partial class Form1 : Form
    {
        AuthorsAndBooksContext AuthorsAndBooks;
        public Form1()
        {
            InitializeComponent();
            AuthorsAndBooks = new AuthorsAndBooksContext();
            comboBox1.DataSource = AuthorsAndBooks.Authors.ToList();
            comboBox1.DisplayMember = "FullName";
            listBox1.DataSource = AuthorsAndBooks.Books.ToList();
            listBox1.DisplayMember = "Name";
            this.Check_AuthorBook();
        }

        private void Check_AuthorBook()
        {
            if (checkBox1.Checked)
            {
                var BooksFilter = from author in AuthorsAndBooks.Authors
                                  join book in AuthorsAndBooks.Books on author.Id equals book.AuthorId
                                  where author.FullName == comboBox1.Text
                                  select book;
                listBox1.DataSource = BooksFilter.ToList();
                listBox1.DisplayMember = "Name";
            }
            else
            {
                listBox1.DataSource = AuthorsAndBooks.Books.ToList();
                listBox1.DisplayMember = "Name";
            }
        }

        private void ShowAllAuthors()
        {
            comboBox1.DataSource = AuthorsAndBooks.Authors.ToList();
            comboBox1.DisplayMember = "FullName";
        }

        private void Click_AddAuthor(object sender, EventArgs e)
        {
            Author author = new Author();
            Form2 frm = new Form2(author, true);
            DialogResult result = frm.ShowDialog();
            if (result == DialogResult.OK)
            {
                AuthorsAndBooks.Authors.Add(author);
                AuthorsAndBooks.SaveChanges();
                this.ShowAllAuthors();
                comboBox1.SelectedItem = author;
                this.Check_AuthorBook();
            }
        }

        private void Click_EditAuthor(object sender, EventArgs e)
        {
            Author? author = comboBox1.SelectedItem as Author;
            if (author != null)
            {
                Form2 frm = new Form2(author, false);
                DialogResult result = frm.ShowDialog();
                if (result == DialogResult.OK)
                {
                    AuthorsAndBooks.SaveChanges();
                    this.ShowAllAuthors();
                    comboBox1.SelectedItem = author;
                    this.Check_AuthorBook();
                }
            }
        }

        private void Click_RemoveAuthor(object sender, EventArgs e)
        {
            Author? author = comboBox1.SelectedItem as Author;
            if (author != null)
            {
                DialogResult result = MessageBox.Show("Ви дійсно бажаєте видалити автора", "Видалення автора", MessageBoxButtons.OKCancel,
                    MessageBoxIcon.Question);
                if (result == DialogResult.OK)
                {
                    AuthorsAndBooks.Authors.RemoveRange(author);
                    AuthorsAndBooks.SaveChanges();
                    this.ShowAllAuthors();
                    this.Check_AuthorBook();
                }
            }
        }

        private void Click_AddBook(object sender, EventArgs e)
        {
            Book book = new Book();
            Author? author = comboBox1.SelectedItem as Author;
            book.Author = author;
            book.AuthorId = author?.Id;
            Form2 frm = new Form2(book, true);
            DialogResult result = frm.ShowDialog();
            if (result == DialogResult.OK)
            {
                AuthorsAndBooks.Books.Add(book);
                AuthorsAndBooks.SaveChanges();
                this.Check_AuthorBook();
            }
        }

        private void Click_RemoveBook(object sender, EventArgs e)
        {
            Book? book = listBox1.SelectedItem as Book;
            if (book != null)
            {
                DialogResult result = MessageBox.Show("Ви дійсно бажаєте видалити книгу", "Видалення книги", MessageBoxButtons.OKCancel,
                   MessageBoxIcon.Question);
                if (result == DialogResult.OK)
                {
                    AuthorsAndBooks.Books.RemoveRange(book);
                    AuthorsAndBooks.SaveChanges();
                    this.Check_AuthorBook();
                }
            }
        }

        private void Click_EditBook(object sender, EventArgs e)
        {
            Book? book = listBox1.SelectedItem as Book;
            if (book != null)
            {
                Form2 frm = new(book, false);
                DialogResult result = frm.ShowDialog();
                if (result == DialogResult.OK)
                {
                    AuthorsAndBooks.SaveChanges();
                    this.Check_AuthorBook();
                }
            }
        }

        private void Check_Author(object sender, EventArgs e)
        {
            this.Check_AuthorBook();
        }

        private void Click_End(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Завершити роботу", "", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (result == DialogResult.OK)
            {
                AuthorsAndBooks.Dispose();
                Application.Exit();
            }
        }
    }
}
