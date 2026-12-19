using System.Collections.Generic;

namespace CurrencyConverterApp
{
    public class ExchangeRateData
    {
        public string Date { get; set; }
        public string Base { get; set; }
        public Dictionary<string, decimal> Rates { get; set; }

        public ExchangeRateData()
        {
            Rates = new Dictionary<string, decimal>();
        }
    }
}