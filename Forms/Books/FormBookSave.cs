using ProjectLibrary.Models;
using ProjectLibrary.Services;
using ProjectLibrary.Shares;
using System;

namespace ProjectLibrary
{
    public partial class FormBookSave : BaseFormSave
    {
        private Book _book;
        private readonly BookService _bookService = new BookService();

        public FormBookSave()
        {
            InitializeComponent();
            Helper.AttachNavigationEvents(this);
            btnCancel.Enabled = false;
        }

        public FormBookSave(Book book)
        {
            InitializeComponent();
            _book = book;
            PopulateFields();
            Helper.AttachNavigationEvents(this);
        }

        private void PopulateFields()
        {
            txtBookCode.Text = _book.BookCode.ToString();
            txtBookTitle.Text = _book.BookTitle;
            txtGenres.Text = _book.Genres;
            txtAuthor.Text = _book.Author;
            txtPublishYear.Text = _book.PublishYear.ToString();
            txtBookQty.Text = _book.BookQty.ToString();
            txtPrice.Text = _book.Price.ToString("F2");
            txtBookCode.ReadOnly = true;
        }

        protected override bool ValidateInputs(out string errorMessage)
        {
            if (!Helper.ValidateTextBoxes(txtBookTitle, txtGenres, txtAuthor, txtPublishYear, txtBookQty, txtPrice))
            {
                errorMessage = "Please fill in all required fields correctly.";
                return false;
            }
            errorMessage = null;
            return true;
        }

        protected override bool CreateOrUpdateEntity()
        {
            var newBook = new Book
            {
                BookTitle = txtBookTitle.Text.Trim(),
                Genres = txtGenres.Text.Trim(),
                Author = txtAuthor.Text.Trim(),
                PublishYear = int.TryParse(txtPublishYear.Text, out int year) ? year : 0,
                BookQty = byte.TryParse(txtBookQty.Text, out byte qty) ? qty : (byte)0,
                Price = decimal.TryParse(txtPrice.Text, out decimal price) ? price : 0
            };

            if (string.IsNullOrEmpty(txtBookCode.Text.Trim()))
            {
                return _bookService.AddBook(newBook);
            }
            else
            {
                newBook.BookCode = int.Parse(txtBookCode.Text.Trim());
                return _bookService.UpdateBook(newBook);
            }
        }
        protected override void Cancel(object sender, EventArgs e) => PopulateFields();
    }
}
