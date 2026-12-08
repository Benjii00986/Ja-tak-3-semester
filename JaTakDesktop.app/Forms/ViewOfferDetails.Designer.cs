namespace JaTak.DesktopApp
{
    partial class ViewOfferDetails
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
            btnEdit = new Button();
            btnPublish = new Button();
            picProductImage = new PictureBox();
            pnlBody = new Panel();
            tblBody = new TableLayoutPanel();
            pnlHeader = new Panel();
            btnReturn = new Button();
            pnlFooter = new Panel();
            btnDelete = new Button();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            flpProductInfo = new FlowLayoutPanel();
            lblProductName = new Label();
            lblOfferStatus = new Label();
            lblExpirationDate = new Label();
            lblAddress = new Label();
            lblDescription = new Label();
            lblLocation = new Label();
            lblPrice = new Label();
            lblQuantity = new Label();
            ((System.ComponentModel.ISupportInitialize)picProductImage).BeginInit();
            pnlBody.SuspendLayout();
            tblBody.SuspendLayout();
            pnlHeader.SuspendLayout();
            pnlFooter.SuspendLayout();
            flpProductInfo.SuspendLayout();
            SuspendLayout();
            // 
            // btnEdit
            // 
            btnEdit.FlatAppearance.BorderColor = Color.Black;
            btnEdit.FlatAppearance.BorderSize = 2;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEdit.Location = new Point(9, 0);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(160, 46);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "Rediger";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnPublish
            // 
            btnPublish.BackColor = Color.FromArgb(1, 90, 62);
            btnPublish.FlatAppearance.BorderColor = Color.Black;
            btnPublish.FlatAppearance.BorderSize = 2;
            btnPublish.FlatStyle = FlatStyle.Flat;
            btnPublish.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnPublish.ForeColor = Color.White;
            btnPublish.Location = new Point(174, 0);
            btnPublish.Name = "btnPublish";
            btnPublish.Size = new Size(169, 46);
            btnPublish.TabIndex = 2;
            btnPublish.Text = "Publicer tilbud";
            btnPublish.UseVisualStyleBackColor = false;
            btnPublish.Click += btnPublish_Click;
            // 
            // picProductImage
            // 
            picProductImage.Dock = DockStyle.Fill;
            picProductImage.Location = new Point(3, 2);
            picProductImage.Margin = new Padding(3, 2, 3, 2);
            picProductImage.Name = "picProductImage";
            picProductImage.Size = new Size(397, 390);
            picProductImage.SizeMode = PictureBoxSizeMode.Zoom;
            picProductImage.TabIndex = 3;
            picProductImage.TabStop = false;
            // 
            // lblLocation
            // 
            lblLocation.AutoSize = true;
            lblLocation.Location = new Point(20, 152);
            lblLocation.Name = "lblLocation";
            lblLocation.Size = new Size(66, 20);
            lblLocation.TabIndex = 6;
            lblLocation.Text = "Location";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(20, 187);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(85, 20);
            lblDescription.TabIndex = 7;
            lblDescription.Text = "Description";
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Location = new Point(20, 225);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(62, 20);
            lblAddress.TabIndex = 8;
            lblAddress.Text = "Address";
            // 
            // lblExpirationDate
            // 
            lblExpirationDate.AutoSize = true;
            lblExpirationDate.Location = new Point(20, 265);
            lblExpirationDate.Name = "lblExpirationDate";
            lblExpirationDate.Size = new Size(112, 20);
            lblExpirationDate.TabIndex = 9;
            lblExpirationDate.Text = "Expiration Date";
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(20, 303);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(41, 20);
            lblPrice.TabIndex = 10;
            lblPrice.Text = "Price";
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(20, 339);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(65, 20);
            lblQuantity.TabIndex = 11;
            lblQuantity.Text = "Quantity";
            // 
            // pnlBody
            // 
            pnlBody.Controls.Add(tblBody);
            pnlBody.Location = new Point(9, 68);
            pnlBody.Name = "pnlBody";
            pnlBody.Size = new Size(807, 394);
            pnlBody.TabIndex = 13;
            // 
            // tblBody
            // 
            tblBody.ColumnCount = 2;
            tblBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblBody.Controls.Add(flpProductInfo, 1, 0);
            tblBody.Controls.Add(picProductImage, 0, 0);
            tblBody.Dock = DockStyle.Fill;
            tblBody.Location = new Point(0, 0);
            tblBody.Margin = new Padding(3, 2, 3, 2);
            tblBody.Name = "tblBody";
            tblBody.RowCount = 1;
            tblBody.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblBody.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblBody.Size = new Size(807, 394);
            tblBody.TabIndex = 12;
            // 
            // pnlProductInfo
            // 
            pnlProductInfo.Controls.Add(lblOfferStatus);
            pnlProductInfo.Controls.Add(lblProductName);
            pnlProductInfo.Controls.Add(lblExpirationDate);
            pnlProductInfo.Controls.Add(lblAddress);
            pnlProductInfo.Controls.Add(lblDescription);
            pnlProductInfo.Controls.Add(lblLocation);
            pnlProductInfo.Controls.Add(lblPrice);
            pnlProductInfo.Controls.Add(lblQuantity);
            pnlProductInfo.Dock = DockStyle.Fill;
            pnlProductInfo.Location = new Point(464, 3);
            pnlProductInfo.Name = "pnlProductInfo";
            pnlProductInfo.Size = new Size(455, 519);
            pnlProductInfo.TabIndex = 4;
            // 
            // lblOfferStatus
            // 
            lblOfferStatus.AutoSize = true;
            lblOfferStatus.BorderStyle = BorderStyle.FixedSingle;
            lblOfferStatus.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOfferStatus.Location = new Point(24, 31);
            lblOfferStatus.Margin = new Padding(6, 3, 6, 3);
            lblOfferStatus.Name = "lblOfferStatus";
            lblOfferStatus.Size = new Size(79, 25);
            lblOfferStatus.TabIndex = 13;
            lblOfferStatus.Text = "KLADDE";
            // 
            // lblProductName
            // 
            lblProductName.Anchor = AnchorStyles.Left;
            lblProductName.AutoSize = true;
            lblProductName.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblProductName.ImageAlign = ContentAlignment.MiddleLeft;
            lblProductName.Location = new Point(14, 73);
            lblProductName.Margin = new Padding(0);
            lblProductName.Name = "lblProductName";
            lblProductName.Size = new Size(257, 50);
            lblProductName.TabIndex = 12;
            lblProductName.Text = "Produkt navn";
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(btnReturn);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(3, 2, 3, 2);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(816, 60);
            pnlHeader.TabIndex = 25;
            // 
            // btnReturn
            // 
            btnReturn.FlatAppearance.BorderColor = Color.Black;
            btnReturn.FlatAppearance.BorderSize = 0;
            btnReturn.FlatStyle = FlatStyle.Flat;
            btnReturn.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReturn.Location = new Point(10, 17);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(192, 26);
            btnReturn.TabIndex = 27;
            btnReturn.Text = "< Tilbage til Mine tilbud";
            btnReturn.UseVisualStyleBackColor = true;
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.White;
            pnlFooter.Controls.Add(btnDelete);
            pnlFooter.Controls.Add(btnPublish);
            pnlFooter.Controls.Add(btnEdit);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(0, 467);
            pnlFooter.Margin = new Padding(3, 2, 3, 2);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(816, 60);
            pnlFooter.TabIndex = 26;
            // 
            // ViewOfferDetails
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(816, 527);
            Controls.Add(pnlFooter);
            Controls.Add(pnlHeader);
            Controls.Add(pnlBody);
            Name = "ViewOfferDetails";
            Text = "ViewOfferDetails";
            ((System.ComponentModel.ISupportInitialize)picProductImage).EndInit();
            pnlBody.ResumeLayout(false);
            tblBody.ResumeLayout(false);
            tblBody.PerformLayout();
            pnlHeader.ResumeLayout(false);
            pnlFooter.ResumeLayout(false);
            flpProductInfo.ResumeLayout(false);
            flpProductInfo.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Button btnEdit;
        private Button btnPublish;
        private PictureBox picProductImage;
        private Label lblReturn;
        private Panel pnlBody;
        private Panel pnlHeader;
        private TableLayoutPanel tblBody;
        private Panel pnlFooter;
        private Button btnReturn;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private FlowLayoutPanel flpProductInfo;
        private Label lblOfferStatus;
    }
}