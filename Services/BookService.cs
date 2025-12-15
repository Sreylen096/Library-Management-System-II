using ProjectLibrary.Repositories;
using ProjectLibrary.Models;
using System;
using System.Collections.Generic;

namespace ProjectLibrary.Services
{
    public class BookService
    {
        private BookRepository _repository;

        public BookService()
        {
            _repository = new BookRepository();
        }
        public Book GetBookByCode(int bookCode)
        {
            return _repository.GetBookByCode(bookCode);
        }

        // Service method to get all books, possibly with additional business logic
        public List<Book> GetAllBooks()
        {
            // Add any business logic here, if necessary
            return _repository.GetAllBooks();
        }
        public bool AddBook(Book book)
        {
            // Business rule validation
            if (string.IsNullOrWhiteSpace(book.BookTitle) || string.IsNullOrWhiteSpace(book.Author))
            {
                throw new ArgumentException("Book title or Author cannot be empty.");
            }

            if (book.Price <= 0)
            {
                throw new ArgumentException("Price must be a positive number.");
            }

            if (_repository.DoesBookExist(book.BookTitle, book.Author))
            {
                throw new ArgumentException("A book with the same title already exists.");
            }

            // Call repository to insert the book if all validations pass
            return _repository.AddBook(book);
        }

        public bool UpdateBook(Book book)
        {
            // Business rule validation
            if (string.IsNullOrWhiteSpace(book.BookTitle))
            {
                throw new ArgumentException("Book title cannot be empty.");
            }

            if (book.Price <= 0)
            {
                throw new ArgumentException("Price must be a positive number.");
            }
            string query = "SELECT * FROM vGetBookTitle WHERE BookCode = @BookCode";
            // Check if the book exists in the database before updating
            var existingBook = Helper.Search(query, "@BookCode", book.BookCode);
            if (existingBook == null)
            {
                throw new ArgumentException("Book does not exist.");
            }

            // Ensure that no other book with the same title already exists
            //if (_repository.DoesOtherBookWithSameTitleExist(book.BookCode, book.BookTitle))
            //{
            //    throw new ArgumentException("Another book with the same title already exists.");
            //}

            // Call repository to update the book
            return _repository.UpdateBook(book);
        }
        public bool DeleteBook(int id)
        {
            return _repository.Delete(id);
        }
        //public bool DeleteBook(int bookId)
        //{
        //    string query = "SELECT * FROM tbBook WHERE BookCode = @BookCode";
        //    // Check if the book exists in the database before deletion
        //    var existingBook = _repository.SearchByID(query, "@BookCode", bookId);
        //    if (existingBook == null)
        //    {
        //        throw new ArgumentException("Book does not exist.");
        //    }

        //    // Call repository to delete the book
        //    return _repository.DeleteBook(bookId);
        //}

        // Service method to add a book
        //public bool AddBook(Book book)
        //{
        //    // Business logic: Validate book data before saving
        //    if (string.IsNullOrEmpty(book.Title) || book.Price <= 0)
        //    {
        //        throw new ArgumentException("Invalid book data");
        //    }

        //    // If validation is passed, call repository to save the book
        //    return _repository.AddBook(book);
        //}

        // Add more methods for UpdateBook, DeleteBook, etc.
    }
}
