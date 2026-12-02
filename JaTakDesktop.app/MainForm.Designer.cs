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
            btnLogout = new Button();
            lblMenu = new Label();
            pnlContent = new Panel();
            pnlSidebar.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BorderStyle = BorderStyle.FixedSingle;
            pnlSidebar.Controls.Add(lblShopName);
            pnlSidebar.Controls.Add(lblLoggedInAs);
            pnlSidebar.Controls.Add(btnLogout);
            pnlSidebar.Controls.Add(lblMenu);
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
            lblShopName.Location = new Point(25, 570);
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
            lblLoggedInAs.Location = new Point(25, 525);
            lblLoggedInAs.Name = "lblLoggedInAs";
            lblLoggedInAs.Size = new Size(133, 23);
            lblLoggedInAs.TabIndex = 2;
            lblLoggedInAs.Text = "Logget ind som:";
            lblLoggedInAs.Click += lblLoggedInAs_Click;
            // 
            // btnLogout
            // 
            btnLogout.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnLogout.FlatAppearance.BorderColor = Color.Black;
            btnLogout.FlatAppearance.BorderSize = 2;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Location = new Point(25, 622);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(199, 46);
            btnLogout.TabIndex = 1;
            btnLogout.TabStop = false;
            btnLogout.Text = "Log ud";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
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
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSidebar;
        private Panel pnlContent;
        private Label lblMenu;
        private Button btnLogout;
        private Label lblShopName;
        private Label lblLoggedInAs;
    }
}