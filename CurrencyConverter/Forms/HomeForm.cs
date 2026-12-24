using System;
using CurrencyConverter.Services;

namespace CurrencyConverter.Forms
{
    internal sealed partial class HomeForm : ModuleForm
    {
        private readonly RateArchive archive;
        private readonly Action<Module> navigate;

        public HomeForm(RateArchive archive, Action<Module> navigate)
        {
            this.archive = archive;
            this.navigate = navigate;
            InitializeComponent();
        }
    }
}
