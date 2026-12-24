using System;
using System.Data;
using Microsoft.Data.SqlClient;
using BusTicketingSystem.Database;
using BusTicketingSystem.Security;

namespace BusTicketingSystem.Entities
{
    /// <summary>
    /// Handles credential verification against LOGINS and USERS tables and instantiates the matching User role.
    /// </summary>
    public class Login
    {
        /// <summary>
        /// Authenticates a user by numeric User ID and password.
        /// Returns an Admin, CounterStaff, or Passenger instance on success, or null if credentials are invalid.
        /// </summary>
        public static User? Authenticate(int userId, string password)
        {
            if (string.IsNullOrEmpty(password))
            {
                return null;
            }

            const string query = @"
                SELECT l.user_id, l.password_hash, l.role, u.full_name, u.phone, u.email
                FROM LOGINS l
                INNER JOIN USERS u ON l.user_id = u.user_id
                WHERE l.user_id = @userId";

            var db = new DbConnection();
            SqlParameter[] parameters =
            {
                new SqlParameter("@userId", SqlDbType.Int) { Value = userId }
            };

            DataTable result = db.ExecuteQuery(query, parameters);
            if (result.Rows.Count == 0)
            {
                return null;
            }

            DataRow row = result.Rows[0];
            string storedHash = Convert.ToString(row["password_hash"]) ?? string.Empty;
            if (!PasswordHasher.Verify(password, storedHash))
            {
                return null;
            }

            int authenticatedId = Convert.ToInt32(row["user_id"]);
            string role = (Convert.ToString(row["role"]) ?? string.Empty).Trim();
            string fullName = Convert.ToString(row["full_name"]) ?? string.Empty;
            string phone = Convert.ToString(row["phone"]) ?? string.Empty;
            string? email = row["email"] == DBNull.Value ? null : Convert.ToString(row["email"]);

            return CreateUserForRole(role, authenticatedId, fullName, phone, email);
        }

        private static User CreateUserForRole(string role, int userId, string fullName, string phone, string? email)
        {
            if (string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                return new Admin(userId, fullName, phone, email);
            }

            if (string.Equals(role, "CounterStaff", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(role, "Counter Staff", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(role, "Counter_Staff", StringComparison.OrdinalIgnoreCase))
            {
                return new CounterStaff(userId, fullName, phone, email);
            }

            if (string.Equals(role, "Passenger", StringComparison.OrdinalIgnoreCase))
            {
                return new Passenger(userId, fullName, phone, email);
            }

            throw new InvalidOperationException($"Unsupported user role '{role}'.");
        }
    }
}
