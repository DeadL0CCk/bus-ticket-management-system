using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using BusTicketingSystem.Entities;
using BusTicketingSystem.Services;

namespace BusTicketingSystem.Forms
{
    public partial class ManageStaffForm : Form
    {
        private readonly User _currentUser;
        private bool _isLoading;
        private int _selectedStaffId;

        public ManageStaffForm(User currentUser)
        {
            _currentUser = currentUser ?? throw new ArgumentNullException(nameof(currentUser));
            InitializeComponent();
            lblUserInfo.Text = DashboardHelper.FormatUserHeader(_currentUser);
        }

        private void ManageStaffForm_Load(object? sender, EventArgs e)
        {
            LoadStaff();
        }

        private void btnClose_Click(object? sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSearch_Click(object? sender, EventArgs e)
        {
            LoadStaff();
        }

        private void btnShowAll_Click(object? sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadStaff();
            txtSearch.Focus();
        }

        private void chkShowPassword_CheckedChanged(object? sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearForm();
        }

        private void LoadStaff()
        {
            _isLoading = true;
            try
            {
                // Backend call: StaffService.SearchStaff runs the SELECT on USERS and LOGINS.
                DataTable dt = StaffService.SearchStaff(txtSearch.Text);

                dgvStaff.DataSource = dt;
                DashboardHelper.StyleGrid(dgvStaff);
                DashboardHelper.SetColumnWeights(dgvStaff,
                    ("User ID", 82f), ("Full Name", 127f), ("Phone", 129f),
                    ("Email", 174f), ("Role", 122f));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load counter staff:\n\n{ex.Message}", "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isLoading = false;
            }
        }

        private void dgvStaff_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isLoading || dgvStaff.SelectedRows.Count == 0)
            {
                return;
            }

            DataGridViewRow row = dgvStaff.SelectedRows[0];
            if (row.Cells["User ID"].Value == null)
            {
                return;
            }

            _selectedStaffId = Convert.ToInt32(row.Cells["User ID"].Value);
            txtUserId.Text = _selectedStaffId.ToString();
            txtUserId.ReadOnly = true;
            txtUserId.BackColor = Color.FromArgb(226, 232, 240);

            txtFullName.Text = Convert.ToString(row.Cells["Full Name"].Value) ?? string.Empty;
            txtPhone.Text = Convert.ToString(row.Cells["Phone"].Value) ?? string.Empty;
            txtEmail.Text = row.Cells["Email"].Value == DBNull.Value
                ? string.Empty
                : Convert.ToString(row.Cells["Email"].Value) ?? string.Empty;
            txtPassword.Clear();
        }

        private void ClearForm()
        {
            _selectedStaffId = 0;
            dgvStaff.ClearSelection();
            txtUserId.ReadOnly = false;
            txtUserId.BackColor = Color.FromArgb(248, 250, 252);
            txtUserId.Clear();
            txtFullName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtPassword.Clear();
            txtUserId.Focus();
        }

        private bool TryValidateInputs(bool requirePassword, out int userId, out string fullName, out string phone, out string? email, out string password)
        {
            userId = 0;
            fullName = txtFullName.Text.Trim();
            phone = txtPhone.Text.Trim();
            string emailInput = txtEmail.Text.Trim();
            email = string.IsNullOrWhiteSpace(emailInput) ? null : emailInput;
            password = txtPassword.Text;

            if (!int.TryParse(txtUserId.Text.Trim(), out userId) || userId <= 0)
            {
                MessageBox.Show("User ID must be a valid positive integer.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUserId.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(fullName))
            {
                MessageBox.Show("Please enter the staff member's full name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFullName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(phone))
            {
                MessageBox.Show("Please enter a phone number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhone.Focus();
                return false;
            }

            if (email != null && (!email.Contains('@') || !email.Contains('.') || email.Contains(' ')))
            {
                MessageBox.Show("Please enter a valid email address or leave Email blank.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return false;
            }

            if (requirePassword && string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter an initial password for the staff account.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return false;
            }

            return true;
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (_selectedStaffId > 0)
            {
                MessageBox.Show("Click Clear before adding a new staff member.", "Add Mode Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!TryValidateInputs(true, out int userId, out string fullName, out string phone, out string? email, out string password))
            {
                return;
            }

            try
            {
                // Backend call: StaffService.AddStaff hashes the password and inserts LOGINS and USERS.
                StaffService.AddStaff(userId, fullName, phone, email, password);

                MessageBox.Show($"Counter Staff '{fullName}' added successfully.", "Staff Added", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadStaff();
                ClearForm();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("A user with this ID, phone number, or email already exists.", "Duplicate Account", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to add staff:\n\n{ex.Message}", "Add Staff Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (_selectedStaffId <= 0)
            {
                MessageBox.Show("Please select a staff member from the table to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TryValidateInputs(false, out int userId, out string fullName, out string phone, out string? email, out string password))
            {
                return;
            }

            try
            {
                // Backend call: StaffService.UpdateStaff updates USERS and, when given, the password hash in LOGINS.
                StaffService.UpdateStaff(userId, fullName, phone, email, password);

                MessageBox.Show("Staff account updated successfully.", "Staff Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadStaff();
                ClearForm();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("Phone number or email is already used by another account.", "Duplicate Details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to update staff:\n\n{ex.Message}", "Update Staff Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (_selectedStaffId <= 0)
            {
                MessageBox.Show("Please select a staff member from the table to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_selectedStaffId == _currentUser.UserId)
            {
                MessageBox.Show("You cannot delete the currently signed-in account.", "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Delete Counter Staff #{_selectedStaffId} ('{txtFullName.Text.Trim()}')?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                // Backend call: StaffService.DeleteStaff removes USERS and LOGINS in one transaction.
                StaffService.DeleteStaff(_selectedStaffId);

                MessageBox.Show("Counter staff deleted successfully.", "Staff Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadStaff();
                ClearForm();
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show(
                    "This staff member cannot be deleted because they have already issued tickets.",
                    "Cannot Delete Staff",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to delete staff:\n\n{ex.Message}", "Delete Staff Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
