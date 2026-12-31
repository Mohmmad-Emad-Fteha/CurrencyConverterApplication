using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverterApplication
{
    public class CurrencyRatesArchiveService : JsonArchiveService, ICurrencyRatesArchiveService
    {
        public CurrencyRatesArchiveService(string path): base(path){ }

        private readonly Dictionary<string, string> currencyNames =
            new Dictionary<string, string>()
        {
        {"USD", "دولار أمريكي"},
        {"ILS", "شيكل"},
        {"JOD", "دينار أردني"},
        {"EGP", "جنيه مصري"},
        {"SAR", "ريال سعودي"},
        {"AED", "درهم إماراتي"},
        {"KWD", "دينار كويتي"},
        {"QAR", "ريال قطري"},
        {"BHD", "دينار بحريني"},
        {"OMR", "ريال عماني"},
        {"TRY", "ليرة تركية"}
        };

        protected override bool IsValid(CurrencyRate data)
        {
            if (data == null)
                return false;

            if (data.Date == default(DateTime))
                return false;

            if (data.BaseCurrency != "USD")
                return false;

            if (data.Rates == null || data.Rates.Count == 0)
                return false;

            foreach (var rate in data.Rates)
            {
                if (string.IsNullOrWhiteSpace(rate.Key) ||
                    rate.Value <= 0)
                {
                    return false;
                }
            }

            return true;
        }

        protected override DateTime GetDate(CurrencyRate data)
        {
            return data.Date.Date;
        }

        public List<CurrencyRateRow> BuildRows(CurrencyRate rate)
        {
            List<CurrencyRateRow> rows =
                new List<CurrencyRateRow>();

            if (rate == null || rate.Rates == null)
                return rows;

            foreach (var item in rate.Rates)
            {
                string name =
                    currencyNames.ContainsKey(item.Key)
                    ? currencyNames[item.Key]
                    : item.Key;

                rows.Add(new CurrencyRateRow
                {
                    Code = item.Key,
                    Currency = name,
                    Rate = item.Value
                });
            }

            return rows;
        }

        public int ImportFiles(List<string> files)
        {
            SortedList<DateTime, CurrencyRate> archive = LoadAll();

            int imported = 0;
            int invalid = 0;
            int duplicated = 0;
            int errors = 0;

            foreach (string file in files)
            {
                try
                {
                    CurrencyRate data = ReadJson(file);

                    if (data == null)
                    {
                        invalid++;
                        System.Diagnostics.Debug.WriteLine(
                            $"ملف فارغ أو تعذر تحويله: {file}");
                        continue;
                    }

                    if (!IsValid(data))
                    {
                        invalid++;
                        System.Diagnostics.Debug.WriteLine(
                            $"البيانات غير صالحة: {file}");
                        System.Diagnostics.Debug.WriteLine(
                            $"Date: {data.Date}, BaseCurrency: {data.BaseCurrency}");
                        continue;
                    }

                    DateTime date = data.Date.Date;

                    if (archive.ContainsKey(date))
                    {
                        duplicated++;
                        System.Diagnostics.Debug.WriteLine(
                            $"التاريخ موجود مسبقاً: {date:yyyy-MM-dd}");
                        continue;
                    }

                    string fileName = date.ToString("yyyy-MM-dd") + ".json";

                    string destination =
                        Path.Combine(ArchivePath, fileName);

                    if (File.Exists(destination))
                    {
                        duplicated++;
                        System.Diagnostics.Debug.WriteLine(
                            $"الملف موجود مسبقاً: {destination}");
                        continue;
                    }

                    File.Copy(file, destination, false);

                    archive.Add(date, data);
                    imported++;
                }
                catch (Exception ex)
                {
                    errors++;

                    System.Diagnostics.Debug.WriteLine(
                        $"خطأ في الملف: {file}");

                    System.Diagnostics.Debug.WriteLine(ex.ToString());
                }
            }

            System.Diagnostics.Debug.WriteLine("===== نتيجة الاستيراد =====");
            System.Diagnostics.Debug.WriteLine($"تم الاستيراد: {imported}");
            System.Diagnostics.Debug.WriteLine($"ملفات غير صالحة: {invalid}");
            System.Diagnostics.Debug.WriteLine($"ملفات مكررة: {duplicated}");
            System.Diagnostics.Debug.WriteLine($"أخطاء: {errors}");

            return imported;
        }
    }
}
