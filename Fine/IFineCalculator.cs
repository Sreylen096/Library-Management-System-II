using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectLibrary.Fine
{
    public interface IFineCalculator
    {
        decimal CalculateFine(int borrowID, int bookCode, DateTime dueDate, DateTime returnDate);
    }

}
