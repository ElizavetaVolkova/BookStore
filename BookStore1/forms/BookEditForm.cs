using BookStore.Classes;
namespace BookStore
{
    public partial class BookEditForm : Form
    {
        private Book book;
        private List<string> genres;

        public BookEditForm(Book book, List<string> genres)
        {
            InitializeComponent();
            saveButton.Click += saveButton_Click;
            cancelButton.Click += cancelButton_Click;
            deleteButton.Click += deleteButton_Click;

            this.book = book;
            this.genres = genres;

            genreComboBox.DataSource = new List<string>(genres);

            if (book != null)
            {
                titleInput.Text = book.Title;
                authorInput.Text = book.Author;
                genreComboBox.SelectedItem = book.Genre;

                if (book.HasDiscount)
                    studDiscYesButton.Checked = true;
                else
                    studDiscNoButton.Checked = true;
            }
            else
            {
                studDiscNoButton.Checked = true;
            }

            genreComboBox.DataSource = new List<string>(genres);

            if (book != null)
            {
                titleInput.Text = book.Title;
                authorInput.Text = book.Author;
                genreComboBox.SelectedItem = book.Genre;

                if (book.HasDiscount)
                    studDiscYesButton.Checked = true;
                else
                    studDiscNoButton.Checked = true;
            }
            else
            {
                studDiscNoButton.Checked = true;
            }
        }

        public Book GetBook()
        {
            bool hasDiscount = studDiscYesButton.Checked;

            return new Book(
                book?.Id ?? Guid.NewGuid(),
                titleInput.Text,
                authorInput.Text,
                genreComboBox.SelectedItem?.ToString(),
                hasDiscount
            );
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            if (book != null && MessageBox.Show("Удалить?", "", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                DialogResult = DialogResult.Abort; 
                Close();
            }
            else
            {
                MessageBox.Show("Книга ещё не создана!");
            }
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(titleInput.Text))
            {
                MessageBox.Show("Введите название книги!");
                return;
            }
            if (genreComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите жанр!");
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}