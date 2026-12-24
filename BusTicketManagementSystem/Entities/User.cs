using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;
using BusTicketingSystem.Database;
using BusTicketingSystem.Forms;

namespace BusTicketingSystem.Entities
{
    /// <summary>
    /// Abstract base entity representing an authenticated system user.
    /// </summary>
    public abstract class User
    {
        public int UserId { get; }
        public string FullName { get; }
        public string Phone { get; }
        public string? Email { get; }
        public abstract string Role { get; }

        /// <summary>
        /// Indicates whether this user is allowed to check in passengers for boarding.
        /// </summary>
        public virtual bool CanBoardPassengers => false;

        protected User(int userId, string fullName, string phone, string? email)
        {
            UserId = userId;
            FullName = fullName;
            Phone = phone;
            Email = email;
        }

        /// <summary>
        /// Creates and returns the role-specific dashboard form for this user.
        /// </summary>
        public abstract Form OpenDashboard();

        /// <summary>
        /// Searches scheduled trips across Trip ID, route origin/destination, coach number, bus type, and departure date.
        /// Pass null or whitespace to return all trips.
        /// </summary>
        public DataTable SearchTrips(string? keyword = null)
        {
            const string query = @"
                SELECT
                    t.trip_id AS [Trip ID],
                    r.origin AS [Origin],
                    r.destination AS [Destination],
                    b.coach_no AS [Coach No],
                    bt.type_name AS [Bus Type],
                    t.departure_time AS [Departure],
                    t.arrival_time AS [Arrival],
                    CAST(ROUND(r.base_fare * bt.fare_multiplier, 2) AS DECIMAL(10, 2)) AS [Fare],
                    (b.total_seats - COUNT(CASE WHEN tk.status <> 'Cancelled' THEN tk.ticket_id END)) AS [Available Seats]
                FROM TRIP t
                INNER JOIN ROUTE r ON t.route_id = r.route_id
                INNER JOIN BUS b ON t.bus_id = b.bus_id
                INNER JOIN BUS_TYPE bt ON b.type_id = bt.type_id
                LEFT JOIN TICKET tk ON t.trip_id = tk.trip_id
                WHERE (@keyword = ''
                    OR CAST(t.trip_id AS VARCHAR(20)) LIKE @pattern
                    OR r.origin LIKE @pattern
                    OR r.destination LIKE @pattern
                    OR b.coach_no LIKE @pattern
                    OR bt.type_name LIKE @pattern
                    OR CONVERT(VARCHAR(30), t.departure_time, 120) LIKE @pattern
                    OR CONVERT(VARCHAR(30), t.departure_time, 107) LIKE @pattern)
                GROUP BY
                    t.trip_id,
                    r.origin,
                    r.destination,
                    b.coach_no,
                    bt.type_name,
                    t.departure_time,
                    t.arrival_time,
                    r.base_fare,
                    bt.fare_multiplier,
                    b.total_seats
                ORDER BY t.departure_time ASC, t.trip_id ASC";

            string trimmed = keyword?.Trim() ?? string.Empty;
            var db = new DbConnection();
            SqlParameter[] parameters =
            {
                new SqlParameter("@keyword", SqlDbType.VarChar, 100) { Value = trimmed },
                new SqlParameter("@pattern", SqlDbType.VarChar, 102) { Value = $"%{trimmed}%" }
            };

            return db.ExecuteQuery(query, parameters);
        }
    }

    public sealed class Admin : User
    {
        public override string Role => "Admin";

        public Admin(int userId, string fullName, string phone, string? email)
            : base(userId, fullName, phone, email)
        {
        }

        public override Form OpenDashboard()
        {
            return new AdminDashboard(this);
        }
    }

    public sealed class CounterStaff : User
    {
        public override string Role => "CounterStaff";
        public override bool CanBoardPassengers => true;

        public CounterStaff(int userId, string fullName, string phone, string? email)
            : base(userId, fullName, phone, email)
        {
        }

        public override Form OpenDashboard()
        {
            return new StaffDashboard(this);
        }
    }

    public sealed class Passenger : User
    {
        public override string Role => "Passenger";

        public Passenger(int userId, string fullName, string phone, string? email)
            : base(userId, fullName, phone, email)
        {
        }

        public override Form OpenDashboard()
        {
            return new PassengerDashboard(this);
        }
    }
}
