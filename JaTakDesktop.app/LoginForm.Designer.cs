namespace JaTakDesktop.app
{
    partial class LoginForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlLogin = new Panel();
            textPassword = new TextBox();
            lblTestCredentials = new Label();
            btnLogin = new Button();
            lblPassword = new Label();
            textEmail = new TextBox();
            lblEmail = new Label();
            lblDescription = new Label();
            lblTitle = new Label();
            pnlLogin.SuspendLayout();
            SuspendLayout();
            // 
            // pnlLogin
            // 
            pnlLogin.Anchor = AnchorStyles.None;
            pnlLogin.BackColor = Color.White;
            pnlLogin.BorderStyle = BorderStyle.FixedSingle;
            pnlLogin.Controls.Add(textPassword);
            pnlLogin.Controls.Add(lblTestCredentials);
            pnlLogin.Controls.Add(btnLogin);
            pnlLogin.Controls.Add(lblPassword);
            pnlLogin.Controls.Add(textEmail);
            pnlLogin.Controls.Add(lblEmail);
            pnlLogin.Controls.Add(lblDescription);
            pnlLogin.Controls.Add(lblTitle);
            pnlLogin.Location = new Point(321, 121);
            pnlLogin.Name = "pnlLogin";
            pnlLogin.Size = new Size(620, 560);
            pnlLogin.TabIndex = 0;
            // 
            // textPassword
            // 
            textPassword.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textPassword.Location = new Point(79, 321);
            textPassword.Name = "textPassword";
            textPassword.Size = new Size(460, 34);
            textPassword.TabIndex = 8;
            textPassword.UseSystemPasswordChar = true;
            // 
            // lblTestCredentials
            // 
            lblTestCredentials.AutoSize = true;
            lblTestCredentials.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTestCredentials.ForeColor = Color.Gray;
            lblTestCredentials.Location = new Point(154, 477);
            lblTestCredentials.Name = "lblTestCredentials";
            lblTestCredentials.Size = new Size(331, 23);
            lblTestCredentials.TabIndex = 7;
            lblTestCredentials.Text = "(tjekkes mod foruddefinerede testbrugere)";
            lblTestCredentials.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(1, 90, 62);
            btnLogin.FlatAppearance.BorderColor = Color.Black;
            btnLogin.FlatAppearance.BorderSize = 2;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(208, 393);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(220, 60);
            btnLogin.TabIndex = 6;
            btnLogin.Text = "Log ind";
            btnLogin.UseVisualStyleBackColor = false;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPassword.Location = new Point(79, 295);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(121, 23);
            lblPassword.TabIndex = 4;
            lblPassword.Text = "Adgangskode";
            // 
            // textEmail
            // 
            textEmail.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textEmail.Location = new Point(79, 236);
            textEmail.Name = "textEmail";
            textEmail.Size = new Size(460, 34);
            textEmail.TabIndex = 3;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmail.Location = new Point(79, 210);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(61, 23);
            lblEmail.TabIndex = 2;
            lblEmail.Text = "E-mail";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDescription.ForeColor = Color.Gray;
            lblDescription.Location = new Point(106, 162);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(407, 23);
            lblDescription.TabIndex = 1;
            lblDescription.Text = "Log ind som butiksejer for at styre dine Ja Tak-tilbud";
            lblDescription.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(210, 78);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(198, 66);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Log ind";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1262, 803);
            Controls.Add(pnlLogin);
            MinimumSize = new Size(1000, 700);
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "JaTak Butik";
            pnlLogin.ResumeLayout(false);
            pnlLogin.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlLogin;
        private Label lblTitle;
        private Label lblDescription;
        private Label lblPassword;
        private TextBox textEmail;
        private Label lblEmail;
        private Button btnLogin;
        private Label lblTestCredentials;
        private TextBox textPassword;
    }
}
