using JaTak.DesktopApp.Services;
using JaTak.WebApi.DTOs;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JaTak.DesktopApp.Forms
{
    public partial class MyOffersForm : Form
    {
        private readonly string _shopName;
        private readonly OfferApiService _offerApiService = new OfferApiService();

        public MyOffersForm(string shopName)
        {
            InitializeComponent();

            _shopName = shopName;

            btnCreateNewOffer.TabStop = false;

            Shown += async (sender, e) => await LoadOffersAsync();
        }

        private async Task LoadOffersAsync()
        {
            try
            {
                List<OfferDto> offers =
                    await _offerApiService.GetOffersByShopOwnerIdAsync(1);

                flpOffers.Controls.Clear();

                pnlEmptyState.Visible = offers.Count == 0;
                flpOffers.Visible = offers.Count > 0;

                foreach (OfferDto offer in offers)
                {
                    OfferCard card = new OfferCard
                    {
                        Size = new Size(260, 300),
                        Margin = new Padding(10)
                    };

                    card.SetOffer(offer);

                    card.OfferClicked += (s, e) =>
                    {
                        using ViewOfferDetails detailsForm =
                            new ViewOfferDetails(card.CurrentOffer);

                        detailsForm.ShowDialog(this);
                    };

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

        private async void btnCreateOffer_Click(object sender, EventArgs e)
        {
            using CreateOfferForm createOfferForm = new CreateOfferForm(_shopName);

            createOfferForm.ShowDialog(this);

            await LoadOffersAsync();
        }
    }
}