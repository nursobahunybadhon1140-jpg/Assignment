using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace ShopEase
{
    public partial class LoginForm : Form
    {
        private readonly UserRepository repo = new UserRepository();
        private int failures;

        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (failures >= 3) return;
            if (txtUsername.Text.Trim() == "" || txtPassword.Text.Length == 0)
            {
                lblMessage.Text = "Enter your username and password.";
                return;
            }
            try
            {
                string error;
                User user = repo.Login(txtUsername.Text.Trim(), txtPassword.Text, out error);
                txtPassword.Clear();
                if (user == null)
                {
                    failures++;
                    lblMessage.Text = error + "  Attempt " + failures + " of 3.";
                    if (failures >= 3)
                    {
                        btnLogin.Enabled = false;
                        lblMessage.Text += " Restart the app to try again.";
                    }
                    txtPassword.Focus();
                    return;
                }
                failures = 0;
                Session.CurrentUser = user;
                Hide();
                try
                {
                    using (Form dashboard = user.CreateDashboard()) dashboard.ShowDialog();
                }
                finally
                {
                    Session.CurrentUser = null;
                    txtUsername.Clear();
                    txtPassword.Clear();
                    lblMessage.Text = "";
                    Show();
                    txtUsername.Focus();
                }
            }
            catch (SqlException ex) { DatabaseError(ex); }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            using (var form = new RegisterForm())
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    txtUsername.Text = form.RegisteredUsername;
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
        }

        private void btnCompare_Click(object sender, EventArgs e)
        {
            // Fixed classroom case. No editable SQL, real session or unsafe query.
            try
            {
                string error;
                User result = repo.Login("Lab'Name", "invalid-demo-value", out error);
                MessageBox.Show(this,
                    "Unsafe design (illustration only)\nMixing input with SQL can alter the login condition. " +
                    "The manual illustrates a false acceptance in Figure 9.7.\n\n" +
                    "Live parameterized query\nThe sample username Lab'Name is one literal value.\nResult: " +
                    (result == null ? error : "Matched a record. No session opened."),
                    "Lab 09 | SQL parameters");
            }
            catch (SqlException ex) { DatabaseError(ex); }
        }

        private void DatabaseError(SqlException ex)
        {
            MessageBox.Show(this, "Check App.config and Database/Setup.sql. SQL error " + ex.Number,
                "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
