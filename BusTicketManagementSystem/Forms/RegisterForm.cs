using System;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;
using BusTicketingSystem.Entities;

namespace BusTicketingSystem.Forms
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
        }

        private void chkShowPassword_CheckedChanged(object? sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void btnRegister_Click(object? sender, EventArgs e)
        {
            if (!TryValidateInputs(out string fullName, out string phone, out string? email, out string password))
            {
                return;
            }

            btnRegister.Enabled = false;
            Cursor = Cursors.WaitCursor;

            try
            {
                // Backend call: Login.RegisterPassenger hashes the password and writes USERS and LOGINS.
                int newUserId = Login.RegisterPassenger(fullName, phone, email, password);

                MessageBox.Show(
                    $"Passenger account created successfully!\n\nYour User ID is {newUserId}.\nKeep this ID safe. Use it with your password to sign in.",
                    "Registration Complete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                this.Close();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show(
                    "An account with this phone number or email already exists.\nPlease review your details and try again.",
                    "Duplicate Account",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (SqlException ex) when (ex.Number == 208)
            {
                MessageBox.Show(
                    "The Passenger User ID sequence is missing from the database.\nRun script.sql to create the database, then try again.",
                    "Database Setup Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Unable to complete passenger registration:\n\n{ex.Message}",
                    "Registration Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnRegister.Enabled = true;
                Cursor = Cursors.Default;
            }
        }

        private void btnBackToLogin_Click(object? sender, EventArgs e)
        {
            this.Close();
        }

        private bool TryValidateInputs(
            out string fullName,
            out string phone,
            out string? email,
            out string password)
        {
            fullName = txtFullName.Text.Trim();
            phone = txtPhone.Text.Trim();
            string emailInput = txtEmail.Text.Trim();
            email = string.IsNullOrWhiteSpace(emailInput) ? null : emailInput;
            password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(fullName))
            {
                ShowValidationError("Please enter your full name.", txtFullName);
                return false;
            }

            if (string.IsNullOrWhiteSpace(phone))
            {
                ShowValidationError("Please enter your phone number.", txtPhone);
                return false;
            }

            if (email != null && (!email.Contains('@') || !email.Contains('.') || email.Contains(' ')))
            {
                ShowValidationError("Please enter a valid email address or leave Email blank.", txtEmail, selectAll: true);
                return false;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                ShowValidationError("Please enter a password.", txtPassword);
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
