using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace CurrencyConverter.Forms
{
    internal sealed partial class HistoryForm
    {
        private ComboBox startDate;
        private ComboBox endDate;
        private ComboBox currency;
        private Chart plot;
        private Series series;
        private Label emptyPlot;
        private Label daysValue;
        private Label minValue;
        private Label maxValue;
        private Label averageValue;

        private void InitializeComponent()
        {
            startDate = Theme.Combo("من تاريخ");
            endDate = Theme.Combo("إلى تاريخ");
            startDate.RightToLeft = endDate.RightToLeft = RightToLeft.No;
            startDate.DropDownStyle = endDate.DropDownStyle = ComboBoxStyle.DropDown;
            startDate.MaxLength = endDate.MaxLength = 10;
            currency = Theme.Combo("عملة التحليل");
            var draw = Theme.Button("عرض الرسم");
            draw.Click += DrawHistory;
            draw.Margin = new Padding(0, 27, 0, 3);

            var filters = Theme.Columns(119, 10, -28, 10, -36, 10, -36);
            filters.Controls.Add(draw, 0, 0);
            filters.Controls.Add(Filter("العملة", currency), 2, 0);
            filters.Controls.Add(Filter("إلى تاريخ", endDate), 4, 0);
            filters.Controls.Add(Filter("من تاريخ", startDate), 6, 0);

            InitializePlot();
            emptyPlot = Theme.Label(string.Empty, Theme.Muted);
            emptyPlot.TextAlign = ContentAlignment.MiddleCenter;
            emptyPlot.BackColor = Theme.Surface;
            var plotHost = new Panel { Dock = DockStyle.Fill, Margin = Padding.Empty };
            plotHost.Controls.Add(plot);
            plotHost.Controls.Add(emptyPlot);

            var contents = Theme.Layout(63, 13, -100);
            contents.Controls.Add(filters, 0, 0);
            contents.Controls.Add(plotHost, 0, 2);

            var metrics = Theme.Columns(-25, 10, -25, 10, -25, 10, -25);
            metrics.Controls.Add(Stat("المتوسط الحسابي", out averageValue), 0, 0);
            metrics.Controls.Add(Stat("أعلى سعر", out maxValue), 2, 0);
            metrics.Controls.Add(Stat("أدنى سعر", out minValue), 4, 0);
            metrics.Controls.Add(Stat("الأيام المتوفرة", out daysValue), 6, 0);

            var body = Theme.Layout(-100, 12, 78);
            body.Controls.Add(Theme.Card(contents, 14), 0, 0);
            body.Controls.Add(metrics, 0, 2);
            BuildPage("التحليل التاريخي مقابل الدولار", "اختر العملة والفترة لعرض تغير سعر الصرف في الأيام المتوفرة.", body);
            AcceptButton = draw;
        }

        private static Control Filter(string title, Control input)
        {
            var group = Theme.Layout(22, -100);
            group.Controls.Add(Theme.Label(title, bold: true), 0, 0);
            group.Controls.Add(input, 0, 1);
            return group;
        }

        private static Control Stat(string title, out Label value)
        {
            var rows = Theme.Layout(24, -100);
            value = Theme.Heading("—", Theme.Highlight);
            value.RightToLeft = RightToLeft.No;
            value.TextAlign = ContentAlignment.MiddleRight;
            rows.Controls.Add(Theme.Label(title, Theme.Muted), 0, 0);
            rows.Controls.Add(value, 0, 1);
            return Theme.Card(rows, 9);
        }

        private void InitializePlot()
        {
            plot = new Chart
            {
                AccessibleName = "رسم تغير سعر العملة حسب التاريخ",
                Dock = DockStyle.Fill,
                Margin = Padding.Empty,
                BackColor = Theme.Surface,
                RightToLeft = RightToLeft.No,
                Palette = ChartColorPalette.None,
                AntiAliasing = AntiAliasingStyles.All
            };
            var area = new ChartArea("History") { BackColor = Theme.Surface };
            area.AxisX.Title = "التاريخ";
            area.AxisX.IsMarginVisible = false;
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisY.IsStartedFromZero = false;
            area.AxisY.LabelStyle.Format = "0.0000";
            area.AxisY.MajorGrid.LineColor = Theme.Line;
            foreach (var axis in new[] { area.AxisX, area.AxisY })
            {
                axis.LineColor = Theme.Muted;
                axis.MajorTickMark.Enabled = false;
                axis.LabelStyle.ForeColor = Theme.Muted;
                axis.LabelStyle.Font = Theme.BodyFont;
                axis.TitleFont = Theme.StrongFont;
                axis.TitleForeColor = Theme.Ink;
            }
            plot.ChartAreas.Add(area);
            series = new Series("Rates")
            {
                ChartArea = area.Name,
                ChartType = SeriesChartType.Line,
                Color = Theme.Highlight,
                BorderWidth = 3,
                MarkerStyle = MarkerStyle.Circle,
                MarkerSize = 8,
                MarkerColor = Theme.Highlight,
                MarkerBorderColor = Theme.Surface,
                MarkerBorderWidth = 1,
                IsVisibleInLegend = false
            };
            plot.Series.Add(series);
        }
    }
}
