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

            OfferCard offerCard = new OfferCard
            {
                Size = new Size(260, 300),
                Margin = new Padding(10)
            };

            flpOffers.Controls.Add(offerCard);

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

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void label1_Click_2(object sender, EventArgs e)
        {

        }

        private void lblPrice_Click(object sender, EventArgs e)
        {

        }

        private void offerCard1_Load(object sender, EventArgs e)
        {

        }
    }
}
