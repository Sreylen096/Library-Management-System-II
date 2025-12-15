using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectLibrary.Models
{
    public class ReturnDetail
    {
        public int ReturnID { get; set; }
        public int BorrowID { get; set; }
        public int BookCode { get; set; }
        public string BookTitle { get; set; }
        public DateTime BorrowDate { get; set; }
        public DateTime DueDate { get; set; }
        public bool CheckRipped { get; set; }
        public decimal FineAmount { get; set; }
    }
}
