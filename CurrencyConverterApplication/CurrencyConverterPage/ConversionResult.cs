using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverterApplication
{
    public class ConversionResult
    {
        public decimal Amount { get; private set; }

        public decimal ExchangeRate { get; private set; }

        public decimal ConvertedAmount { get; private set; }

        public string FromCurrency { get; private set; }

        public string ToCurrency { get; private set; }

        public ConversionResult(decimal amount,decimal exchangeRate,decimal convertedAmount,string fromCurrency,string toCurrency)
        {
            Amount = amount;
            ExchangeRate = exchangeRate;
            ConvertedAmount = convertedAmount;
            FromCurrency = fromCurrency;
            ToCurrency = toCurrency;
        }
    }
}
