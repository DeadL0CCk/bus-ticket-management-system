using System;
using System.Windows.Forms;
using BusTicketingSystem.Entities;

namespace BusTicketingSystem.Forms
{
    public partial class ChangePasswordForm : Form
    {
        private const int MinPasswordLength = 6;

        private readonly User _user;

        public ChangePasswordForm(User user)
        {
            _user = user ?? throw new ArgumentNullException(nameof(user));
            InitializeComponent();
            lblUserInfo.Text = $"ID: {_user.UserId}  |  {_user.Role}  |  {_user.FullName}";
        }

        private void chkShowPassword_CheckedChanged(object? sender, EventArgs e)
        {
            txtNewPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
            txtConfirmPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            string currentPassword = txtCurrentPassword.Text;
            string newPassword = txtNewPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (!TryValidateInputs(currentPassword, newPassword, confirmPassword))
            {
                return;
            }

            btnUpdate.Enabled = false;
            Cursor = Cursors.WaitCursor;

            try
            {
                bool changed = Login.ChangePassword(_user.UserId, currentPassword, newPassword);

                if (!changed)
                {
                    MessageBox.Show(
                        "The current password is not correct. Please try again.",
                        "Change Password",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtCurrentPassword.Focus();
                    txtCurrentPassword.SelectAll();
                    return;
                }

                MessageBox.Show(
                    "Your password was changed successfully.\nUse the new password the next time you sign in.",
                    "Password Changed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Unable to change your password:\n\n{ex.Message}",
                    "Change Password Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnUpdate.Enabled = true;
                Cursor = Cursors.Default;
            }
        }

        private void btnCancel_Click(object? sender, EventArgs e)
        {
            this.Close();
        }

        private bool TryValidateInputs(string currentPassword, string newPassword, string confirmPassword)
        {
            if (string.IsNullOrWhiteSpace(currentPassword))
            {
                ShowValidationError("Please enter your current password.", txtCurrentPassword);
                return false;
            }

            if (string.IsNullOrWhiteSpace(newPassword))
            {
                ShowValidationError("Please enter a new password.", txtNewPassword);
                return false;
            }

            if (newPassword.Length < MinPasswordLength)
            {
                ShowValidationError($"The new password must be at least {MinPasswordLength} characters long.", txtNewPassword);
                return false;
            }

            if (newPassword == currentPassword)
            {
                ShowValidationError("The new password must be different from the current password.", txtNewPassword);
                return false;
            }

            if (confirmPassword != newPassword)
            {
                ShowValidationError("The new password and the confirmation do not match.", txtConfirmPassword);
                return false;
            }

            return true;
        }

        private static void ShowValidationError(string message, TextBox target)
        {
            MessageBox.Show(
                message,
                "Validation Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            target.Focus();
            target.SelectAll();
        }
    }
}
