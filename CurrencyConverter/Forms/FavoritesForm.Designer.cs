using System.Windows.Forms;

namespace CurrencyConverter.Forms
{
    internal sealed partial class FavoritesForm
    {
        private DataGridView pairsGrid;
        private Button useButton;
        private Button deleteButton;
        private Label statusLabel;

        private void InitializeComponent()
        {
            useButton = Theme.Button("✓  استخدام الزوج");
            useButton.AccessibleName = "استخدام الزوج";
            useButton.Click += UseSelected;
            deleteButton = Theme.Button("✕  حذف المحدد", primary: false);
            deleteButton.AccessibleName = "حذف المحدد";
            deleteButton.Click += DeleteSelected;

            pairsGrid = Theme.Grid("جدول المفضلة");
            pairsGrid.Columns.AddRange(
                Theme.Column("Item1", "من عملة", 50),
                Theme.Column("Item2", "إلى عملة", 50));
            pairsGrid.CellDoubleClick += OnPairDoubleClick;
            pairsGrid.SelectionChanged += UpdateActions;
            statusLabel = Theme.Label(string.Empty, Theme.Muted);
            var actions = Theme.Columns(-100, 150, 10, 170);
            actions.Controls.Add(deleteButton, 1, 0);
            actions.Controls.Add(useButton, 3, 0);
            var contents = Theme.Layout(42, 14, -100, 35);
            contents.Controls.Add(actions, 0, 0);
            contents.Controls.Add(pairsGrid, 0, 2);
            contents.Controls.Add(statusLabel, 0, 3);            BuildPage("التحويلات المفضلة", "استخدم أزواج العملات التي حفظتها خلال هذه الجلسة.", Theme.Card(contents));
        }
    }
}