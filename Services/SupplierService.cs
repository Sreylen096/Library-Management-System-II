using ProjectLibrary.Repositories;
using ProjectLibrary.Models;
using System;
using System.Collections.Generic;

namespace ProjectLibrary.Services
{
    public class SupplierService
    {
        private readonly SupplierRepository _supplierRepository;

        public SupplierService()
        {
            _supplierRepository = new SupplierRepository();
        }

        public List<Supplier> GetAllSuppliers()
        {
            return _supplierRepository.GetAllSuppliers();
        }
        public Supplier GetSupplierByID(byte supplierId)
        {
            if (supplierId <= 0)
            {
                throw new ArgumentException("Supplier ID must be greater than 0.");
            }

            return _supplierRepository.GetSupplierByID(supplierId);
        }
        public Supplier GetSupplierByName(string supplierName)
        {
            return _supplierRepository.GetSupplierByName(supplierName);
        }
        public bool AddSupplier(Supplier supplier)
        {
            if (string.IsNullOrEmpty(supplier.SupplierName))
            {
                throw new ArgumentException("Supplier name is required.");
            }

            if (string.IsNullOrEmpty(supplier.SupplierAddr))
            {
                throw new ArgumentException("Supplier address is required.");
            }

            return _supplierRepository.AddSupplier(supplier);
        }

        public bool UpdateSupplier(Supplier supplier)
        {
            if (supplier.SupplierID <= 0)
            {
                throw new ArgumentException("Invalid Supplier ID.");
            }

            if (string.IsNullOrEmpty(supplier.SupplierName))
            {
                throw new ArgumentException("Supplier name is required.");
            }

            if (string.IsNullOrEmpty(supplier.SupplierAddr))
            {
                throw new ArgumentException("Supplier address is required.");
            }

            return _supplierRepository.UpdateSupplier(supplier);
        }

        public bool DeleteSupplier(byte supplierId)
        {
            if (supplierId <= 0)
            {
                throw new ArgumentException("Invalid Supplier ID.");
            }

            return _supplierRepository.DeleteSupplier(supplierId);
        }
    }
}
