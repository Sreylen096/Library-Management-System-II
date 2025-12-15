using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectLibrary.Forms.Suppliers.Strategies
{
    public class SearchSupplier : ISearchStrategy
    {
        public DataTable Search(string searchTerm)
        {
            string query = "SELECT * FROM fnSearchSuppliers (N'" + searchTerm + "');";
            return Helper.Search(query, "@Search", searchTerm);
        }
    }
}
