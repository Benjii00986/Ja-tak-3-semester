namespace JaTakDesktop.app
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();

            CenterLoginPanel();
            CenterLoginControls();
        }

        /// <summary>
        /// Centers the login panel horizontally and vertically within the form.
        /// </summary>
        private void CenterLoginPanel()
        {
            pnlLogin.Left = (ClientSize.Width - pnlLogin.Width) / 2;
            pnlLogin.Top = (ClientSize.Height - pnlLogin.Height) / 2;
        }

        /// <summary>
        /// Centers the login controls horizontally within the login panel.
        /// </summary>
        private void CenterLoginControls()
        {
            CenterControl(lblTitle);
            CenterControl(lblDescription);
            CenterControl(textEmail);
            CenterControl(textPassword);
            CenterControl(btnLogin);
            CenterControl(lblTestCredentials);

            // Align input labels with their textboxes
            lblEmail.Left = textEmail.Left;
            lblPassword.Left = textPassword.Left;
        }

        /// <summary>
        /// Centers a control horizontally within its parent container.
        /// </summary>
        /// <param name="control">The control to center.</param>
        private void CenterControl(Control control)
        {
            control.Left = (control.Parent.ClientSize.Width - control.Width) / 2;
        }

        private void textEmail_TextChanged(object sender, EventArgs e)
        {

        }
    }
}