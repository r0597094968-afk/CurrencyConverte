using System;
using System.Windows.Forms;

namespace CurrencyConverter.Forms
{
    internal sealed partial class RatesForm
    {
        private ComboBox dateList;
        private DataGridView ratesGrid;
        private Label countLabel;
        private Label importStatus;

        private void InitializeComponent()
        {
            dateList = Theme.Combo("تاريخ الأسعار");
            dateList.RightToLeft = RightToLeft.No;
            dateList.FormattingEnabled = true;
            dateList.Format += (sender, e) =>
            {
                if (e.ListItem is DateTime day)
                    e.Value = Theme.Date(day);
            };
            dateList.SelectedIndexChanged += RefreshRates;

            var import = Theme.Button("↓  استيراد ملفات JSON");
            import.AccessibleName = "استيراد ملفات JSON";
            import.Click += ImportFiles;

            ratesGrid = Theme.Grid("جدول أسعار العملات");
            ratesGrid.Columns.AddRange(
                Theme.Column("Code", "الرمز", 24),
                Theme.Column("Currency", "العملة", 45),
                Theme.Column("PerDollar", "لكل دولار", 31, "F4"));
            countLabel = Theme.Label(string.Empty, Theme.Muted, true);
            importStatus = Theme.Label(string.Empty, Theme.Highlight);
            var toolbar = Theme.Columns(200, -100, 184, 10, 66);
            toolbar.Controls.Add(import, 0, 0);
            toolbar.Controls.Add(dateList, 2, 0);
            toolbar.Controls.Add(Theme.Label("التاريخ", bold: true), 4, 0);
            var footer = Theme.Columns(-46, 12, -54);
            footer.Controls.Add(importStatus, 0, 0);
            footer.Controls.Add(countLabel, 2, 0);
            var contents = Theme.Layout(42, 14, -100, 34);
            contents.Controls.Add(toolbar, 0, 0);
            contents.Controls.Add(ratesGrid, 0, 2);
            contents.Controls.Add(footer, 0, 3);            BuildPage("أسعار العملات اليومية", "اختر تاريخًا من الأرشيف. يعرض الجدول قيمة كل عملة مقابل دولار أمريكي واحد.",
                Theme.Card(contents));
        }
    }
}