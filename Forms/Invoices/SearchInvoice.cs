using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectLibrary.Forms.Invoices
{
    public class SearchInvoice : ISearchStrategy
    {
        public DataTable Search(string searchTerm)
        {
            string query = "SELECT * FROM fnSearchInvoice (N'" + searchTerm + "');";
            return Helper.Search(query, "@Search", searchTerm);
        }
    }
}
