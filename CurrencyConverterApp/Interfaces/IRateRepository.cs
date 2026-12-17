using System;
using System.Collections.Generic;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Interfaces
{
    public interface IRateRepository
    {
        IReadOnlyList<DailyRateRecord> GetAllRecords();
        DailyRateRecord GetLatestRecord();
        DailyRateRecord GetRecordByDate(DateTime date);
        IReadOnlyList<string> GetAvailableCurrencies();
    }
}