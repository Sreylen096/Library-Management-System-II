using ProjectLibrary.Repositories;
using ProjectLibrary.Models;
using System;
using System.Collections.Generic;

namespace ProjectLibrary.Services
{
    public class InvoiceService
    {
        private readonly InvoiceRepository _invoiceRepository;

        public InvoiceService()
        {
            _invoiceRepository = new InvoiceRepository();
        }

        public bool AddInvoice(Invoice invoice)
        {
            ValidateInvoice(invoice, isUpdate: false);
            return _invoiceRepository.AddInvoice(invoice);
        }

        public bool UpdateInvoice(Invoice invoice)
        {
            if (invoice.InvoiceNo <= 0)
            {
                throw new ArgumentException("Invoice number must be greater than 0.");
            }

            ValidateInvoice(invoice, isUpdate: true);
            return _invoiceRepository.UpdateInvoice(invoice);
        }

        public bool DeleteInvoice(int invoiceNo)
        {
            if (invoiceNo <= 0)
            {
                throw new ArgumentException("Invoice number must be greater than 0.");
            }

            return _invoiceRepository.DeleteInvoice(invoiceNo);
        }

        public List<Invoice> GetAllInvoices()
        {
            return _invoiceRepository.GetAllInvoices();
        }

        public Invoice GetInvoiceByNo(int invoiceNo)
        {
            if (invoiceNo <= 0)
            {
                throw new ArgumentException("Invoice number must be greater than 0.");
            }

            return _invoiceRepository.GetInvoiceByNo(invoiceNo);
        }

        private void ValidateInvoice(Invoice invoice, bool isUpdate)
        {
            if (invoice == null)
            {
                throw new ArgumentNullException(nameof(invoice), "Invoice cannot be null.");
            }

            if (invoice.TotalAmount <= 0)
            {
                throw new ArgumentException("Total amount must be greater than 0.");
            }

            if (invoice.MemberID <= 0)
            {
                throw new ArgumentException("Member ID must be valid.");
            }

            if (invoice.StaffID <= 0)
            {
                throw new ArgumentException("Staff ID must be valid.");
            }

            if (isUpdate && invoice.InvoiceNo <= 0)
            {
                throw new ArgumentException("Invoice number is required for updating.");
            }
        }
    }
}
