using System;
using System.Collections.Generic;

namespace CurrencyConverterApp.Models
{
    public class RatePoint
    {
        public DateTime Date { get; set; }
        public decimal Rate { get; set; }
    }

    public class HistoricalStats
    {
        public string CurrencyCode { get; set; }
        public List<RatePoint> Points { get; set; } = new List<RatePoint>();
        public int DaysCount => Points?.Count ?? 0;
        public decimal MinRate { get; set; }
        public decimal MaxRate { get; set; }
        public decimal AverageRate { get; set; }
    }
}