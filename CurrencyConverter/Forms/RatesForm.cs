using System;
using System.Linq;
using System.Windows.Forms;
using CurrencyConverter.Domain;
using CurrencyConverter.Services;

namespace CurrencyConverter.Forms
{
    internal sealed partial class RatesForm : ModuleForm
    {
        private readonly RateArchive archive;

        public RatesForm(RateArchive archive)
        {
            this.archive = archive;
            InitializeComponent();
            LoadDates();
        }

        private void LoadDates()
        {
            dateList.DataSource = archive.Dates.Reverse().ToList();
            RefreshRates(this, EventArgs.Empty);
        }

        private void RefreshRates(object sender, EventArgs e)
        {
            var day = dateList.SelectedItem is DateTime date ? archive.ForDate(date) : null;
            if (day == null)
            {
                ratesGrid.DataSource = null;
                countLabel.Text = "لا توجد أسعار متاحة. استورد ملف JSON للبدء.";
                return;
            }

            var rows = day.Rates.OrderBy(x => x.Key == "USD" ? 0 : 1)
                .ThenBy(x => x.Key, StringComparer.Ordinal)
                .Select(x => new RateRow(x.Key, CurrencyCatalog.NameOf(x.Key), x.Value))
                .ToList();
            ratesGrid.DataSource = rows;
            countLabel.Text = $"عدد العملات {rows.Count}  •  بيانات يوم {Theme.InlineDate(day.Date)}";
        }

        private void ImportFiles(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog
            {
                Title = "اختيار ملفات أسعار العملات",
                Filter = "JSON (*.json)|*.json",
                Multiselect = true,
                CheckFileExists = true,
                RestoreDirectory = true
            })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                var report = archive.Import(dialog.FileNames);
                if (report.ImportedCount > 0)
                    LoadDates();
                importStatus.ForeColor = report.Errors.Count == 0 ? Theme.Highlight : Theme.Error;
                importStatus.Text = $"تم استيراد {report.ImportedCount} من {dialog.FileNames.Length} ملف.";
                if (report.Errors.Count > 0)
                {
                    var details = string.Join(Environment.NewLine, report.Errors.Take(8));
                    if (report.Errors.Count > 8)
                        details += Environment.NewLine + $"أخطاء إضافية: {report.Errors.Count - 8}";
                    Theme.Message(this, "نتيجة الاستيراد", importStatus.Text + Environment.NewLine + details, MessageBoxIcon.Warning);
                }
            }
        }

        private sealed class RateRow
        {
            public string Code { get; }
            public string Currency { get; }
            public decimal PerDollar { get; }

            public RateRow(string code, string currency, decimal perDollar)
            {
                Code = code;
                Currency = currency;
                PerDollar = perDollar;
            }
        }
    }
}
