using JaTak.DesktopApp.Services;
using JaTak.WebApi.DTOs;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Linq;

namespace JaTak.DesktopApp.Forms
{
    public partial class MyOffersForm : Form
    {
        private readonly string _shopName;
        private readonly OfferApiService _offerApiService = new OfferApiService();

        public MyOffersForm(string shopName)
        {
            InitializeComponent();

            flpOffers.Resize += (s, e) => ResizeOfferCards();

            _shopName = shopName;

            btnCreateNewOffer.TabStop = false;

            Shown += async (sender, e) => await LoadOffersAsync();
        }
        private void ResizeOfferCards()
        {
            int availableWidth = flpOffers.ClientSize.Width;
            int cardWidth = 260;
            int spacing = 20;

            int cardsPerRow = Math.Max(1, availableWidth / (cardWidth + spacing));

            foreach (OfferCard card in flpOffers.Controls.OfType<OfferCard>())
            {
                card.Width = cardWidth;
            }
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
                        MainForm mainForm = (MainForm)Application.OpenForms["MainForm"];

                        mainForm.ShowContent(
                            new ViewOfferDetails(card.CurrentOffer));
                    };

                    flpOffers.Controls.Add(card);

                    ResizeOfferCards();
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