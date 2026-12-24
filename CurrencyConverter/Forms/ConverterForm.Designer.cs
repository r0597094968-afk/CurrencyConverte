using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverter.Forms
{
    internal sealed partial class ConverterForm
    {
        private ComboBox fromList;
        private ComboBox toList;
        private TextBox amountInput;
        private TextBox resultBox;
        private Label unitLabel;
        private Label dateLabel;
        private Label feedback;
        private Panel inputArea;

        private void InitializeComponent()
        {
            fromList = Theme.Combo("من عملة");
            toList = Theme.Combo("إلى عملة");
            amountInput = Theme.Input("المبلغ", rightToLeft: false);
            amountInput.MaxLength = 32;
            fromList.SelectedIndexChanged += OnInputChanged;
            toList.SelectedIndexChanged += OnInputChanged;
            amountInput.TextChanged += OnInputChanged;

            var source = Theme.Layout(28, -100);
            source.Controls.Add(Theme.Label("من عملة", bold: true), 0, 0);
            source.Controls.Add(fromList, 0, 1);
            var target = Theme.Layout(28, -100);
            target.Controls.Add(Theme.Label("إلى عملة", bold: true), 0, 0);
            target.Controls.Add(toList, 0, 1);
            var swapHost = Theme.Layout(31, -100);
            var swap = Theme.Button("⇄", primary: false);
            swap.AccessibleName = "تبديل العملات";
            swap.Click += Swap;
            swapHost.Controls.Add(swap, 0, 1);
            var pairRow = Theme.Columns(-50, 10, 48, 10, -50);
            pairRow.Controls.Add(target, 0, 0);
            pairRow.Controls.Add(swapHost, 2, 0);
            pairRow.Controls.Add(source, 4, 0);

            var calculate = Theme.Button("تحويل");
            calculate.Click += ConvertAmount;
            var save = Theme.Button("☆  إضافة للمفضلة", primary: false);
            save.Click += AddFavorite;
            var actions = Theme.Columns(-50, 12, -50);
            actions.Controls.Add(save, 0, 0);
            actions.Controls.Add(calculate, 2, 0);
            feedback = Theme.Label(string.Empty, Theme.Error);

            var inputs = Theme.Layout(40, 68, 14, 28, 42, 18, 44, 34, -100);
            inputs.Controls.Add(Theme.Heading("بيانات التحويل"), 0, 0);
            inputs.Controls.Add(pairRow, 0, 1);
            inputs.Controls.Add(Theme.Label("المبلغ", bold: true), 0, 3);
            inputs.Controls.Add(amountInput, 0, 4);
            inputs.Controls.Add(actions, 0, 6);
            inputs.Controls.Add(feedback, 0, 7);
            inputArea = Theme.Card(inputs);

            resultBox = Theme.Input("المبلغ بعد التحويل", rightToLeft: false);
            resultBox.ReadOnly = true;
            resultBox.BackColor = Theme.Field;
            unitLabel = Theme.Label(string.Empty, Theme.Highlight, true);
            unitLabel.RightToLeft = RightToLeft.No;
            unitLabel.TextAlign = ContentAlignment.MiddleRight;
            dateLabel = Theme.Label(string.Empty, Theme.Muted);
            var results = Theme.Layout(40, 30, 42, 36, 30, -100);
            results.Controls.Add(Theme.Heading("نتيجة التحويل"), 0, 0);
            results.Controls.Add(Theme.Label("المبلغ بعد التحويل", Theme.Muted), 0, 1);
            results.Controls.Add(resultBox, 0, 2);
            results.Controls.Add(unitLabel, 0, 3);
            results.Controls.Add(dateLabel, 0, 4);
            var resultPanel = Theme.Card(results);
            resultPanel.BackColor = Theme.Raised;

            var columns = Theme.Columns(-42, 16, -58);
            columns.Controls.Add(resultPanel, 0, 0);
            columns.Controls.Add(inputArea, 2, 0);
            var body = Theme.Layout(330, -100);
            body.Controls.Add(columns, 0, 0);
            BuildPage("تحويل العملات", "اختر العملتين وأدخل المبلغ. يُحسب التحويل باستخدام أحدث أسعار الأرشيف.", body);
            AcceptButton = calculate;
        }
    }
}
