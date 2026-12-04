using JaTak.DataAccess.Models;
using JaTak.DesktopApp.Forms;
using JaTak.WebApi.DTOs;

namespace JaTak.DesktopApp
{
    public partial class ViewOfferDetails : Form
    {
        private readonly OfferDto _offer;

        public ViewOfferDetails(OfferDto offer)
        {
            InitializeComponent();

            _offer = offer;

            lblTilbageTilMineTilbud.Cursor = Cursors.Hand;
            lblTilbageTilMineTilbud.Click += lblTilbageTilMineTilbud_Click;

            Load += ViewOfferDetails_Load;
        }

        private void LoadOfferImage(string? imageUrl)
        {
            if (string.IsNullOrWhiteSpace(imageUrl))
            {
                return;
            }

            picProductImage.ImageLocation = $"https://localhost:7217/images/{imageUrl}";
            picProductImage.SizeMode = PictureBoxSizeMode.Zoom;
        }

        private void ViewOfferDetails_Load(object? sender, EventArgs e)
        {
            if (_offer == null)
            {
                return;
            }

            lblProductName.Text = _offer.ProductName;
            lblLocation.Text = $"Lokation: {_offer.PickupPoint}";
            lblDescription.Text = $"Beskrivelse: {_offer.Description}";

            if (_offer.PickupStartDateTime.HasValue && _offer.PickupEndDateTime.HasValue)
            {
                lblAddress.Text = $"Adresse: {_offer.ShopName} ({_offer.PickupStartDateTime.Value:dd-MM-yyyy} kl. {_offer.PickupStartDateTime.Value:HH:mm}-{_offer.PickupEndDateTime.Value:HH:mm})";
            }
            else
            {
                lblAddress.Text = $"Adresse: {_offer.ShopName}";
            }

            if (_offer.PickupEndDateTime.HasValue)
            {
                lblExpirationDate.Text = $"Udløbsdato: {_offer.PickupEndDateTime.Value:dd-MM-yyyy}";
            }
            else
            {
                lblExpirationDate.Text = "Udløbsdato: Ikke angivet";
            }

            lblPrice.Text = $"Pris: {_offer.Price:0.00} kr. - Original pris: {_offer.OriginalPrice:0.00} kr.";
            lblQuantity.Text = $"Antal tilbage: {_offer.QuantityLeft} - Start Antal: {_offer.Quantity}";

            LoadOfferImage(_offer.ImageUrl);
        }

        private void lblTilbageTilMineTilbud_Click(object? sender, EventArgs e)
        {
            MainForm? mainForm = (MainForm?)Application.OpenForms["MainForm"];

            if (mainForm != null)
            {
                mainForm.ShowContent(new MyOffersForm(_offer.ShopName));
            }
        }

        private void lblProductName_Click(object sender, EventArgs e)
        {
        }

    }
}
