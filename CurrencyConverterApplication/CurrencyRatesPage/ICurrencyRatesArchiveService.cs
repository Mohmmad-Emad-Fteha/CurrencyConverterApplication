using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverterApplication
{
    internal interface ICurrencyRatesArchiveService
    {
        SortedList<DateTime, CurrencyRate> LoadAll();

        int ImportFiles(List<string> files);

        List<CurrencyRateRow> BuildRows(CurrencyRate rate);
    }
}
