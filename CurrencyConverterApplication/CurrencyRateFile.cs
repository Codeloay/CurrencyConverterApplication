using System.Collections.Generic;
using Newtonsoft.Json;

namespace CurrencyConverterApp
{
    public class CurrencyRateFile
    {
        [JsonProperty("date")]
        public string Date { get; set; } = string.Empty;

        [JsonProperty("base")]
        public string Base { get; set; } = string.Empty;

        [JsonProperty("rates")]
        public Dictionary<string, decimal> Rates { get; set; } = new Dictionary<string, decimal>();
    }
}