using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectLibrary.Models
{
    public class Staff : Person
    {
        //public short StaffID { get; set; }
        public string StaffName { get; set; }
        public string StaffPosition { get; set; }
        public string HouseNo { get; set; }
        public string StreetNo { get; set; }
        public string ContactNumber { get; set; }
        public string PersonalNumber { get; set; }
        public decimal Salary { get; set; }
        public DateTime HiredDate { get; set; }
        //public Image? Photo { get; set; }
        public bool StopWork { get; set; }

        public bool IsValid()
        {
            //if (string.IsNullOrWhiteSpace(StaffName) || StaffName.Length < 3)
            //    throw new ArgumentException("Staff name must be at least 3 characters.");

            if (string.IsNullOrWhiteSpace(StaffPosition))
                throw new ArgumentException("Staff position is required.");

            if (!decimal.TryParse(Salary.ToString(), out _) || Salary < 0)
                throw new ArgumentException("Salary must be a positive value.");

            if (HiredDate > DateTime.Now)
                throw new ArgumentException("Hired date cannot be in the future.");

            if (StopWork && HiredDate > DateTime.Now.AddYears(-1))
                throw new ArgumentException("Cannot mark staff as stopped if hired less than 1 year ago.");

            // Additional validations for contact numbers if needed
            return true;
        }
    }
}
