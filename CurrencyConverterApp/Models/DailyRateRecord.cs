using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace CurrencyConverterApp.Models
{
    public class DailyRateRecord
    {
        private DateTime _date;
        private string _baseCurrency;
        private Dictionary<string, decimal> _rates;

        [JsonProperty("date")]
        public string DateString { get; set; }

        [JsonIgnore]
        public DateTime Date
        {
            get => _date;
            set => _date = value;
        }

        [JsonProperty("base")]
        public string BaseCurrency
        {
            get => _baseCurrency;
            set => _baseCurrency = value?.Trim().ToUpperInvariant();
        }

        [JsonProperty("rates")]
        public Dictionary<string, decimal> Rates
        {
            get => _rates;
            set => _rates = value ?? new Dictionary<string, decimal>();
        }

        public DailyRateRecord()
        {
            _rates = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
        }

        public bool TryGetRate(string currencyCode, out decimal rate)
        {
            rate = 0m;
            if (string.IsNullOrWhiteSpace(currencyCode) || _rates == null)
                return false;

            return _rates.TryGetValue(currencyCode.Trim().ToUpperInvariant(), out rate);
        }
    }
}