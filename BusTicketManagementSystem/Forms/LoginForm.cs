using System;
using System.Windows.Forms;
using BusTicketingSystem.Entities;

namespace BusTicketingSystem.Forms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnSignIn_Click(object? sender, EventArgs e)
        {
            string userIdInput = txtUserId.Text.Trim();
            string passwordInput = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(userIdInput))
            {
                MessageBox.Show(
                    "Please enter your User ID.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtUserId.Focus();
                return;
            }

            if (!int.TryParse(userIdInput, out int userId))
            {
                MessageBox.Show(
                    "User ID must be a valid integer.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtUserId.Focus();
                txtUserId.SelectAll();
                return;
            }

            if (string.IsNullOrWhiteSpace(passwordInput))
            {
                MessageBox.Show(
                    "Please enter your password.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            btnSignIn.Enabled = false;
            Cursor = Cursors.WaitCursor;

            try
            {
                User? user = Login.Authenticate(userId, passwordInput);

                if (user == null)
                {
                    MessageBox.Show(
                        "Invalid User ID or password. Please check your credentials and try again.",
                        "Authentication Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtPassword.Focus();
                    return;
                }

                Form dashboard = user.OpenDashboard();
                dashboard.FormClosed += (s, args) =>
                {
                    txtPassword.Clear();
                    this.Show();
                    txtUserId.Focus();
                };
                dashboard.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Unable to complete sign in due to a system or database error:\n\n{ex.Message}",
                    "Sign In Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnSignIn.Enabled = true;
                Cursor = Cursors.Default;
            }
        }

        private void chkShowPassword_CheckedChanged(object? sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void lnkForgotPassword_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
        {
            string userIdInput = txtUserId.Text.Trim();
            int? prefillUserId = int.TryParse(userIdInput, out int userId) ? userId : null;

            using var forgotForm = new ForgotPasswordForm(prefillUserId);
            forgotForm.ShowDialog(this);
            txtUserId.Focus();
        }

        private void lnkRegister_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
        {
            var registerForm = new RegisterForm();
            registerForm.FormClosed += (s, args) =>
            {
                this.Show();
                txtUserId.Focus();
            };
            registerForm.Show();
            this.Hide();
        }

    }
}
