using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverterApplication
{
    public interface IFavoritePairsService
    {
        void Clear();
        bool AddPair(string fromCurrency, string toCurrency);

        bool RemovePair(string fromCurrency, string toCurrency);

        List<Tuple<string, string>> GetAllPairs();

        bool ContainsPair(string fromCurrency, string toCurrency);
    }
}
