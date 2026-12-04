using JaTak.DesktopApp.Forms;
using JaTakDesktop.app;
using System;
using System.Windows.Forms;

namespace JaTak.DesktopApp
{
    public partial class MainForm : Form
    {
        private readonly string _shopName;
        public MainForm(string shopName)
        {
            InitializeComponent();

            _shopName = shopName;

            lblShopName.Text = shopName;

            btnMyOffers.TabStop = false;
            btnLogout.TabStop = false;

            CancelButton = null;

            Shown += (sender, e) => ShowContent(new MyOffersForm(_shopName));
        }

        /// <summary>
        /// Displays a form inside the main content panel.
        /// </summary>
        public void ShowContent(Form form)
        {
            pnlContent.Controls.Clear();

            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(form);
            form.Show();
        }

        /// <summary>
        /// Opens the My Offers view.
        /// </summary>
        private void btnMyOffers_Click(object sender, EventArgs e)
        {
            ShowContent(new MyOffersForm(_shopName));
        }

        // <summary>
        /// Opens the Create Offer view.
        /// </summary>
        private void btnCreateOffer_Click(object sender, EventArgs e)
        {
            ShowContent(new CreateOfferForm(_shopName));
        }

        /// <summary>
        /// Logs out and returns to the login form.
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