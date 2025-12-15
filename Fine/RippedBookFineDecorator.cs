using ProjectLibrary.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectLibrary.Fine
{
    public class RippedBookFineDecorator : FineDecorator
    {
        private  ReturnService _returnService;

        // Constructor expects an IReturnService, not just ReturnService
        public RippedBookFineDecorator(IFineCalculator fineCalculator, ReturnService returnService)
            : base(fineCalculator)
        {
            _returnService = returnService;
        }

        public override decimal CalculateFine(int borrowID, int bookCode, DateTime dueDate, DateTime returnDate)
        {
            decimal baseFine = base.CalculateFine(borrowID, bookCode, dueDate, returnDate);

            // Add additional fine if the book is ripped.
            decimal rippedFine = _returnService.GetBookPriceByBookCode(bookCode);
            return baseFine + rippedFine;
        }
    }
}
    
