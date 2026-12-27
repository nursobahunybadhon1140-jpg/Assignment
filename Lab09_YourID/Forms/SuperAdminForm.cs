using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace ShopEase
{
    public partial class SuperAdminForm : Form
    {
        private readonly UserRepository repo = new UserRepository();

        public SuperAdminForm()
        {
            InitializeComponent();
            this.cmbRole.SelectedIndex = 0;
            this.cmbStatus.SelectedIndex = 0;
        }

        internal SuperAdminForm(SuperAdmin admin) : this()
        {
            lblSummary.Text = admin.Username;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadUsers();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            cmbRole.SelectedIndex = cmbStatus.SelectedIndex = 0;
            LoadUsers();
        }

        private void btnApprove_Click(object sender, EventArgs e)
        {
            Change(true);
        }

        private void btnSuspend_Click(object sender, EventArgs e)
        {
            Change(false);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void SuperAdminForm_Shown(object sender, EventArgs e)
        {
            if (Session.CurrentUser is SuperAdmin) LoadUsers();
        }

        private void grid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || !grid.Columns.Contains("Status")) return;
            string status = Convert.ToString(grid.Rows[e.RowIndex].Cells["Status"].Value);
            if (status == "Pending")
                e.CellStyle.BackColor = Color.FromArgb(255, 243, 196);
            else if (status == "Suspended")
                e.CellStyle.BackColor = Color.FromArgb(255, 224, 224);
        }

        void LoadUsers()
        {
            try
            {
                var table = repo.ListUsers(txtSearch.Text.Trim(), cmbRole.Text, cmbStatus.Text);
                grid.DataSource = table;
                if (grid.Columns.Contains("UserId"))
                {
                    grid.Columns["UserId"].HeaderText = "ID";
                    grid.Columns["UserId"].FillWeight = 40;
                }
                if (grid.Columns.Contains("Email"))
                    grid.Columns["Email"].FillWeight = 145;
                if (grid.Columns.Contains("ShopName"))
                    grid.Columns["ShopName"].HeaderText = "Shop";
                if (grid.Columns.Contains("CreatedAt"))
                {
                    grid.Columns["CreatedAt"].HeaderText = "Joined";
                    grid.Columns["CreatedAt"].DefaultCellStyle.Format = "dd-MMM-yyyy";
                }
                int active = table.Select("Status = 'Active'").Length;
                int pending = table.Select("Status = 'Pending'").Length;
                lblSummary.Text = Session.CurrentUser.Username + "  |  Users: " + table.Rows.Count +
                    "  |  Active: " + active + "  |  Pending: " + pending;
                grid.ClearSelection();
            }
            catch (SqlException ex) { DatabaseError(ex); }
        }

        void Change(bool approve)
        {
            if (grid.SelectedRows.Count == 0) { MessageBox.Show(this, "Select an account."); return; }
            var cells = grid.SelectedRows[0].Cells;
            if (cells["Role"].Value.ToString() == "SuperAdmin")
            {
                MessageBox.Show(this, "Administrator accounts are protected.");
                return;
            }
            string action = approve ? "Activate " : "Suspend ";
            if (MessageBox.Show(this, action + cells["Username"].Value + "?", "Confirm status change",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
                != DialogResult.Yes) return;
            try
            {
                if (!repo.ChangeStatus((int)cells["UserId"].Value, approve))
                    MessageBox.Show(this, "No change made. Check the current status.");
                LoadUsers();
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
