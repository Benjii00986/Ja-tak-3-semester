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
            flpProductInfo = new FlowLayoutPanel();
            lblOfferStatus = new Label();
            lblProductName = new Label();
            lblLocation = new Label();
            lblDescription = new Label();
            lblAddress = new Label();
            lblExpirationDate = new Label();
            lblPrice = new Label();
            lblQuantity = new Label();
            pnlHeader = new Panel();
            btnReturn = new Button();
            pnlFooter = new Panel();
            btnDelete = new Button();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            ((System.ComponentModel.ISupportInitialize)picProductImage).BeginInit();
            pnlBody.SuspendLayout();
            tblBody.SuspendLayout();
            flpProductInfo.SuspendLayout();
            pnlHeader.SuspendLayout();
            pnlFooter.SuspendLayout();
            SuspendLayout();
            // 
            // btnEdit
            // 
            btnEdit.FlatAppearance.BorderColor = Color.Black;
            btnEdit.FlatAppearance.BorderSize = 2;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEdit.Location = new Point(10, 0);
            btnEdit.Margin = new Padding(3, 4, 3, 4);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(183, 61);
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
            btnPublish.Location = new Point(199, 0);
            btnPublish.Margin = new Padding(3, 4, 3, 4);
            btnPublish.Name = "btnPublish";
            btnPublish.Size = new Size(193, 61);
            btnPublish.TabIndex = 2;
            btnPublish.Text = "Publicer tilbud";
            btnPublish.UseVisualStyleBackColor = false;
            btnPublish.Click += btnPublish_Click;
            // 
            // picProductImage
            // 
            picProductImage.Dock = DockStyle.Fill;
            picProductImage.Location = new Point(3, 3);
            picProductImage.Name = "picProductImage";
            picProductImage.Size = new Size(455, 519);
            picProductImage.SizeMode = PictureBoxSizeMode.Zoom;
            picProductImage.TabIndex = 3;
            picProductImage.TabStop = false;
            // 
            // pnlBody
            // 
            pnlBody.Controls.Add(tblBody);
            pnlBody.Location = new Point(10, 90);
            pnlBody.Margin = new Padding(3, 4, 3, 4);
            pnlBody.Name = "pnlBody";
            pnlBody.Size = new Size(922, 525);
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
            tblBody.Name = "tblBody";
            tblBody.RowCount = 1;
            tblBody.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblBody.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblBody.Size = new Size(922, 525);
            tblBody.TabIndex = 12;
            // 
            // flpProductInfo
            // 
            flpProductInfo.AutoScroll = true;
            flpProductInfo.AutoSize = true;
            flpProductInfo.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpProductInfo.Controls.Add(lblOfferStatus);
            flpProductInfo.Controls.Add(lblProductName);
            flpProductInfo.Controls.Add(lblLocation);
            flpProductInfo.Controls.Add(lblDescription);
            flpProductInfo.Controls.Add(lblAddress);
            flpProductInfo.Controls.Add(lblExpirationDate);
            flpProductInfo.Controls.Add(lblPrice);
            flpProductInfo.Controls.Add(lblQuantity);
            flpProductInfo.Dock = DockStyle.Fill;
            flpProductInfo.FlowDirection = FlowDirection.TopDown;
            flpProductInfo.Location = new Point(464, 3);
            flpProductInfo.Name = "flpProductInfo";
            flpProductInfo.Size = new Size(455, 519);
            flpProductInfo.TabIndex = 14;
            flpProductInfo.WrapContents = false;
            // 
            // lblOfferStatus
            // 
            lblOfferStatus.AutoSize = true;
            lblOfferStatus.BorderStyle = BorderStyle.FixedSingle;
            lblOfferStatus.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOfferStatus.Location = new Point(20, 20);
            lblOfferStatus.Margin = new Padding(20, 20, 20, 10);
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
            lblProductName.Location = new Point(10, 65);
            lblProductName.Margin = new Padding(10, 10, 10, 15);
            lblProductName.Name = "lblProductName";
            lblProductName.Size = new Size(257, 50);
            lblProductName.TabIndex = 12;
            lblProductName.Text = "Produkt navn";
            // 
            // lblLocation
            // 
            lblLocation.AutoSize = true;
            lblLocation.Location = new Point(17, 130);
            lblLocation.Margin = new Padding(17, 0, 3, 15);
            lblLocation.Name = "lblLocation";
            lblLocation.Size = new Size(66, 20);
            lblLocation.TabIndex = 6;
            lblLocation.Text = "Location";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(17, 165);
            lblDescription.Margin = new Padding(17, 0, 3, 15);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(85, 20);
            lblDescription.TabIndex = 7;
            lblDescription.Text = "Description";
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Location = new Point(17, 200);
            lblAddress.Margin = new Padding(17, 0, 3, 15);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(62, 20);
            lblAddress.TabIndex = 8;
            lblAddress.Text = "Address";
            // 
            // lblExpirationDate
            // 
            lblExpirationDate.AutoSize = true;
            lblExpirationDate.Location = new Point(17, 235);
            lblExpirationDate.Margin = new Padding(17, 0, 3, 15);
            lblExpirationDate.Name = "lblExpirationDate";
            lblExpirationDate.Size = new Size(112, 20);
            lblExpirationDate.TabIndex = 9;
            lblExpirationDate.Text = "Expiration Date";
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(17, 270);
            lblPrice.Margin = new Padding(17, 0, 3, 15);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(41, 20);
            lblPrice.TabIndex = 10;
            lblPrice.Text = "Price";
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(17, 305);
            lblQuantity.Margin = new Padding(17, 0, 3, 15);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(65, 20);
            lblQuantity.TabIndex = 11;
            lblQuantity.Text = "Quantity";
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(btnReturn);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(932, 80);
            pnlHeader.TabIndex = 25;
            // 
            // btnReturn
            // 
            btnReturn.FlatAppearance.BorderColor = Color.Black;
            btnReturn.FlatAppearance.BorderSize = 0;
            btnReturn.FlatStyle = FlatStyle.Flat;
            btnReturn.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReturn.Location = new Point(12, 23);
            btnReturn.Margin = new Padding(3, 4, 3, 4);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(220, 35);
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
            pnlFooter.Location = new Point(0, 623);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(932, 80);
            pnlFooter.TabIndex = 26;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Red;
            btnDelete.FlatAppearance.BorderColor = Color.Black;
            btnDelete.FlatAppearance.BorderSize = 2;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(398, 0);
            btnDelete.Margin = new Padding(3, 4, 3, 4);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(193, 61);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "Slet kladde";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // ViewOfferDetails
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(932, 703);
            Controls.Add(pnlFooter);
            Controls.Add(pnlHeader);
            Controls.Add(pnlBody);
            Margin = new Padding(3, 4, 3, 4);
            Name = "ViewOfferDetails";
            Text = "ViewOfferDetails";
            ((System.ComponentModel.ISupportInitialize)picProductImage).EndInit();
            pnlBody.ResumeLayout(false);
            tblBody.ResumeLayout(false);
            tblBody.PerformLayout();
            flpProductInfo.ResumeLayout(false);
            flpProductInfo.PerformLayout();
            pnlHeader.ResumeLayout(false);
            pnlFooter.ResumeLayout(false);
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
        private Label lblProductName;
        private Label lblLocation;
        private Label lblDescription;
        private Label lblAddress;
        private Label lblExpirationDate;
        private Label lblPrice;
        private Label lblQuantity;
        private Button btnDelete;
    }
}