using System;
using System.Linq;
using System.Windows.Forms;
using CurrencyConverter.Services;

namespace CurrencyConverter.Forms
{
    internal sealed partial class FavoritesForm : ModuleForm
    {
        private readonly FavoritesSession favorites;
        private readonly Func<Tuple<string, string>, bool> usePair;

        public FavoritesForm(FavoritesSession favorites, Func<Tuple<string, string>, bool> usePair)
        {
            this.favorites = favorites;
            this.usePair = usePair;
            InitializeComponent();
            RefreshRows();
        }

        private void RefreshRows()
        {
            pairsGrid.DataSource = favorites.Pairs.ToList();
            statusLabel.ForeColor = Theme.Muted;
            statusLabel.Text = favorites.Pairs.Count == 0
                ? "المفضلة فارغة. أضف زوجًا من شاشة تحويل العملات."
                : "انقر مرتين على صف لاستخدام الزوج.";
            UpdateActions(this, EventArgs.Empty);
        }

        private void UpdateActions(object sender, EventArgs e)
        {
            useButton.Enabled = deleteButton.Enabled = pairsGrid.SelectedRows.Count > 0;
        }

        private void UseSelected(object sender, EventArgs e)
        {
            if (pairsGrid.SelectedRows.Count > 0)
                UseRow(pairsGrid.SelectedRows[0]);
        }

        private void OnPairDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
                UseRow(pairsGrid.Rows[e.RowIndex]);
        }

        private void UseRow(DataGridViewRow row)
        {
            if (row.DataBoundItem is Tuple<string, string> pair && !usePair(pair))
            {
                statusLabel.ForeColor = Theme.Error;
                statusLabel.Text = "إحدى العملتين غير متوفرة في أحدث ملف أسعار.";
            }
        }

        private void DeleteSelected(object sender, EventArgs e)
        {
            if (pairsGrid.SelectedRows.Count == 0)
                return;

            var pair = (Tuple<string, string>)pairsGrid.SelectedRows[0].DataBoundItem;
            favorites.Remove(pair);
            RefreshRows();
        }
    }
}
