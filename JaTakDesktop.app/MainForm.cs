using JaTakDesktop.app;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace JaTak.DesktopApp
{
    public partial class MainForm : Form
    {
        public MainForm(string shopName)
        {
            InitializeComponent();

            CancelButton = null;

            lblShopName.Text = shopName;
        }

        private void lblLoggedInAs_Click(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// Logs out the current shop owner and returns to the login form.
        /// </summary>
        private void btnLogout_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();

            Hide();

            loginForm.FormClosed += (s, args) => Close();

            loginForm.Show();
        }
    }
}
