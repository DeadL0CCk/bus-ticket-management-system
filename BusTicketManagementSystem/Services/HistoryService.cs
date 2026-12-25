using System;
using System.Data;
using Microsoft.Data.SqlClient;
using BusTicketingSystem.Database;

namespace BusTicketingSystem.Services
{
    /// <summary>
    /// Payment record for receipt reprint.
    /// </summary>
    public sealed class PaymentRecord
    {
        public int PaymentId { get; }
        public decimal Amount { get; }
        public string Method { get; }
        public string Status { get; }
        public DateTime PaidAt { get; }

        public PaymentRecord(int paymentId, decimal amount, string method, string status, DateTime paidAt)
        {
            PaymentId = paymentId;
            Amount = amount;
            Method = method;
            Status = status;
            PaidAt = paidAt;
        }
    }

    /// <summary>
    /// Database logic for booking history, receipt reprint, and cancel/refund (TICKET and PAYMENT tables).
    /// </summary>
    public static class HistoryService
    {
        /// <summary>
        /// Returns ticket history rows. Passengers see only their own tickets.
        /// </summary>
        public static DataTable SearchHistory(int currentUserId, bool isPassenger, string? keyword)
        {
            const string query = @"
                SELECT
                    tk.ticket_id AS [Ticket ID],
                    tk.passenger_id AS [Passenger ID],
                    u.full_name AS [Passenger],
                    r.origin AS [Origin],
                    r.destination AS [Destination],
                    b.coach_no AS [Coach No],
                    s.seat_no AS [Seat],
                    t.departure_time AS [Departure],
                    tk.fare AS [Fare],
                    tk.status AS [Status],
                    ISNULL(p.method, 'N/A') AS [Payment Method],
                    ISNULL(p.status, 'N/A') AS [Payment Status],
                    tk.booked_at AS [Booked At],
                    tk.boarded_at AS [Boarded At]
                FROM TICKET tk
                INNER JOIN USERS u ON tk.passenger_id = u.user_id
                INNER JOIN TRIP t ON tk.trip_id = t.trip_id
                INNER JOIN ROUTE r ON t.route_id = r.route_id
                INNER JOIN BUS b ON t.bus_id = b.bus_id
                INNER JOIN SEAT s ON tk.seat_id = s.seat_id
                LEFT JOIN PAYMENT p ON tk.ticket_id = p.ticket_id
                WHERE (@isPassenger = 0 OR tk.passenger_id = @currentUserId)
                  AND (@keyword = ''
                    OR CAST(tk.ticket_id AS VARCHAR(20)) LIKE @pattern
                    OR CAST(tk.passenger_id AS VARCHAR(20)) LIKE @pattern
                    OR u.full_name LIKE @pattern
                    OR r.origin LIKE @pattern
                    OR r.destination LIKE @pattern
                    OR b.coach_no LIKE @pattern
                    OR s.seat_no LIKE @pattern
                    OR tk.status LIKE @pattern
                    OR ISNULL(p.status, '') LIKE @pattern)
                ORDER BY tk.booked_at DESC, tk.ticket_id DESC";

            string trimmed = keyword?.Trim() ?? string.Empty;
            var db = new DbConnection();
            SqlParameter[] parameters =
            {
                new SqlParameter("@isPassenger", SqlDbType.Bit) { Value = isPassenger },
                new SqlParameter("@currentUserId", SqlDbType.Int) { Value = currentUserId },
                new SqlParameter("@keyword", SqlDbType.VarChar, 100) { Value = trimmed },
                new SqlParameter("@pattern", SqlDbType.VarChar, 102) { Value = $"%{trimmed}%" }
            };

            return db.ExecuteQuery(query, parameters);
        }

        /// <summary>
        /// Returns the latest payment of a ticket, or null when the ticket has no payment.
        /// </summary>
        public static PaymentRecord? GetPayment(int ticketId)
        {
            const string paymentSql = @"
                SELECT TOP 1 payment_id, amount, method, status, paid_at
                FROM PAYMENT
                WHERE ticket_id = @ticketId
                ORDER BY payment_id DESC";

            var db = new DbConnection();
            DataTable dt = db.ExecuteQuery(paymentSql, new[]
            {
                new SqlParameter("@ticketId", SqlDbType.Int) { Value = ticketId }
            });

            if (dt.Rows.Count == 0)
            {
                return null;
            }

            DataRow row = dt.Rows[0];
            return new PaymentRecord(
                Convert.ToInt32(row["payment_id"]),
                Convert.ToDecimal(row["amount"]),
                Convert.ToString(row["method"]) ?? "N/A",
                Convert.ToString(row["status"]) ?? "N/A",
                Convert.ToDateTime(row["paid_at"]));
        }

        /// <summary>
        /// Cancels a ticket and refunds its payment in one transaction.
        /// Throws InvalidOperationException when the ticket cannot be cancelled.
        /// </summary>
        public static void CancelAndRefund(int ticketId, int currentUserId, bool isPassenger)
        {
            const string verifySql = @"
                SELECT tk.status, t.departure_time, tk.boarded_at
                FROM TICKET tk
                INNER JOIN TRIP t ON tk.trip_id = t.trip_id
                WHERE tk.ticket_id = @ticketId
                  AND (@isPassenger = 0 OR tk.passenger_id = @currentUserId)";

            const string cancelTicketSql = @"
                UPDATE TICKET
                SET status = 'Cancelled'
                WHERE ticket_id = @ticketId AND status = 'Booked'";

            const string refundPaymentSql = @"
                UPDATE PAYMENT
                SET status = 'Refunded'
                WHERE ticket_id = @ticketId";

            var db = new DbConnection();
            db.ExecuteInTransaction((conn, transaction) =>
            {
                using (var verifyCmd = new SqlCommand(verifySql, conn, transaction))
                {
                    verifyCmd.Parameters.Add("@ticketId", SqlDbType.Int).Value = ticketId;
                    verifyCmd.Parameters.Add("@isPassenger", SqlDbType.Bit).Value = isPassenger;
                    verifyCmd.Parameters.Add("@currentUserId", SqlDbType.Int).Value = currentUserId;

                    using SqlDataReader reader = verifyCmd.ExecuteReader();
                    if (!reader.Read())
                    {
                        throw new InvalidOperationException($"Ticket #{ticketId} was not found.");
                    }

                    string dbStatus = Convert.ToString(reader["status"]) ?? string.Empty;
                    DateTime dbDeparture = Convert.ToDateTime(reader["departure_time"]);
                    if (!string.Equals(dbStatus, "Booked", StringComparison.OrdinalIgnoreCase))
                    {
                        throw new InvalidOperationException($"Ticket #{ticketId} is already '{dbStatus}'.");
                    }

                    if (reader["boarded_at"] != DBNull.Value)
                    {
                        throw new InvalidOperationException("Cannot cancel a ticket after the passenger has boarded.");
                    }

                    if (dbDeparture <= DateTime.Now)
                    {
                        throw new InvalidOperationException("Cannot cancel a ticket after trip departure.");
                    }
                }

                using var cancelCmd = new SqlCommand(cancelTicketSql, conn, transaction);
                cancelCmd.Parameters.Add("@ticketId", SqlDbType.Int).Value = ticketId;
                cancelCmd.ExecuteNonQuery();

                using var refundCmd = new SqlCommand(refundPaymentSql, conn, transaction);
                refundCmd.Parameters.Add("@ticketId", SqlDbType.Int).Value = ticketId;
                refundCmd.ExecuteNonQuery();
            });
        }
    }
}
