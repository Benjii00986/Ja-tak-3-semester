namespace JaTak.DesktopApp
{
    partial class EditOfferForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtProductName = new TextBox();
            lblProductName = new Label();
            txtDescription = new TextBox();
            lblDescription = new Label();
            lblOriginalPrice = new Label();
            lblOfferPrice = new Label();
            txtOriginalPrice = new TextBox();
            txtOfferPrice = new TextBox();
            txtPickupPoint = new TextBox();
            txtQuantity = new TextBox();
            lblQuantity = new Label();
            lblPickupPoint = new Label();
            lblPickupStart = new Label();
            lblPickupEnd = new Label();
            dtpPickupStart = new DateTimePicker();
            dtpPickupEnd = new DateTimePicker();
            btnChooseImage = new Button();
            lblProductImage = new Label();
            picProductImage = new PictureBox();
            btnCancel = new Button();
            btnSave = new Button();
            ofdProductImage = new OpenFileDialog();
            pnlBody = new Panel();
            lblCategoryError = new Label();
            cmbCity = new ComboBox();
            lblCity = new Label();
            lblCityError = new Label();
            lblShopAddressError = new Label();
            txtShopAddress = new TextBox();
            lblShopAddress = new Label();
            cmbCategory = new ComboBox();
            lblCategory = new Label();
            lblOriginalPriceError = new Label();
            lblPickupTimeError = new Label();
            lblImageError = new Label();
            lblPickupPointError = new Label();
            lblDiscountedPriceError = new Label();
            lblQuantityError = new Label();
            lblDescriptionError = new Label();
            lblProductNameError = new Label();
            lblInfo = new Label();
            lblImageName = new Label();
            lblPageTitle = new Label();
            pnlHeader = new Panel();
            ((System.ComponentModel.ISupportInitialize)picProductImage).BeginInit();
            pnlBody.SuspendLayout();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            // 
            // txtProductName
            // 
            txtProductName.Location = new Point(13, 96);
            txtProductName.Margin = new Padding(3, 4, 3, 4);
            txtProductName.Name = "txtProductName";
            txtProductName.Size = new Size(452, 27);
            txtProductName.TabIndex = 0;
            // 
            // lblProductName
            // 
            lblProductName.AutoSize = true;
            lblProductName.Location = new Point(9, 72);
            lblProductName.Name = "lblProductName";
            lblProductName.Size = new Size(91, 20);
            lblProductName.TabIndex = 1;
            lblProductName.Text = "Produktnavn";
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(13, 187);
            txtDescription.Margin = new Padding(3, 4, 3, 4);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(452, 121);
            txtDescription.TabIndex = 2;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(9, 163);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(81, 20);
            lblDescription.TabIndex = 3;
            lblDescription.Text = "Beskrivelse";
            // 
            // lblOriginalPrice
            // 
            lblOriginalPrice.AutoSize = true;
            lblOriginalPrice.Location = new Point(9, 435);
            lblOriginalPrice.Name = "lblOriginalPrice";
            lblOriginalPrice.Size = new Size(112, 20);
            lblOriginalPrice.TabIndex = 4;
            lblOriginalPrice.Text = "Normalpris (kr.)";
            // 
            // lblOfferPrice
            // 
            lblOfferPrice.AutoSize = true;
            lblOfferPrice.Location = new Point(9, 353);
            lblOfferPrice.Name = "lblOfferPrice";
            lblOfferPrice.Size = new Size(110, 20);
            lblOfferPrice.TabIndex = 5;
            lblOfferPrice.Text = "Tilbudspris (kr.)";
            // 
            // txtOriginalPrice
            // 
            txtOriginalPrice.Location = new Point(13, 459);
            txtOriginalPrice.Margin = new Padding(3, 4, 3, 4);
            txtOriginalPrice.Name = "txtOriginalPrice";
            txtOriginalPrice.Size = new Size(132, 27);
            txtOriginalPrice.TabIndex = 6;
            // 
            // txtOfferPrice
            // 
            txtOfferPrice.Location = new Point(13, 377);
            txtOfferPrice.Margin = new Padding(3, 4, 3, 4);
            txtOfferPrice.Name = "txtOfferPrice";
            txtOfferPrice.Size = new Size(132, 27);
            txtOfferPrice.TabIndex = 7;
            // 
            // txtPickupPoint
            // 
            txtPickupPoint.Location = new Point(520, 542);
            txtPickupPoint.Margin = new Padding(3, 4, 3, 4);
            txtPickupPoint.Name = "txtPickupPoint";
            txtPickupPoint.Size = new Size(377, 27);
            txtPickupPoint.TabIndex = 8;
            // 
            // txtQuantity
            // 
            txtQuantity.Location = new Point(13, 545);
            txtQuantity.Margin = new Padding(3, 4, 3, 4);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(132, 27);
            txtQuantity.TabIndex = 9;
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(9, 521);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(113, 20);
            lblQuantity.TabIndex = 10;
            lblQuantity.Text = "Antal produkter";
            // 
            // lblPickupPoint
            // 
            lblPickupPoint.AutoSize = true;
            lblPickupPoint.Location = new Point(517, 518);
            lblPickupPoint.Name = "lblPickupPoint";
            lblPickupPoint.Size = new Size(126, 20);
            lblPickupPoint.TabIndex = 11;
            lblPickupPoint.Text = "Afhentningssted *";
            // 
            // lblPickupStart
            // 
            lblPickupStart.AutoSize = true;
            lblPickupStart.Location = new Point(517, 599);
            lblPickupStart.Name = "lblPickupStart";
            lblPickupStart.Size = new Size(115, 20);
            lblPickupStart.TabIndex = 12;
            lblPickupStart.Text = "Afhentning start";
            // 
            // lblPickupEnd
            // 
            lblPickupEnd.AutoSize = true;
            lblPickupEnd.Location = new Point(713, 599);
            lblPickupEnd.Name = "lblPickupEnd";
            lblPickupEnd.Size = new Size(109, 20);
            lblPickupEnd.TabIndex = 13;
            lblPickupEnd.Text = "Afhentning slut";
            // 
            // dtpPickupStart
            // 
            dtpPickupStart.CustomFormat = "dd-MM-yyyy HH:mm";
            dtpPickupStart.Format = DateTimePickerFormat.Custom;
            dtpPickupStart.Location = new Point(520, 627);
            dtpPickupStart.Margin = new Padding(3, 4, 3, 4);
            dtpPickupStart.Name = "dtpPickupStart";
            dtpPickupStart.ShowUpDown = true;
            dtpPickupStart.Size = new Size(180, 27);
            dtpPickupStart.TabIndex = 14;
            // 
            // dtpPickupEnd
            // 
            dtpPickupEnd.CustomFormat = "dd-MM-yyyy HH:mm";
            dtpPickupEnd.Format = DateTimePickerFormat.Custom;
            dtpPickupEnd.Location = new Point(712, 627);
            dtpPickupEnd.Margin = new Padding(3, 4, 3, 4);
            dtpPickupEnd.Name = "dtpPickupEnd";
            dtpPickupEnd.ShowUpDown = true;
            dtpPickupEnd.Size = new Size(182, 27);
            dtpPickupEnd.TabIndex = 15;
            // 
            // btnChooseImage
            // 
            btnChooseImage.FlatAppearance.BorderColor = Color.Black;
            btnChooseImage.FlatAppearance.BorderSize = 2;
            btnChooseImage.FlatStyle = FlatStyle.Flat;
            btnChooseImage.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnChooseImage.Location = new Point(737, 283);
            btnChooseImage.Margin = new Padding(3, 4, 3, 4);
            btnChooseImage.Name = "btnChooseImage";
            btnChooseImage.Size = new Size(160, 53);
            btnChooseImage.TabIndex = 16;
            btnChooseImage.Text = "Skift billede";
            btnChooseImage.UseVisualStyleBackColor = true;
            btnChooseImage.Click += btnChooseImage_Click;
            // 
            // lblProductImage
            // 
            lblProductImage.AutoSize = true;
            lblProductImage.Location = new Point(517, 65);
            lblProductImage.Name = "lblProductImage";
            lblProductImage.Size = new Size(106, 20);
            lblProductImage.TabIndex = 17;
            lblProductImage.Text = "Produktbillede";
            // 
            // picProductImage
            // 
            picProductImage.BorderStyle = BorderStyle.FixedSingle;
            picProductImage.Location = new Point(520, 96);
            picProductImage.Margin = new Padding(3, 4, 3, 4);
            picProductImage.Name = "picProductImage";
            picProductImage.Size = new Size(377, 175);
            picProductImage.SizeMode = PictureBoxSizeMode.Zoom;
            picProductImage.TabIndex = 18;
            picProductImage.TabStop = false;
            // 
            // btnCancel
            // 
            btnCancel.FlatAppearance.BorderColor = Color.Black;
            btnCancel.FlatAppearance.BorderSize = 2;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancel.ForeColor = Color.Black;
            btnCancel.Location = new Point(575, 693);
            btnCancel.Margin = new Padding(3, 4, 3, 4);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(149, 60);
            btnCancel.TabIndex = 21;
            btnCancel.Text = "Annuller";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(1, 90, 62);
            btnSave.FlatAppearance.BorderColor = Color.Black;
            btnSave.FlatAppearance.BorderSize = 2;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(747, 693);
            btnSave.Margin = new Padding(3, 4, 3, 4);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(149, 60);
            btnSave.TabIndex = 22;
            btnSave.Text = "Gem ændringer";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // ofdProductImage
            // 
            ofdProductImage.Filter = "Billeder|*.jpg;*.jpeg;*.png";
            // 
            // pnlBody
            // 
            pnlBody.BackColor = Color.White;
            pnlBody.Controls.Add(lblCategoryError);
            pnlBody.Controls.Add(cmbCity);
            pnlBody.Controls.Add(lblCity);
            pnlBody.Controls.Add(lblCityError);
            pnlBody.Controls.Add(lblShopAddressError);
            pnlBody.Controls.Add(txtShopAddress);
            pnlBody.Controls.Add(lblShopAddress);
            pnlBody.Controls.Add(cmbCategory);
            pnlBody.Controls.Add(lblCategory);
            pnlBody.Controls.Add(lblOriginalPriceError);
            pnlBody.Controls.Add(lblPickupTimeError);
            pnlBody.Controls.Add(lblImageError);
            pnlBody.Controls.Add(lblPickupPointError);
            pnlBody.Controls.Add(lblDiscountedPriceError);
            pnlBody.Controls.Add(lblQuantityError);
            pnlBody.Controls.Add(lblDescriptionError);
            pnlBody.Controls.Add(lblProductNameError);
            pnlBody.Controls.Add(lblInfo);
            pnlBody.Controls.Add(lblImageName);
            pnlBody.Controls.Add(txtProductName);
            pnlBody.Controls.Add(lblProductName);
            pnlBody.Controls.Add(txtDescription);
            pnlBody.Controls.Add(lblDescription);
            pnlBody.Controls.Add(lblOriginalPrice);
            pnlBody.Controls.Add(lblOfferPrice);
            pnlBody.Controls.Add(txtOriginalPrice);
            pnlBody.Controls.Add(txtOfferPrice);
            pnlBody.Controls.Add(txtPickupPoint);
            pnlBody.Controls.Add(txtQuantity);
            pnlBody.Controls.Add(lblQuantity);
            pnlBody.Controls.Add(lblPickupPoint);
            pnlBody.Controls.Add(lblPickupStart);
            pnlBody.Controls.Add(lblPickupEnd);
            pnlBody.Controls.Add(dtpPickupStart);
            pnlBody.Controls.Add(dtpPickupEnd);
            pnlBody.Controls.Add(btnChooseImage);
            pnlBody.Controls.Add(lblProductImage);
            pnlBody.Controls.Add(picProductImage);
            pnlBody.Controls.Add(btnCancel);
            pnlBody.Controls.Add(btnSave);
            pnlBody.Location = new Point(10, 91);
            pnlBody.Name = "pnlBody";
            pnlBody.Padding = new Padding(10, 11, 10, 11);
            pnlBody.Size = new Size(946, 787);
            pnlBody.TabIndex = 23;
            // 
            // lblCategoryError
            // 
            lblCategoryError.AutoSize = true;
            lblCategoryError.Font = new Font("Segoe UI", 9.2F, FontStyle.Bold);
            lblCategoryError.ForeColor = Color.Red;
            lblCategoryError.Location = new Point(9, 581);
            lblCategoryError.Name = "lblCategoryError";
            lblCategoryError.Size = new Size(0, 21);
            lblCategoryError.TabIndex = 45;
            lblCategoryError.Visible = false;
            // 
            // cmbCity
            // 
            cmbCity.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCity.FormattingEnabled = true;
            cmbCity.Location = new Point(520, 462);
            cmbCity.Name = "cmbCity";
            cmbCity.Size = new Size(377, 28);
            cmbCity.TabIndex = 44;
            // 
            // lblCity
            // 
            lblCity.AutoSize = true;
            lblCity.Location = new Point(517, 435);
            lblCity.Name = "lblCity";
            lblCity.Size = new Size(25, 20);
            lblCity.TabIndex = 42;
            lblCity.Text = "By";
            // 
            // lblCityError
            // 
            lblCityError.AutoSize = true;
            lblCityError.Font = new Font("Segoe UI", 9.2F, FontStyle.Bold);
            lblCityError.ForeColor = Color.Red;
            lblCityError.Location = new Point(517, 414);
            lblCityError.Name = "lblCityError";
            lblCityError.Size = new Size(0, 21);
            lblCityError.TabIndex = 43;
            lblCityError.TextAlign = ContentAlignment.MiddleCenter;
            lblCityError.Visible = false;
            // 
            // lblShopAddressError
            // 
            lblShopAddressError.AutoSize = true;
            lblShopAddressError.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblShopAddressError.ForeColor = Color.Red;
            lblShopAddressError.Location = new Point(517, 334);
            lblShopAddressError.Name = "lblShopAddressError";
            lblShopAddressError.Size = new Size(0, 20);
            lblShopAddressError.TabIndex = 41;
            lblShopAddressError.Visible = false;
            // 
            // txtShopAddress
            // 
            txtShopAddress.Location = new Point(520, 378);
            txtShopAddress.Margin = new Padding(3, 4, 3, 4);
            txtShopAddress.Name = "txtShopAddress";
            txtShopAddress.Size = new Size(377, 27);
            txtShopAddress.TabIndex = 40;
            // 
            // lblShopAddress
            // 
            lblShopAddress.AutoSize = true;
            lblShopAddress.Location = new Point(517, 354);
            lblShopAddress.Name = "lblShopAddress";
            lblShopAddress.Size = new Size(61, 20);
            lblShopAddress.TabIndex = 39;
            lblShopAddress.Text = "Adresse";
            // 
            // cmbCategory
            // 
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(13, 626);
            cmbCategory.Margin = new Padding(3, 4, 3, 4);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(270, 28);
            cmbCategory.TabIndex = 36;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(9, 602);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(66, 20);
            lblCategory.TabIndex = 35;
            lblCategory.Text = "Kategori";
            // 
            // lblOriginalPriceError
            // 
            lblOriginalPriceError.AutoSize = true;
            lblOriginalPriceError.Font = new Font("Segoe UI", 9.2F, FontStyle.Bold);
            lblOriginalPriceError.ForeColor = Color.Red;
            lblOriginalPriceError.Location = new Point(9, 414);
            lblOriginalPriceError.Name = "lblOriginalPriceError";
            lblOriginalPriceError.Size = new Size(0, 21);
            lblOriginalPriceError.TabIndex = 32;
            lblOriginalPriceError.TextAlign = ContentAlignment.MiddleCenter;
            lblOriginalPriceError.Visible = false;
            // 
            // lblPickupTimeError
            // 
            lblPickupTimeError.AutoSize = true;
            lblPickupTimeError.Font = new Font("Segoe UI", 9.2F, FontStyle.Bold);
            lblPickupTimeError.ForeColor = Color.Red;
            lblPickupTimeError.Location = new Point(517, 578);
            lblPickupTimeError.Name = "lblPickupTimeError";
            lblPickupTimeError.Size = new Size(0, 21);
            lblPickupTimeError.TabIndex = 31;
            lblPickupTimeError.TextAlign = ContentAlignment.MiddleCenter;
            lblPickupTimeError.Visible = false;
            // 
            // lblImageError
            // 
            lblImageError.AutoSize = true;
            lblImageError.Font = new Font("Segoe UI", 9.2F, FontStyle.Bold);
            lblImageError.ForeColor = Color.Red;
            lblImageError.Location = new Point(517, 49);
            lblImageError.Name = "lblImageError";
            lblImageError.Size = new Size(0, 21);
            lblImageError.TabIndex = 29;
            lblImageError.TextAlign = ContentAlignment.MiddleCenter;
            lblImageError.Visible = false;
            // 
            // lblPickupPointError
            // 
            lblPickupPointError.AutoSize = true;
            lblPickupPointError.Font = new Font("Segoe UI", 9.2F, FontStyle.Bold);
            lblPickupPointError.ForeColor = Color.Red;
            lblPickupPointError.Location = new Point(517, 497);
            lblPickupPointError.Name = "lblPickupPointError";
            lblPickupPointError.Size = new Size(0, 21);
            lblPickupPointError.TabIndex = 30;
            lblPickupPointError.TextAlign = ContentAlignment.MiddleCenter;
            lblPickupPointError.Visible = false;
            // 
            // lblDiscountedPriceError
            // 
            lblDiscountedPriceError.AutoSize = true;
            lblDiscountedPriceError.Font = new Font("Segoe UI", 9.2F, FontStyle.Bold);
            lblDiscountedPriceError.ForeColor = Color.Red;
            lblDiscountedPriceError.Location = new Point(9, 332);
            lblDiscountedPriceError.Name = "lblDiscountedPriceError";
            lblDiscountedPriceError.Size = new Size(0, 21);
            lblDiscountedPriceError.TabIndex = 27;
            lblDiscountedPriceError.TextAlign = ContentAlignment.MiddleCenter;
            lblDiscountedPriceError.Visible = false;
            // 
            // lblQuantityError
            // 
            lblQuantityError.AutoSize = true;
            lblQuantityError.Font = new Font("Segoe UI", 9.2F, FontStyle.Bold);
            lblQuantityError.ForeColor = Color.Red;
            lblQuantityError.Location = new Point(9, 497);
            lblQuantityError.Name = "lblQuantityError";
            lblQuantityError.Size = new Size(0, 21);
            lblQuantityError.TabIndex = 28;
            lblQuantityError.TextAlign = ContentAlignment.MiddleCenter;
            lblQuantityError.Visible = false;
            // 
            // lblDescriptionError
            // 
            lblDescriptionError.AutoSize = true;
            lblDescriptionError.Font = new Font("Segoe UI", 9.2F, FontStyle.Bold);
            lblDescriptionError.ForeColor = Color.Red;
            lblDescriptionError.Location = new Point(9, 139);
            lblDescriptionError.Name = "lblDescriptionError";
            lblDescriptionError.Size = new Size(0, 21);
            lblDescriptionError.TabIndex = 26;
            lblDescriptionError.TextAlign = ContentAlignment.MiddleCenter;
            lblDescriptionError.Visible = false;
            // 
            // lblProductNameError
            // 
            lblProductNameError.AutoSize = true;
            lblProductNameError.Font = new Font("Segoe UI", 9.2F, FontStyle.Bold);
            lblProductNameError.ForeColor = Color.Red;
            lblProductNameError.Location = new Point(9, 49);
            lblProductNameError.Name = "lblProductNameError";
            lblProductNameError.Size = new Size(0, 21);
            lblProductNameError.TabIndex = 25;
            lblProductNameError.TextAlign = ContentAlignment.MiddleCenter;
            lblProductNameError.Visible = false;
            // 
            // lblInfo
            // 
            lblInfo.AutoSize = true;
            lblInfo.Font = new Font("Segoe UI Semibold", 11.2F, FontStyle.Bold);
            lblInfo.Location = new Point(9, 11);
            lblInfo.Name = "lblInfo";
            lblInfo.Size = new Size(637, 25);
            lblInfo.TabIndex = 24;
            lblInfo.Text = "Rediger oplysninger om tilbuddet. Gem dine ændringer, når du er færdig.";
            // 
            // lblImageName
            // 
            lblImageName.AutoSize = true;
            lblImageName.Location = new Point(517, 276);
            lblImageName.Name = "lblImageName";
            lblImageName.Size = new Size(0, 20);
            lblImageName.TabIndex = 23;
            // 
            // lblPageTitle
            // 
            lblPageTitle.Anchor = AnchorStyles.Left;
            lblPageTitle.AutoSize = true;
            lblPageTitle.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPageTitle.ImageAlign = ContentAlignment.MiddleLeft;
            lblPageTitle.Location = new Point(21, 15);
            lblPageTitle.Margin = new Padding(0);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Size = new Size(271, 50);
            lblPageTitle.TabIndex = 0;
            lblPageTitle.Text = "Rediger tilbud";
            lblPageTitle.Click += lblPageTitle_Click;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(1, 90, 62);
            pnlHeader.Controls.Add(lblPageTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.ForeColor = SystemColors.ControlLightLight;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(968, 80);
            pnlHeader.TabIndex = 24;
            // 
            // EditOfferForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnCancel;
            ClientSize = new Size(968, 890);
            Controls.Add(pnlHeader);
            Controls.Add(pnlBody);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "EditOfferForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Rediger tilbud";
            ((System.ComponentModel.ISupportInitialize)picProductImage).EndInit();
            pnlBody.ResumeLayout(false);
            pnlBody.PerformLayout();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TextBox txtProductName;
        private Label lblProductName;
        private TextBox txtDescription;
        private Label lblDescription;
        private Label lblOriginalPrice;
        private Label lblOfferPrice;
        private TextBox txtOriginalPrice;
        private TextBox txtOfferPrice;
        private TextBox txtPickupPoint;
        private TextBox txtQuantity;
        private Label lblQuantity;
        private Label lblPickupPoint;
        private Label lblPickupStart;
        private Label lblPickupEnd;
        private DateTimePicker dtpPickupStart;
        private DateTimePicker dtpPickupEnd;
        private Button btnChooseImage;
        private Label lblProductImage;
        private PictureBox picProductImage;
        private Button btnCancel;
        private Button btnSave;
        private OpenFileDialog ofdProductImage;
        private Panel pnlBody;
        private Label lblPageTitle;
        private Panel pnlHeader;
        private Label lblInfo;
        private Label lblImageName;
        private Label lblProductNameError;
        private Label lblImageError;
        private Label lblDiscountedPriceError;
        private Label lblQuantityError;
        private Label lblDescriptionError;
        private Label lblPickupTimeError;
        private Label lblPickupPointError;
        private Label lblOriginalPriceError;
        private ComboBox cmbCategory;
        private Label lblCategory;
        private Label lblShopAddressError;
        private TextBox txtShopAddress;
        private Label lblShopAddress;
        private ComboBox cmbCity;
        private Label lblCity;
        private Label lblCityError;
        private Label lblCategoryError;
    }
}