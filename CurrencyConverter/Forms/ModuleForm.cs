using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverter.Forms
{
    internal class ModuleForm : Form
    {
        protected void BuildPage(string title, string description, Control body)
        {
            Theme.FormStyle(this);
            Text = title;
            ClientSize = new Size(860, 700);
            var page = Theme.Layout(52, 32, 18, -100);
            page.Padding = new Padding(30, 22, 30, 24);
            page.Controls.Add(Theme.Title(title), 0, 0);
            page.Controls.Add(Theme.Label(description, Theme.Muted), 0, 1);
            page.Controls.Add(body, 0, 3);
            Controls.Add(page);
        }
    }
}
