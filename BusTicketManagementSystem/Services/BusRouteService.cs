using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using BusTicketingSystem.Database;

namespace BusTicketingSystem.Services
{
    /// <summary>
    /// Database logic for buses, bus seats, and routes (BUS, SEAT, ROUTE, BUS_TYPE tables).
    /// </summary>
    public static class BusRouteService
    {
        // ==================== BUSES ====================

        /// <summary>
        /// Returns bus types for the type drop-down.
        /// </summary>
        public static DataTable GetBusTypes()
        {
            const string sql = @"
                SELECT type_id, type_name, fare_multiplier,
                       type_name + ' (' + CAST(fare_multiplier AS VARCHAR(10)) + 'x)' AS display_name
                FROM BUS_TYPE
                ORDER BY type_id ASC";

            var db = new DbConnection();
            return db.ExecuteQuery(sql);
        }

        /// <summary>
        /// Returns buses, filtered by the optional search keyword.
        /// </summary>
        public static DataTable SearchBuses(string? keyword)
        {
            const string sql = @"
                SELECT
                    b.bus_id AS [Bus ID],
                    b.type_id AS [type_id],
                    b.coach_no AS [Coach No],
                    bt.type_name AS [Bus Type],
                    bt.fare_multiplier AS [Multiplier],
                    b.total_seats AS [Total Seats]
                FROM BUS b
                INNER JOIN BUS_TYPE bt ON b.type_id = bt.type_id
                WHERE (@keyword = ''
                    OR b.coach_no LIKE @pattern
                    OR bt.type_name LIKE @pattern
                    OR CAST(b.bus_id AS VARCHAR(20)) LIKE @pattern)
                ORDER BY b.bus_id ASC";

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
        /// Inserts a bus and generates its seats in one transaction.
        /// </summary>
        public static void AddBus(int typeId, string coachNo, int totalSeats, int seatsPerRow)
        {
            const string insertBusSql = @"
                INSERT INTO BUS (type_id, coach_no, total_seats)
                OUTPUT INSERTED.bus_id
                VALUES (@typeId, @coachNo, @totalSeats)";

            var db = new DbConnection();
            db.ExecuteInTransaction((conn, transaction) =>
            {
                int newBusId;
                using (var busCmd = new SqlCommand(insertBusSql, conn, transaction))
                {
                    busCmd.Parameters.Add("@typeId", SqlDbType.Int).Value = typeId;
                    busCmd.Parameters.Add("@coachNo", SqlDbType.VarChar, 50).Value = coachNo;
                    busCmd.Parameters.Add("@totalSeats", SqlDbType.Int).Value = totalSeats;
                    newBusId = Convert.ToInt32(busCmd.ExecuteScalar());
                }

                InsertSeats(conn, transaction, newBusId, GenerateSeatLabels(totalSeats, seatsPerRow), 0);
            });
        }

        /// <summary>
        /// Returns the total seats of a bus, or 0 when the bus does not exist.
        /// </summary>
        public static int GetTotalSeats(int busId)
        {
            var db = new DbConnection();
            object? value = db.ExecuteScalar(
                "SELECT total_seats FROM BUS WHERE bus_id = @busId",
                new[] { new SqlParameter("@busId", SqlDbType.Int) { Value = busId } });

            return value == null || value == DBNull.Value ? 0 : Convert.ToInt32(value);
        }

        /// <summary>
        /// Updates a bus. When totalSeats is larger than currentTotalSeats, the extra seats are added.
        /// </summary>
        public static void UpdateBus(int busId, int typeId, string coachNo, int totalSeats, int currentTotalSeats, int seatsPerRow)
        {
            const string updateBusSql = @"
                UPDATE BUS
                SET type_id = @typeId, coach_no = @coachNo, total_seats = @totalSeats
                WHERE bus_id = @busId";

            var db = new DbConnection();
            db.ExecuteInTransaction((conn, transaction) =>
            {
                using (var cmd = new SqlCommand(updateBusSql, conn, transaction))
                {
                    cmd.Parameters.Add("@typeId", SqlDbType.Int).Value = typeId;
                    cmd.Parameters.Add("@coachNo", SqlDbType.VarChar, 50).Value = coachNo;
                    cmd.Parameters.Add("@totalSeats", SqlDbType.Int).Value = totalSeats;
                    cmd.Parameters.Add("@busId", SqlDbType.Int).Value = busId;
                    cmd.ExecuteNonQuery();
                }

                if (totalSeats > currentTotalSeats)
                {
                    IReadOnlyList<string> allLabels = GenerateSeatLabels(totalSeats, seatsPerRow);
                    InsertSeats(conn, transaction, busId, allLabels, currentTotalSeats);
                }
            });
        }

        /// <summary>
        /// Deletes a bus and its seats in one transaction.
        /// </summary>
        public static void DeleteBus(int busId)
        {
            var db = new DbConnection();
            db.ExecuteInTransaction((conn, transaction) =>
            {
                using var seatCmd = new SqlCommand("DELETE FROM SEAT WHERE bus_id = @busId", conn, transaction);
                seatCmd.Parameters.Add("@busId", SqlDbType.Int).Value = busId;
                seatCmd.ExecuteNonQuery();

                using var busCmd = new SqlCommand("DELETE FROM BUS WHERE bus_id = @busId", conn, transaction);
                busCmd.Parameters.Add("@busId", SqlDbType.Int).Value = busId;
                busCmd.ExecuteNonQuery();
            });
        }

        // ==================== ROUTES ====================

        /// <summary>
        /// Returns routes, filtered by the optional search keyword.
        /// </summary>
        public static DataTable SearchRoutes(string? keyword)
        {
            const string sql = @"
                SELECT
                    route_id AS [Route ID],
                    origin AS [Origin],
                    destination AS [Destination],
                    distance_km AS [Distance (km)],
                    base_fare AS [Base Fare]
                FROM ROUTE
                WHERE (@keyword = ''
                    OR origin LIKE @pattern
                    OR destination LIKE @pattern
                    OR CAST(route_id AS VARCHAR(20)) LIKE @pattern)
                ORDER BY route_id ASC";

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
        /// Inserts a new route.
        /// </summary>
        public static void AddRoute(string origin, string destination, decimal distanceKm, decimal baseFare)
        {
            const string sql = @"
                INSERT INTO ROUTE (origin, destination, distance_km, base_fare)
                VALUES (@origin, @destination, @distanceKm, @baseFare)";

            var db = new DbConnection();
            db.ExecuteNonQuery(sql, BuildRouteParameters(origin, destination, distanceKm, baseFare));
        }

        /// <summary>
        /// Updates an existing route.
        /// </summary>
        public static void UpdateRoute(int routeId, string origin, string destination, decimal distanceKm, decimal baseFare)
        {
            const string sql = @"
                UPDATE ROUTE
                SET origin = @origin, destination = @destination, distance_km = @distanceKm, base_fare = @baseFare
                WHERE route_id = @routeId";

            var db = new DbConnection();
            db.ExecuteNonQuery(sql, BuildRouteParameters(origin, destination, distanceKm, baseFare, routeId));
        }

        /// <summary>
        /// Deletes a route by its Route ID.
        /// </summary>
        public static void DeleteRoute(int routeId)
        {
            var db = new DbConnection();
            db.ExecuteNonQuery("DELETE FROM ROUTE WHERE route_id = @routeId", new[]
            {
                new SqlParameter("@routeId", SqlDbType.Int) { Value = routeId }
            });
        }

        // ==================== HELPERS ====================

        /// <summary>
        /// Builds row-first seat names such as A1, A2, A3, B1, B2, B3, ... using the given seats per row.
        /// </summary>
        private static IReadOnlyList<string> GenerateSeatLabels(int totalSeats, int seatsPerRow)
        {
            var labels = new List<string>(totalSeats);
            for (int i = 0; i < totalSeats; i++)
            {
                int rowIndex = i / seatsPerRow;
                int colIndex = i % seatsPerRow;
                string rowPrefix = rowIndex < 26
                    ? ((char)('A' + rowIndex)).ToString()
                    : $"R{rowIndex + 1}-";
                labels.Add($"{rowPrefix}{colIndex + 1}");
            }

            return labels;
        }

        /// <summary>
        /// Inserts seat rows starting at startIndex. Used by both AddBus and UpdateBus.
        /// </summary>
        private static void InsertSeats(
            SqlConnection conn,
            SqlTransaction transaction,
            int busId,
            IReadOnlyList<string> seatLabels,
            int startIndex)
        {
            const string insertSeatSql = @"
                INSERT INTO SEAT (bus_id, seat_no)
                VALUES (@busId, @seatNo)";

            using var seatCmd = new SqlCommand(insertSeatSql, conn, transaction);
            seatCmd.Parameters.Add("@busId", SqlDbType.Int).Value = busId;
            SqlParameter seatNoParam = seatCmd.Parameters.Add("@seatNo", SqlDbType.VarChar, 10);

            for (int i = startIndex; i < seatLabels.Count; i++)
            {
                seatNoParam.Value = seatLabels[i];
                seatCmd.ExecuteNonQuery();
            }
        }

        private static SqlParameter[] BuildRouteParameters(
            string origin,
            string destination,
            decimal distanceKm,
            decimal baseFare,
            int? routeId = null)
        {
            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@origin", SqlDbType.VarChar, 100) { Value = origin },
                new SqlParameter("@destination", SqlDbType.VarChar, 100) { Value = destination },
                new SqlParameter("@distanceKm", SqlDbType.Decimal) { Precision = 10, Scale = 2, Value = distanceKm },
                new SqlParameter("@baseFare", SqlDbType.Decimal) { Precision = 10, Scale = 2, Value = baseFare }
            };

            if (routeId.HasValue)
            {
                parameters.Add(new SqlParameter("@routeId", SqlDbType.Int) { Value = routeId.Value });
            }

            return parameters.ToArray();
        }
    }
}
