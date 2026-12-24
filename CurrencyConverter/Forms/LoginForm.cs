using System;
using System.Windows.Forms;

namespace CurrencyConverter.Forms
{
    internal sealed partial class LoginForm : Form
    {
        public bool Authenticated { get; private set; }

        public LoginForm()
        {
            InitializeComponent();
            Shown += (sender, args) => userInput.Focus();
        }

        private void SignIn(object sender, EventArgs args)
        {
            if (userInput.Text.Trim() == "Admin" && passwordInput.Text == "123")
            {
                Authenticated = true;
                Close();
                return;
            }

            statusLabel.Text = "اسم المستخدم أو كلمة المرور غير صحيحة.";
            passwordInput.Clear();
            passwordInput.Focus();
        }
    }
}
