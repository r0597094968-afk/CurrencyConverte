using System;
using System.Collections.Generic;

namespace CurrencyConverter.Services
{
    internal sealed class FavoritesSession
    {
        private readonly List<Tuple<string, string>> pairs = new List<Tuple<string, string>>();

        public IReadOnlyList<Tuple<string, string>> Pairs => pairs.AsReadOnly();

        public bool Add(string from, string to)
        {
            var pair = Tuple.Create(from, to);
            if (pairs.Contains(pair))
                return false;

            pairs.Add(pair);
            return true;
        }

        public void Remove(Tuple<string, string> pair)
        {
            pairs.Remove(pair);
        }

        public void Clear()
        {
            pairs.Clear();
        }
    }
}
