using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using CurrencyConverter.Domain;

namespace CurrencyConverter.Services
{
    internal interface IRateFileReader
    {
        DailyRates Read(byte[] data);
    }

    internal sealed class JsonRateFileReader : IRateFileReader
    {
        private static readonly Regex CurrencyCode = new Regex(@"\A[A-Z]{3}\z");
        private static readonly Regex JsonNumber = new Regex(@"\A-?(0|[1-9][0-9]*)(\.[0-9]+)?([eE][+-]?[0-9]+)?\z");
        private static readonly Regex JsonString = new Regex("\"(?:[^\"\\\\\\x00-\\x1F]|\\\\(?:[\"\\\\/bfnrt]|u[0-9a-fA-F]{4}))*\"");

        public DailyRates Read(byte[] data)
        {
            CheckJsonBoundaries(data);
            XElement root;
            try
            {
                using (var reader = JsonReaderWriterFactory.CreateJsonReader(
                    data, new XmlDictionaryReaderQuotas { MaxDepth = 24, MaxStringContentLength = 65536 }))
                {
                    if (reader.MoveToContent() != XmlNodeType.Element)
                        throw new InvalidDataException("ملف JSON فارغ أو لا يحتوي على كائن صالح.");
                    root = XDocument.Load(reader).Root;
                }
            }
            catch (XmlException ex)
            {
                throw new InvalidDataException("محتوى الملف لا يتبع صيغة JSON صحيحة.", ex);
            }

            if (TypeOf(root) != "object")
                throw new InvalidDataException("يجب أن يحتوي الملف على كائن JSON واحد.");

            var dateText = Required(root, "date", "string").Value;
            if (!DateTime.TryParseExact(dateText, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out var date))
                throw new InvalidDataException("التاريخ غير صالح. الصيغة المطلوبة هي yyyy-MM-dd.");

            if (Required(root, "base", "string").Value != "USD")
                throw new InvalidDataException("العملة المرجعية يجب أن تكون USD.");

            var rates = new Dictionary<string, decimal>(StringComparer.Ordinal);
            foreach (var entry in Required(root, "rates", "object").Elements())
            {
                var code = entry.Name.LocalName;
                if (!CurrencyCode.IsMatch(code))
                    throw new InvalidDataException("رمز العملة يجب أن يتألف من ثلاثة أحرف إنجليزية كبيرة.");

                if (TypeOf(entry) != "number" || !JsonNumber.IsMatch(entry.Value)
                    || !decimal.TryParse(entry.Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var value)
                    || value <= 0)
                    throw new InvalidDataException("يجب أن يكون سعر " + code + " رقمًا موجبًا.");

                if (rates.ContainsKey(code))
                    throw new InvalidDataException("رمز العملة مكرر في الملف: " + code);
                rates.Add(code, value);
            }

            if (!rates.TryGetValue("USD", out var usd) || usd != 1m)
                throw new InvalidDataException("يجب وجود USD بسعر يساوي 1.");

            return new DailyRates(date, rates);
        }

        private static void CheckJsonBoundaries(byte[] data)
        {
            string text;
            try
            {
                using (var stream = new MemoryStream(data))
                using (var reader = new StreamReader(stream, new UTF8Encoding(false, true), detectEncodingFromByteOrderMarks: true))
                    text = reader.ReadToEnd();
            }
            catch (DecoderFallbackException ex)
            {
                throw new InvalidDataException("ترميز ملف JSON غير صالح.", ex);
            }

            var tokens = JsonString.Replace(text, "s").Trim(' ', '\t', '\r', '\n');
            const string error = "محتوى الملف لا يتبع صيغة JSON صحيحة.";
            if (tokens.Length < 2 || tokens[0] != '{' || tokens.IndexOf('"') >= 0)
                throw new InvalidDataException(error);

            var expected = new Stack<char>();
            char previous = '\0';
            for (var i = 0; i < tokens.Length; i++)
            {
                var token = tokens[i];
                if (token == ' ' || token == '\t' || token == '\r' || token == '\n')
                    continue;
                if (token == '{' || token == '[')
                {
                    expected.Push(token == '{' ? '}' : ']');
                    if (expected.Count > 24)
                        throw new InvalidDataException(error);
                }
                else if (token == '}' || token == ']')
                {
                    if (expected.Count == 0 || expected.Pop() != token || previous == ','
                        || (expected.Count == 0 && i != tokens.Length - 1))
                        throw new InvalidDataException(error);
                }
                previous = token;
            }

            if (expected.Count != 0)
                throw new InvalidDataException(error);
        }

        private static XElement Required(XElement root, string name, string type)
        {
            var matches = root.Elements(name).Take(2).ToList();
            if (matches.Count != 1 || TypeOf(matches[0]) != type)
                throw new InvalidDataException("الحقل " + name + " مفقود أو مكرر أو بنوع غير صحيح.");
            return matches[0];
        }

        private static string TypeOf(XElement element)
        {
            return (string)element?.Attribute("type");
        }
    }
}
