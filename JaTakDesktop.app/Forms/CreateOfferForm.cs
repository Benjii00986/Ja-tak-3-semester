using JaTak.DesktopApp.Services;
using JaTak.WebApi.DTOs;

namespace JaTak.DesktopApp
{
    public partial class CreateOfferForm : Form
    {
        private readonly List<Control> _invalidControls = new List<Control>();

        private readonly OfferApiService _offerApiService = new OfferApiService();

        private readonly string _shopName;

        private string _imageFilePath = string.Empty;

        public CreateOfferForm(string shopName)
        {
            InitializeComponent();

            _shopName = shopName;

            Paint += CreateOfferForm_Paint;
        }

        private void CreateOfferForm_Load(object sender, EventArgs e)
        {
            dtpPickupStart.Value = DateTime.Now.AddHours(1);
            dtpPickupEnd.Value = DateTime.Now.AddHours(3);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnChooseImage_Click(object sender, EventArgs e)
        {
            if (ofdProductImage.ShowDialog() == DialogResult.OK)
            {
                picProductImage.ImageLocation = ofdProductImage.FileName;
                _imageFilePath = ofdProductImage.FileName;
            }
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateForm())
            {
                return;
            }

            CreateOfferDto offer = new CreateOfferDto
            {
                ProductName = txtProductName.Text.Trim(),
                Description = txtDescription.Text.Trim(),
                ImageUrl = string.Empty,
                ShopName = _shopName,
                OriginalPrice = decimal.Parse(txtOriginalPrice.Text),
                Price = decimal.Parse(txtOfferPrice.Text),
                PickupPoint = txtPickupPoint.Text.Trim(),
                Quantity = int.Parse(txtQuantity.Text),
                PickupStartDateTime = dtpPickupStart.Value,
                PickupEndDateTime = dtpPickupEnd.Value
            };

            try
            {
                if (_imageFilePath != string.Empty)
                {
                    string? uploadedFileName = await _offerApiService.UploadImageAsync(_imageFilePath);

                    if (uploadedFileName == null)
                    {
                        MessageBox.Show(
                            "Billedet kunne ikke uploades. Prøv et andet billede.",
                            "Fejl",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);

                        return;
                    }

                    offer.ImageUrl = uploadedFileName;
                }

                bool offerCreated = await _offerApiService.CreateOfferAsync(offer);

                if (offerCreated)
                {
                    MessageBox.Show(
                        "Tilbuddet er oprettet som kladde.",
                        "Tilbud oprettet",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    Close();
                }
                else
                {
                    MessageBox.Show(
                        "Tilbuddet kunne ikke oprettes. Tjek felterne og prøv igen.",
                        "Fejl",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show(
                    $"Kunne ikke forbinde til serveren: {ex.Message}",
                    "Fejl",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private bool ValidateForm()
        {
            List<string> errors = new List<string>();

            _invalidControls.Clear();

            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                errors.Add("Produktnavn skal udfyldes.");
                _invalidControls.Add(txtProductName);
            }

            bool originalPriceIsValid = decimal.TryParse(txtOriginalPrice.Text, out decimal originalPrice);

            if (!originalPriceIsValid || originalPrice <= 0)
            {
                errors.Add("Normalpris skal være et tal større end 0.");
                _invalidControls.Add(txtOriginalPrice);
            }

            bool offerPriceIsValid = decimal.TryParse(txtOfferPrice.Text, out decimal offerPrice);

            if (!offerPriceIsValid || offerPrice <= 0)
            {
                errors.Add("Tilbudspris skal være et tal større end 0.");
                _invalidControls.Add(txtOfferPrice);
            }
            else if (originalPriceIsValid && offerPrice >= originalPrice)
            {
                errors.Add("Tilbudsprisen skal være lavere end normalprisen.");
                _invalidControls.Add(txtOfferPrice);
            }

            if (string.IsNullOrWhiteSpace(txtPickupPoint.Text))
            {
                errors.Add("Afhentningssted skal udfyldes.");
                _invalidControls.Add(txtPickupPoint);
            }

            bool quantityIsValid = int.TryParse(txtQuantity.Text, out int quantity);

            if (!quantityIsValid || quantity <= 0)
            {
                errors.Add("Antal skal være et helt tal på mindst 1.");
                _invalidControls.Add(txtQuantity);
            }

            if (dtpPickupEnd.Value <= dtpPickupStart.Value)
            {
                errors.Add("Afhentning slut skal være efter afhentning start.");
                _invalidControls.Add(dtpPickupEnd);
            }

            lblValidationErrors.Text = string.Join(Environment.NewLine, errors);

            Invalidate();

            return errors.Count == 0;
        }

        private void CreateOfferForm_Paint(object? sender, PaintEventArgs e)
        {
            using Pen redPen = new Pen(Color.Red, 2);

            foreach (Control control in _invalidControls)
            {
                Rectangle outline = new Rectangle(
                    control.Left - 2, control.Top - 2,
                    control.Width + 3, control.Height + 3);

                e.Graphics.DrawRectangle(redPen, outline);
            }
        }

        private void lblProductName_Click(object sender, EventArgs e)
        {

        }

        private void lblPickupStart_Click(object sender, EventArgs e)
        {

        }

        private void lblPickupEnd_Click(object sender, EventArgs e)
        {

        }

        private void lblProductImage_Click(object sender, EventArgs e)
        {

        }
    }
}