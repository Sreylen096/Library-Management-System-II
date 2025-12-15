using System;

namespace ProjectLibrary.Models
{
    public class Borrow
    {
        public int BorrowID { get; set; }
        public DateTime BorrowDate { get; set; }
        public short StaffID { get; set; }
        public string StaffName { get; set; }
        public string StaffPosition { get; set; }
        public int MemberID { get; set; }
        public string MemberName { get; set; } = null;

        public bool Validate()
        {
            // BorrowID validation (positive integer)
            if (BorrowID <= 0)
                return false;

            // BorrowDate validation (should not be in the future)
            if (BorrowDate > DateTime.Now)
                return false;

            // StaffID validation (valid short integer)
            if (StaffID < -32768 || StaffID > 32767)
                return false;

            // StaffName validation (should not be null or empty)
            if (string.IsNullOrWhiteSpace(StaffName) || StaffName.Length < 3 || StaffName.Length > 100)
                return false;

            // StaffPosition validation (should not be null or empty)
            if (string.IsNullOrWhiteSpace(StaffPosition) || StaffPosition.Length < 3 || StaffPosition.Length > 50)
                return false;

            // MemberID validation (positive integer)
            if (MemberID <= 0)
                return false;

            // MemberName validation (if provided, should not be null or empty)
            if (MemberName != null && (string.IsNullOrWhiteSpace(MemberName) || MemberName.Length > 100))
                return false;

            return true;
        }

    }
}
