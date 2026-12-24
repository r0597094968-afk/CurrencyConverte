using System;
using System.Collections.Generic;
using System.Linq;

namespace CurrencyConverter.Services
{
    internal sealed class RatePoint
    {
        public DateTime Date { get; }
        public decimal Rate { get; }

        public RatePoint(DateTime date, decimal rate)
        {
            Date = date;
            Rate = rate;
        }
    }

    internal sealed class HistoryResult
    {
        public IReadOnlyList<RatePoint> Points { get; }
        public decimal Minimum { get; }
        public decimal Maximum { get; }
        public decimal Average { get; }

        public HistoryResult(List<RatePoint> points)
        {
            Points = points.AsReadOnly();
            if (points.Count == 0)
                return;

            Minimum = points.Min(p => p.Rate);
            Maximum = points.Max(p => p.Rate);
            decimal average = 0;
            for (int i = 0; i < points.Count; i++)
                average += (points[i].Rate - average) / (i + 1);
            Average = average;
        }
    }

    internal static class HistoryService
    {
        public static HistoryResult Analyze(RateArchive archive, string currency, DateTime start, DateTime end)
        {
            if (start.Date > end.Date)
                throw new ArgumentException("تاريخ البداية يجب أن يسبق تاريخ النهاية أو يساويه.");

            var points = new List<RatePoint>();
            foreach (var day in archive.Days)
            {
                if (day.Date >= start.Date && day.Date <= end.Date && day.Rates.TryGetValue(currency, out var rate))
                    points.Add(new RatePoint(day.Date, rate));
            }

            return new HistoryResult(points);
        }
    }
}
