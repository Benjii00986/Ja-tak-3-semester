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
            btnCreateOffer = new Button();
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
            flpOffers.AutoScroll = true;
            flpOffers.BackColor = Color.White;
            flpOffers.Controls.Add(offerCard1);
            flpOffers.Controls.Add(offerCard2);
            flpOffers.Controls.Add(offerCard3);
            flpOffers.Location = new Point(10, 90);
            flpOffers.Name = "flpOffers";
            flpOffers.Padding = new Padding(10);
            flpOffers.Size = new Size(922, 610);
            flpOffers.TabIndex = 3;
            // 
            // offerCard1
            // 
            offerCard1.Location = new Point(20, 20);
            offerCard1.Margin = new Padding(10);
            offerCard1.Name = "offerCard1";
            offerCard1.Size = new Size(260, 300);
            offerCard1.TabIndex = 1;
            // 
            // offerCard2
            // 
            offerCard2.Location = new Point(300, 20);
            offerCard2.Margin = new Padding(10);
            offerCard2.Name = "offerCard2";
            offerCard2.Size = new Size(260, 300);
            offerCard2.TabIndex = 2;
            // 
            // offerCard3
            // 
            offerCard3.Location = new Point(580, 20);
            offerCard3.Margin = new Padding(10);
            offerCard3.Name = "offerCard3";
            offerCard3.Size = new Size(260, 300);
            offerCard3.TabIndex = 3;
            // 
            // btnCreateOffer
            // 
            btnCreateOffer.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCreateOffer.BackColor = Color.FromArgb(1, 90, 62);
            btnCreateOffer.FlatAppearance.BorderColor = Color.Black;
            btnCreateOffer.FlatAppearance.BorderSize = 2;
            btnCreateOffer.FlatStyle = FlatStyle.Flat;
            btnCreateOffer.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCreateOffer.ForeColor = Color.White;
            btnCreateOffer.Location = new Point(769, 12);
            btnCreateOffer.Name = "btnCreateOffer";
            btnCreateOffer.Size = new Size(151, 60);
            btnCreateOffer.TabIndex = 1;
            btnCreateOffer.TabStop = false;
            btnCreateOffer.Text = "Opret tilbud";
            btnCreateOffer.UseVisualStyleBackColor = false;
            btnCreateOffer.Click += btnCreateOffer_Click;
            // 
            // lblPageTitle
            // 
            lblPageTitle.AutoSize = true;
            lblPageTitle.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPageTitle.Location = new Point(3, 12);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Size = new Size(224, 50);
            lblPageTitle.TabIndex = 0;
            lblPageTitle.Text = "\tMine tilbud";
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(btnCreateOffer);
            pnlHeader.Controls.Add(lblPageTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(932, 80);
            pnlHeader.TabIndex = 4;
            // 
            // pnlEmptyState
            // 
            pnlEmptyState.Controls.Add(lblEmptyDescription);
            pnlEmptyState.Controls.Add(lblEmptyTitle);
            pnlEmptyState.Controls.Add(btnCreateNewOffer);
            pnlEmptyState.Location = new Point(166, 201);
            pnlEmptyState.Name = "pnlEmptyState";
            pnlEmptyState.Size = new Size(600, 300);
            pnlEmptyState.TabIndex = 4;
            pnlEmptyState.Visible = false;
            // 
            // lblEmptyDescription
            // 
            lblEmptyDescription.AutoSize = true;
            lblEmptyDescription.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEmptyDescription.Location = new Point(124, 140);
            lblEmptyDescription.Name = "lblEmptyDescription";
            lblEmptyDescription.Size = new Size(353, 25);
            lblEmptyDescription.TabIndex = 3;
            lblEmptyDescription.Text = "Klik på \"Opret tilbud\" for at komme i gang.";
            // 
            // lblEmptyTitle
            // 
            lblEmptyTitle.AutoSize = true;
            lblEmptyTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold);
            lblEmptyTitle.Location = new Point(20, 102);
            lblEmptyTitle.Name = "lblEmptyTitle";
            lblEmptyTitle.Size = new Size(561, 38);
            lblEmptyTitle.TabIndex = 2;
            lblEmptyTitle.Text = "Du har ikke oprettet nogen tilbud endnu.";
            lblEmptyTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblEmptyTitle.Click += label1_Click;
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
            btnCreateNewOffer.Location = new Point(225, 199);
            btnCreateNewOffer.Name = "btnCreateNewOffer";
            btnCreateNewOffer.Size = new Size(151, 60);
            btnCreateNewOffer.TabIndex = 2;
            btnCreateNewOffer.TabStop = false;
            btnCreateNewOffer.Text = "Opret tilbud";
            btnCreateNewOffer.UseVisualStyleBackColor = false;
            // 
            // MyOffersForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(932, 703);
            Controls.Add(pnlHeader);
            Controls.Add(flpOffers);
            Controls.Add(pnlEmptyState);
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
        private Button btnCreateOffer;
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