using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectLibrary.Models
{
    public class User
    {
        public int UserID { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public short StaffID { get; set; }
        public string StaffName { get; set; }
        public string StaffPosition { get; set; }
        public bool Validate()
        {
            // UserID validation (non-negative)
            if (UserID < 0)
                return false;

            // UserName validation
            if (string.IsNullOrWhiteSpace(UserName) || UserName.Length < 3 || UserName.Length > 50)
                return false;

            // Password validation
            if (string.IsNullOrWhiteSpace(Password) || Password.Length < 8)
                return false;

            // StaffID validation (valid short range)
            if (StaffID < -32768 || StaffID > 32767)
                return false;

            // StaffName validation
            if (string.IsNullOrWhiteSpace(StaffName) || StaffName.Length > 100)
                return false;

            // StaffPosition validation
            if (string.IsNullOrWhiteSpace(StaffPosition) || StaffPosition.Length > 50)
                return false;

            return true;
        }

    }
}
