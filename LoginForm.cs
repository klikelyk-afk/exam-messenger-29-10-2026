using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace exam_messenger_29_10_2026
{
    public partial class LoginForm : Form
    {
        public string LoggedInUsername { get; private set; } = "";
        public string ServerHost => txtHost.Text.Trim();
        public int ServerPort => int.TryParse(txtPort.Text.Trim(), out int p) ? p : 5000;

        public LoginForm()
        {
            InitializeComponent();
            txtPassword.UseSystemPasswordChar = true;

            button1.Click += btnLogin_Click;
            button2.Click += btnRegister_Click;

            List<UserAccount> users = LocalStorage.LoadUsers();
            if (users.Count == 0)
            {
                lblStatus.Text = "First launch: enter a username and password and click Register.";
            }
            else
            {
                lblStatus.Text = "";
            }
        }

        private void btnRegister_Click(object? sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                lblStatus.Text = "Enter a username and password.";
                return;
            }

            List<UserAccount> users = LocalStorage.LoadUsers();
            if (users.Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
            {
                lblStatus.Text = "This username is already taken.";
                return;
            }

            users.Add(new UserAccount
            {
                Username = username,
                PasswordHash = LocalStorage.HashPassword(password)
            });
            LocalStorage.SaveUsers(users);
            LocalStorage.SaveProfile(new UserProfileData { Username = username });

            OpenMainAndHide(username);
        }

        private void btnLogin_Click(object? sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                lblStatus.Text = "Enter a username and password.";
                return;
            }

            List<UserAccount> users = LocalStorage.LoadUsers();
            string hash = LocalStorage.HashPassword(password);

            UserAccount? found = users.FirstOrDefault(u =>
                u.Username.Equals(username, StringComparison.OrdinalIgnoreCase) &&
                u.PasswordHash == hash);

            if (found == null)
            {
                lblStatus.Text = "Invalid username or password.";
                return;
            }

            OpenMainAndHide(found.Username);
        }

        private void OpenMainAndHide(string username)
        {
            LoggedInUsername = username;
            var mainForm = new MainForm(LoggedInUsername, ServerHost, ServerPort);
            mainForm.FormClosed += (_, _) => Close();
            mainForm.Show();
            Hide();
        }
    }
}