using System;
using System.Collections.Generic;
using System.Linq;
using CurrencyConverterApp.Interfaces;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    public class ConversionService : IConversionService
    {
        private readonly IRateRepository _rateRepository;

        public ConversionService(IRateRepository rateRepository)
        {
            _rateRepository = rateRepository ?? throw new ArgumentNullException(nameof(rateRepository));
        }

        private bool TryGetCurrencyRateInRecord(DailyRateRecord record, string currencyCode, out decimal rateToBase)
        {
            rateToBase = 0m;
            if (record == null || string.IsNullOrWhiteSpace(currencyCode))
                return false;

            string code = currencyCode.Trim().ToUpperInvariant();

            if (!string.IsNullOrWhiteSpace(record.BaseCurrency) &&
                code.Equals(record.BaseCurrency.Trim().ToUpperInvariant(), StringComparison.OrdinalIgnoreCase))
            {
                rateToBase = 1m;
                return true;
            }

            return record.TryGetRate(code, out rateToBase) && rateToBase > 0m;
        }

        public ConversionResult Convert(string fromCurrency, string toCurrency, decimal amount, DateTime? specificDate = null)
        {
            if (amount < 0m)
                throw new ArgumentException("Amount cannot be negative.", nameof(amount));

            var record = specificDate.HasValue
                ? _rateRepository.GetRecordByDate(specificDate.Value)
                : _rateRepository.GetLatestRecord();

            if (record == null)
                throw new InvalidOperationException("No exchange rate record found for the requested date.");

            if (!TryGetCurrencyRateInRecord(record, fromCurrency, out decimal fromRate))
                throw new ArgumentException($"Unsupported source currency: {fromCurrency}");

            if (!TryGetCurrencyRateInRecord(record, toCurrency, out decimal toRate))
                throw new ArgumentException($"Unsupported target currency: {toCurrency}");

       
            decimal unitRate = toRate / fromRate;
            decimal convertedAmount = decimal.Round(amount * unitRate, 4, MidpointRounding.AwayFromZero);

            return new ConversionResult
            {
                FromCurrency = fromCurrency.Trim().ToUpperInvariant(),
                ToCurrency = toCurrency.Trim().ToUpperInvariant(),
                Amount = amount,
                ConvertedAmount = convertedAmount,
                UnitRate = decimal.Round(unitRate, 6, MidpointRounding.AwayFromZero),
                LatestDateFormatted = record.Date != DateTime.MinValue
                    ? record.Date.ToString("yyyy-MM-dd")
                    : record.DateString
            };
        }

        public HistoricalStats GetHistoricalStats(string currencyCode, DateTime? startDate = null, DateTime? endDate = null)
        {
            if (string.IsNullOrWhiteSpace(currencyCode))
                throw new ArgumentException("Currency code is required.", nameof(currencyCode));

            string code = currencyCode.Trim().ToUpperInvariant();
            var records = _rateRepository.GetAllRecords().AsEnumerable();

            if (startDate.HasValue)
                records = records.Where(r => r.Date.Date >= startDate.Value.Date);

            if (endDate.HasValue)
                records = records.Where(r => r.Date.Date <= endDate.Value.Date);

            var points = new List<RatePoint>();

            foreach (var rec in records.OrderBy(r => r.Date))
            {
                if (TryGetCurrencyRateInRecord(rec, code, out decimal rate))
                {
                    points.Add(new RatePoint
                    {
                        Date = rec.Date,
                        Rate = rate
                    });
                }
            }

            var stats = new HistoricalStats
            {
                CurrencyCode = code,
                Points = points
            };

            if (points.Count > 0)
            {
                stats.MinRate = points.Min(p => p.Rate);
                stats.MaxRate = points.Max(p => p.Rate);
                stats.AverageRate = decimal.Round(points.Average(p => p.Rate), 6, MidpointRounding.AwayFromZero);
            }

            return stats;
        }
    }
}