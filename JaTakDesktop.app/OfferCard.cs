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
        }

        /// <summary>
        /// Updates the offer card with information from an offer.
        /// </summary>
        /// <param name="offer">The offer data to display.</param>
        public void SetOffer(OfferDto offer)
        {
            lblProductName.Text = offer.ProductName;
            lblShopName2.Text = offer.ShopName;
            lblPrice.Text = $"{offer.Price:N2} kr.";
            lblOriginalPrice.Text = $"{offer.OriginalPrice:N2} kr.";
            lblQuantity.Text = $"Quantity: {offer.QuantityLeft}";
        }
    }
}