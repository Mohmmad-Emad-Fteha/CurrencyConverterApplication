using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverterApplication 
{
    public class FavoritePairsService : IFavoritePairsService
    {
        public void Clear()
        {
            _favorites.Clear();
        }

        private static readonly FavoritePairsService _instance =
        new FavoritePairsService();
        private FavoritePairsService()
        {
        }

        public static FavoritePairsService Instance
        {
            get { return _instance; }
        }

        private readonly List<Tuple<string, string>> _favorites = new List<Tuple<string, string>>();
        public bool ContainsPair(string fromCurrency,string toCurrency)
        {
            return _favorites.Contains(
                Tuple.Create(fromCurrency, toCurrency)
            );
        }

        public bool AddPair(string fromCurrency,string toCurrency)
        {
            if (string.IsNullOrWhiteSpace(fromCurrency) ||
                string.IsNullOrWhiteSpace(toCurrency))
            {
                return false;
            }

            if (ContainsPair(fromCurrency, toCurrency))
                return false;

            _favorites.Add(
                Tuple.Create(fromCurrency, toCurrency)
            );

            return true;
        }

        public bool RemovePair(string fromCurrency,string toCurrency)
        {
            return _favorites.Remove(
                Tuple.Create(fromCurrency, toCurrency)
            );
        }

        public List<Tuple<string, string>> GetAllPairs()
        {
            return _favorites;
        }
    }
}
