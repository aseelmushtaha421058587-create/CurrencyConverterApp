using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using CurrencyConverterApp.Interfaces;
using CurrencyConverterApp.Models;
using Newtonsoft.Json;

namespace CurrencyConverterApp.Services
{
    public class JsonRateRepository : IRateRepository
    {
        private readonly string _dataFolderPath;
        private readonly List<DailyRateRecord> _records;

        public JsonRateRepository(string dataFolderPath = null)
        {
            _dataFolderPath = string.IsNullOrWhiteSpace(dataFolderPath)
                ? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data")
                : dataFolderPath;

            _records = LoadRecords();
        }

        private List<DailyRateRecord> LoadRecords()
        {
            var result = new List<DailyRateRecord>();

            if (!Directory.Exists(_dataFolderPath))
                return result;

            var jsonFiles = Directory.GetFiles(_dataFolderPath, "*.json");

            foreach (var filePath in jsonFiles)
            {
                try
                {
                    string jsonContent = File.ReadAllText(filePath);
                    var record = JsonConvert.DeserializeObject<DailyRateRecord>(jsonContent);

                    if (record == null)
                        continue;

                    DateTime parsedDate;
                    if (!string.IsNullOrWhiteSpace(record.DateString) &&
                        DateTime.TryParseExact(record.DateString.Trim(), "yyyy-MM-dd",
                            CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedDate))
                    {
                        record.Date = parsedDate;
                    }
                    else
                    {
                        string fileNameWithoutExt = Path.GetFileNameWithoutExtension(filePath);
                        if (DateTime.TryParseExact(fileNameWithoutExt, "yyyy-MM-dd",
                            CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedDate))
                        {
                            record.Date = parsedDate;
                        }
                    }

                    if (string.IsNullOrWhiteSpace(record.BaseCurrency))
                        record.BaseCurrency = "USD";

                    result.Add(record);
                }
                catch
                {
                    
                }
            }

            return result.OrderBy(r => r.Date).ToList();
        }

        public IReadOnlyList<DailyRateRecord> GetAllRecords()
        {
            return _records.AsReadOnly();
        }

        public DailyRateRecord GetLatestRecord()
        {
            return _records.LastOrDefault();
        }

        public DailyRateRecord GetRecordByDate(DateTime date)
        {
            return _records.FirstOrDefault(r => r.Date.Date == date.Date);
        }

        public IReadOnlyList<string> GetAvailableCurrencies()
        {
            var set = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var record in _records)
            {
                if (!string.IsNullOrWhiteSpace(record.BaseCurrency))
                    set.Add(record.BaseCurrency);

                if (record.Rates != null)
                {
                    foreach (var key in record.Rates.Keys)
                    {
                        if (!string.IsNullOrWhiteSpace(key))
                            set.Add(key.Trim().ToUpperInvariant());
                    }
                }
            }

            return set.ToList().AsReadOnly();
        }
    }
}