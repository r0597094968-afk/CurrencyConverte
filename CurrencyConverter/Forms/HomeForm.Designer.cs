using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverter.Forms
{
    internal sealed partial class HomeForm
    {
        private void InitializeComponent()
        {
            var body = Theme.Layout(106, 20, 144, 14, 144, -100);
            body.Controls.Add(ArchiveSummary(), 0, 0);
            var firstRow = Theme.Columns(-50, 14, -50);
            firstRow.Controls.Add(HomeCard("تحويل العملات", "احسب المبلغ بأحدث أسعار الصرف المتوفرة.", Module.Converter), 0, 0);
            firstRow.Controls.Add(HomeCard("أسعار العملات", "استعرض أسعار أي يوم أو استورد ملفات JSON.", Module.Rates), 2, 0);
            body.Controls.Add(firstRow, 0, 2);
            var secondRow = Theme.Columns(-50, 14, -50);
            secondRow.Controls.Add(HomeCard("التحليل التاريخي", "تتبّع سعر العملة مقابل الدولار خلال فترة تختارها.", Module.History), 0, 0);
            secondRow.Controls.Add(HomeCard("المفضلة", "أعد استخدام أزواج العملات المحفوظة خلال الجلسة.", Module.Favorites), 2, 0);
            body.Controls.Add(secondRow, 0, 4);
            BuildPage("الرئيسية", "مرحبًا بك في نظام تحويل العملات. اختر الوظيفة التي تريد استخدامها.", body);
        }

        private Panel ArchiveSummary()
        {
            var latest = Theme.Layout(28, -100);
            latest.Controls.Add(Theme.Label("أحدث تاريخ للأسعار", Theme.Muted), 0, 0);
            latest.Controls.Add(Theme.Metric(archive.Latest == null ? "—" : Theme.Date(archive.Latest.Date)), 0, 1);
            var count = Theme.Layout(28, -100);
            count.Controls.Add(Theme.Label("عدد الأيام في الأرشيف", Theme.Muted), 0, 0);
            count.Controls.Add(Theme.Metric(archive.Dates.Count.ToString()), 0, 1);
            var columns = Theme.Columns(-50, 24, -50);
            columns.Controls.Add(count, 0, 0);
            columns.Controls.Add(latest, 2, 0);
            var card = Theme.Card(columns, 16);
            card.BackColor = Theme.Raised;
            return card;
        }

        private Panel HomeCard(string title, string description, Module module)
        {
            var sections = Theme.Layout(32, -100, 35);
            sections.Controls.Add(Theme.Heading(title), 0, 0);
            sections.Controls.Add(Theme.Label(description, Theme.Muted), 0, 1);
            var actions = Theme.Columns(-100, 150);
            var button = Theme.Button("فتح الشاشة", primary: false);
            button.AccessibleName = "فتح شاشة " + title;
            button.Click += (sender, args) => navigate(module);
            actions.Controls.Add(button, 1, 0);
            sections.Controls.Add(actions, 0, 2);
            return Theme.Card(sections, 14);
        }
    }
}
