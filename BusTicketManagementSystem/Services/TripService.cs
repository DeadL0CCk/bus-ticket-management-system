using System;
using System.Data;
using Microsoft.Data.SqlClient;
using BusTicketingSystem.Database;

namespace BusTicketingSystem.Services
{
    /// <summary>
    /// Database logic for trip schedules (TRIP table) and their lookup lists.
    /// </summary>
    public static class TripService
    {
        /// <summary>
        /// Returns routes for the route drop-down as route_id and display_name.
        /// </summary>
        public static DataTable GetRoutes()
        {
            const string sql = @"
                SELECT
                    route_id,
                    origin + ' -> ' + destination AS display_name
                FROM ROUTE
                ORDER BY origin ASC, destination ASC";

            var db = new DbConnection();
            return db.ExecuteQuery(sql);
        }

        /// <summary>
        /// Returns buses for the bus drop-down as bus_id and display_name.
        /// </summary>
        public static DataTable GetBuses()
        {
            const string sql = @"
                SELECT
                    b.bus_id,
                    b.coach_no + ' - ' + bt.type_name + ' (' + CAST(b.total_seats AS VARCHAR(10)) + ' seats)' AS display_name
                FROM BUS b
                INNER JOIN BUS_TYPE bt ON b.type_id = bt.type_id
                ORDER BY b.coach_no ASC";

            var db = new DbConnection();
            return db.ExecuteQuery(sql);
        }

        /// <summary>
        /// Returns scheduled trips, filtered by the optional search keyword.
        /// </summary>
        public static DataTable SearchTrips(string? keyword)
        {
            const string sql = @"
                SELECT
                    t.trip_id AS [Trip ID],
                    t.route_id AS [route_id],
                    t.bus_id AS [bus_id],
                    r.origin AS [Origin],
                    r.destination AS [Destination],
                    b.coach_no AS [Coach No],
                    bt.type_name AS [Bus Type],
                    t.departure_time AS [Departure],
                    t.arrival_time AS [Arrival]
                FROM TRIP t
                INNER JOIN ROUTE r ON t.route_id = r.route_id
                INNER JOIN BUS b ON t.bus_id = b.bus_id
                INNER JOIN BUS_TYPE bt ON b.type_id = bt.type_id
                WHERE (@keyword = ''
                    OR CAST(t.trip_id AS VARCHAR(20)) LIKE @pattern
                    OR r.origin LIKE @pattern
                    OR r.destination LIKE @pattern
                    OR b.coach_no LIKE @pattern
                    OR bt.type_name LIKE @pattern)
                ORDER BY t.departure_time ASC, t.trip_id ASC";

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
        /// Inserts a new trip and returns the number of rows added.
        /// </summary>
        public static void AddTrip(int routeId, int busId, DateTime departure, DateTime arrival)
        {
            const string sql = @"
                INSERT INTO TRIP (route_id, bus_id, departure_time, arrival_time)
                VALUES (@routeId, @busId, @departureTime, @arrivalTime)";

            var db = new DbConnection();
            db.ExecuteNonQuery(sql, BuildTripParameters(routeId, busId, departure, arrival));
        }

        /// <summary>
        /// Updates the route, bus, and times of an existing trip.
        /// </summary>
        public static void UpdateTrip(int tripId, int routeId, int busId, DateTime departure, DateTime arrival)
        {
            const string sql = @"
                UPDATE TRIP
                SET route_id = @routeId,
                    bus_id = @busId,
                    departure_time = @departureTime,
                    arrival_time = @arrivalTime
                WHERE trip_id = @tripId";

            var db = new DbConnection();
            db.ExecuteNonQuery(sql, BuildTripParameters(routeId, busId, departure, arrival, tripId));
        }

        /// <summary>
        /// Deletes a trip by its Trip ID.
        /// </summary>
        public static void DeleteTrip(int tripId)
        {
            var db = new DbConnection();
            db.ExecuteNonQuery("DELETE FROM TRIP WHERE trip_id = @tripId", new[]
            {
                new SqlParameter("@tripId", SqlDbType.Int) { Value = tripId }
            });
        }

        private static SqlParameter[] BuildTripParameters(
            int routeId,
            int busId,
            DateTime departure,
            DateTime arrival,
            int? tripId = null)
        {
            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@routeId", SqlDbType.Int) { Value = routeId },
                new SqlParameter("@busId", SqlDbType.Int) { Value = busId },
                new SqlParameter("@departureTime", SqlDbType.DateTime) { Value = departure },
                new SqlParameter("@arrivalTime", SqlDbType.DateTime) { Value = arrival }
            };

            if (tripId.HasValue)
            {
                parameters.Add(new SqlParameter("@tripId", SqlDbType.Int) { Value = tripId.Value });
            }

            return parameters.ToArray();
        }
    }
}
