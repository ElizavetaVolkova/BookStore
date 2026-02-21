using BookStore.Classes;
using System;
using System.Windows.Forms;
using System.Collections.Generic;

namespace BookStore
{
    public partial class BookCardForm : Form
    {
        Catalog catalog = new Catalog();

        public BookCardForm()
        {
            InitializeComponent();

            if (authorComboBox == null || genreComboBox == null || booksGrid == null || titleComboBox == null)
            {
                MessageBox.Show("Данные не найдены!");
                return;
            }

            authorComboBox.SelectedIndexChanged += authorComboBox_SelectedIndexChanged;
            genreComboBox.SelectedIndexChanged += genreComboBox_SelectedIndexChanged;
            titleComboBox.SelectedIndexChanged += titleComboBox_SelectedIndexChanged;

            booksGrid.SelectionChanged += booksGrid_SelectionChanged;

            var titles = new List<string>();
            foreach (var book in catalog.Books.Values)
            {
                if (!titles.Contains(book.Title))
                    titles.Add(book.Title);
            }
            titles.Sort();

            titleComboBox.DataSource = titles;
            authorComboBox.DataSource = catalog.Authors;
            genreComboBox.DataSource = catalog.Genres;

            titleComboBox.SelectedIndex = -1;
            authorComboBox.SelectedIndex = -1; 
            genreComboBox.SelectedIndex = -1;  

            RefreshGrid();
        }

        void RefreshGrid()
        {
            string title = titleComboBox.SelectedItem?.ToString();
            string author = authorComboBox.SelectedItem?.ToString();
            string genre = genreComboBox.SelectedItem?.ToString();
            booksGrid.DataSource = catalog.GetBooks(author, genre);
        }

        void titleComboBox_SelectedIndexChanged(object sender, EventArgs e) => RefreshGrid();
        void authorComboBox_SelectedIndexChanged(object sender, EventArgs e) => RefreshGrid();
        void genreComboBox_SelectedIndexChanged(object sender, EventArgs e) => RefreshGrid();
        void booksGrid_SelectionChanged(object sender, EventArgs e)
        {
            if (booksGrid.CurrentRow?.DataBoundItem is Book book)
            {
                if (book.HasDiscount)
                {
                    discountYesButton.Checked = true;
                }
                else
                {
                    discountNoButton.Checked = true;
                }
            }
            else
            {
                discountYesButton.Checked = false;
                discountNoButton.Checked = false;
            }
        }

        void addToolMenu_Click(object sender, EventArgs e)
        {
            var form = new BookEditForm(null, catalog.Genres);
            if (form.ShowDialog() == DialogResult.OK)
            {
                catalog.Add(form.GetBook());
                RefreshGrid();
            }
        }
        void changeToolMenu_Click(object sender, EventArgs e)
        {
            if (booksGrid.CurrentRow?.DataBoundItem is Book book)
            {
                var form = new BookEditForm(book, catalog.Genres);
                var result = form.ShowDialog();

                if (result == DialogResult.OK)
                {
                    catalog.Update(form.GetBook());
                    RefreshGrid();
                }
                else if (result == DialogResult.Abort)
                {
                    catalog.Remove(book.Id);
                    RefreshGrid();
                }
            }
            else
            {
                MessageBox.Show("Выберите книгу!");
            }
        }

        void removeToolMenu_Click(object sender, EventArgs e)
        {
            if (booksGrid.CurrentRow?.DataBoundItem is Book book)
            {
                if (MessageBox.Show("Удалить?", "", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    catalog.Remove(book.Id);
                    RefreshGrid();
                }
            }
            else
            {
                MessageBox.Show("Выберите книгу!");
            }
        }

        void closeToolMenu_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

    }
}