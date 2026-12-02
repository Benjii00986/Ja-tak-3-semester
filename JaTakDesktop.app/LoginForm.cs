using JaTak.DesktopApp;

namespace JaTakDesktop.app
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            textEmail.TextChanged += ClearLoginError;
            textPassword.TextChanged += ClearLoginError;
            AcceptButton = btnLogin;
        }

        private const string TestEmail = "butik@test.dk";
        private const string TestPassword = "123456";
        private const string TestShopName = "Test Butik";

        /// <summary>
        /// Validates the entered test credentials and opens the main application when login succeeds.
        /// </summary>
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string email = textEmail.Text.Trim();
            string password = textPassword.Text;

            if (email == TestEmail && password == TestPassword)
            {
                MainForm mainForm = new MainForm(TestShopName);

                Hide();

                mainForm.FormClosed += (s, args) => Close();

                mainForm.Show();
            }
            else
            {
                lblLoginError.Visible = true;

                textEmail.BackColor = Color.MistyRose;
                textPassword.BackColor = Color.MistyRose;
            }
        }

        /// <summary>
        /// Clears the login error when the user changes their credentials.
        /// </summary>
        private void ClearLoginError(object sender, EventArgs e)
        {
            lblLoginError.Visible = false;

            textEmail.BackColor = Color.White;
            textPassword.BackColor = Color.White;
        }
    }
}

