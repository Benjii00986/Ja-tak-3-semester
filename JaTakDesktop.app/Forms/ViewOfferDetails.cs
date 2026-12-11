using JaTak.DesktopApp.Forms;
using JaTak.DesktopApp.Services;
using JaTak.WebApi.DTOs;

namespace JaTak.DesktopApp
{
    public partial class ViewOfferDetails : Form
    {
        private readonly OfferDto _offer;

        private readonly OfferApiService _offerApiService = new OfferApiService();
        private readonly HttpClient _httpClient = new HttpClient();

        private readonly MainForm _mainForm;

        public ViewOfferDetails(OfferDto offer, MainForm mainForm)
        {
            InitializeComponent();

            _offer = offer;
            _mainForm = mainForm;

            btnReturn.Cursor = Cursors.Hand;
            btnPublish.Cursor = Cursors.Hand;

            btnReturn.Click += btnReturn_Click;

            Load += ViewOfferDetails_Load;
        }

        // Loads the offer image.
        private void LoadOfferImage(string? imageUrl)
        {
            if (string.IsNullOrWhiteSpace(imageUrl))
            {
                return;
            }

            picProductImage.ImageLocation =
                $"https://localhost:7217/images/{imageUrl}";

            picProductImage.SizeMode = PictureBoxSizeMode.Zoom;
        }

        // Loads and displays the offer details.
        private void ViewOfferDetails_Load(object? sender, EventArgs e)
        {
            if (_offer == null)
            {
                return;
            }

            lblProductName.Text = _offer.ProductName;
            lblPickupPoint.Text = $"Afhentningssted: {_offer.PickupPoint}";
            lblDescription.Text = $"Beskrivelse: {_offer.Description}";
            lblCity.Text = string.IsNullOrWhiteSpace(_offer.City) ? "By: Ikke angivet" : $"By: {_offer.City}"; 
            if (_offer.PickupStartDateTime.HasValue &&
                _offer.PickupEndDateTime.HasValue)
            {
                lblAddress.Text =
                    $"Adresse: {_offer.ShopName} " +
                    $"({_offer.PickupStartDateTime.Value:dd-MM-yyyy} kl. " +
                    $"{_offer.PickupStartDateTime.Value:HH:mm}-" +
                    $"{_offer.PickupEndDateTime.Value:HH:mm})";
            }
            else
            {
                lblAddress.Text = $"Adresse: {_offer.ShopName}";
            }

            if (_offer.PickupEndDateTime.HasValue)
            {
                lblExpirationDate.Text =
                    $"Udløbsdato: {_offer.PickupEndDateTime.Value:dd-MM-yyyy}";
            }
            else
            {
                lblExpirationDate.Text = "Udløbsdato: Ikke angivet";
            }

            lblPrice.Text =
                $"Pris: {_offer.Price:0.00} kr. - " +
                $"Original pris: {_offer.OriginalPrice:0.00} kr.";

            lblQuantity.Text =
                $"Antal tilbage: {_offer.QuantityLeft} - " +
                $"Antal i alt: {_offer.Quantity}";

            LoadOfferImage(_offer.ImageUrl);

            UpdateOfferStatus();
        }

        // Updates the visual status indicator and publishing button.
        private void UpdateOfferStatus()
        {
            bool isDraft = !_offer.IsActive;

            if (_offer.IsActive)
            {
                lblOfferStatus.Text = "PUBLICERET";
                lblOfferStatus.ForeColor = Color.DarkGreen;
                lblOfferStatus.BackColor = Color.Honeydew;
            }
            else
            {
                lblOfferStatus.Text = "KLADDE";
                lblOfferStatus.ForeColor = Color.DimGray;
                lblOfferStatus.BackColor = Color.WhiteSmoke;
            }

            btnPublish.Enabled = isDraft;
            btnDelete.Visible = isDraft;
            btnEdit.Enabled = isDraft;
        }

        // Returns to the offers overview.
        private void btnReturn_Click(object? sender, EventArgs e)
        {
            MainForm? mainForm =
                (MainForm?)Application.OpenForms["MainForm"];

            if (mainForm != null)
            {
                mainForm.ShowContent(new MyOffersForm(_offer.ShopName, mainForm));
            }
        }

        // Publishes the offer through the API.
        private async void btnPublish_Click(object sender, EventArgs e)
        {
            if (_offer.IsActive)
            {
                return;
            }

            DialogResult confirmation = MessageBox.Show(
                $"Er du sikker på, at du vil publicere {_offer.ProductName}?",
                "Bekræft publicering",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmation != DialogResult.Yes)
            {
                return;
            }

            btnPublish.Enabled = false;

            try
            {
                HttpResponseMessage response = await _httpClient.PutAsync(
                    $"https://localhost:7217/api/Offers/{_offer.OfferId}/publish",
                    null);

                string responseContent =
                    await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    _offer.IsActive = true;

                    UpdateOfferStatus();

                    MessageBox.Show(
                        "Tilbuddet er nu publiceret.",
                        "Publicering lykkedes",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    btnPublish.Enabled = true;

                    MessageBox.Show(
                        responseContent,
                        "Kunne ikke publicere tilbud",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (HttpRequestException)
            {
                btnPublish.Enabled = true;

                MessageBox.Show(
                    "Kunne ikke oprette forbindelse til serveren.",
                    "Forbindelsesfejl",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void btnEdit_Click(object sender, EventArgs e)
        {
            _mainForm.ShowContent(new EditOfferForm(_offer, _mainForm));
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            DialogResult confirmation = MessageBox.Show(
                $"Er du sikker på, at du vil slette {_offer.ProductName}? Det kan ikke fortrydes.",
                "Bekræft sletning",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirmation != DialogResult.Yes)
            {
                return;
            }

            try
            {
                bool offerDeleted = await _offerApiService.DeleteDraftOfferAsync(_offer.OfferId);

                if (offerDeleted)
                {
                    MessageBox.Show(
                        "Kladden er slettet.",
                        "Sletning lykkedes",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    btnReturn_Click(sender, e);
                }
                else
                {
                    MessageBox.Show(
                        "Kladden kunne ikke slettes.",
                        "Kunne ikke slette",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (HttpRequestException)
            {
                MessageBox.Show(
                    "Kunne ikke oprette forbindelse til serveren.",
                    "Forbindelsesfejl",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
