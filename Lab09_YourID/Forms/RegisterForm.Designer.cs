namespace ShopEase
{
    partial class RegisterForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblHeader = new System.Windows.Forms.Label();
            this.lblFullName = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblConfirm = new System.Windows.Forms.Label();
            this.txtConfirm = new System.Windows.Forms.TextBox();
            this.lblRole = new System.Windows.Forms.Label();
            this.cmbRole = new System.Windows.Forms.ComboBox();
            this.lblShop = new System.Windows.Forms.Label();
            this.txtShop = new System.Windows.Forms.TextBox();
            this.lblLocation = new System.Windows.Forms.Label();
            this.txtLocation = new System.Windows.Forms.TextBox();
            this.btnRegister = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.errors = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.errors)).BeginInit();
            this.SuspendLayout();
            // lblHeader
            this.lblHeader.Location = new System.Drawing.Point(0, 0);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(525, 65);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Text = "   ShopEase     /     Create account";
            this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblHeader.UseMnemonic = false;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblHeader.BackColor = System.Drawing.Color.FromArgb(23, 48, 72);
            this.lblHeader.ForeColor = System.Drawing.Color.White;
            // lblFullName
            this.lblFullName.Location = new System.Drawing.Point(25, 82);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new System.Drawing.Size(150, 30);
            this.lblFullName.TabIndex = 1;
            this.lblFullName.Text = "Full name";
            this.lblFullName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblFullName.UseMnemonic = false;
            // txtFullName
            this.txtFullName.Location = new System.Drawing.Point(175, 85);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Size = new System.Drawing.Size(306, 26);
            this.txtFullName.TabIndex = 2;
            this.txtFullName.MaxLength = 100;
            this.txtFullName.UseSystemPasswordChar = false;
            // lblUsername
            this.lblUsername.Location = new System.Drawing.Point(25, 125);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(150, 30);
            this.lblUsername.TabIndex = 3;
            this.lblUsername.Text = "Username";
            this.lblUsername.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblUsername.UseMnemonic = false;
            // txtUsername
            this.txtUsername.Location = new System.Drawing.Point(175, 128);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(306, 26);
            this.txtUsername.TabIndex = 4;
            this.txtUsername.MaxLength = 50;
            this.txtUsername.UseSystemPasswordChar = false;
            // lblEmail
            this.lblEmail.Location = new System.Drawing.Point(25, 168);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(150, 30);
            this.lblEmail.TabIndex = 5;
            this.lblEmail.Text = "Email";
            this.lblEmail.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblEmail.UseMnemonic = false;
            // txtEmail
            this.txtEmail.Location = new System.Drawing.Point(175, 171);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(306, 26);
            this.txtEmail.TabIndex = 6;
            this.txtEmail.MaxLength = 100;
            this.txtEmail.UseSystemPasswordChar = false;
            // lblPhone
            this.lblPhone.Location = new System.Drawing.Point(25, 211);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(150, 30);
            this.lblPhone.TabIndex = 7;
            this.lblPhone.Text = "Phone (optional)";
            this.lblPhone.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblPhone.UseMnemonic = false;
            // txtPhone
            this.txtPhone.Location = new System.Drawing.Point(175, 214);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(306, 26);
            this.txtPhone.TabIndex = 8;
            this.txtPhone.MaxLength = 20;
            this.txtPhone.UseSystemPasswordChar = false;
            // lblPassword
            this.lblPassword.Location = new System.Drawing.Point(25, 254);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(150, 30);
            this.lblPassword.TabIndex = 9;
            this.lblPassword.Text = "Password";
            this.lblPassword.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblPassword.UseMnemonic = false;
            // txtPassword
            this.txtPassword.Location = new System.Drawing.Point(175, 257);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(306, 26);
            this.txtPassword.TabIndex = 10;
            this.txtPassword.MaxLength = 128;
            this.txtPassword.UseSystemPasswordChar = true;
            // lblConfirm
            this.lblConfirm.Location = new System.Drawing.Point(25, 297);
            this.lblConfirm.Name = "lblConfirm";
            this.lblConfirm.Size = new System.Drawing.Size(150, 30);
            this.lblConfirm.TabIndex = 11;
            this.lblConfirm.Text = "Confirm password";
            this.lblConfirm.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblConfirm.UseMnemonic = false;
            // txtConfirm
            this.txtConfirm.Location = new System.Drawing.Point(175, 300);
            this.txtConfirm.Name = "txtConfirm";
            this.txtConfirm.Size = new System.Drawing.Size(306, 26);
            this.txtConfirm.TabIndex = 12;
            this.txtConfirm.MaxLength = 128;
            this.txtConfirm.UseSystemPasswordChar = true;
            // lblRole
            this.lblRole.Location = new System.Drawing.Point(25, 340);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(150, 30);
            this.lblRole.TabIndex = 13;
            this.lblRole.Text = "Account type";
            this.lblRole.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblRole.UseMnemonic = false;
            // cmbRole
            this.cmbRole.Location = new System.Drawing.Point(175, 343);
            this.cmbRole.Name = "cmbRole";
            this.cmbRole.Size = new System.Drawing.Size(306, 28);
            this.cmbRole.TabIndex = 14;
            this.cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRole.Items.AddRange(new object[] { "Customer", "ShopOwner" });
            this.cmbRole.SelectedIndexChanged += new System.EventHandler(this.cmbRole_SelectedIndexChanged);
            // lblShop
            this.lblShop.Location = new System.Drawing.Point(25, 383);
            this.lblShop.Name = "lblShop";
            this.lblShop.Size = new System.Drawing.Size(150, 30);
            this.lblShop.TabIndex = 15;
            this.lblShop.Text = "Shop name";
            this.lblShop.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblShop.UseMnemonic = false;
            // txtShop
            this.txtShop.Location = new System.Drawing.Point(175, 386);
            this.txtShop.Name = "txtShop";
            this.txtShop.Size = new System.Drawing.Size(306, 26);
            this.txtShop.TabIndex = 16;
            this.txtShop.MaxLength = 100;
            this.txtShop.UseSystemPasswordChar = false;
            this.txtShop.Enabled = false;
            // lblLocation
            this.lblLocation.Location = new System.Drawing.Point(25, 426);
            this.lblLocation.Name = "lblLocation";
            this.lblLocation.Size = new System.Drawing.Size(150, 30);
            this.lblLocation.TabIndex = 17;
            this.lblLocation.Text = "Location";
            this.lblLocation.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblLocation.UseMnemonic = false;
            // txtLocation
            this.txtLocation.Location = new System.Drawing.Point(175, 429);
            this.txtLocation.Name = "txtLocation";
            this.txtLocation.Size = new System.Drawing.Size(306, 26);
            this.txtLocation.TabIndex = 18;
            this.txtLocation.MaxLength = 100;
            this.txtLocation.UseSystemPasswordChar = false;
            this.txtLocation.Enabled = false;
            // btnRegister
            this.btnRegister.Location = new System.Drawing.Point(175, 483);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(306, 40);
            this.btnRegister.TabIndex = 19;
            this.btnRegister.Text = "Register";
            this.btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegister.FlatAppearance.BorderSize = 0;
            this.btnRegister.BackColor = System.Drawing.Color.Teal;
            this.btnRegister.ForeColor = System.Drawing.Color.White;
            this.btnRegister.UseVisualStyleBackColor = false;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            // btnCancel
            this.btnCancel.Location = new System.Drawing.Point(25, 483);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(130, 40);
            this.btnCancel.TabIndex = 20;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(219, 230, 239);
            this.btnCancel.ForeColor = System.Drawing.Color.MidnightBlue;
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            this.errors.ContainerControl = this;
            this.errors.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.ClientSize = new System.Drawing.Size(525, 550);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ForeColor = System.Drawing.Color.FromArgb(23, 48, 72);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "RegisterForm";
            this.Text = "ShopEase | Create account";
            this.AcceptButton = this.btnRegister;
            this.CancelButton = this.btnCancel;
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnRegister);
            this.Controls.Add(this.txtLocation);
            this.Controls.Add(this.lblLocation);
            this.Controls.Add(this.txtShop);
            this.Controls.Add(this.lblShop);
            this.Controls.Add(this.cmbRole);
            this.Controls.Add(this.lblRole);
            this.Controls.Add(this.txtConfirm);
            this.Controls.Add(this.lblConfirm);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtPhone);
            this.Controls.Add(this.lblPhone);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.lblUsername);
            this.Controls.Add(this.txtFullName);
            this.Controls.Add(this.lblFullName);
            this.Controls.Add(this.lblHeader);
            ((System.ComponentModel.ISupportInitialize)(this.errors)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion

        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblConfirm;
        private System.Windows.Forms.TextBox txtConfirm;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.ComboBox cmbRole;
        private System.Windows.Forms.Label lblShop;
        private System.Windows.Forms.TextBox txtShop;
        private System.Windows.Forms.Label lblLocation;
        private System.Windows.Forms.TextBox txtLocation;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.ErrorProvider errors;
    }
}
