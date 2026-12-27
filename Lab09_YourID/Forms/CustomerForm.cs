using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace ShopEase
{
    public partial class CustomerForm : Form
    {

        public CustomerForm()
        {
            InitializeComponent();
        }

        internal CustomerForm(Customer user) : this()
        {
            lblWelcome.Text = "Welcome, " + user.FullName;
            lblDetails.Text = "Customer account   /   " + user.Username + "   /   Active";
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
