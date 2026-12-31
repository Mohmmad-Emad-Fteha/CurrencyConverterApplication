using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace CurrencyConverterApplication
{

    public abstract class JsonArchiveService
    {
        protected readonly string ArchivePath;

        protected JsonArchiveService(string archivePath)
        {
            ArchivePath = archivePath;

            Directory.CreateDirectory(ArchivePath);
        }

        protected CurrencyRate ReadJson(string file)
        {
            string json = File.ReadAllText(file);

            return JsonSerializer.Deserialize<CurrencyRate>(
                json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }
            );
        }

        protected abstract bool IsValid(CurrencyRate data);

        protected abstract DateTime GetDate(CurrencyRate data);

        public SortedList<DateTime, CurrencyRate> LoadAll()
        {
            SortedList<DateTime, CurrencyRate> archive =
                new SortedList<DateTime, CurrencyRate>();

            string[] files =
                Directory.GetFiles(ArchivePath, "*.json");

            foreach (string file in files)
            {
                try
                {
                    CurrencyRate data = ReadJson(file);

                    if (data == null || !IsValid(data))
                        continue;

                    DateTime date = GetDate(data).Date;

                    if (!archive.ContainsKey(date))
                    {
                        archive.Add(date, data);
                    }
                }
                catch (Exception)
                {
                    continue;
                }
            }

            return archive;
        }
    }

}
