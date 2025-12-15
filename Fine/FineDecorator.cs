using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectLibrary.Fine
{
    public abstract class FineDecorator : IFineCalculator
    {
        protected IFineCalculator _innerFineCalculator;

        public FineDecorator(IFineCalculator fineCalculator)
        {
            _innerFineCalculator = fineCalculator;
        }

        public virtual decimal CalculateFine(int borrowID, int bookCode, DateTime dueDate, DateTime returnDate)
        {
            return _innerFineCalculator.CalculateFine(borrowID, bookCode, dueDate, returnDate);
        }
    }

}
