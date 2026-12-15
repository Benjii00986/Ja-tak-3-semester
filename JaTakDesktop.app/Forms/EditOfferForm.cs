using JaTak.DesktopApp.Services;
using JaTak.WebApi.DTOs;

namespace JaTak.DesktopApp
{
    public partial class EditOfferForm : Form
    {
        private readonly OfferApiService _offerApiService =
            new OfferApiService();

        private readonly OfferDto _offer;
        private readonly MainForm _mainForm;
        private readonly string _shopName;
        private readonly List<Control> _invalidControls =
            new List<Control>();

        private string _imageFilePath = string.Empty;
        private readonly string _existingImageUrl;

        public EditOfferForm(OfferDto offer, MainForm mainForm)
        {
            InitializeComponent();

            _offer = offer ??
                throw new ArgumentNullException(nameof(offer));

            _mainForm = mainForm;
            _shopName = offer.ShopName;
            _existingImageUrl = offer.ImageUrl;

            txtProductName.TextChanged += ClearValidationHighlight;
            txtDescription.TextChanged += ClearValidationHighlight;
            txtOriginalPrice.TextChanged += ClearValidationHighlight;
            txtOfferPrice.TextChanged += ClearValidationHighlight;
            txtPickupPoint.TextChanged += ClearValidationHighlight;
            txtQuantity.TextChanged += ClearValidationHighlight;
            txtShopAddress.TextChanged += ClearValidationHighlight;

            dtpPickupStart.ValueChanged += ClearValidationHighlight;
            dtpPickupEnd.ValueChanged += ClearValidationHighlight;

            cmbCity.SelectedIndexChanged +=
                ClearValidationHighlight;

            cmbCategory.SelectedIndexChanged +=
                ClearValidationHighlight;

            Load += EditOfferForm_Load;
        }

        private async void EditOfferForm_Load(
            object? sender,
            EventArgs e)
        {
            cmbCity.Items.Clear();

            cmbCity.Items.AddRange(new object[]
            {
                "København",
                "Aarhus",
                "Odense",
                "Aalborg"
            });

            await LoadCategoriesAsync();

            LoadOfferData();
        }

        private async Task LoadCategoriesAsync()
        {
            try
            {
                List<CategoryDto> categories =
                    await _offerApiService.GetCategoriesAsync();

                cmbCategory.DisplayMember = "CategoryName";
                cmbCategory.ValueMember = "CategoryId";
                cmbCategory.DataSource = categories;

                if (_offer.CategoryId.HasValue)
                {
                    cmbCategory.SelectedValue =
                        _offer.CategoryId.Value;
                }
                else
                {
                    cmbCategory.SelectedIndex = -1;
                }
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

        private void LoadOfferData()
        {
            txtProductName.Text = _offer.ProductName;
            txtDescription.Text = _offer.Description;
            txtOriginalPrice.Text =
                _offer.OriginalPrice.ToString();

            txtOfferPrice.Text =
                _offer.Price.ToString();

            txtPickupPoint.Text = _offer.PickupPoint;
            txtQuantity.Text = _offer.Quantity.ToString();

            txtShopAddress.Text =
                _offer.ShopAddress ?? string.Empty;

            if (!string.IsNullOrWhiteSpace(_offer.City))
            {
                cmbCity.SelectedItem = _offer.City;
            }
            else
            {
                cmbCity.SelectedIndex = -1;
            }

            if (_offer.PickupStartDateTime.HasValue)
            {
                dtpPickupStart.Value =
                    _offer.PickupStartDateTime.Value;
            }

            if (_offer.PickupEndDateTime.HasValue)
            {
                dtpPickupEnd.Value =
                    _offer.PickupEndDateTime.Value;
            }

            if (!string.IsNullOrWhiteSpace(_existingImageUrl))
            {
                picProductImage.ImageLocation =
                    $"https://localhost:7217/images/" +
                    $"{_existingImageUrl}";

                lblImageName.Text = "Nuværende billede";
                lblImageName.Visible = true;
            }
        }

        private void btnCancel_Click(
            object sender,
            EventArgs e)
        {
            _mainForm.ShowContent(
                new ViewOfferDetails(_offer, _mainForm));
        }

        private void btnChooseImage_Click(
            object sender,
            EventArgs e)
        {
            if (ofdProductImage.ShowDialog() !=
                DialogResult.OK)
            {
                return;
            }

            _imageFilePath = ofdProductImage.FileName;

            picProductImage.ImageLocation =
                _imageFilePath;

            lblImageName.Text =
                "Nyt billede: " +
                Path.GetFileName(_imageFilePath);

            lblImageName.Visible = true;

            lblImageError.Text = string.Empty;
            lblImageError.Visible = false;

            picProductImage.BackColor = Color.White;
        }

        private async void btnSave_Click(
            object sender,
            EventArgs e)
        {
            if (!ValidateForm())
            {
                return;
            }

            btnSave.Enabled = false;

            try
            {
                string imageUrl = _existingImageUrl;

                if (!string.IsNullOrEmpty(_imageFilePath))
                {
                    string? uploadedFileName =
                        await _offerApiService.UploadImageAsync(
                            _imageFilePath);

                    if (uploadedFileName == null)
                    {
                        MessageBox.Show(
                            "Billedet kunne ikke uploades. " +
                            "Prøv et andet billede.",
                            "Fejl",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);

                        btnSave.Enabled = true;
                        return;
                    }

                    imageUrl = uploadedFileName;
                }

                int? categoryId =
                    cmbCategory.SelectedValue is int selectedCategoryId
                        ? selectedCategoryId
                        : null;

                OfferDto updatedOffer = new OfferDto
                {
                    OfferId = _offer.OfferId,

                    ProductName =
                        txtProductName.Text.Trim(),

                    Description =
                        txtDescription.Text.Trim(),

                    ImageUrl = imageUrl,
                    ShopName = _shopName,

                    ShopAddress =
                        txtShopAddress.Text.Trim(),

                    OriginalPrice =
                        decimal.Parse(txtOriginalPrice.Text),

                    Price =
                        decimal.Parse(txtOfferPrice.Text),

                    PickupPoint =
                        txtPickupPoint.Text.Trim(),

                    Quantity =
                        int.Parse(txtQuantity.Text),

                    QuantityLeft =
                        _offer.QuantityLeft,

                    PickupStartDateTime =
                        dtpPickupStart.Value,

                    PickupEndDateTime =
                        dtpPickupEnd.Value,

                    IsActive =
                        _offer.IsActive,

                    City =
                        cmbCity.SelectedItem?
                            .ToString()?
                            .Trim(),

                    CategoryId = categoryId
                };

                bool updated =
                    await _offerApiService.UpdateOfferAsync(
                        updatedOffer);

                if (updated)
                {
                    _offer.ProductName =
                        updatedOffer.ProductName;

                    _offer.Description =
                        updatedOffer.Description;

                    _offer.ImageUrl =
                        updatedOffer.ImageUrl;

                    _offer.ShopAddress =
                        updatedOffer.ShopAddress;

                    _offer.OriginalPrice =
                        updatedOffer.OriginalPrice;

                    _offer.Price =
                        updatedOffer.Price;

                    _offer.PickupPoint =
                        updatedOffer.PickupPoint;

                    _offer.Quantity =
                        updatedOffer.Quantity;

                    _offer.PickupStartDateTime =
                        updatedOffer.PickupStartDateTime;

                    _offer.PickupEndDateTime =
                        updatedOffer.PickupEndDateTime;

                    _offer.City =
                        updatedOffer.City;

                    _offer.CategoryId =
                        updatedOffer.CategoryId;

                    MessageBox.Show(
                        "Tilbuddet er blevet opdateret.",
                        "Opdatering lykkedes",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    _mainForm.ShowContent(
                        new ViewOfferDetails(
                            _offer,
                            _mainForm));
                }
                else
                {
                    MessageBox.Show(
                        "Tilbuddet kunne ikke opdateres.",
                        "Fejl",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    btnSave.Enabled = true;
                }
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show(
                    $"Kunne ikke forbinde til serveren: " +
                    $"{ex.Message}",
                    "Fejl",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                btnSave.Enabled = true;
            }
        }

        private bool ValidateForm()
        {
            _invalidControls.Clear();

            ResetErrorLabels();
            ResetControlColors();

            bool valid = true;

            if (string.IsNullOrWhiteSpace(
                txtProductName.Text))
            {
                SetError(
                    lblProductNameError,
                    "Produktnavn skal udfyldes.");

                MarkInvalid(txtProductName);
                valid = false;
            }

            if (string.IsNullOrWhiteSpace(
                txtDescription.Text))
            {
                SetError(
                    lblDescriptionError,
                    "Beskrivelse skal udfyldes.");

                MarkInvalid(txtDescription);
                valid = false;
            }

            bool originalPriceValid =
                decimal.TryParse(
                    txtOriginalPrice.Text,
                    out decimal originalPrice)
                && originalPrice > 0;

            bool offerPriceValid =
                decimal.TryParse(
                    txtOfferPrice.Text,
                    out decimal offerPrice)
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
            else if (
                originalPriceValid &&
                offerPrice >= originalPrice)
            {
                SetError(
                    lblDiscountedPriceError,
                    "Tilbudsprisen skal være lavere " +
                    "end normalprisen.");

                MarkInvalid(txtOfferPrice);
                valid = false;
            }

            if (string.IsNullOrWhiteSpace(
                txtPickupPoint.Text))
            {
                SetError(
                    lblPickupPointError,
                    "Afhentningssted skal udfyldes.");

                MarkInvalid(txtPickupPoint);
                valid = false;
            }

            if (string.IsNullOrWhiteSpace(
                txtShopAddress.Text))
            {
                SetError(
                    lblShopAddressError,
                    "Butiksadresse skal udfyldes.");

                MarkInvalid(txtShopAddress);
                valid = false;
            }

            if (cmbCity.SelectedIndex < 0)
            {
                SetError(
                    lblCityError,
                    "By skal vælges.");

                MarkInvalid(cmbCity);
                valid = false;
            }

            if (cmbCategory.SelectedIndex < 0)
            {
                SetError(
                    lblCategoryError,
                    "Kategori skal vælges.");

                MarkInvalid(cmbCategory);
                valid = false;
            }

            if (!int.TryParse(
                txtQuantity.Text,
                out int quantity)
                || quantity <= 0)
            {
                SetError(
                    lblQuantityError,
                    "Antal skal være et helt tal " +
                    "på mindst 1.");

                MarkInvalid(txtQuantity);
                valid = false;
            }

            if (dtpPickupEnd.Value <=
                dtpPickupStart.Value)
            {
                SetError(
                    lblPickupTimeError,
                    "Afhentning slut skal være " +
                    "efter afhentning start.");

                MarkInvalid(dtpPickupEnd);
                valid = false;
            }

            if (string.IsNullOrWhiteSpace(
                _imageFilePath)
                && string.IsNullOrWhiteSpace(
                    _existingImageUrl))
            {
                SetError(
                    lblImageError,
                    "Produktbillede skal vælges.");

                MarkInvalid(picProductImage);
                valid = false;
            }

            return valid;
        }

        private void SetError(
            Label label,
            string message)
        {
            label.Text = message;
            label.Visible =
                !string.IsNullOrWhiteSpace(message);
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
                lblShopAddressError,
                lblCityError,
                lblCategoryError,
                lblQuantityError,
                lblPickupTimeError,
                lblImageError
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
            {
                _invalidControls.Add(control);
            }

            control.BackColor = Color.MistyRose;
        }

        private void ResetControlColors()
        {
            txtProductName.BackColor = Color.White;
            txtDescription.BackColor = Color.White;
            txtOriginalPrice.BackColor = Color.White;
            txtOfferPrice.BackColor = Color.White;
            txtPickupPoint.BackColor = Color.White;
            txtShopAddress.BackColor = Color.White;
            txtQuantity.BackColor = Color.White;

            cmbCity.BackColor = Color.White;
            cmbCategory.BackColor = Color.White;

            picProductImage.BackColor = Color.White;
        }

        private void ClearValidationHighlight(
            object? sender,
            EventArgs e)
        {
            if (sender is Control control)
            {
                control.BackColor = Color.White;
            }
        }

        private void lblPickupEnd_Click(
            object sender,
            EventArgs e)
        {
        }

        private void lblPageTitle_Click(
            object sender,
            EventArgs e)
        {
        }
    }
}