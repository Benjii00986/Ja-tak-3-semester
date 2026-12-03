using System;
using System.IO;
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
            LoadOfferImage(offer.ImageUrl);

            lblProductName.Text = offer.ProductName;
            lblShopName2.Text = offer.ShopName;
            lblPrice.Text = $"{offer.Price:N2} kr.";
            lblOriginalPrice.Text = $"{offer.OriginalPrice:N2} kr.";
            lblQuantity.Text = $"Quantity: {offer.QuantityLeft}";
        }

        /// <summary>
        /// Loads the product image from the DesktopApp Images folder.
        /// </summary>
        /// <param name="imageUrl">The filename of the product image.</param>
        private void LoadOfferImage(string imageUrl)
        {
            string imagePath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Images",
                imageUrl);

            if (File.Exists(imagePath))
            {
                picProduct.ImageLocation = imagePath;
                picProduct.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }
    }
}