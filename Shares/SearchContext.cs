using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectLibrary.Shares
{
    public class SearchContext
    {
        private ISearchStrategy _strategy;

        public SearchContext(ISearchStrategy strategy)
        {
            _strategy = strategy;
        }

        public void SetStrategy(ISearchStrategy strategy)
        {
            _strategy = strategy;
        }
        public DataTable ExecuteSearch(string searchTerm)
        {
            return _strategy.Search(searchTerm);
        }

    }
}
