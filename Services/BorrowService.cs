using ProjectLibrary.Repositories;
using ProjectLibrary.Models;
using System;
using System.Data;

namespace ProjectLibrary.Services
{
    public class BorrowService
    {
        private readonly BorrowRepository _borrowRepository;

        // Constructor to inject the BorrowRepository
        public BorrowService()
        {
            _borrowRepository = new BorrowRepository();
        }

        // Service method to get borrow details by a custom query
        public DataTable GetBorrowDetails(string query)
        {
            return _borrowRepository.GetBorrowDetails(query);
        }

        // Service method to insert a new borrow record with details
        public int InsertBorrowWithDetails(Borrow borrow, DataTable bookDetailsTable, out int rowsAffected)
        {
            // You can add some validation or business logic before passing data to the repository
            if (borrow.BorrowDate == DateTime.MinValue)
            {
                throw new InvalidOperationException("Borrow date is required.");
            }

            if (borrow.MemberID <= 0 || borrow.StaffID <= 0)
            {
                throw new InvalidOperationException("Invalid member or staff ID.");
            }

            // Call the repository to perform the insert operation
            return _borrowRepository.InsertBorrowWithDetails(borrow, bookDetailsTable, out rowsAffected);
        }

        // Service method to update an existing borrow record
        public bool UpdateBorrow(Borrow borrow)
        {
            // You can add business validation here if needed
            if (borrow.BorrowID <= 0)
            {
                throw new InvalidOperationException("Invalid borrow ID.");
            }

            return _borrowRepository.UpdateBorrow(borrow);
        }

        // Service method to update borrow details (book-level details within a borrow record)
        public bool UpdateBorrowDetail(BorrowDetail borrowDetail)
        {
            if (borrowDetail.BorrowId <= 0 || borrowDetail.BookCode <= 0)
            {
                throw new InvalidOperationException("Invalid borrow or book ID.");
            }

            // Additional business logic can be placed here, such as ensuring the return date is in the future
            if (borrowDetail.DueDate <= DateTime.Now)
            {
                throw new InvalidOperationException("Return date must be in the future.");
            }

            return _borrowRepository.UpdateBorrowDetail(borrowDetail);
        }

        // Service method to delete a borrow detail (book from borrow record)
        public bool DeleteBorrowDetail(int borrowID, int bookCode)
        {
            if (borrowID <= 0 || bookCode <= 0)
            {
                throw new InvalidOperationException("Invalid borrow or book ID.");
            }

            return _borrowRepository.DeleteBorrowDetail(borrowID, bookCode);
        }

        // Service method to delete an entire borrow record
        public bool DeleteBorrow(int borrowID)
        {
            if (borrowID <= 0)
            {
                throw new InvalidOperationException("Invalid borrow ID.");
            }

            return _borrowRepository.DeleteBorrow(borrowID);
        }
    }
}
