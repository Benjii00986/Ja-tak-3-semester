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
            lblTilbageTilMineTilbud = new Label();
            lblLocation = new Label();
            lblDescription = new Label();
            lblAddress = new Label();
            lblExpirationDate = new Label();
            lblPrice = new Label();
            lblQuantity = new Label();
            pnlBody = new Panel();
            pnlHeader = new Panel();
            pnlFooter = new Panel();
            tableLayoutPanel1 = new TableLayoutPanel();
            panel1 = new Panel();
            lblProductName = new Label();
            ((System.ComponentModel.ISupportInitialize)picProductImage).BeginInit();
            pnlBody.SuspendLayout();
            pnlHeader.SuspendLayout();
            pnlFooter.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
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
            // lblTilbageTilMineTilbud
            // 
            lblTilbageTilMineTilbud.AutoSize = true;
            lblTilbageTilMineTilbud.ForeColor = Color.Gray;
            lblTilbageTilMineTilbud.Location = new Point(12, 23);
            lblTilbageTilMineTilbud.Name = "lblTilbageTilMineTilbud";
            lblTilbageTilMineTilbud.Size = new Size(170, 20);
            lblTilbageTilMineTilbud.TabIndex = 4;
            lblTilbageTilMineTilbud.Text = "< Tilbage til Mine tilbud";
            // 
            // lblLocation
            // 
            lblLocation.AutoSize = true;
            lblLocation.Location = new Point(14, 99);
            lblLocation.Name = "lblLocation";
            lblLocation.Size = new Size(66, 20);
            lblLocation.TabIndex = 6;
            lblLocation.Text = "Location";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(14, 145);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(85, 20);
            lblDescription.TabIndex = 7;
            lblDescription.Text = "Description";
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Location = new Point(14, 188);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(62, 20);
            lblAddress.TabIndex = 8;
            lblAddress.Text = "Address";
            // 
            // lblExpirationDate
            // 
            lblExpirationDate.AutoSize = true;
            lblExpirationDate.Location = new Point(14, 232);
            lblExpirationDate.Name = "lblExpirationDate";
            lblExpirationDate.Size = new Size(112, 20);
            lblExpirationDate.TabIndex = 9;
            lblExpirationDate.Text = "Expiration Date";
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(14, 273);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(41, 20);
            lblPrice.TabIndex = 10;
            lblPrice.Text = "Price";
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(15, 315);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(65, 20);
            lblQuantity.TabIndex = 11;
            lblQuantity.Text = "Quantity";
            // 
            // pnlBody
            // 
            pnlBody.Controls.Add(tableLayoutPanel1);
            pnlBody.Location = new Point(10, 90);
            pnlBody.Margin = new Padding(3, 4, 3, 4);
            pnlBody.Name = "pnlBody";
            pnlBody.Size = new Size(922, 525);
            pnlBody.TabIndex = 13;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(lblTilbageTilMineTilbud);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(932, 80);
            pnlHeader.TabIndex = 25;
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.White;
            pnlFooter.Controls.Add(btnPublish);
            pnlFooter.Controls.Add(btnEdit);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(0, 623);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(932, 80);
            pnlFooter.TabIndex = 26;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(picProductImage, 0, 0);
            tableLayoutPanel1.Controls.Add(panel1, 1, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(922, 525);
            tableLayoutPanel1.TabIndex = 12;
            // 
            // panel1
            // 
            panel1.Controls.Add(lblProductName);
            panel1.Controls.Add(lblExpirationDate);
            panel1.Controls.Add(lblAddress);
            panel1.Controls.Add(lblDescription);
            panel1.Controls.Add(lblLocation);
            panel1.Controls.Add(lblPrice);
            panel1.Controls.Add(lblQuantity);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(464, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(455, 519);
            panel1.TabIndex = 4;
            // 
            // lblProductName
            // 
            lblProductName.Anchor = AnchorStyles.Left;
            lblProductName.AutoSize = true;
            lblProductName.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblProductName.ImageAlign = ContentAlignment.MiddleLeft;
            lblProductName.Location = new Point(8, 12);
            lblProductName.Margin = new Padding(0);
            lblProductName.Name = "lblProductName";
            lblProductName.Size = new Size(257, 50);
            lblProductName.TabIndex = 12;
            lblProductName.Text = "Produkt navn";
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
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlFooter.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Button btnEdit;
        private Button btnPublish;
        private PictureBox picProductImage;
        private Label lblTilbageTilMineTilbud;
        private Label lblLocation;
        private Label lblDescription;
        private Label lblAddress;
        private Label lblExpirationDate;
        private Label lblPrice;
        private Label lblQuantity;
        private Panel pnlBody;
        private Panel pnlHeader;
        private TableLayoutPanel tableLayoutPanel1;
        private Panel pnlFooter;
        private Panel panel1;
        private Label lblProductName;
    }
}