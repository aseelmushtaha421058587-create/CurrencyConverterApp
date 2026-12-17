using System;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Interfaces
{
    public interface IConversionService
    {
        ConversionResult Convert(string fromCurrency, string toCurrency, decimal amount, DateTime? specificDate = null);
        HistoricalStats GetHistoricalStats(string currencyCode, DateTime? startDate = null, DateTime? endDate = null);
    }
}