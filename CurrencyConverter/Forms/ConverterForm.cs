using System;
using System.Linq;
using CurrencyConverter.Domain;
using CurrencyConverter.Services;

namespace CurrencyConverter.Forms
{
    internal sealed partial class ConverterForm : ModuleForm
    {
        private readonly DailyRates day;
        private readonly FavoritesSession favorites;
        private bool selectingPair;

        public ConverterForm(RateArchive archive, FavoritesSession favorites, Tuple<string, string> pair = null)
        {
            this.favorites = favorites;
            day = archive.Latest;
            InitializeComponent();

            if (day == null)
            {
                inputArea.Enabled = false;
                dateLabel.Text = "لا توجد أسعار متاحة";
                unitLabel.Text = "استورد ملف أسعار من شاشة أسعار العملات.";
                return;
            }

            dateLabel.Text = "أحدث تاريخ للأسعار  " + Theme.InlineDate(day.Date);
            var codes = day.Rates.Keys.OrderBy(code => code == "USD" ? 0 : 1)
                .ThenBy(code => code, StringComparer.Ordinal).Cast<object>().ToArray();
            fromList.Items.AddRange(codes);
            toList.Items.AddRange(codes);
            var target = day.Rates.ContainsKey("ILS") ? "ILS" : (string)codes[Math.Min(1, codes.Length - 1)];
            SelectPair(pair?.Item1 ?? "USD", pair?.Item2 ?? target);
        }

        private void SelectPair(string from, string to)
        {
            selectingPair = true;
            fromList.SelectedItem = from;
            toList.SelectedItem = to;
            selectingPair = false;
            Recalculate(showMissingAmount: false);
        }

        private void OnInputChanged(object sender, EventArgs e)
        {
            if (!selectingPair)
                Recalculate(showMissingAmount: false);
        }

        private void ConvertAmount(object sender, EventArgs e)
        {
            Recalculate(showMissingAmount: true);
        }

        private void Recalculate(bool showMissingAmount)
        {
            if (!(fromList.SelectedItem is string from) || !(toList.SelectedItem is string to))
                return;

            resultBox.Clear();
            unitLabel.Text = string.Empty;
            feedback.ForeColor = Theme.Error;
            feedback.Text = string.Empty;
            try
            {
                var unit = ExchangeService.Convert(day, from, to, 1m).UnitRate;
                unitLabel.Text = $"1 {from} = {Theme.Number(unit, "F6")} {to}";

                if (ExchangeService.TryParseAmount(amountInput.Text, out var amount))
                {
                    var result = ExchangeService.Convert(day, from, to, amount);
                    resultBox.Text = Theme.Number(result.Amount) + " " + to;
                }
                else if (showMissingAmount || !string.IsNullOrWhiteSpace(amountInput.Text))
                {
                    feedback.Text = "أدخل مبلغًا رقميًا غير سالب.";
                }
            }
            catch (OverflowException)
            {
                feedback.Text = "القيمة أكبر من النطاق المتاح للحساب.";
            }
        }

        private void Swap(object sender, EventArgs e)
        {
            SelectPair((string)toList.SelectedItem, (string)fromList.SelectedItem);
        }

        private void AddFavorite(object sender, EventArgs e)
        {
            var added = favorites.Add((string)fromList.SelectedItem, (string)toList.SelectedItem);
            feedback.ForeColor = Theme.Highlight;
            feedback.Text = added ? "تمت إضافة الزوج إلى المفضلة." : "هذا الزوج موجود في المفضلة.";
        }
    }
}
