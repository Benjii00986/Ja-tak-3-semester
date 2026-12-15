using JaTak.DesktopApp.Forms;
using JaTak.DesktopApp.Services;
using JaTak.WebApi.DTOs;

namespace JaTak.DesktopApp
{
    public partial class CreateOfferForm : Form
    {
        private readonly OfferApiService _offerApiService = new OfferApiService();
        private readonly string _shopName;
        private readonly List<Control> _invalidControls = new List<Control>();

        private string _imageFilePath = string.Empty;

        public CreateOfferForm(string shopName)
        {
            InitializeComponent();

            if (string.IsNullOrWhiteSpace(shopName))
                throw new ArgumentException("ShopName cannot be empty.", nameof(shopName));

            _shopName = shopName;

            txtProductName.TextChanged += ClearValidationHighlight;
            txtDescription.TextChanged += ClearValidationHighlight;
            txtOriginalPrice.TextChanged += ClearValidationHighlight;
            txtOfferPrice.TextChanged += ClearValidationHighlight;
            txtPickupPoint.TextChanged += ClearValidationHighlight;
            txtQuantity.TextChanged += ClearValidationHighlight;
            txtShopAddress.TextChanged += ClearValidationHighlight;

            dtpPickupStart.ValueChanged += ClearValidationHighlight;
            dtpPickupEnd.ValueChanged += ClearValidationHighlight;
            cmbCategory.SelectedIndexChanged += ClearValidationHighlight;
            cmbCity.SelectedIndexChanged += ClearValidationHighlight;
        }

        private async void CreateOfferForm_Load(object sender, EventArgs e)
        {
            dtpPickupStart.Value = DateTime.Now;
            dtpPickupEnd.Value = DateTime.Now.AddHours(8);

            cmbCity.Items.Clear();
            cmbCity.Items.AddRange(new object[]
            {
                "København", "Aarhus", "Odense", "Aalborg"
            });

            await LoadCategoriesAsync();
        }

        /// <summary>
        /// Fills the category dropdown with categories from the API.
        /// </summary>
        private async Task LoadCategoriesAsync()
        {
            try
            {
                List<CategoryDto> categories = await _offerApiService.GetCategoriesAsync();

                // Shows the name in the list, but uses the ID as the selected value.
                cmbCategory.DisplayMember = "CategoryName";
                cmbCategory.ValueMember = "CategoryId";
                cmbCategory.DataSource = categories;

                // No category is selected until the shop owner chooses one.
                cmbCategory.SelectedIndex = -1;
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show(
                    $"Kategorierne kunne ikke hentes: {ex.Message}",
                    "Fejl",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnChooseImage_Click(object sender, EventArgs e)
        {
            if (ofdProductImage.ShowDialog() != DialogResult.OK)
                return;

            _imageFilePath = ofdProductImage.FileName;

            picProductImage.ImageLocation = _imageFilePath;

            lblImageName.Text = Path.GetFileName(_imageFilePath);
            lblImageName.Visible = true;

            lblImageError.Text = string.Empty;
            lblImageError.Visible = false;

            picProductImage.BackColor = Color.White;
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateForm())
                return;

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
                PickupEndDateTime = dtpPickupEnd.Value,
                CategoryId = (int?)cmbCategory.SelectedValue,
                City = cmbCity.SelectedItem?.ToString()?.Trim(),
                ShopAddress = txtShopAddress.Text.Trim(),
            };

            try
            {
                if (!string.IsNullOrEmpty(_imageFilePath))
                {
                    string uploadedFileName =
                        await _offerApiService.UploadImageAsync(_imageFilePath);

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

                bool offerCreated =
                    await _offerApiService.CreateOfferAsync(offer);

                if (offerCreated)
                {
                    MessageBox.Show(
                        "Tilbuddet er oprettet som kladde.",
                        "Tilbud oprettet",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    MainForm? mainForm = Application.OpenForms
                        .OfType<MainForm>()
                        .FirstOrDefault();

                    if (mainForm != null)
                    {
                        mainForm.ShowContent(new MyOffersForm(_shopName, mainForm));
                    }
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
            _invalidControls.Clear();

            ResetErrorLabels();
            ResetControlColors();

            bool valid = true;

            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                SetError(lblProductNameError, "Produktnavn skal udfyldes.");
                MarkInvalid(txtProductName);
                valid = false;
            }

            if (string.IsNullOrWhiteSpace(txtDescription.Text))
            {
                SetError(lblDescriptionError, "Beskrivelse skal udfyldes.");
                MarkInvalid(txtDescription);
                valid = false;
            }

            bool originalPriceValid =
                decimal.TryParse(txtOriginalPrice.Text, out decimal originalPrice)
                && originalPrice > 0;

            bool offerPriceValid =
                decimal.TryParse(txtOfferPrice.Text, out decimal offerPrice)
                && offerPrice > 0;

            if (!originalPriceValid)
            {
                SetError(
                    lblOriginalPriceError,
                    "Normalpris skal være et tal større end 0.");

                MarkInvalid(txtOriginalPrice);
                valid = false;
            }

            if (!offerPriceValid)
            {
                SetError(
                    lblDiscountedPriceError,
                    "Tilbudspris skal være et tal større end 0.");

                MarkInvalid(txtOfferPrice);
                valid = false;
            }
            else if (originalPriceValid && offerPrice >= originalPrice)
            {
                SetError(
                    lblDiscountedPriceError,
                    "Tilbudsprisen skal være lavere end normalprisen.");

                MarkInvalid(txtOfferPrice);
                valid = false;
            }

            if (string.IsNullOrWhiteSpace(txtPickupPoint.Text))
            {
                SetError(
                    lblPickupPointError,
                    "Afhentningssted skal udfyldes.");

                MarkInvalid(txtPickupPoint);
                valid = false;
            }

            if (!int.TryParse(txtQuantity.Text, out int quantity) || quantity <= 0)
            {
                SetError(
                    lblQuantityError,
                    "Antal skal være et helt tal på mindst 1.");

                MarkInvalid(txtQuantity);
                valid = false;
            }

            if (dtpPickupEnd.Value <= dtpPickupStart.Value)
            {
                SetError(
                    lblPickupTimeError,
                    "Afhentning slut skal være efter afhentning start.");

                MarkInvalid(dtpPickupEnd);
                valid = false;
            }

            if (cmbCategory.SelectedIndex < 0)
            {
                SetError(lblCategoryError, "Kategori skal vælges.");
                MarkInvalid(cmbCategory);
                valid = false;
            }


            if (string.IsNullOrWhiteSpace(_imageFilePath))
            {
                SetError(
                    lblImageError,
                    "Produktbillede skal vælges.");

                MarkInvalid(picProductImage);
                valid = false;
            }

            if (cmbCity.SelectedIndex < 0)
            {
                SetError(lblCityError, "By skal vælges.");
                MarkInvalid(cmbCity);
                valid = false;
            }

            if (string.IsNullOrWhiteSpace(txtShopAddress.Text))
            {
                SetError(
                    lblShopAddressError,
                    "Butiksadresse skal udfyldes.");

                MarkInvalid(txtShopAddress);
                valid = false;
            }

            return valid;
        }

        private void SetError(Label label, string message)
        {
            label.Text = message;
            label.Visible = !string.IsNullOrWhiteSpace(message);
        }

        private void ResetErrorLabels()
        {
            Label[] labels =
            {
                lblProductNameError,
                lblDescriptionError,
                lblOriginalPriceError,
                lblDiscountedPriceError,
                lblPickupPointError,
                lblQuantityError,
                lblPickupTimeError,
                lblImageError,
                lblCategoryError,
                lblCityError,
                lblShopAddressError
            };

            foreach (Label label in labels)
            {
                label.Text = string.Empty;
                label.Visible = false;
            }
        }

        private void MarkInvalid(Control control)
        {
            if (!_invalidControls.Contains(control))
                _invalidControls.Add(control);

            control.BackColor = Color.MistyRose;
        }

        private void ResetControlColors()
        {
            txtProductName.BackColor = Color.White;
            txtDescription.BackColor = Color.White;
            txtOriginalPrice.BackColor = Color.White;
            txtOfferPrice.BackColor = Color.White;
            txtPickupPoint.BackColor = Color.White;
            txtQuantity.BackColor = Color.White;
            picProductImage.BackColor = Color.White;
            cmbCategory.BackColor = Color.White;
            cmbCity.BackColor = Color.White;
        }

        private void ClearValidationHighlight(object? sender, EventArgs e)
        {
            if (sender is Control control)
                control.BackColor = Color.White;
        }

        private void lblPickupPoint_Click(object sender, EventArgs e)
        {

        }

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}