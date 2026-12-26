using System;
using System.Windows.Forms;
using BusTicketingSystem.Entities;

namespace BusTicketingSystem.Forms
{
    public partial class ForgotPasswordForm : Form
    {
        private const int MinPasswordLength = 6;

        private readonly LockoutHelper _lockout;

        public ForgotPasswordForm(int? prefillUserId = null)
        {
            InitializeComponent();
            _lockout = new LockoutHelper(
                "ForgotPassword", lblLockout, timerLockout, txtUserId, txtPhone, txtNewPassword, txtConfirmPassword, chkShowPassword, btnReset);
            if (prefillUserId.HasValue)
            {
                txtUserId.Text = prefillUserId.Value.ToString();
            }
        }

        private void chkShowPassword_CheckedChanged(object? sender, EventArgs e)
        {
            txtNewPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
            txtConfirmPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void btnReset_Click(object? sender, EventArgs e)
        {
            string userIdInput = txtUserId.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string newPassword = txtNewPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (!TryValidateInputs(userIdInput, phone, newPassword, confirmPassword, out int userId))
            {
                return;
            }

            btnReset.Enabled = false;
            Cursor = Cursors.WaitCursor;

            try
            {
                bool reset = Login.ResetPassword(userId, phone, newPassword);

                if (!reset)
                {
                    MessageBox.Show(
                        "No account matches this User ID and phone number. Please check your details and try again.",
                        "Reset Password",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtPhone.Focus();
                    txtPhone.SelectAll();
                    _lockout.RecordFailure();
                    return;
                }

                _lockout.RecordSuccess();
                MessageBox.Show(
                    "Your password was reset successfully.\nUse the new password the next time you sign in.",
                    "Password Reset",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Unable to reset your password:\n\n{ex.Message}",
                    "Reset Password Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnReset.Enabled = !_lockout.IsLocked;
                Cursor = Cursors.Default;
            }
        }

        private void btnCancel_Click(object? sender, EventArgs e)
        {
            this.Close();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _lockout.Stop();
            base.OnFormClosed(e);
        }

        private void timerLockout_Tick(object? sender, EventArgs e)
        {
            _lockout.Tick();
        }

        private bool TryValidateInputs(
            string userIdInput,
            string phone,
            string newPassword,
            string confirmPassword,
            out int userId)
        {
            userId = 0;

            if (string.IsNullOrWhiteSpace(userIdInput))
            {
                ShowValidationError("Please enter your User ID.", txtUserId);
                return false;
            }

            if (!int.TryParse(userIdInput, out userId))
            {
                ShowValidationError("User ID must be a valid integer.", txtUserId, selectAll: true);
                return false;
            }

            if (string.IsNullOrWhiteSpace(phone))
            {
                ShowValidationError("Please enter the phone number on your account.", txtPhone);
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

            if (confirmPassword != newPassword)
            {
                ShowValidationError("The new password and the confirmation do not match.", txtConfirmPassword);
                return false;
            }

            return true;
        }

        private static void ShowValidationError(string message, TextBox target, bool selectAll = false)
        {
            MessageBox.Show(
                message,
                "Validation Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            target.Focus();
            if (selectAll)
            {
                target.SelectAll();
            }
        }

        
    }
}
