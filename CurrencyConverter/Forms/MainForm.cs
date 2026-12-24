using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CurrencyConverter.Services;

namespace CurrencyConverter.Forms
{
    internal enum Module
    {
        Home, Rates, Converter, Favorites, History
    }

    internal sealed partial class MainForm : Form
    {
        private readonly RateArchive archive;
        private readonly FavoritesSession favorites;
        private readonly Dictionary<Module, Button> navigation = new Dictionary<Module, Button>();
        private ModuleForm currentPage;
        private Module currentModule;
        private bool collapsed;

        public bool LoggedOut { get; private set; }

        public MainForm(RateArchive archive, FavoritesSession favorites)
        {
            this.archive = archive;
            this.favorites = favorites;
            InitializeComponent();
            Navigate(Module.Home);
        }

        private void Navigate(Module module)
        {
            ModuleForm page;
            switch (module)
            {
                case Module.Rates:
                    page = new RatesForm(archive);
                    break;
                case Module.Converter:
                    page = new ConverterForm(archive, favorites);
                    break;
                case Module.Favorites:
                    page = new FavoritesForm(favorites, UsePair);
                    break;
                case Module.History:
                    page = new HistoryForm(archive);
                    break;
                default:
                    page = new HomeForm(archive, Navigate);
                    break;
            }

            ShowPage(module, page);
        }

        private bool UsePair(Tuple<string, string> pair)
        {
            var latest = archive.Latest;
            if (latest == null || !latest.Rates.ContainsKey(pair.Item1) || !latest.Rates.ContainsKey(pair.Item2))
                return false;

            ShowPage(Module.Converter, new ConverterForm(archive, favorites, pair));
            return true;
        }

        private void ShowPage(Module module, ModuleForm page)
        {
            contentHost.SuspendLayout();
            if (currentPage != null)
            {
                contentHost.Controls.Remove(currentPage);
                currentPage.Dispose();
            }

            currentModule = module;
            currentPage = page;
            page.TopLevel = false;
            page.FormBorderStyle = FormBorderStyle.None;
            page.Dock = DockStyle.Fill;
            contentHost.Controls.Add(page);
            page.Show();
            contentHost.ResumeLayout(true);
            UpdateNavigation();
        }

        private void ToggleNavigation(object sender, EventArgs e)
        {
            collapsed = !collapsed;
            navigationBar.Width = (int)Math.Round((collapsed ? 70 : 220) * DeviceDpi / 96.0);
            UpdateNavigation();
        }

        private void UpdateNavigation()
        {
            sidebarTitle.Text = collapsed ? "⇄" : "نظام تحويل العملات";
            sidebarTitle.TextAlign = collapsed ? ContentAlignment.MiddleCenter : ContentAlignment.MiddleLeft;
            foreach (var entry in navigation)
                UpdateNavigationButton(entry.Value, entry.Key == currentModule);
            UpdateNavigationButton(logoutButton, false);
        }

        private void UpdateNavigationButton(Button button, bool active)
        {
            button.Text = collapsed ? (string)button.Tag : button.AccessibleName;
            button.TextAlign = collapsed ? ContentAlignment.MiddleCenter : ContentAlignment.MiddleLeft;
            button.BackColor = active ? Theme.Accent : Theme.Navy;
            button.Font = active ? Theme.StrongFont : Theme.BodyFont;
            button.ForeColor = active ? Color.White : Theme.Ink;
        }

        private void Logout(object sender, EventArgs e)
        {
            LoggedOut = true;
            Close();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            favorites.Clear();
            base.OnFormClosed(e);
        }

        private void ShowStartupErrors(object sender, EventArgs e)
        {
            if (archive.StartupErrors.Count == 0)
                return;
            var errors = string.Join(Environment.NewLine, archive.StartupErrors.Take(8));
            Theme.Message(this, "ملفات الأسعار", errors, MessageBoxIcon.Warning);
        }
    }
}
