using Microsoft.Data.SqlClient;
using ProjectLibrary.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace ProjectLibrary.Repositories
{
    public class BookRepository
    {
        public List<Book> GetAllBooks()
        {
            List<Book> books = new List<Book>();
            string query = @"SELECT * FROM vGetAllBooks";
            using (SqlCommand command = new SqlCommand(query, Helper.Connection))
            using (SqlDataReader reader = command.ExecuteReader())
            {
                command.CommandType = CommandType.Text;
                while (reader.Read())
                {
                    books.Add(new Book()
                    {
                        BookCode = (int)reader["BookCode"],
                        BookTitle = reader["BookTitle"].ToString(),
                        Genres = reader["Genres"].ToString(),
                        Author = reader["Author"].ToString(),
                        PublishYear = (short)reader["PublishYear"],
                        BookQty = (byte)reader["BookQty"],
                        //LateFee = (decimal)reader["LateFee"],
                        Price = (decimal)reader["Price"]
                    });
                }
            }
            return books;
        }
        public Book GetBookByCode(int bookCode)
        {
            // Assuming you have a database connection here or a list of books
            // Replace this with your data access logic, e.g., SQL or ORM query
            return GetAllBooks().FirstOrDefault(b => b.BookCode == bookCode);
        }
        public bool AddBook(Book book)
        {
            bool isSuccess = false;
            using (SqlCommand command = new SqlCommand("spInsertBook", Helper.Connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@BookTitle", book.BookTitle);
                command.Parameters.AddWithValue("@Genres", book.Genres);
                command.Parameters.AddWithValue("@Author", book.Author);
                command.Parameters.AddWithValue("@PublishYear", book.PublishYear);
                command.Parameters.AddWithValue("@BookQty", book.BookQty);
                //command.Parameters.AddWithValue("@LateFee", book.lateFee);
                command.Parameters.AddWithValue("@Price", book.Price);

                SqlParameter outputParam = new SqlParameter("@OutputMessage", SqlDbType.NVarChar, 255) { Direction = ParameterDirection.Output };
                command.Parameters.Add(outputParam);

                command.ExecuteNonQuery();

                //isSuccess = Convert.ToBoolean(command.Parameters["@OutputMessage"].Value);
                //int result = command.ExecuteNonQuery();

                //// Return true if the insert was successful
                //return result > 0;
                isSuccess = true;
            }
            return isSuccess;
        }
        public bool UpdateBook(Book book)
        {
            bool isSuccess = false;
            using (SqlCommand command = new SqlCommand("spUpdateBookByBookCode", Helper.Connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@BookCode", book.BookCode);
                command.Parameters.AddWithValue("@BookTitle", book.BookTitle);
                command.Parameters.AddWithValue("@Genres", book.Genres);
                command.Parameters.AddWithValue("@Author", book.Author);
                command.Parameters.AddWithValue("@BookQty", book.BookQty);
                command.Parameters.AddWithValue("@PublishYear", book.PublishYear);
                //command.Parameters.AddWithValue("@LateFee", book.lateFee);
                command.Parameters.AddWithValue("@Price", book.Price);

                //int result = command.ExecuteNonQuery();

                //// Return true if the update was successful
                //return result > 0;
                SqlParameter outputParam = new SqlParameter("@OutputMessage", SqlDbType.NVarChar, 255) { Direction = ParameterDirection.Output };
                command.Parameters.Add(outputParam);

                command.ExecuteNonQuery();

                //count = Convert.ToInt32(command.Parameters["@OutputMessage"].Value);
                isSuccess = true;
            }
            return isSuccess;
        }
        public bool DeleteBook(int bookId)
        {
            string query = "DELETE FROM tbBook WHERE BookCode = @BookId";
            using (SqlCommand command = new SqlCommand(query, Helper.Connection))
            {
                command.Parameters.AddWithValue("@BookId", bookId);

                int result = command.ExecuteNonQuery();

                // Return true if the delete was successful
                return result > 0;
            }
        }

        // Method to check if a book with the same title already exists
        public bool DoesBookExist(string title, string author)
        {
            string query = "SELECT COUNT(*) FROM tbBook WHERE BookTitle = @BookTitle AND Author = @Author";
            using (SqlCommand command = new SqlCommand(query, Helper.Connection))
            {
                command.Parameters.AddWithValue("@BookTitle", title);
                command.Parameters.AddWithValue("@Author", author);
                int count = (int)command.ExecuteScalar();

                // Return true if a book with the same title exists
                return count > 0;
            }
        }
        public bool Delete(int id)
        {
            bool isSuccess = false;

            using (SqlCommand command = new SqlCommand("spDeleteBook", Helper.Connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@BookCode", id);

                SqlParameter outputParam = new SqlParameter("@isSuccess", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                command.Parameters.Add(outputParam);

                command.ExecuteNonQuery();
                isSuccess = Convert.ToBoolean(command.Parameters["@isSuccess"].Value);
            }

            return isSuccess;
        }
    }
}
