using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverterApplication
{
    internal class CurrencyConversionService : ICurrencyConversionService
    {
        public bool TryConvert(CurrencyRate latestRate,decimal amount,string fromCurrency,string toCurrency,out ConversionResult result,out string errorMessage)
        {
            result = null;
            errorMessage = "";

            if (latestRate == null ||
                latestRate.Rates == null ||
                latestRate.Rates.Count == 0)
            {
                errorMessage = "لا توجد أسعار عملات متاحة.";
                return false;
            }

            if (amount <= 0)
            {
                errorMessage = "يجب إدخال مبلغ أكبر من صفر.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(fromCurrency) ||
                string.IsNullOrWhiteSpace(toCurrency))
            {
                errorMessage = "يرجى اختيار العملتين.";
                return false;
            }

            decimal fromRate;
            decimal toRate;

            if (fromCurrency == "USD")
            {
                fromRate = 1m;
            }
            else if (!latestRate.Rates.TryGetValue(
                fromCurrency, out fromRate))
            {
                errorMessage = "سعر العملة المصدر غير متوفر.";
                return false;
            }

            if (toCurrency == "USD")
            {
                toRate = 1m;
            }
            else if (!latestRate.Rates.TryGetValue(
                toCurrency, out toRate))
            {
                errorMessage = "سعر العملة المستهدفة غير متوفر.";
                return false;
            }

            if (fromRate <= 0 || toRate <= 0)
            {
                errorMessage = "سعر الصرف غير صالح.";
                return false;
            }

            decimal exchangeRate = toRate / fromRate;

            decimal convertedAmount = amount * exchangeRate;

            result = new ConversionResult(
                amount,
                exchangeRate,
                convertedAmount,
                fromCurrency,
                toCurrency
            );

            return true;
        }
    }
}
