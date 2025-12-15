using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectLibrary.Forms.Books.Strategies
{
    public class SearchBookByTitleStrategy : ISearchStrategy
    {
        public DataTable Search(string searchTerm)
        {
            string query = "SELECT * FROM fnSearchBookByBookTitle (N'" + searchTerm + "');";
            return Helper.Search(query, "@Search", searchTerm);
        }   
    }
}
