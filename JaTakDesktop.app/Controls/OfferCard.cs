using System;
using System.Windows.Forms;
using JaTak.WebApi.DTOs;

namespace JaTak.DesktopApp
{
    public partial class OfferCard : UserControl
    {
        public OfferCard()
        {
            InitializeComponent();
            WireClickEvents(this);
        }

        private void WireClickEvents(Control parent)
        {
            parent.Click += OfferCard_Click;

            foreach (Control child in parent.Controls)
            {
                WireClickEvents(child);
            }
        }

        public OfferDto CurrentOffer { get; private set; }

        public event EventHandler OfferClicked;

        /// <summary>
        /// Updates the offer card with information from an offer.
        /// </summary>
        /// <param name="offer">The offer data to display.</param>
        public void SetOffer(OfferDto offer)
        {
            CurrentOffer = offer;

            LoadOfferImage(offer.ImageUrl);

            lblProductName.Text = offer.ProductName;
            lblShopName2.Text = offer.ShopName;
            lblPrice.Text = $"{offer.Price:N2} kr.";
            lblOriginalPrice.Text = $"{offer.OriginalPrice:N2} kr.";
            lblQuantity.Text = $"Quantity: {offer.QuantityLeft}";
        }

        /// <summary>
        /// Loads the product image from the API.
        /// </summary>
        /// <param name="imageUrl">The filename of the product image.</param>
        private void LoadOfferImage(string imageUrl)
        {
            if (string.IsNullOrWhiteSpace(imageUrl))
            {
                return;
            }

            picProduct.ImageLocation = $"https://localhost:7217/images/{imageUrl}";
            picProduct.SizeMode = PictureBoxSizeMode.Zoom;
        }

        private void OfferCard_Click(object sender, EventArgs e)
        {
            OfferClicked?.Invoke(this, EventArgs.Empty);
        }
    }
}