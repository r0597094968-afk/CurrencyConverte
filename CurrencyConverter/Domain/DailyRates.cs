using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace CurrencyConverter.Domain
{
    internal sealed class DailyRates
    {
        public DateTime Date { get; }
        public IReadOnlyDictionary<string, decimal> Rates { get; }

        public DailyRates(DateTime date, Dictionary<string, decimal> rates)
        {
            Date = date.Date;
            Rates = new ReadOnlyDictionary<string, decimal>(
                new Dictionary<string, decimal>(rates, StringComparer.Ordinal));
        }
    }
}
