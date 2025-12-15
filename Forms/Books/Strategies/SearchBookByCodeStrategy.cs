using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProjectLibrary.Shares;

namespace ProjectLibrary
{
    public class SearchBookByCodeStrategy : ISearchStrategy
    {
        public DataTable Search(string searchTerm)
        {
            string query = "SELECT * FROM fnSearchBookByBookCode (N'" + searchTerm + "');";
            return Helper.Search(query, "@Search", searchTerm);
        }   
    }
}
