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

        /// <summary>
        /// Verifies the current password and replaces the stored hash with a hash of the new password.
        /// Returns false when the current password is incorrect.
        /// </summary>
        public static bool ChangePassword(int userId, string currentPassword, string newPassword)
        {
            const string selectSql = "SELECT password_hash FROM LOGINS WHERE user_id = @userId";
            const string updateSql = "UPDATE LOGINS SET password_hash = @passwordHash WHERE user_id = @userId";

            var db = new DbConnection();
            SqlParameter[] selectParameters =
            {
                new SqlParameter("@userId", SqlDbType.Int) { Value = userId }
            };

            object? storedValue = db.ExecuteScalar(selectSql, selectParameters);
            string storedHash = Convert.ToString(storedValue) ?? string.Empty;
            if (!PasswordHasher.Verify(currentPassword, storedHash))
            {
                return false;
            }

            string newHash = PasswordHasher.Hash(newPassword);
            SqlParameter[] updateParameters =
            {
                new SqlParameter("@passwordHash", SqlDbType.VarChar, 100) { Value = newHash },
                new SqlParameter("@userId", SqlDbType.Int) { Value = userId }
            };

            db.ExecuteNonQuery(updateSql, updateParameters);
            return true;
        }

        /// <summary>
        /// Resets a forgotten password when the User ID and registered phone number match.
        /// Returns false when no account matches both details.
        /// </summary>
        public static bool ResetPassword(int userId, string phone, string newPassword)
        {
            const string matchSql = @"
                SELECT COUNT(*)
                FROM USERS
                WHERE user_id = @userId AND LTRIM(RTRIM(phone)) = @phone";
            const string updateSql = "UPDATE LOGINS SET password_hash = @passwordHash WHERE user_id = @userId";

            var db = new DbConnection();
            SqlParameter[] matchParameters =
            {
                new SqlParameter("@userId", SqlDbType.Int) { Value = userId },
                new SqlParameter("@phone", SqlDbType.VarChar, 20) { Value = phone.Trim() }
            };

            object? matchCount = db.ExecuteScalar(matchSql, matchParameters);
            if (Convert.ToInt32(matchCount) == 0)
            {
                return false;
            }

            string newHash = PasswordHasher.Hash(newPassword);
            SqlParameter[] updateParameters =
            {
                new SqlParameter("@passwordHash", SqlDbType.VarChar, 100) { Value = newHash },
                new SqlParameter("@userId", SqlDbType.Int) { Value = userId }
            };

            db.ExecuteNonQuery(updateSql, updateParameters);
            return true;
        }

        /// <summary>
        /// Creates a passenger account with the next system-assigned User ID from
        /// the 3000+ range. LOGINS and USERS are inserted in one transaction.
        /// Returns the new User ID.
        /// </summary>
        public static int RegisterPassenger(string fullName, string phone, string? email, string password)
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
            int userId = 0;

            db.ExecuteInTransaction((conn, transaction) =>
            {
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
            });

            return userId;
        }

        private static User CreateUserForRole(string role, int userId, string fullName, string phone, string? email)
        {
            return role.ToUpperInvariant() switch
            {
                "ADMIN" => new Admin(userId, fullName, phone, email),
                "COUNTERSTAFF" => new CounterStaff(userId, fullName, phone, email),
                "PASSENGER" => new Passenger(userId, fullName, phone, email),
                _ => throw new InvalidOperationException($"Unsupported user role '{role}'.")
            };
        }
    }
}
