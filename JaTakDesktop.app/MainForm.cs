using JaTak.DesktopApp.Services;
using JaTak.WebApi.DTOs;
using JaTakDesktop.app;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using JaTak.WebApi.DTOs;

namespace JaTak.DesktopApp
{
    public partial class MainForm : Form
    {
        private readonly OfferApiService _offerApiService = new OfferApiService();
        public MainForm(string shopName)
        {
            InitializeComponent();

            CancelButton = null;

            lblShopName.Text = shopName;

            Shown += async (sender, e) => await LoadOffersAsync();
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

        /// <summary>
        /// Retrieves the shop owner's offers from the API
        /// and displays them as OfferCard controls.
        /// </summary>
        private async Task LoadOffersAsync()
        {
            try
            {
                List<OfferDto> offers =
                    await _offerApiService.GetOffersByShopOwnerIdAsync(1);

                flpOffers.Controls.Clear();

                foreach (OfferDto offer in offers)
                {
                    OfferCard card = new OfferCard
                    {
                        Size = new Size(260, 300),
                        Margin = new Padding(10)
                    };

                    card.SetOffer(offer);

                    flpOffers.Controls.Add(card);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Kunne ikke hente tilbud: {ex.Message}",
                    "Fejl",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
