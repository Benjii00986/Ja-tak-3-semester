using JaTak.WebApi.DTOs;

namespace JaTak.DesktopApp
{

    /// <summary>
    /// Represents a user control for displaying offer information.
    /// </summary>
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

            UpdateOfferStatus(offer);
        }

        /// <summary>
        /// Updates the status display for the offer.
        /// </summary>
        /// <param name="offer"></param>
        private void UpdateOfferStatus(OfferDto offer)
        {
            lblStatus.Text = "Status:";
            lblStatus.ForeColor = Color.Gray;
            lblStatus.BackColor = Color.Transparent;

            if (offer.IsActive)
            {
                lblStatusValue.Text = "PUBLICERET";
                lblStatusValue.ForeColor = Color.DarkGreen;
                lblStatusValue.BackColor = Color.Honeydew;
            }
            else
            {
                lblStatusValue.Text = "KLADDE";
                lblStatusValue.ForeColor = Color.DimGray;
                lblStatusValue.BackColor = Color.WhiteSmoke;
            }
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