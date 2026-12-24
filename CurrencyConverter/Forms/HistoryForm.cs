using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using CurrencyConverter.Services;

namespace CurrencyConverter.Forms
{
    internal sealed partial class HistoryForm : ModuleForm
    {
        private readonly RateArchive archive;
        private static readonly string[] DateFormats = { "dd-MM-yyyy", "yyyy-MM-dd" };

        public HistoryForm(RateArchive archive)
        {
            this.archive = archive;
            InitializeComponent();
            LoadFilters();
            DrawHistory(this, EventArgs.Empty);
        }

        private void LoadFilters()
        {
            var dates = archive.Dates.Select(date => (object)Theme.Date(date)).ToArray();
            startDate.Items.AddRange(dates);
            endDate.Items.AddRange(dates);
            if (dates.Length > 0)
            {
                startDate.SelectedIndex = 0;
                endDate.SelectedIndex = dates.Length - 1;
                startDate.SelectionLength = endDate.SelectionLength = 0;
            }

            var codes = archive.Days.SelectMany(day => day.Rates.Keys)
                .Where(code => code != "USD")
                .Distinct(StringComparer.Ordinal).OrderBy(code => code, StringComparer.Ordinal)
                .Cast<object>().ToArray();
            currency.Items.AddRange(codes);
            if (currency.Items.Contains("ILS"))
                currency.SelectedItem = "ILS";
            else if (currency.Items.Count > 0)
                currency.SelectedIndex = 0;
        }

        private void DrawHistory(object sender, EventArgs e)
        {
            series.Points.Clear();
            if (!(currency.SelectedItem is string code))
            {
                ShowEmpty("لا توجد عملات متاحة للتحليل. استورد ملفات أسعار أولًا.");
                return;
            }

            if (!ParseDate(startDate.Text, out var start) || !ParseDate(endDate.Text, out var end))
            {
                ShowEmpty("أدخل تاريخي البداية والنهاية بصيغة dd-MM-yyyy.");
                return;
            }

            if (start > end)
            {
                ShowEmpty("تاريخ البداية يجب أن يسبق تاريخ النهاية أو يساويه.");
                return;
            }

            var result = HistoryService.Analyze(archive, code, start, end);
            if (result.Points.Count == 0)
            {
                ShowEmpty("لا توجد أسعار لهذه العملة في الفترة المحددة.");
                return;
            }

            Plot(result, code);
            plot.Visible = true;
            emptyPlot.Visible = false;
            daysValue.Text = result.Points.Count.ToString(CultureInfo.InvariantCulture);
            minValue.Text = Theme.Number(result.Minimum);
            maxValue.Text = Theme.Number(result.Maximum);
            averageValue.Text = Theme.Number(result.Average);
        }

        private static bool ParseDate(string value, out DateTime date)
        {
            return DateTime.TryParseExact(value.Trim(), DateFormats, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out date);
        }

        private void Plot(HistoryResult result, string code)
        {
            var chartArea = plot.ChartAreas[0];
            var first = result.Points[0].Date;
            var last = result.Points[result.Points.Count - 1].Date;
            foreach (var point in result.Points)
            {
                var index = series.Points.AddXY((point.Date - first).TotalDays, (double)point.Rate);
                series.Points[index].ToolTip = Theme.Date(point.Date) + "  •  " + Theme.Number(point.Rate) + " " + code;
            }

            chartArea.AxisY.Title = code + " لكل دولار";
            var min = (double)result.Minimum;
            var max = (double)result.Maximum;
            var spacing = min == max ? Math.Max(min * .005, .0001) : (max - min) * .17;
            chartArea.AxisY.Minimum = double.NaN;
            chartArea.AxisY.Maximum = double.NaN;
            chartArea.AxisY.Maximum = max + spacing;
            chartArea.AxisY.Minimum = Math.Max(0, min - spacing);

            var axis = chartArea.AxisX;
            axis.CustomLabels.Clear();
            var span = (last - first).Days;
            var padding = Math.Max(.45, span * .035);
            axis.Minimum = -padding;
            axis.Maximum = span + padding;
            var format = first.Year == last.Year ? "dd-MM" : "dd-MM-yy";
            if (span <= 6)
            {
                foreach (var point in result.Points)
                    AddDateLabel(axis, first, point.Date, format);
            }
            else
            {
                for (var tick = 0; tick <= 5; tick++)
                    AddDateLabel(axis, first, first.AddDays(Math.Round(span * tick / 5.0)), format);
            }
        }

        private static void AddDateLabel(Axis axis, DateTime first, DateTime date, string format)
        {
            var x = (date - first).TotalDays;
            axis.CustomLabels.Add(x - .45, x + .45, date.ToString(format, CultureInfo.InvariantCulture));
        }

        private void ShowEmpty(string message)
        {
            plot.Visible = false;
            emptyPlot.Text = message;
            emptyPlot.Visible = true;
            daysValue.Text = "0";
            minValue.Text = maxValue.Text = averageValue.Text = "—";
        }
    }
}
