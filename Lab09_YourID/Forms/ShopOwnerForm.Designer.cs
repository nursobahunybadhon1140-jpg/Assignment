namespace ShopEase
{
    partial class ShopOwnerForm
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
            this.lblHeader = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblDetails = new System.Windows.Forms.Label();
            this.lblLocation = new System.Windows.Forms.Label();
            this.btnLogout = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // lblHeader
            this.lblHeader.Location = new System.Drawing.Point(0, 0);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(510, 65);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Text = "   ShopEase     /     Shop owner dashboard";
            this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblHeader.UseMnemonic = false;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblHeader.BackColor = System.Drawing.Color.FromArgb(23, 48, 72);
            this.lblHeader.ForeColor = System.Drawing.Color.White;
            // lblWelcome
            this.lblWelcome.Location = new System.Drawing.Point(30, 80);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(450, 45);
            this.lblWelcome.TabIndex = 1;
            this.lblWelcome.Text = "Welcome, ";
            this.lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblWelcome.UseMnemonic = false;
            // lblDetails
            this.lblDetails.Location = new System.Drawing.Point(30, 130);
            this.lblDetails.Name = "lblDetails";
            this.lblDetails.Size = new System.Drawing.Size(450, 45);
            this.lblDetails.TabIndex = 2;
            this.lblDetails.Text = "Shop";
            this.lblDetails.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDetails.UseMnemonic = false;
            // lblLocation
            this.lblLocation.Location = new System.Drawing.Point(30, 180);
            this.lblLocation.Name = "lblLocation";
            this.lblLocation.Size = new System.Drawing.Size(450, 45);
            this.lblLocation.TabIndex = 3;
            this.lblLocation.Text = "Location";
            this.lblLocation.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblLocation.UseMnemonic = false;
            // btnLogout
            this.btnLogout.Location = new System.Drawing.Point(30, 248);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(150, 40);
            this.btnLogout.TabIndex = 4;
            this.btnLogout.Text = "Logout";
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.BackColor = System.Drawing.Color.Teal;
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            this.ClientSize = new System.Drawing.Size(510, 315);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ForeColor = System.Drawing.Color.FromArgb(23, 48, 72);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "ShopOwnerForm";
            this.Text = "ShopEase | Shop owner dashboard";
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.lblLocation);
            this.Controls.Add(this.lblDetails);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.lblHeader);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion

        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblDetails;
        private System.Windows.Forms.Label lblLocation;
        private System.Windows.Forms.Button btnLogout;
    }
}
