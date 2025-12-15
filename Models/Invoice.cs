using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectLibrary.Models
{
    public class Invoice
    {
        public int InvoiceNo { get; set; }
        public DateTime InvoiceDate { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public int ReturnID { get; set; }
        public short StaffID { get; set; }
        public string StaffName { get; set; } 
        public int MemberID { get; set; }

        public bool Validate()
        {
            // InvoiceNo validation (positive integer)
            if (InvoiceNo <= 0)
                return false;

            // InvoiceDate validation (should not be in the future)
            if (InvoiceDate > DateTime.Now)
                return false;

            // TotalAmount validation (should not be negative)
            if (TotalAmount < 0)
                return false;

            // PaidAmount validation (should not be negative and should not exceed TotalAmount)
            if (PaidAmount < 0 || PaidAmount > TotalAmount)
                return false;

            // ReturnID validation (if ReturnID is provided, it should refer to a valid return)
            if (ReturnID < 0) // Assuming 0 or a negative value means no return
                return false;

            // StaffID validation (valid short integer)
            if (StaffID < -32768 || StaffID > 32767)
                return false;

            // MemberID validation (positive integer)
            if (MemberID <= 0)
                return false;

            return true;
        }

    }
}
