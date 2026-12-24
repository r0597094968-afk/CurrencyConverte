using System;
using System.IO;
using System.Windows.Forms;
using CurrencyConverter.Forms;
using CurrencyConverter.Services;

namespace CurrencyConverter
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var bundled = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            var imports = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "CurrencyConverter", "Rates");
            var archive = new RateArchive(new JsonRateFileReader(), imports);
            archive.LoadDirectory(bundled, optional: false);
            archive.LoadDirectory(imports, optional: true);

            using (var context = new ConverterApplicationContext(archive))
                Application.Run(context);
        }
    }

    internal sealed class ConverterApplicationContext : ApplicationContext
    {
        private readonly RateArchive archive;

        public ConverterApplicationContext(RateArchive archive) : base(new LoginForm())
        {
            this.archive = archive;
        }

        protected override void OnMainFormClosed(object sender, EventArgs e)
        {
            if (MainForm is LoginForm login && login.Authenticated)
            {
                MainForm = new MainForm(archive, new FavoritesSession());
                MainForm.Show();
            }
            else if (MainForm is MainForm main && main.LoggedOut)
            {
                MainForm = new LoginForm();
                MainForm.Show();
            }
            else
            {
                base.OnMainFormClosed(sender, e);
            }
        }
    }
}
