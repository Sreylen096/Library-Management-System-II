using ProjectLibrary.Repositories;
using ProjectLibrary.Models;
using System;
using System.Data;

namespace ProjectLibrary.Services
{
    public class ReturnService
    {
        private readonly ReturnRepository _returnRepository;

        // Constructor to inject the ReturnRepository
        public ReturnService()
        {
            _returnRepository = new ReturnRepository();
        }

        // Service method to get return details by a custom query
        public DataTable GetReturnDetails(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                throw new ArgumentException("Query cannot be null or empty.");
            }

            return _returnRepository.GetReturnDetails(query);
        }

        // Service method to get the price of a book by its BookCode
        public decimal GetBookPriceByBookCode(int bookCode)
        {
            if (bookCode <= 0)
            {
                throw new ArgumentException("Book code must be a positive integer.");
            }

            return _returnRepository.GetBookPriceByBookCode(bookCode);
        }

        // Service method to get late fee by BookCode
        public decimal GetLateFeeByBookCode(int bookCode)
        {
            if (bookCode <= 0)
            {
                throw new ArgumentException("Book code must be a positive integer.");
            }

            return _returnRepository.GetLateFeeByBookCode(bookCode);
        }

        // Service method to get borrow and due date by BorrowID and BookCode
        public ReturnDetail GetBorrowAndDueDateByBorrowID(int borrowID, int bookCode)
        {
            if (borrowID <= 0 || bookCode <= 0)
            {
                throw new ArgumentException("Borrow ID and Book code must be positive integers.");
            }

            return _returnRepository.GetBorrowAndDueDateByBorrowID(borrowID, bookCode);
        }

        // Service method to insert a return record with details
        public int InsertReturnWithDetails(Return r, DataTable returnDetail, out int rowsAffected)
        {
            if (returnDetail == null || returnDetail.Rows.Count == 0)
            {
                throw new ArgumentException("Return details table cannot be null or empty.");
            }

            return _returnRepository.InsertReturnWithDetails(r, returnDetail, out rowsAffected);
        }
        public bool InsertExistedReturnDetail(ReturnDetail returnDetail)
        {
            // Validate the input
            if (returnDetail.ReturnID <= 0 || returnDetail.BookCode <= 0)
            {
                throw new InvalidOperationException("Invalid return or book ID.");
            }

            if (returnDetail.FineAmount < 0)
            {
                throw new InvalidOperationException("Fine amount cannot be negative.");
            }

            return _returnRepository.InsertExistedReturnDetail(returnDetail);
        }


        // Service method to update an existing return record
        public bool UpdateReturn(Return r)
        {
            if (r == null)
            {
                throw new ArgumentNullException(nameof(r), "Return object cannot be null.");
            }
            return _returnRepository.UpdateReturn(r);
        }

        // Service method to update return details (book-level details within a return record)
        public bool UpdateReturnDetail(ReturnDetail returnDetail)
        {
            if (returnDetail == null)
            {
                throw new ArgumentNullException(nameof(returnDetail), "ReturnDetail object cannot be null.");
            }
            return _returnRepository.UpdateReturnDetail(returnDetail);
        }

        // Service method to delete return detail (a book from a return record)
        public bool DeleteReturnDetail(int returnID, int bookCode)
        {
            if (returnID <= 0 || bookCode <= 0)
            {
                throw new InvalidOperationException("Invalid return or book ID.");
            }

            return _returnRepository.DeleteReturnDetail(returnID, bookCode);
        }

        // Service method to delete an entire return record
        public bool DeleteReturn(int returnID)
        {
            if (returnID <= 0)
            {
                throw new InvalidOperationException("Invalid return ID.");
            }

            return _returnRepository.DeleteReturn(returnID);
        }
    }
}
