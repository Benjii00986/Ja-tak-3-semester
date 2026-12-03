namespace JaTak.DesktopApp
{
    partial class MainForm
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
            pnlSidebar = new Panel();
            lblShopName = new Label();
            lblLoggedInAs = new Label();
            lblMenu = new Label();
            btnMyOffers = new Button();
            btnLogout = new Button();
            pnlContent = new Panel();
            pnlHeader = new Panel();
            btnCreateOffer = new Button();
            lblPageTitle = new Label();
            flpOffers = new FlowLayoutPanel();
            offerCard1 = new OfferCard();
            offerCard2 = new OfferCard();
            offerCard3 = new OfferCard();
            pnlEmptyState = new Panel();
            btnCreateNewOffer = new Button();
            lblEmptyTitle = new Label();
            lblEmptyDescription = new Label();
            sqlCommandBuilder1 = new Microsoft.Data.SqlClient.SqlCommandBuilder();
            pnlSidebar.SuspendLayout();
            pnlContent.SuspendLayout();
            pnlHeader.SuspendLayout();
            flpOffers.SuspendLayout();
            pnlEmptyState.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BorderStyle = BorderStyle.FixedSingle;
            pnlSidebar.Controls.Add(lblShopName);
            pnlSidebar.Controls.Add(lblLoggedInAs);
            pnlSidebar.Controls.Add(lblMenu);
            pnlSidebar.Controls.Add(btnMyOffers);
            pnlSidebar.Controls.Add(btnLogout);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(250, 703);
            pnlSidebar.TabIndex = 0;
            // 
            // lblShopName
            // 
            lblShopName.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblShopName.AutoSize = true;
            lblShopName.BackColor = Color.White;
            lblShopName.ForeColor = Color.Gray;
            lblShopName.Location = new Point(25, 588);
            lblShopName.Name = "lblShopName";
            lblShopName.Size = new Size(0, 23);
            lblShopName.TabIndex = 3;
            // 
            // lblLoggedInAs
            // 
            lblLoggedInAs.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblLoggedInAs.AutoSize = true;
            lblLoggedInAs.BackColor = Color.White;
            lblLoggedInAs.ForeColor = Color.Gray;
            lblLoggedInAs.Location = new Point(25, 541);
            lblLoggedInAs.Name = "lblLoggedInAs";
            lblLoggedInAs.Size = new Size(133, 23);
            lblLoggedInAs.TabIndex = 2;
            lblLoggedInAs.Text = "Logget ind som:";
            // 
            // lblMenu
            // 
            lblMenu.Anchor = AnchorStyles.Top;
            lblMenu.AutoSize = true;
            lblMenu.BackColor = Color.White;
            lblMenu.ForeColor = Color.Gray;
            lblMenu.Location = new Point(97, 27);
            lblMenu.Name = "lblMenu";
            lblMenu.Size = new Size(54, 23);
            lblMenu.TabIndex = 0;
            lblMenu.Text = "Menu";
            // 
            // btnMyOffers
            // 
            btnMyOffers.AutoSize = true;
            btnMyOffers.BackColor = Color.FromArgb(1, 90, 62);
            btnMyOffers.FlatAppearance.BorderColor = Color.Black;
            btnMyOffers.FlatAppearance.BorderSize = 2;
            btnMyOffers.FlatStyle = FlatStyle.Flat;
            btnMyOffers.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMyOffers.ForeColor = Color.White;
            btnMyOffers.Location = new Point(25, 62);
            btnMyOffers.Name = "btnMyOffers";
            btnMyOffers.Size = new Size(199, 46);
            btnMyOffers.TabIndex = 2;
            btnMyOffers.TabStop = false;
            btnMyOffers.Text = "Mine tilbud";
            btnMyOffers.UseVisualStyleBackColor = false;
            btnMyOffers.Click += btnMyOffers_Click;
            // 
            // btnLogout
            // 
            btnLogout.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnLogout.FlatAppearance.BorderColor = Color.Black;
            btnLogout.FlatAppearance.BorderSize = 2;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Location = new Point(25, 634);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(199, 46);
            btnLogout.TabIndex = 1;
            btnLogout.TabStop = false;
            btnLogout.Text = "Log ud";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // pnlContent
            // 
            pnlContent.Controls.Add(pnlHeader);
            pnlContent.Controls.Add(flpOffers);
            pnlContent.Controls.Add(pnlEmptyState);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(250, 0);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(932, 703);
            pnlContent.TabIndex = 1;
            // 
            // pnlHeader
            // 
            pnlHeader.Controls.Add(btnCreateOffer);
            pnlHeader.Controls.Add(lblPageTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(932, 80);
            pnlHeader.TabIndex = 0;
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
            btnCreateOffer.Location = new Point(772, 9);
            btnCreateOffer.Name = "btnCreateOffer";
            btnCreateOffer.Size = new Size(151, 60);
            btnCreateOffer.TabIndex = 1;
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
            flpOffers.TabIndex = 2;
            flpOffers.Visible = false;
            // 
            // offerCard1
            // 
            offerCard1.Location = new Point(20, 20);
            offerCard1.Margin = new Padding(10);
            offerCard1.Name = "offerCard1";
            offerCard1.Size = new Size(260, 300);
            offerCard1.TabIndex = 0;
            offerCard1.Load += offerCard1_Load;
            // 
            // offerCard2
            // 
            offerCard2.Location = new Point(300, 20);
            offerCard2.Margin = new Padding(10);
            offerCard2.Name = "offerCard2";
            offerCard2.Size = new Size(260, 300);
            offerCard2.TabIndex = 1;
            // 
            // offerCard3
            // 
            offerCard3.Location = new Point(580, 20);
            offerCard3.Margin = new Padding(10);
            offerCard3.Name = "offerCard3";
            offerCard3.Size = new Size(260, 300);
            offerCard3.TabIndex = 2;
            // 
            // pnlEmptyState
            // 
            pnlEmptyState.Controls.Add(btnCreateNewOffer);
            pnlEmptyState.Controls.Add(lblEmptyTitle);
            pnlEmptyState.Controls.Add(lblEmptyDescription);
            pnlEmptyState.Location = new Point(140, 231);
            pnlEmptyState.Name = "pnlEmptyState";
            pnlEmptyState.Size = new Size(652, 241);
            pnlEmptyState.TabIndex = 3;
            pnlEmptyState.Visible = false;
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
            btnCreateNewOffer.Location = new Point(251, 139);
            btnCreateNewOffer.Name = "btnCreateNewOffer";
            btnCreateNewOffer.Size = new Size(151, 60);
            btnCreateNewOffer.TabIndex = 9;
            btnCreateNewOffer.Text = "Opret tilbud";
            btnCreateNewOffer.UseVisualStyleBackColor = false;
            // 
            // lblEmptyTitle
            // 
            lblEmptyTitle.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblEmptyTitle.AutoSize = true;
            lblEmptyTitle.BackColor = Color.White;
            lblEmptyTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmptyTitle.ForeColor = Color.Black;
            lblEmptyTitle.Location = new Point(26, 42);
            lblEmptyTitle.Name = "lblEmptyTitle";
            lblEmptyTitle.Size = new Size(600, 41);
            lblEmptyTitle.TabIndex = 10;
            lblEmptyTitle.Text = "\tDu har ikke oprettet nogen tilbud endnu.";
            // 
            // lblEmptyDescription
            // 
            lblEmptyDescription.AutoSize = true;
            lblEmptyDescription.Font = new Font("Segoe UI", 12F);
            lblEmptyDescription.ForeColor = Color.Gray;
            lblEmptyDescription.Location = new Point(127, 92);
            lblEmptyDescription.Name = "lblEmptyDescription";
            lblEmptyDescription.Size = new Size(387, 28);
            lblEmptyDescription.TabIndex = 11;
            lblEmptyDescription.Text = "Klik på \"Opret tilbud\" for at komme i gang.";
            lblEmptyDescription.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1182, 703);
            Controls.Add(pnlContent);
            Controls.Add(pnlSidebar);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(900, 600);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "JaTak Butik";
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
            pnlContent.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            flpOffers.ResumeLayout(false);
            pnlEmptyState.ResumeLayout(false);
            pnlEmptyState.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSidebar;
        private Panel pnlContent;
        private Label lblMenu;
        private Button btnLogout;
        private Label lblShopName;
        private Label lblLoggedInAs;
        private FlowLayoutPanel flpOffers;
        private Button btnCreateOffer;
        private Label lblPageTitle;
        private Panel pnlHeader;
        private OfferCard offerCard1;
        private OfferCard offerCard2;
        private OfferCard offerCard3;
        private Button btnMyOffers;
        private Microsoft.Data.SqlClient.SqlCommandBuilder sqlCommandBuilder1;
        private Panel pnlEmptyState;
        private Button btnCreateNewOffer;
        private Label lblEmptyTitle;
        private Label lblEmptyDescription;
    }
}