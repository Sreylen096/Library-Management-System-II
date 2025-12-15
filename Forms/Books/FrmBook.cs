using System;
using System.Data;
using System.Windows.Forms;
using ProjectLibrary.Models;
using ProjectLibrary.Services;
using ProjectLibrary.Forms.Book;
using ProjectLibrary.Forms;
using System.Collections.Generic;
using System.Linq;
using ProjectLibrary.Forms.Books.Strategies;
using ProjectLibrary.Shares;

namespace ProjectLibrary
{
    public partial class FrmBook : FrmBase
    {
        private BookService bookService = new BookService();
        private static List<string> cachedAuthors = null;
        public FrmBook()
        {
            InitializeComponent();
            InitializeDataLoader(dgvBook);
        }
        private void RefreshForm()
        {
            dgvBook.DataSource = null;
            var books = bookService.GetAllBooks();
            dgvBook.DataSource = books;
            dgvBook.Refresh();

            var (totalCount, borrow, expire) = GetBookCounts();

            lblBookCount.Text = $"{totalCount}";
            lblBorrow.Text = $"{borrow}";
            lblExpire.Text = $"{expire}";
            lblCount.Text = $"{totalCount}";
            dgvBook.ClearSelection();
            txtSearch.Text = "";
        }
        private void LoadBookView()
        {
            dataLoader.LoadData("Book", EditBook, DeleteBook); 
            var (totalCount, borrow, expire) = GetBookCounts();

            lblBookCount.Text = $"{totalCount}";
            lblBorrow.Text = $"{borrow}";
            lblExpire.Text = $"{expire}";
            lblCount.Text = $"{totalCount}";
        }
        private void EditBook(dynamic bookCode)
        {
            var book = dataLoader.GetEntityById<Book>(bookCode);
            if (book == null) return;

            FormBookSave editForm = new FormBookSave(book);
            editForm.ShowDialog();
            RefreshForm();
        }

        private void DeleteBook(dynamic bookCode)
        {
            var result = MessageBox.Show(
                 "Are you sure you want to delete this book?",
                 "Confirm Delete",
                 MessageBoxButtons.YesNo,
                 MessageBoxIcon.Warning
             );

            if (result == DialogResult.Yes)
            {
                bool isDeleted = dataLoader.DeleteEntityById<Book>(bookCode);

                if (isDeleted)
                {
                    Helper.ShowSuccess("Member was deleted successfully.", "Deleting Member");
                    RefreshForm();
                }
                else
                {
                    Helper.ShowError("Failed to delete the member. Please try again.", "Error Deleting Member");
                }
            }
        }

        private void FrmBook_Load(object sender, EventArgs e)
        {
            LoadBookView();
            cachedAuthors = Helper.GetAllAuthorNames();
        }

        private void BtnBorrowBook_Click(object sender, EventArgs e)
        {
            FormBorrowBook formBorrowBook = new FormBorrowBook();
            formBorrowBook.ShowDialog();
            RefreshForm();
        }

        private void BtnReturnBook_Click(object sender, EventArgs e)
        {
            FormReturnBook formReturnBook = new FormReturnBook();
            formReturnBook.ShowDialog();
            RefreshForm();
        }
        private void BtnInsert_Click(object sender, EventArgs e)
        {
            FormBookSave formbook = new FormBookSave();
            formbook.ShowDialog();
            RefreshForm();
        }
        private void btnImportBook_Click(object sender, EventArgs e)
        {
            FormImportBook formImportBook = new FormImportBook();
            formImportBook.ShowDialog();
            RefreshForm();
        }
        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (string.IsNullOrEmpty(txtSearch.Text.Trim()))
                {
                    Helper.ShowMessage("Please input Book title, Book Code, or Author name to search!", "Search Book", txtSearch);
                    return;
                }

                string searchTerm = txtSearch.Text.Trim();

                ISearchStrategy strategy;

                // Check for BookCode (all digits)
                if (searchTerm.All(char.IsDigit))
                {
                    strategy = new SearchBookByCodeStrategy();
                }
                // Check for Author (known authors from database)
                else if (IsKnownAuthor(searchTerm))
                {
                    strategy = new SearchBookByAuthorStrategy();
                }
                // Default to Title search
                else
                {
                    strategy = new SearchBookByTitleStrategy();
                }

                // Create a context with the selected strategy
                SearchContext context = new SearchContext(strategy);

                // Execute search using the context
                DataTable results = context.ExecuteSearch(searchTerm);

                if (results != null && results.Rows.Count > 0)
                {
                    dgvBook.DataSource = results; // Bind data to DataGridView
                    dgvBook.ClearSelection(); // Clear any existing selection
                    dgvBook.Refresh(); // Refresh the DataGridView to reflect the changes
                }
                else
                {
                    dgvBook.DataSource = null; // Clear data if no results
                    MessageBox.Show($"No Book found for the given search: {searchTerm}.", "Search Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtSearch.Clear(); // Optionally clear the search box
                }

                e.SuppressKeyPress = true; // Prevent the 'ding' sound from pressing Enter
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtSearch.Text.Trim()))
            {
                RefreshForm();
            }
            else
            {
                string searchTerm = txtSearch.Text.Trim();

                ISearchStrategy strategy;

                if(searchTerm.All(char.IsDigit))
                {
                    strategy = new SearchBookByCodeStrategy();
                }
                else if (IsKnownAuthor(searchTerm))
                {
                    strategy = new SearchBookByAuthorStrategy();
                }
                else
                {
                    strategy = new SearchBookByTitleStrategy();
                }

                // Create a context with the strategy
                SearchContext context = new SearchContext(strategy);
                DataTable results = context.ExecuteSearch(searchTerm);

                // Bind results to the DataGridView
                dgvBook.DataSource = null;
                dgvBook.DataSource = results;
                dgvBook.ClearSelection();
                dgvBook.Refresh();
            }
        }

        private bool IsKnownAuthor(string searchTerm)
        {
            if (cachedAuthors == null)
            {
                cachedAuthors = Helper.GetAllAuthorNames(); // returns List<string>
            }

            return cachedAuthors.Any(author =>
                author != null &&
                author.IndexOf(searchTerm, StringComparison.OrdinalIgnoreCase) >= 0);
        }

    }
}
