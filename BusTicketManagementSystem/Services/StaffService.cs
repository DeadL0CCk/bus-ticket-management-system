using System;
using System.Data;
using Microsoft.Data.SqlClient;
using BusTicketingSystem.Database;
using BusTicketingSystem.Security;

namespace BusTicketingSystem.Services
{
    /// <summary>
    /// Database logic for counter staff accounts (USERS and LOGINS tables).
    /// </summary>
    public static class StaffService
    {
        /// <summary>
        /// Returns all counter staff rows, filtered by the optional search keyword.
        /// </summary>
        public static DataTable SearchStaff(string? keyword)
        {
            const string sql = @"
                SELECT
                    u.user_id AS [User ID],
                    u.full_name AS [Full Name],
                    u.phone AS [Phone],
                    u.email AS [Email],
                    l.role AS [Role]
                FROM USERS u
                INNER JOIN LOGINS l ON u.user_id = l.user_id
                WHERE l.role = 'CounterStaff'
                  AND (@keyword = ''
                    OR CAST(u.user_id AS VARCHAR(20)) LIKE @pattern
                    OR u.full_name LIKE @pattern
                    OR u.phone LIKE @pattern
                    OR ISNULL(u.email, '') LIKE @pattern)
                ORDER BY u.user_id ASC";

            string trimmed = keyword?.Trim() ?? string.Empty;
            var db = new DbConnection();
            SqlParameter[] parameters =
            {
                new SqlParameter("@keyword", SqlDbType.VarChar, 100) { Value = trimmed },
                new SqlParameter("@pattern", SqlDbType.VarChar, 102) { Value = $"%{trimmed}%" }
            };

            return db.ExecuteQuery(sql, parameters);
        }

        /// <summary>
        /// Adds a new counter staff account. Inserts LOGINS and USERS in one transaction.
        /// </summary>
        public static void AddStaff(int userId, string fullName, string phone, string? email, string password)
        {
            string passwordHash = PasswordHasher.Hash(password);

            const string insertLoginSql = @"
                INSERT INTO LOGINS (user_id, password_hash, role)
                VALUES (@userId, @passwordHash, 'CounterStaff')";

            const string insertUserSql = @"
                INSERT INTO USERS (user_id, full_name, phone, email)
                VALUES (@userId, @fullName, @phone, @email)";

            var db = new DbConnection();
            db.ExecuteInTransaction((conn, transaction) =>
            {
                using var loginCmd = new SqlCommand(insertLoginSql, conn, transaction);
                loginCmd.Parameters.Add("@userId", SqlDbType.Int).Value = userId;
                loginCmd.Parameters.Add("@passwordHash", SqlDbType.VarChar, 100).Value = passwordHash;
                loginCmd.ExecuteNonQuery();

                using var userCmd = new SqlCommand(insertUserSql, conn, transaction);
                userCmd.Parameters.Add("@userId", SqlDbType.Int).Value = userId;
                userCmd.Parameters.Add("@fullName", SqlDbType.VarChar, 100).Value = fullName;
                userCmd.Parameters.Add("@phone", SqlDbType.VarChar, 20).Value = phone;
                userCmd.Parameters.Add("@email", SqlDbType.VarChar, 100).Value = (object?)email ?? DBNull.Value;
                userCmd.ExecuteNonQuery();
            });
        }

        /// <summary>
        /// Updates a counter staff account. The password hash changes only when newPassword has a value.
        /// </summary>
        public static void UpdateStaff(int userId, string fullName, string phone, string? email, string? newPassword)
        {
            string? passwordHash = string.IsNullOrWhiteSpace(newPassword)
                ? null
                : PasswordHasher.Hash(newPassword);

            const string updateUserSql = @"
                UPDATE USERS
                SET full_name = @fullName, phone = @phone, email = @email
                WHERE user_id = @userId";

            const string updateLoginSql = @"
                UPDATE LOGINS
                SET password_hash = @passwordHash
                WHERE user_id = @userId AND role = 'CounterStaff'";

            var db = new DbConnection();
            db.ExecuteInTransaction((conn, transaction) =>
            {
                using var userCmd = new SqlCommand(updateUserSql, conn, transaction);
                userCmd.Parameters.Add("@fullName", SqlDbType.VarChar, 100).Value = fullName;
                userCmd.Parameters.Add("@phone", SqlDbType.VarChar, 20).Value = phone;
                userCmd.Parameters.Add("@email", SqlDbType.VarChar, 100).Value = (object?)email ?? DBNull.Value;
                userCmd.Parameters.Add("@userId", SqlDbType.Int).Value = userId;
                userCmd.ExecuteNonQuery();

                if (passwordHash is not null)
                {
                    using var loginCmd = new SqlCommand(updateLoginSql, conn, transaction);
                    loginCmd.Parameters.Add("@passwordHash", SqlDbType.VarChar, 100).Value = passwordHash;
                    loginCmd.Parameters.Add("@userId", SqlDbType.Int).Value = userId;
                    loginCmd.ExecuteNonQuery();
                }
            });
        }

        /// <summary>
        /// Deletes a counter staff account. Removes USERS and LOGINS in one transaction.
        /// </summary>
        public static void DeleteStaff(int userId)
        {
            var db = new DbConnection();
            db.ExecuteInTransaction((conn, transaction) =>
            {
                using var userCmd = new SqlCommand("DELETE FROM USERS WHERE user_id = @userId", conn, transaction);
                userCmd.Parameters.Add("@userId", SqlDbType.Int).Value = userId;
                userCmd.ExecuteNonQuery();

                using var loginCmd = new SqlCommand("DELETE FROM LOGINS WHERE user_id = @userId AND role = 'CounterStaff'", conn, transaction);
                loginCmd.Parameters.Add("@userId", SqlDbType.Int).Value = userId;
                loginCmd.ExecuteNonQuery();
            });
        }
    }
}
