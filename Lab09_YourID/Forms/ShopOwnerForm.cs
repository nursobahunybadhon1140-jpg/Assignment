using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace ShopEase
{
    public partial class ShopOwnerForm : Form
    {

        public ShopOwnerForm()
        {
            InitializeComponent();
        }

        internal ShopOwnerForm(ShopOwner user) : this()
        {
            lblWelcome.Text = "Welcome, " + user.FullName;
            lblDetails.Text = "Shop   /   " + user.ShopName;
            lblLocation.Text = "Location   /   " + user.Location;
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
