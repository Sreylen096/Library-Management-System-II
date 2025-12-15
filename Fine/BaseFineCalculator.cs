using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectLibrary.Fine
{
    public class BaseFineCalculator : IFineCalculator
    {
        public virtual decimal CalculateFine(int borrowID, int bookCode, DateTime dueDate, DateTime returnDate)
        {
            if (returnDate <= dueDate)
                return 0; // No fine if returned on or before the due date.

            int daysLate = (returnDate - dueDate).Days;
            decimal lateFee = 1; // Assume $1 per day late fee.
            return daysLate * lateFee;
        }
    }

}
