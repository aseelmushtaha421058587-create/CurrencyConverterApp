namespace CurrencyConverterApp.Models
{
    public class ConversionResult
    {
        public string FromCurrency { get; set; }
        public string ToCurrency { get; set; }
        public decimal Amount { get; set; }
        public decimal ConvertedAmount { get; set; }
        public decimal UnitRate { get; set; }
        public string LatestDateFormatted { get; set; }
    }
}