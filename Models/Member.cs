using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectLibrary.Models
{
    public class Member:Person
    {
        public int MemberID { get; set; }
        public string MemberName { get; set; }
    }
}
