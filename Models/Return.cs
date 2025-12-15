using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectLibrary.Models
{
    public class Return
    {
        public int ReturnID { get; set; }
        public DateTime ReturnDate { get; set; }
        public short StaffID { get; set; }
        public int MemberID { get; set; }
    }
}
