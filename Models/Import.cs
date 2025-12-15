using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectLibrary.Models
{
    public class Import
    {
        public int ImportID { get; set; }
        public DateTime ImportDate { get; set; }
        public decimal TotalAmount { get; set; } = 0;
        public byte SupplierID { get; set; }
        public string SupplierName { get; set; }
        public short StaffID { get; set; }
        public string StaffName { get; set; }
        public string StaffPosition { get; set; }
    }
}
