using System;
using System.Data;
using Microsoft.Data.SqlClient;
using BusTicketingSystem.Database;

namespace BusTicketingSystem.Services
{
    /// <summary>
    /// Database logic for the boarding manifest and passenger check-in (TICKET table).
    /// </summary>
    public static class BoardingService
    {
        /// <summary>
        /// Returns all booked passengers of a trip with their boarding status.
        /// </summary>
        public static DataTable GetManifest(int tripId)
        {
            const string manifestSql = @"
                SELECT
                    tk.ticket_id AS [Ticket ID],
                    tk.passenger_id AS [Passenger ID],
                    tk.issued_by AS [Issued By],
                    tk.seat_id AS [Seat ID],
                    u.full_name AS [Passenger],
                    u.phone AS [Phone],
                    s.seat_no AS [Seat],
                    tk.fare AS [Fare],
                    ISNULL(p.method, 'N/A') AS [Payment],
                    tk.status AS [Status],
                    tk.booked_at AS [Booked At],
                    CASE WHEN tk.boarded_at IS NULL THEN 'Waiting' ELSE 'Boarded' END AS [Boarding],
                    tk.boarded_at AS [Boarded At],
                    ISNULL(bu.full_name, '') AS [Boarded By]
                FROM TICKET tk
                INNER JOIN USERS u ON tk.passenger_id = u.user_id
                INNER JOIN SEAT s ON tk.seat_id = s.seat_id
                LEFT JOIN PAYMENT p ON tk.ticket_id = p.ticket_id
                LEFT JOIN USERS bu ON tk.boarded_by = bu.user_id
                WHERE tk.trip_id = @tripId
                  AND tk.status = 'Booked'
                ORDER BY s.seat_no ASC, tk.ticket_id ASC";

            var db = new DbConnection();
            return db.ExecuteQuery(manifestSql, new[]
            {
                new SqlParameter("@tripId", SqlDbType.Int) { Value = tripId }
            });
        }

        /// <summary>
        /// Marks a ticket as boarded. Returns 0 when the ticket was already boarded or is no longer Booked.
        /// </summary>
        public static int CheckInTicket(int ticketId, DateTime boardedAt, int boardedBy)
        {
            const string updateSql = @"
                UPDATE TICKET
                SET boarded_at = @boardedAt, boarded_by = @boardedBy
                WHERE ticket_id = @ticketId
                  AND status = 'Booked'
                  AND boarded_at IS NULL";

            var db = new DbConnection();
            return db.ExecuteNonQuery(updateSql, new[]
            {
                new SqlParameter("@boardedAt", SqlDbType.DateTime2) { Value = boardedAt },
                new SqlParameter("@boardedBy", SqlDbType.Int) { Value = boardedBy },
                new SqlParameter("@ticketId", SqlDbType.Int) { Value = ticketId }
            });
        }
    }
}
