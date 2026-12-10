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
            btnCreateOffer = new Button();
            lblShopName = new Label();
            lblLoggedInAs = new Label();
            lblMenu = new Label();
            btnMyOffers = new Button();
            btnLogout = new Button();
            pnlContent = new Panel();
            sqlCommandBuilder1 = new Microsoft.Data.SqlClient.SqlCommandBuilder();
            pnlSidebar.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BorderStyle = BorderStyle.FixedSingle;
            pnlSidebar.Controls.Add(btnCreateOffer);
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
            // btnCreateOffer
            // 
            btnCreateOffer.AutoSize = true;
            btnCreateOffer.BackColor = Color.FromArgb(1, 90, 62);
            btnCreateOffer.FlatAppearance.BorderColor = Color.Black;
            btnCreateOffer.FlatAppearance.BorderSize = 2;
            btnCreateOffer.FlatStyle = FlatStyle.Flat;
            btnCreateOffer.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCreateOffer.ForeColor = Color.White;
            btnCreateOffer.Location = new Point(25, 147);
            btnCreateOffer.Name = "btnCreateOffer";
            btnCreateOffer.Size = new Size(199, 46);
            btnCreateOffer.TabIndex = 4;
            btnCreateOffer.TabStop = false;
            btnCreateOffer.Text = "Opret tilbud";
            btnCreateOffer.UseVisualStyleBackColor = false;
            btnCreateOffer.Click += btnCreateOffer_Click;
            // 
            // lblShopName
            // 
            lblShopName.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblShopName.AutoSize = true;
            lblShopName.BackColor = Color.White;
            lblShopName.ForeColor = Color.Gray;
            lblShopName.Location = new Point(25, 588);
            lblShopName.Name = "lblShopName";
            lblShopName.Size = new Size(0, 19);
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
            lblLoggedInAs.Size = new Size(108, 19);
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
            lblMenu.Size = new Size(45, 19);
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
            btnMyOffers.Location = new Point(25, 70);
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
            btnLogout.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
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
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(250, 0);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(932, 703);
            pnlContent.TabIndex = 1;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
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
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSidebar;
        private Panel pnlContent;
        private Label lblMenu;
        private Button btnLogout;
        private Label lblShopName;
        private Label lblLoggedInAs;
        private Button btnMyOffers;
        private Microsoft.Data.SqlClient.SqlCommandBuilder sqlCommandBuilder1;
        private Panel pnlEmptyState;
        private Button btnCreateNewOffer;
        private Label lblEmptyTitle;
        private Label lblEmptyDescription;
        private Button btnCreateOffer;
    }
}