using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectLibrary
{
    public interface ISearchStrategy
    {
        DataTable Search(string searchTerm);
    }
}
