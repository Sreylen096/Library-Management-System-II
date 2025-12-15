using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectLibrary.Forms.Staffs.Strategies
{
    public class SearchStaff : ISearchStrategy
    {
        public DataTable Search(string searchTerm)
        {
            string query = "SELECT * FROM fnSearchStaffs (N'" + searchTerm + "');";
            return Helper.Search(query, "@Search", searchTerm);
        }
    }
}
