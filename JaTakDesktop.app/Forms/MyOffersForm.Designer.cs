namespace JaTak.DesktopApp.Forms
{
    partial class MyOffersForm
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
            flpOffers = new FlowLayoutPanel();
            offerCard1 = new OfferCard();
            offerCard2 = new OfferCard();
            offerCard3 = new OfferCard();
            lblPageTitle = new Label();
            pnlHeader = new Panel();
            pnlEmptyState = new Panel();
            lblEmptyDescription = new Label();
            lblEmptyTitle = new Label();
            btnCreateNewOffer = new Button();
            flpOffers.SuspendLayout();
            pnlHeader.SuspendLayout();
            pnlEmptyState.SuspendLayout();
            SuspendLayout();
            // 
            // flpOffers
            // 
            flpOffers.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flpOffers.AutoScroll = true;
            flpOffers.BackColor = Color.White;
            flpOffers.Controls.Add(offerCard1);
            flpOffers.Controls.Add(offerCard2);
            flpOffers.Controls.Add(offerCard3);
            flpOffers.Location = new Point(9, 68);
            flpOffers.Margin = new Padding(3, 2, 3, 2);
            flpOffers.Name = "flpOffers";
            flpOffers.Padding = new Padding(9, 8, 9, 8);
            flpOffers.Size = new Size(807, 458);
            flpOffers.TabIndex = 3;
            // 
            // offerCard1
            // 
            offerCard1.Location = new Point(18, 16);
            offerCard1.Margin = new Padding(9, 8, 9, 8);
            offerCard1.Name = "offerCard1";
            offerCard1.Size = new Size(228, 225);
            offerCard1.TabIndex = 1;
            // 
            // offerCard2
            // 
            offerCard2.Location = new Point(264, 16);
            offerCard2.Margin = new Padding(9, 8, 9, 8);
            offerCard2.Name = "offerCard2";
            offerCard2.Size = new Size(228, 225);
            offerCard2.TabIndex = 2;
            // 
            // offerCard3
            // 
            offerCard3.Location = new Point(510, 16);
            offerCard3.Margin = new Padding(9, 8, 9, 8);
            offerCard3.Name = "offerCard3";
            offerCard3.Size = new Size(228, 225);
            offerCard3.TabIndex = 3;
            // 
            // lblPageTitle
            // 
            lblPageTitle.Anchor = AnchorStyles.Left;
            lblPageTitle.AutoSize = true;
            lblPageTitle.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPageTitle.ImageAlign = ContentAlignment.MiddleLeft;
            lblPageTitle.Location = new Point(18, 11);
            lblPageTitle.Margin = new Padding(0);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Size = new Size(184, 41);
            lblPageTitle.TabIndex = 0;
            lblPageTitle.Text = "Mine tilbud";
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(1, 90, 62);
            pnlHeader.Controls.Add(lblPageTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.ForeColor = SystemColors.ControlLightLight;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(3, 2, 3, 2);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(816, 60);
            pnlHeader.TabIndex = 4;
            // 
            // pnlEmptyState
            // 
            pnlEmptyState.Controls.Add(lblEmptyDescription);
            pnlEmptyState.Controls.Add(lblEmptyTitle);
            pnlEmptyState.Controls.Add(btnCreateNewOffer);
            pnlEmptyState.Location = new Point(145, 151);
            pnlEmptyState.Margin = new Padding(3, 2, 3, 2);
            pnlEmptyState.Name = "pnlEmptyState";
            pnlEmptyState.Size = new Size(525, 225);
            pnlEmptyState.TabIndex = 4;
            pnlEmptyState.Visible = false;
            // 
            // lblEmptyDescription
            // 
            lblEmptyDescription.AutoSize = true;
            lblEmptyDescription.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEmptyDescription.Location = new Point(108, 105);
            lblEmptyDescription.Name = "lblEmptyDescription";
            lblEmptyDescription.Size = new Size(294, 20);
            lblEmptyDescription.TabIndex = 3;
            lblEmptyDescription.Text = "Klik på \"Opret tilbud\" for at komme i gang.";
            // 
            // lblEmptyTitle
            // 
            lblEmptyTitle.AutoSize = true;
            lblEmptyTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold);
            lblEmptyTitle.Location = new Point(18, 76);
            lblEmptyTitle.Name = "lblEmptyTitle";
            lblEmptyTitle.Size = new Size(439, 30);
            lblEmptyTitle.TabIndex = 2;
            lblEmptyTitle.Text = "Du har ikke oprettet nogen tilbud endnu.";
            lblEmptyTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnCreateNewOffer
            // 
            btnCreateNewOffer.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCreateNewOffer.BackColor = Color.FromArgb(1, 90, 62);
            btnCreateNewOffer.FlatAppearance.BorderColor = Color.Black;
            btnCreateNewOffer.FlatAppearance.BorderSize = 2;
            btnCreateNewOffer.FlatStyle = FlatStyle.Flat;
            btnCreateNewOffer.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCreateNewOffer.ForeColor = Color.White;
            btnCreateNewOffer.Location = new Point(197, 149);
            btnCreateNewOffer.Margin = new Padding(3, 2, 3, 2);
            btnCreateNewOffer.Name = "btnCreateNewOffer";
            btnCreateNewOffer.Size = new Size(132, 45);
            btnCreateNewOffer.TabIndex = 2;
            btnCreateNewOffer.TabStop = false;
            btnCreateNewOffer.Text = "Opret tilbud";
            btnCreateNewOffer.UseVisualStyleBackColor = false;
            // 
            // MyOffersForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(816, 527);
            Controls.Add(pnlHeader);
            Controls.Add(flpOffers);
            Controls.Add(pnlEmptyState);
            Margin = new Padding(3, 2, 3, 2);
            Name = "MyOffersForm";
            Text = "MyOffersForm";
            flpOffers.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlEmptyState.ResumeLayout(false);
            pnlEmptyState.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel flpOffers;
        private Label lblPageTitle;
        private Panel pnlHeader;
        private OfferCard offerCard1;
        private OfferCard offerCard2;
        private OfferCard offerCard3;
        private Panel pnlEmptyState;
        private Label lblEmptyDescription;
        private Label lblEmptyTitle;
        private Button btnCreateNewOffer;
    }
}