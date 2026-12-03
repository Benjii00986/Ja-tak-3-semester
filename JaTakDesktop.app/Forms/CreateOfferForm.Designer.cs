namespace JaTak.DesktopApp
{
    partial class CreateOfferForm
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
            lblValidationErrors = new Label();
            btnCancel = new Button();
            btnSave = new Button();
            ofdProductImage = new OpenFileDialog();
            ((System.ComponentModel.ISupportInitialize)picProductImage).BeginInit();
            SuspendLayout();
            // 
            // txtProductName
            // 
            txtProductName.Location = new Point(30, 45);
            txtProductName.Name = "txtProductName";
            txtProductName.Size = new Size(540, 23);
            txtProductName.TabIndex = 0;
            // 
            // lblProductName
            // 
            lblProductName.AutoSize = true;
            lblProductName.Location = new Point(30, 20);
            lblProductName.Name = "lblProductName";
            lblProductName.Size = new Size(83, 15);
            lblProductName.TabIndex = 1;
            lblProductName.Text = "Produktnavn *";
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(30, 110);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(540, 70);
            txtDescription.TabIndex = 2;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(30, 85);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(64, 15);
            lblDescription.TabIndex = 3;
            lblDescription.Text = "Beskrivelse";
            // 
            // lblOriginalPrice
            // 
            lblOriginalPrice.AutoSize = true;
            lblOriginalPrice.Location = new Point(30, 190);
            lblOriginalPrice.Name = "lblOriginalPrice";
            lblOriginalPrice.Size = new Size(98, 15);
            lblOriginalPrice.TabIndex = 4;
            lblOriginalPrice.Text = "Normalpris (kr.) *";
            // 
            // lblOfferPrice
            // 
            lblOfferPrice.AutoSize = true;
            lblOfferPrice.Location = new Point(310, 190);
            lblOfferPrice.Name = "lblOfferPrice";
            lblOfferPrice.Size = new Size(97, 15);
            lblOfferPrice.TabIndex = 5;
            lblOfferPrice.Text = "Tilbudspris (kr.) *";
            // 
            // txtOriginalPrice
            // 
            txtOriginalPrice.Location = new Point(30, 215);
            txtOriginalPrice.Name = "txtOriginalPrice";
            txtOriginalPrice.Size = new Size(260, 23);
            txtOriginalPrice.TabIndex = 6;
            // 
            // txtOfferPrice
            // 
            txtOfferPrice.Location = new Point(310, 215);
            txtOfferPrice.Name = "txtOfferPrice";
            txtOfferPrice.Size = new Size(260, 23);
            txtOfferPrice.TabIndex = 7;
            // 
            // txtPickupPoint
            // 
            txtPickupPoint.Location = new Point(30, 285);
            txtPickupPoint.Name = "txtPickupPoint";
            txtPickupPoint.Size = new Size(260, 23);
            txtPickupPoint.TabIndex = 8;
            // 
            // txtQuantity
            // 
            txtQuantity.Location = new Point(310, 285);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(260, 23);
            txtQuantity.TabIndex = 9;
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(310, 260);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(43, 15);
            lblQuantity.TabIndex = 10;
            lblQuantity.Text = "Antal *";
            // 
            // lblPickupPoint
            // 
            lblPickupPoint.AutoSize = true;
            lblPickupPoint.Location = new Point(30, 260);
            lblPickupPoint.Name = "lblPickupPoint";
            lblPickupPoint.Size = new Size(102, 15);
            lblPickupPoint.TabIndex = 11;
            lblPickupPoint.Text = "Afhentningssted *";
            // 
            // lblPickupStart
            // 
            lblPickupStart.AutoSize = true;
            lblPickupStart.Location = new Point(30, 330);
            lblPickupStart.Name = "lblPickupStart";
            lblPickupStart.Size = new Size(101, 15);
            lblPickupStart.TabIndex = 12;
            lblPickupStart.Text = "Afhentning start *";
            // 
            // lblPickupEnd
            // 
            lblPickupEnd.AutoSize = true;
            lblPickupEnd.Location = new Point(310, 330);
            lblPickupEnd.Name = "lblPickupEnd";
            lblPickupEnd.Size = new Size(97, 15);
            lblPickupEnd.TabIndex = 13;
            lblPickupEnd.Text = "Afhentning slut *";
            // 
            // dtpPickupStart
            // 
            dtpPickupStart.CustomFormat = "dd-MM-yyyy HH:mm";
            dtpPickupStart.Format = DateTimePickerFormat.Custom;
            dtpPickupStart.Location = new Point(30, 355);
            dtpPickupStart.Name = "dtpPickupStart";
            dtpPickupStart.Size = new Size(260, 23);
            dtpPickupStart.TabIndex = 14;
            // 
            // dtpPickupEnd
            // 
            dtpPickupEnd.CustomFormat = "dd-MM-yyyy HH:mm";
            dtpPickupEnd.Format = DateTimePickerFormat.Custom;
            dtpPickupEnd.Location = new Point(310, 355);
            dtpPickupEnd.Name = "dtpPickupEnd";
            dtpPickupEnd.Size = new Size(260, 23);
            dtpPickupEnd.TabIndex = 15;
            // 
            // btnChooseImage
            // 
            btnChooseImage.Location = new Point(30, 425);
            btnChooseImage.Name = "btnChooseImage";
            btnChooseImage.Size = new Size(140, 40);
            btnChooseImage.TabIndex = 16;
            btnChooseImage.Text = "Vælg billede";
            btnChooseImage.UseVisualStyleBackColor = true;
            btnChooseImage.Click += btnChooseImage_Click;
            // 
            // lblProductImage
            // 
            lblProductImage.AutoSize = true;
            lblProductImage.Location = new Point(30, 400);
            lblProductImage.Name = "lblProductImage";
            lblProductImage.Size = new Size(84, 15);
            lblProductImage.TabIndex = 17;
            lblProductImage.Text = "Produktbillede";
            // 
            // picProductImage
            // 
            picProductImage.BorderStyle = BorderStyle.FixedSingle;
            picProductImage.Location = new Point(190, 425);
            picProductImage.Name = "picProductImage";
            picProductImage.Size = new Size(120, 120);
            picProductImage.SizeMode = PictureBoxSizeMode.Zoom;
            picProductImage.TabIndex = 18;
            picProductImage.TabStop = false;
            // 
            // lblValidationErrors
            // 
            lblValidationErrors.AutoSize = true;
            lblValidationErrors.ForeColor = Color.Red;
            lblValidationErrors.Location = new Point(30, 560);
            lblValidationErrors.Name = "lblValidationErrors";
            lblValidationErrors.Size = new Size(0, 15);
            lblValidationErrors.TabIndex = 19;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(304, 640);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(130, 45);
            btnCancel.TabIndex = 21;
            btnCancel.Text = "Annuller";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(440, 640);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(130, 45);
            btnSave.TabIndex = 22;
            btnSave.Text = "Gem som kladde";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // ofdProductImage
            // 
            ofdProductImage.Filter = "Billeder|*.jpg;*.jpeg;*.png";
            // 
            // CreateOfferForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(604, 721);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Controls.Add(lblValidationErrors);
            Controls.Add(picProductImage);
            Controls.Add(lblProductImage);
            Controls.Add(btnChooseImage);
            Controls.Add(dtpPickupEnd);
            Controls.Add(dtpPickupStart);
            Controls.Add(lblPickupEnd);
            Controls.Add(lblPickupStart);
            Controls.Add(lblPickupPoint);
            Controls.Add(lblQuantity);
            Controls.Add(txtQuantity);
            Controls.Add(txtPickupPoint);
            Controls.Add(txtOfferPrice);
            Controls.Add(txtOriginalPrice);
            Controls.Add(lblOfferPrice);
            Controls.Add(lblOriginalPrice);
            Controls.Add(lblDescription);
            Controls.Add(txtDescription);
            Controls.Add(lblProductName);
            Controls.Add(txtProductName);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "CreateOfferForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Opret tilbud";
            Load += CreateOfferForm_Load;
            ((System.ComponentModel.ISupportInitialize)picProductImage).EndInit();
            ResumeLayout(false);
            PerformLayout();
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
        private Label lblValidationErrors;
        private Button btnCancel;
        private Button btnSave;
        private OpenFileDialog ofdProductImage;
    }
}