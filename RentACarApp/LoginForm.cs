using System;
using System.Windows.Forms;
using RentACarApp.DataAccess;

namespace RentACarApp
{
    public partial class LoginForm : Form
    {
        private readonly IUserRepository _userRepo = new UserRepository();

        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                string username = txtUsername.Text.Trim();
                string password = txtPassword.Text.Trim();

                if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                {
                    MessageBox.Show("İstifadəçi adı və şifrəni daxil edin.", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var user = _userRepo.Authenticate(username, password);
                if (user == null)
                {
                    MessageBox.Show("İstifadəçi adı və ya şifrə yanlışdır!", "Giriş Xətası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                this.Hide();
                var mainForm = new MainForm(user);
                mainForm.FormClosed += (s, args) => this.Close();
                mainForm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Verilənlər bazası ilə bağlantı xətası: " + ex.Message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
