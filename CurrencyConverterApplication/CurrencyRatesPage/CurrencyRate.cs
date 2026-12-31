using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.IO;

namespace CurrencyConverterApplication
{
    public class CurrencyRate
    {
        public DateTime Date {  get; set; }

        [JsonPropertyName("base")]
        public string BaseCurrency { get; set; }

        public Dictionary<string,decimal> Rates { get; set; }
    }
}
