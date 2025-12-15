using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectLibrary.Forms.Members.Strategies
{
    public class SearchMember : ISearchStrategy
    {
        public DataTable Search(string searchTerm)
        {
            string query = "SELECT * FROM fnSearchMembers (N'" + searchTerm + "');";
            return Helper.Search(query, "@Search", searchTerm);
        }
    }   
}
