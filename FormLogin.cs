using System;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
            this.Text = "Авторизация";
            this.StartPosition = FormStartPosition.CenterScreen;
            txtPassword.PasswordChar = '*';
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль!");
                return;
            }

            if (DBHelper.ValidateUser(login, password, out string fullName, out string role))
            {
                FormMain mainForm = new FormMain(fullName, role);
                mainForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль!");
            }
        }

        private void btnGuest_Click(object sender, EventArgs e)
        {
            FormMain mainForm = new FormMain("Гость", "гость");
            mainForm.Show();
            this.Hide();
        }
    }
}
