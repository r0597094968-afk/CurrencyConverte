using System.Collections.Generic;

namespace CurrencyConverter.Domain
{
    internal static class CurrencyCatalog
    {
        private static readonly Dictionary<string, string> Names = new Dictionary<string, string>
        {
            { "USD", "دولار أمريكي" }, { "ILS", "شيكل" }, { "JOD", "دينار أردني" },
            { "EGP", "جنيه مصري" }, { "SAR", "ريال سعودي" }, { "AED", "درهم إماراتي" },
            { "KWD", "دينار كويتي" }, { "QAR", "ريال قطري" }, { "BHD", "دينار بحريني" },
            { "OMR", "ريال عُماني" }, { "TRY", "ليرة تركية" }, { "EUR", "يورو" },
            { "GBP", "جنيه إسترليني" }, { "JPY", "ين ياباني" }, { "CAD", "دولار كندي" },
            { "AUD", "دولار أسترالي" }, { "CHF", "فرنك سويسري" }
        };

        public static string NameOf(string code)
        {
            return Names.TryGetValue(code, out var name) ? name : code;
        }
    }
}
