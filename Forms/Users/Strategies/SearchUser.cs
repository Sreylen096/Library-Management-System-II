using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectLibrary.Forms.Users.Strategies
{
    public class SearchUser : ISearchStrategy
    {
        public DataTable Search(string searchTerm)
        {
            string query = "SELECT * FROM fnSearchUsers (N'" + searchTerm + "');";
            return Helper.Search(query, "@Search", searchTerm);
        }
    }
}
