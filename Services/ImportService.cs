using ProjectLibrary.Repositories;
using ProjectLibrary.Models;
using System;
using System.Data;

namespace ProjectLibrary.Services
{
    public class ImportService
    {
        private readonly ImportRepository _importRepository;

        // Constructor to inject the ImportRepository
        public ImportService()
        {
            _importRepository = new ImportRepository();
        }

        // Service method to get import details by a custom query
        public DataTable GetImportDetails(string query)
        {
            return _importRepository.GetImportDetails(query);
        }

        // Service method to insert a new import record with details
        public int InsertImportWithDetails(Import import, DataTable bookDetailsTable, out int rowsAffected)
        {
            if (import.ImportDate == DateTime.MinValue)
            {
                throw new InvalidOperationException("Import date is required.");
            }

            if (import.SupplierID <= 0 || import.StaffID <= 0)
            {
                throw new InvalidOperationException("Invalid supplier or staff ID.");
            }

            return _importRepository.InsertImportWithDetails(import, bookDetailsTable, out rowsAffected);
        }

        public bool InsertExistedImportDetail(ImportDetail importDetail)
        {
            if (importDetail.ImportID <= 0 || importDetail.BookCode <= 0)
            {
                throw new InvalidOperationException("Invalid import or book ID.");
            }

            if (importDetail.UnitPrice <= 0)
            {
                throw new InvalidOperationException("Unit price must be greater than zero.");
            }
            return _importRepository.InsertExistedImportDetail(importDetail);
        }

        // Service method to update an existing import record
        public bool UpdateImport(Import import)
        {
            if (import.ImportID <= 0)
            {
                throw new InvalidOperationException("Invalid import ID.");
            }

            return _importRepository.UpdateImport(import);
        }

        // Service method to update import detail (book-level details within an import record)
        public bool UpdateImportDetail(ImportDetail importDetail)
        {
            if (importDetail.ImportID <= 0 || importDetail.BookCode <= 0)
            {
                throw new InvalidOperationException("Invalid import or book ID.");
            }

            if (importDetail.UnitPrice <= 0)
            {
                throw new InvalidOperationException("Unit price must be greater than zero.");
            }

            return _importRepository.UpdateImportDetail(importDetail);
        }

        // Service method to delete an import detail (book from import record)
        public bool DeleteImportDetail(int importID, int bookCode)
        {
            if (importID <= 0 || bookCode <= 0)
            {
                throw new InvalidOperationException("Invalid import or book ID.");
            }

            return _importRepository.DeleteImportDetail(importID, bookCode);
        }

        // Service method to delete an entire import record
        public bool DeleteImport(int importID)
        {
            if (importID <= 0)
            {
                throw new InvalidOperationException("Invalid import ID.");
            }

            return _importRepository.DeleteImport(importID);
        }
    }
}
