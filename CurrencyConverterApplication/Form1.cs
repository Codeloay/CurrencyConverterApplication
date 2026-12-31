using System;
using System.Windows.Forms;

namespace CurrencyConverterApplication
{
    public partial class form_login : Form
    {
        public form_login()
        {
            InitializeComponent();
            TB_pass.UseSystemPasswordChar = false;
            TB_pass.PasswordChar = '*';
            AcceptButton = btn_login;
        }

        private void chb_viewpass_CheckedChanged(object sender, EventArgs e)
        {
            if (chb_viewpass.Checked)
            {
                TB_pass.PasswordChar = '\0';
                chb_viewpass.Text = "إخفاء كلمة المرور";
            }
            else
            {
                TB_pass.PasswordChar = '*';
                chb_viewpass.Text = "إظهار كلمة المرور";
            }
        }

        private void btn_login_Click(object sender, EventArgs e)
        {
            Login();
        }

        private void Login()
        {
            string username = TB_username.Text.Trim();
            string pass = TB_pass.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show(
                    "الرجاء إدخال اسم المستخدم وكلمة المرور.",
                    "تنبيه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                if (string.IsNullOrEmpty(username))
                    TB_username.Focus();
                else
                    TB_pass.Focus();
                return;
            }

            if (username == "Admin" && pass == "123")
            {
                MainForm main = new MainForm();
                main.FormClosed += (s, args) => Close();
                main.Show();
                Hide();
            }
            else
            {
                MessageBox.Show(
                    "اسم المستخدم أو كلمة المرور غير صحيحة.",
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                TB_pass.Clear();
                TB_pass.Focus();
            }
        }
    }
}