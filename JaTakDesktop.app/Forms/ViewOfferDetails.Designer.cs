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
            lblProductName = new Label();
            lblLocation = new Label();
            lblDescription = new Label();
            lblAddress = new Label();
            lblExpirationDate = new Label();
            lblPrice = new Label();
            lblQuantity = new Label();
            flowLayoutPanel1 = new FlowLayoutPanel();
            panel1 = new Panel();
            ((System.ComponentModel.ISupportInitialize)picProductImage).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(12, 653);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(199, 46);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "Rediger";
            btnEdit.UseVisualStyleBackColor = true;
            // 
            // btnPublish
            // 
            btnPublish.BackColor = Color.Green;
            btnPublish.Location = new Point(217, 653);
            btnPublish.Name = "btnPublish";
            btnPublish.Size = new Size(199, 46);
            btnPublish.TabIndex = 2;
            btnPublish.Text = "Publicer tilbud";
            btnPublish.UseVisualStyleBackColor = false;
            // 
            // picProductImage
            // 
            picProductImage.Location = new Point(40, 103);
            picProductImage.Margin = new Padding(3, 2, 3, 2);
            picProductImage.Name = "picProductImage";
            picProductImage.Size = new Size(376, 388);
            picProductImage.SizeMode = PictureBoxSizeMode.Zoom;
            picProductImage.TabIndex = 3;
            picProductImage.TabStop = false;
            // 
            // lblTilbageTilMineTilbud
            // 
            lblTilbageTilMineTilbud.AutoSize = true;
            lblTilbageTilMineTilbud.ForeColor = Color.Gray;
            lblTilbageTilMineTilbud.Location = new Point(52, 45);
            lblTilbageTilMineTilbud.Name = "lblTilbageTilMineTilbud";
            lblTilbageTilMineTilbud.Size = new Size(134, 15);
            lblTilbageTilMineTilbud.TabIndex = 4;
            lblTilbageTilMineTilbud.Text = "< Tilbage til Mine tilbud";
            // 
            // lblProductName
            // 
            lblProductName.AutoSize = true;
            lblProductName.Font = new Font("Segoe UI", 20F);
            lblProductName.Location = new Point(497, 149);
            lblProductName.Name = "lblProductName";
            lblProductName.Size = new Size(187, 37);
            lblProductName.TabIndex = 5;
            lblProductName.Text = "Product Name";
            lblProductName.Click += lblProductName_Click;
            // 
            // lblLocation
            // 
            lblLocation.AutoSize = true;
            lblLocation.Location = new Point(507, 228);
            lblLocation.Name = "lblLocation";
            lblLocation.Size = new Size(53, 15);
            lblLocation.TabIndex = 6;
            lblLocation.Text = "Location";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(507, 252);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(67, 15);
            lblDescription.TabIndex = 7;
            lblDescription.Text = "Description";
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Location = new Point(507, 279);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(49, 15);
            lblAddress.TabIndex = 8;
            lblAddress.Text = "Address";
            // 
            // lblExpirationDate
            // 
            lblExpirationDate.AutoSize = true;
            lblExpirationDate.Location = new Point(507, 307);
            lblExpirationDate.Name = "lblExpirationDate";
            lblExpirationDate.Size = new Size(86, 15);
            lblExpirationDate.TabIndex = 9;
            lblExpirationDate.Text = "Expiration Date";
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(507, 333);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(33, 15);
            lblPrice.TabIndex = 10;
            lblPrice.Text = "Price";
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(507, 357);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(53, 15);
            lblQuantity.TabIndex = 11;
            lblQuantity.Text = "Quantity";
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Location = new Point(0, 0);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(0, 0);
            flowLayoutPanel1.TabIndex = 12;
            // 
            // panel1
            // 
            panel1.Controls.Add(picProductImage);
            panel1.Controls.Add(lblQuantity);
            panel1.Controls.Add(lblPrice);
            panel1.Controls.Add(lblTilbageTilMineTilbud);
            panel1.Controls.Add(lblProductName);
            panel1.Controls.Add(lblLocation);
            panel1.Controls.Add(lblDescription);
            panel1.Controls.Add(lblAddress);
            panel1.Controls.Add(lblExpirationDate);
            panel1.Controls.Add(btnPublish);
            panel1.Controls.Add(btnEdit);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(934, 711);
            panel1.TabIndex = 13;
            // 
            // ViewOfferDetails
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(934, 711);
            Controls.Add(panel1);
            Controls.Add(flowLayoutPanel1);
            Name = "ViewOfferDetails";
            Text = "ViewOfferDetails";
            ((System.ComponentModel.ISupportInitialize)picProductImage).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Button btnEdit;
        private Button btnPublish;
        private PictureBox picProductImage;
        private Label lblTilbageTilMineTilbud;
        private Label lblProductName;
        private Label lblLocation;
        private Label lblDescription;
        private Label lblAddress;
        private Label lblExpirationDate;
        private Label lblPrice;
        private Label lblQuantity;
        private FlowLayoutPanel flowLayoutPanel1;
        private Panel panel1;
    }
}