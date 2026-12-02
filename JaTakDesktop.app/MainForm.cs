using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace JaTak.DesktopApp
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();

            lblShopName.Text = "Købmanden Nord";
        }

        private void pnlContent_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblLoggedInAs_Click(object sender, EventArgs e)
        {

        }
    }
}
