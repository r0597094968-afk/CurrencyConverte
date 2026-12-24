using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverter.Forms
{
    internal sealed partial class LoginForm
    {
        private TextBox userInput;
        private TextBox passwordInput;
        private Label statusLabel;

        private void InitializeComponent()
        {
            Theme.FormStyle(this);
            SuspendLayout();
            Text = "نظام تحويل العملات";
            ClientSize = new Size(820, 460);
            MinimumSize = new Size(836, 499);
            StartPosition = FormStartPosition.CenterScreen;
            MaximizeBox = false;
            FormBorderStyle = FormBorderStyle.FixedSingle;

            var shell = Theme.Columns(-42, -58);
            var brand = Theme.Layout(-44, 55, 92, 54, -56);
            brand.Padding = new Padding(28);
            brand.BackColor = Theme.Sidebar;
            var brandMark = Theme.Metric("⇄");
            brandMark.ForeColor = Theme.Highlight;
            var brandTitle = Theme.Title("نظام تحويل\nالعملات");
            brandTitle.ForeColor = Color.White;
            brand.Controls.Add(brandMark, 0, 1);
            brand.Controls.Add(brandTitle, 0, 2);
            brand.Controls.Add(Theme.Label("أسعار الصرف والتحويل والتحليل التاريخي", Theme.Muted), 0, 3);
            shell.Controls.Add(brand, 0, 0);

            var fields = Theme.Layout(-50, 54, 32, 42, 32, 42, 16, 43, 34, -50);
            fields.Padding = new Padding(52, 16, 52, 12);
            fields.BackColor = Theme.Surface;
            userInput = Theme.Input("اسم المستخدم", rightToLeft: false);
            passwordInput = Theme.Input("كلمة المرور", rightToLeft: false);
            passwordInput.UseSystemPasswordChar = true;
            userInput.TabIndex = 0;
            passwordInput.TabIndex = 1;
            var signIn = Theme.Button("تسجيل الدخول");
            signIn.TabIndex = 2;
            signIn.Click += SignIn;
            statusLabel = Theme.Label(string.Empty, Theme.Error, true);
            fields.Controls.Add(Theme.Title("تسجيل الدخول"), 0, 1);
            fields.Controls.Add(Theme.Label("اسم المستخدم"), 0, 2);
            fields.Controls.Add(userInput, 0, 3);
            fields.Controls.Add(Theme.Label("كلمة المرور"), 0, 4);
            fields.Controls.Add(passwordInput, 0, 5);
            fields.Controls.Add(signIn, 0, 7);
            fields.Controls.Add(statusLabel, 0, 8);
            shell.Controls.Add(fields, 1, 0);
            Controls.Add(shell);
            AcceptButton = signIn;
            ResumeLayout(false);
        }
    }
}
