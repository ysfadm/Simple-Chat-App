using Simple_Chat_App.Services;

namespace Simple_Chat_App.Forms
{
    public partial class LoginForm : Form
    {
        public string Username { get; private set; } = string.Empty;
        public bool LoginSuccessful { get; private set; }

        public LoginForm()
        {
            InitializeComponent();
            this.AcceptButton = btnLogin;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username))
            {
                ShowStatus("Please enter a username.", Color.Red);
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                ShowStatus("Please enter a password.", Color.Red);
                return;
            }

            if (username.Length < 3)
            {
                ShowStatus("Username must be at least 3 characters.", Color.Red);
                return;
            }

            if (password.Length < 4)
            {
                ShowStatus("Password must be at least 4 characters.", Color.Red);
                return;
            }

            bool isNewUser = !AuthenticationService.UserExists(username);

            if (AuthenticationService.Login(username, password))
            {
                Username = username;
                LoginSuccessful = true;

                if (isNewUser)
                {
                    MessageBox.Show($"Welcome, {username}! Your account has been created.", 
                        "Registration Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                ShowStatus("Invalid username or password.", Color.Red);
                LoginSuccessful = false;
            }
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = chkShowPassword.Checked ? '\0' : '*';
        }

        private void ShowStatus(string message, Color color)
        {
            lblStatus.Text = message;
            lblStatus.ForeColor = color;
        }
    }
}
