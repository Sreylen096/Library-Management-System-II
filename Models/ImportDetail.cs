using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectLibrary.Models
{
    public class ImportDetail
    {
        public int ImportID { get; set; }
        public int BookCode { get; set; }
        public string BookTitle { get; set; }
        public byte ImportQty { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Amount { get; set; }
    }
}
