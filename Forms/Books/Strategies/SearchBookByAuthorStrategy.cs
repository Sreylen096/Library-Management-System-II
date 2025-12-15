using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectLibrary.Forms.Books.Strategies
{
    public class SearchBookByAuthorStrategy : ISearchStrategy
    {
        public DataTable Search(string searchTerm)
        {
            string query = "SELECT * FROM fnSearchBookByAuthor (N'" + searchTerm + "');";
            return Helper.Search(query, "@Search", searchTerm);
        }
    }
}
