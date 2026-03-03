using Microsoft.EntityFrameworkCore;
using volonteer.Models;
namespace volonteer
{
    public partial class FormLogin : Form
    {
        public User CurrentUser { get; private set; }
        public Role UserRole { get; private set; }
        public bool IsGuest { get; private set; }
        public FormLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(txtLogin.Text) || String.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Необходимо ввести логин и пароль", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using(var db = new VolonterContext())
            {
                var user = db.Users
                    .Include(u => u.Role)
                    .FirstOrDefault(u=>u.Login == txtLogin.Text && u.UserPassword == txtPassword.Text);

                if (user != null)
                {
                    CurrentUser = user;
                    UserRole = user.Role;
                    IsGuest = false;
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnGuest_Click(object sender, EventArgs e)
        {
           IsGuest = true;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
