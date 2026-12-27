using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace ShopEase
{
    public partial class RegisterForm : Form
    {
        private readonly UserRepository repo = new UserRepository();
        public string RegisteredUsername { get; private set; }

        public RegisterForm()
        {
            InitializeComponent();
            this.cmbRole.SelectedIndex = 0;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void cmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtShop.Enabled = txtLocation.Enabled = cmbRole.Text == "ShopOwner";
            errors.Clear();
        }

        bool Check(Control field, bool valid, string reason)
        {
            if (!valid) errors.SetError(field, reason);
            return valid;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            errors.Clear();
            bool owner = cmbRole.Text == "ShopOwner";
            string login = txtUsername.Text.Trim();
            string mail = txtEmail.Text.Trim();
            string number = txtPhone.Text.Trim();
            bool ok = Check(txtFullName, txtFullName.Text.Trim().Length >= 2, "Enter your full name.");
            ok &= Check(txtUsername, Regex.IsMatch(login, @"^[a-zA-Z0-9_.]{3,50}$"),
                "Use 3 to 50 letters, numbers, dots or underscores.");
            ok &= Check(txtEmail, Regex.IsMatch(mail, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"), "Enter a valid email.");
            ok &= Check(txtPhone, number == "" || Regex.IsMatch(number, @"^\+?[0-9]{7,15}$"),
                "Use 7 to 15 digits, optionally starting with +.");
            ok &= Check(txtPassword, txtPassword.Text.Trim().Length >= 4, "At least four characters.");
            ok &= Check(txtConfirm, txtConfirm.Text == txtPassword.Text, "Passwords must match.");
            if (owner)
            {
                ok &= Check(txtShop, txtShop.Text.Trim() != "", "Enter a shop name.");
                ok &= Check(txtLocation, txtLocation.Text.Trim() != "", "Enter the shop location.");
            }
            if (!ok) return;
            try
            {
                var counts = repo.Duplicates(login, mail);
                ok &= Check(txtUsername, (int)counts["UsernameCount"] == 0, "Username already taken.");
                ok &= Check(txtEmail, (int)counts["EmailCount"] == 0, "Email already registered.");
                if (!ok) return;
                repo.Register(txtFullName.Text.Trim(), login, mail, number, txtPassword.Text, owner,
                    txtShop.Text.Trim(), txtLocation.Text.Trim());
                RegisteredUsername = login;
                MessageBox.Show(this, owner ? "Account pending Super Admin approval." :
                    "Account active. You can log in now.", "Registration complete");
                DialogResult = DialogResult.OK;
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                    MessageBox.Show(this, "Username or email already registered.");
                else DatabaseError(ex);
            }
        }

        private void DatabaseError(SqlException ex)
        {
            MessageBox.Show(this, "Check App.config and Database/Setup.sql. SQL error " + ex.Number,
                "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
