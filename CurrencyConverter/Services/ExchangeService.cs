using System;
using System.Globalization;
using CurrencyConverter.Domain;

namespace CurrencyConverter.Services
{
    internal sealed class ConversionResult
    {
        public decimal Amount { get; }
        public decimal UnitRate { get; }

        public ConversionResult(decimal amount, decimal unitRate)
        {
            Amount = amount;
            UnitRate = unitRate;
        }
    }

    internal static class ExchangeService
    {
        public static ConversionResult Convert(DailyRates day, string from, string to, decimal amount)
        {
            if (amount < 0)
                throw new ArgumentOutOfRangeException(nameof(amount));
            var unitRate = day.Rates[to] / day.Rates[from];
            return new ConversionResult(amount * unitRate, unitRate);
        }

        public static bool TryParseAmount(string text, out decimal amount)
        {
            var number = text.Trim().ToCharArray();
            for (var i = 0; i < number.Length; i++)
            {
                var c = number[i];
                if (c >= '٠' && c <= '٩')
                    number[i] = (char)('0' + c - '٠');
                else if (c >= '۰' && c <= '۹')
                    number[i] = (char)('0' + c - '۰');
                else if (c == '٫' || c == ',')
                    number[i] = '.';
            }

            return decimal.TryParse(new string(number), NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture, out amount);
        }
    }
}
