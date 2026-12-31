using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverterApplication
{
    internal interface ICurrencyConversionService
    {
        bool TryConvert(
        CurrencyRate latestRate,
        decimal amount,
        string fromCurrency,
        string toCurrency,
        out ConversionResult result,
        out string errorMessage);
    }
}
