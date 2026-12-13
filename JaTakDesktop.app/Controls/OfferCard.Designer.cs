namespace JaTak.DesktopApp
{
    partial class OfferCard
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlCard = new Panel();
            lblStatusValue = new Label();
            lblStatus = new Label();
            lblQuantity = new Label();
            lblOriginalPrice = new Label();
            lblPrice = new Label();
            lblShopName2 = new Label();
            lblProductName = new Label();
            picProduct = new PictureBox();
            pnlCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picProduct).BeginInit();
            SuspendLayout();
            // 
            // pnlCard
            // 
            pnlCard.BackColor = Color.White;
            pnlCard.BorderStyle = BorderStyle.FixedSingle;
            pnlCard.Controls.Add(lblStatusValue);
            pnlCard.Controls.Add(lblStatus);
            pnlCard.Controls.Add(lblQuantity);
            pnlCard.Controls.Add(lblOriginalPrice);
            pnlCard.Controls.Add(lblPrice);
            pnlCard.Controls.Add(lblShopName2);
            pnlCard.Controls.Add(lblProductName);
            pnlCard.Controls.Add(picProduct);
            pnlCard.Dock = DockStyle.Fill;
            pnlCard.Location = new Point(0, 0);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new Size(260, 300);
            pnlCard.TabIndex = 0;
            // 
            // lblStatusValue
            // 
            lblStatusValue.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblStatusValue.AutoSize = true;
            lblStatusValue.BackColor = Color.White;
            lblStatusValue.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatusValue.ForeColor = Color.Gray;
            lblStatusValue.Location = new Point(58, 256);
            lblStatusValue.Name = "lblStatusValue";
            lblStatusValue.Size = new Size(62, 23);
            lblStatusValue.TabIndex = 10;
            lblStatusValue.Text = "Kladde";
            // 
            // lblStatus
            // 
            lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblStatus.AutoSize = true;
            lblStatus.BackColor = Color.White;
            lblStatus.Font = new Font("Segoe UI", 10F);
            lblStatus.ForeColor = Color.Gray;
            lblStatus.Location = new Point(2, 256);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(60, 23);
            lblStatus.TabIndex = 9;
            lblStatus.Text = "Status:";
            // 
            // lblQuantity
            // 
            lblQuantity.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblQuantity.AutoSize = true;
            lblQuantity.BackColor = Color.White;
            lblQuantity.Font = new Font("Segoe UI", 10F);
            lblQuantity.ForeColor = Color.Gray;
            lblQuantity.Location = new Point(2, 233);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(80, 23);
            lblQuantity.TabIndex = 8;
            lblQuantity.Text = "Quantity:";
            // 
            // lblOriginalPrice
            // 
            lblOriginalPrice.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblOriginalPrice.AutoSize = true;
            lblOriginalPrice.BackColor = Color.White;
            lblOriginalPrice.Font = new Font("Segoe UI", 10F);
            lblOriginalPrice.ForeColor = Color.Gray;
            lblOriginalPrice.Location = new Point(75, 210);
            lblOriginalPrice.Name = "lblOriginalPrice";
            lblOriginalPrice.Size = new Size(116, 23);
            lblOriginalPrice.TabIndex = 7;
            lblOriginalPrice.Text = "Original Price:";
            // 
            // lblPrice
            // 
            lblPrice.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblPrice.AutoSize = true;
            lblPrice.BackColor = Color.White;
            lblPrice.Font = new Font("Segoe UI", 10F);
            lblPrice.ForeColor = Color.Gray;
            lblPrice.Location = new Point(3, 210);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(51, 23);
            lblPrice.TabIndex = 6;
            lblPrice.Text = "Price:";
            // 
            // lblShopName2
            // 
            lblShopName2.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblShopName2.AutoSize = true;
            lblShopName2.BackColor = Color.White;
            lblShopName2.Font = new Font("Segoe UI", 10F);
            lblShopName2.ForeColor = Color.Gray;
            lblShopName2.Location = new Point(3, 187);
            lblShopName2.Name = "lblShopName2";
            lblShopName2.Size = new Size(104, 23);
            lblShopName2.TabIndex = 5;
            lblShopName2.Text = "Shop Name:";
            // 
            // lblProductName
            // 
            lblProductName.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblProductName.AutoSize = true;
            lblProductName.BackColor = Color.White;
            lblProductName.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblProductName.ForeColor = Color.Gray;
            lblProductName.Location = new Point(3, 147);
            lblProductName.Name = "lblProductName";
            lblProductName.Size = new Size(149, 28);
            lblProductName.TabIndex = 4;
            lblProductName.Text = "Product name:";
            // 
            // picProduct
            // 
            picProduct.Location = new Point(-1, -1);
            picProduct.Name = "picProduct";
            picProduct.Size = new Size(260, 145);
            picProduct.SizeMode = PictureBoxSizeMode.Zoom;
            picProduct.TabIndex = 1;
            picProduct.TabStop = false;
            // 
            // OfferCard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(pnlCard);
            Name = "OfferCard";
            Size = new Size(260, 300);
            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picProduct).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlCard;
        private PictureBox picProduct;
        private Label lblProductName;
        private Label lblShopName2;
        private Label lblPrice;
        private Label lblOriginalPrice;
        private Label lblQuantity;
        private Label lblStatus;
        private Label lblStatusValue;
    }
}
