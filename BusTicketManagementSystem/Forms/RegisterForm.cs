using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;
using BusTicketingSystem.Database;
using BusTicketingSystem.Security;

namespace BusTicketingSystem.Forms
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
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
                int newUserId = RegisterPassenger(fullName, phone, email, password);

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

        /// <summary>
        /// Creates the passenger account with the next system-assigned User ID from
        /// the 3000+ range. LOGINS and USERS are inserted in one transaction.
        /// </summary>
        private static int RegisterPassenger(string fullName, string phone, string? email, string password)
        {
            string passwordHash = PasswordHasher.Hash(password);

            const string nextIdSql = "SELECT NEXT VALUE FOR dbo.PassengerUserIdSeq";

            const string insertLoginSql = @"
                INSERT INTO LOGINS (user_id, password_hash, role)
                VALUES (@userId, @passwordHash, 'Passenger')";

            const string insertUserSql = @"
                INSERT INTO USERS (user_id, full_name, phone, email)
                VALUES (@userId, @fullName, @phone, @email)";

            var db = new DbConnection();
            using SqlConnection conn = db.GetConnection();
            conn.Open();

            using SqlTransaction transaction = conn.BeginTransaction();
            try
            {
                int userId;
                using (var nextIdCmd = new SqlCommand(nextIdSql, conn, transaction))
                {
                    userId = Convert.ToInt32(nextIdCmd.ExecuteScalar());
                }

                // Insert into LOGINS before USERS to satisfy FK_Users_Logins.
                using (var loginCmd = new SqlCommand(insertLoginSql, conn, transaction))
                {
                    loginCmd.Parameters.Add("@userId", SqlDbType.Int).Value = userId;
                    loginCmd.Parameters.Add("@passwordHash", SqlDbType.VarChar, 100).Value = passwordHash;
                    loginCmd.ExecuteNonQuery();
                }

                using (var userCmd = new SqlCommand(insertUserSql, conn, transaction))
                {
                    userCmd.Parameters.Add("@userId", SqlDbType.Int).Value = userId;
                    userCmd.Parameters.Add("@fullName", SqlDbType.VarChar, 100).Value = fullName;
                    userCmd.Parameters.Add("@phone", SqlDbType.VarChar, 20).Value = phone;
                    userCmd.Parameters.Add("@email", SqlDbType.VarChar, 100).Value = (object?)email ?? DBNull.Value;
                    userCmd.ExecuteNonQuery();
                }

                transaction.Commit();
                return userId;
            }
            catch
            {
                try
                {
                    transaction.Rollback();
                }
                catch
                {
                    // Ignore rollback failure so the original SQL exception surfaces.
                }

                throw;
            }
        }
    }
}
