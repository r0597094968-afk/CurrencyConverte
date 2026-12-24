using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverter.Forms
{
    internal sealed partial class MainForm
    {
        private Panel contentHost;
        private Panel navigationBar;
        private Label sidebarTitle;
        private Button logoutButton;
        private ToolTip navigationTips;

        private void InitializeComponent()
        {
            Theme.FormStyle(this);
            SuspendLayout();
            Text = "نظام تحويل العملات";
            ClientSize = new Size(1120, 720);
            MinimumSize = new Size(920, 667);
            StartPosition = FormStartPosition.CenterScreen;
            contentHost = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Canvas };
            navigationBar = new Panel { Dock = DockStyle.Right, Width = 220, BackColor = Theme.Sidebar };
            navigationTips = new ToolTip();

            var sidebar = Theme.Layout(66, 40, 18, 49, 49, 49, 49, 49, -100, 48);
            sidebar.Padding = new Padding(12, 10, 12, 18);
            sidebarTitle = Theme.Heading("نظام تحويل العملات", Color.White);
            var menu = Theme.Button("☰", primary: false);
            menu.AccessibleName = "طي القائمة أو توسيعها";
            menu.Click += ToggleNavigation;
            navigationTips.SetToolTip(menu, menu.AccessibleName);
            sidebar.Controls.Add(sidebarTitle, 0, 0);
            sidebar.Controls.Add(menu, 0, 1);
            AddNavigation(sidebar, Module.Home, "الرئيسية", "⌂", 3);
            AddNavigation(sidebar, Module.Rates, "أسعار العملات", "≡", 4);
            AddNavigation(sidebar, Module.Converter, "تحويل العملات", "⇄", 5);
            AddNavigation(sidebar, Module.Favorites, "المفضلة", "★", 6);
            AddNavigation(sidebar, Module.History, "التحليل التاريخي", "↗", 7);
            logoutButton = NavigationButton("تسجيل الخروج", "↪");
            logoutButton.Click += Logout;
            sidebar.Controls.Add(logoutButton, 0, 9);
            navigationBar.Controls.Add(sidebar);
            Controls.Add(contentHost);
            Controls.Add(navigationBar);
            Shown += ShowStartupErrors;
            ResumeLayout(false);
        }

        private void AddNavigation(TableLayoutPanel sidebar, Module module, string text, string symbol, int row)
        {
            var button = NavigationButton(text, symbol);
            button.Click += (sender, args) => Navigate(module);
            navigation.Add(module, button);
            sidebar.Controls.Add(button, 0, row);
        }

        private Button NavigationButton(string text, string symbol)
        {
            var button = Theme.Button(text);
            button.AccessibleName = text;
            button.Tag = symbol;
            button.Margin = new Padding(0, 2, 0, 3);
            button.Padding = new Padding(8, 0, 8, 0);
            button.BackColor = Theme.Navy;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = Theme.NavHover;
            navigationTips.SetToolTip(button, text);
            return button;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                navigationTips?.Dispose();
            base.Dispose(disposing);
        }
    }
}
