using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Linq;
using BusTicketingSystem.Database;
using BusTicketingSystem.Entities;

namespace BusTicketingSystem.Services
{
    /// <summary>
    /// Trip details for the booking form: route, bus, and computed fare.
    /// </summary>
    public sealed class TripDetails
    {
        public int TripId { get; }
        public string Origin { get; }
        public string Destination { get; }
        public DateTime DepartureTime { get; }
        public Bus Bus { get; }
        public decimal Fare { get; }

        public string RouteSummary => $"{Origin} -> {Destination}";

        public TripDetails(int tripId, string origin, string destination, DateTime departureTime, Bus bus, decimal fare)
        {
            TripId = tripId;
            Origin = origin;
            Destination = destination;
            DepartureTime = departureTime;
            Bus = bus;
            Fare = fare;
        }
    }

    /// <summary>
    /// Result of looking up a User ID before a booking.
    /// </summary>
    public sealed class PassengerLookupResult
    {
        public bool Found { get; }
        public string Role { get; }
        public string FullName { get; }

        public PassengerLookupResult(bool found, string role, string fullName)
        {
            Found = found;
            Role = role;
            FullName = fullName;
        }
    }

    /// <summary>
    /// Database logic for booking seats: trip details, seats, passenger lookup, and ticket/payment insert.
    /// </summary>
    public static class BookingService
    {
        /// <summary>
        /// Returns the route, bus, departure time, and fare for a trip. Returns null when the trip does not exist.
        /// </summary>
        public static TripDetails? GetTripDetails(int tripId)
        {
            const string tripSql = @"
                SELECT
                    t.trip_id, t.bus_id, t.departure_time,
                    r.origin, r.destination, r.base_fare,
                    b.type_id, b.coach_no, b.total_seats,
                    bt.type_name, bt.fare_multiplier
                FROM TRIP t
                INNER JOIN ROUTE r ON t.route_id = r.route_id
                INNER JOIN BUS b ON t.bus_id = b.bus_id
                INNER JOIN BUS_TYPE bt ON b.type_id = bt.type_id
                WHERE t.trip_id = @tripId";

            var db = new DbConnection();
            DataTable tripTable = db.ExecuteQuery(tripSql, new[]
            {
                new SqlParameter("@tripId", SqlDbType.Int) { Value = tripId }
            });

            if (tripTable.Rows.Count == 0)
            {
                return null;
            }

            DataRow tripRow = tripTable.Rows[0];
            int busId = Convert.ToInt32(tripRow["bus_id"]);
            int typeId = Convert.ToInt32(tripRow["type_id"]);
            string coachNo = Convert.ToString(tripRow["coach_no"]) ?? string.Empty;
            int totalSeats = Convert.ToInt32(tripRow["total_seats"]);
            string typeName = Convert.ToString(tripRow["type_name"]) ?? string.Empty;
            decimal fareMultiplier = Convert.ToDecimal(tripRow["fare_multiplier"]);
            decimal baseFare = Convert.ToDecimal(tripRow["base_fare"]);
            string origin = Convert.ToString(tripRow["origin"]) ?? string.Empty;
            string destination = Convert.ToString(tripRow["destination"]) ?? string.Empty;
            DateTime departureTime = Convert.ToDateTime(tripRow["departure_time"]);

            Bus bus = Bus.Create(busId, typeId, coachNo, totalSeats, typeName, fareMultiplier);
            decimal fare = bus.CalculateFare(baseFare);

            return new TripDetails(tripId, origin, destination, departureTime, bus, fare);
        }

        /// <summary>
        /// Returns all seats of a bus for a trip. A seat is marked booked when a Booked ticket uses it.
        /// </summary>
        public static List<Seat> GetSeats(int tripId, int busId)
        {
            const string seatSql = @"
                SELECT
                    s.seat_id,
                    s.seat_no,
                    CASE WHEN EXISTS (
                        SELECT 1 FROM TICKET tk
                        WHERE tk.trip_id = @tripId AND tk.seat_id = s.seat_id AND tk.status = 'Booked'
                    ) THEN 1 ELSE 0 END AS is_booked
                FROM SEAT s
                WHERE s.bus_id = @busId
                ORDER BY s.seat_id ASC";

            var db = new DbConnection();
            DataTable seatTable = db.ExecuteQuery(seatSql, new[]
            {
                new SqlParameter("@tripId", SqlDbType.Int) { Value = tripId },
                new SqlParameter("@busId", SqlDbType.Int) { Value = busId }
            });

            var seats = new List<Seat>(seatTable.Rows.Count);
            foreach (DataRow seatRow in seatTable.Rows)
            {
                seats.Add(new Seat(
                    Convert.ToInt32(seatRow["seat_id"]),
                    busId,
                    Convert.ToString(seatRow["seat_no"]) ?? string.Empty,
                    Convert.ToInt32(seatRow["is_booked"]) == 1));
            }

            return seats;
        }

        /// <summary>
        /// Looks up a user by ID and returns their role and name.
        /// </summary>
        public static PassengerLookupResult LookupPassenger(int userId)
        {
            const string lookupSql = @"
                SELECT u.full_name, l.role
                FROM USERS u
                INNER JOIN LOGINS l ON u.user_id = l.user_id
                WHERE u.user_id = @userId";

            var db = new DbConnection();
            DataTable dt = db.ExecuteQuery(lookupSql, new[]
            {
                new SqlParameter("@userId", SqlDbType.Int) { Value = userId }
            });

            if (dt.Rows.Count == 0)
            {
                return new PassengerLookupResult(false, string.Empty, string.Empty);
            }

            string role = (Convert.ToString(dt.Rows[0]["role"]) ?? string.Empty).Trim();
            string fullName = Convert.ToString(dt.Rows[0]["full_name"]) ?? string.Empty;
            return new PassengerLookupResult(true, role, fullName);
        }

        /// <summary>
        /// Books every selected seat in one transaction: one TICKET ('Booked') and one
        /// PAYMENT ('Paid') per seat. Any failure rolls the whole booking back.
        /// </summary>
        public static (Payment Payment, List<string> TicketLines) BookSeats(
            int passengerId,
            int? issuedBy,
            int tripId,
            IReadOnlyList<(int SeatId, string SeatNo)> seats,
            decimal farePerSeat,
            string paymentMethod,
            string passengerInfo,
            string routeSummary,
            string coachNo,
            DateTime departureTime)
        {
            const string insertTicketSql = @"
                INSERT INTO TICKET (passenger_id, issued_by, trip_id, seat_id, fare, status)
                OUTPUT INSERTED.ticket_id
                VALUES (@passengerId, @issuedBy, @tripId, @seatId, @fare, 'Booked')";

            const string insertPaymentSql = @"
                INSERT INTO PAYMENT (ticket_id, amount, method, status)
                OUTPUT INSERTED.payment_id, INSERTED.paid_at
                VALUES (@ticketId, @amount, @method, 'Paid')";

            var db = new DbConnection();
            var ticketLines = new List<string>();
            int firstTicketId = 0;
            int firstPaymentId = 0;
            DateTime firstPaidAt = DateTime.Now;

            db.ExecuteInTransaction((conn, transaction) =>
            {
                foreach ((int seatId, string seatNo) in seats)
                {
                    int ticketId;
                    using (var ticketCmd = new SqlCommand(insertTicketSql, conn, transaction))
                    {
                        ticketCmd.Parameters.Add("@passengerId", SqlDbType.Int).Value = passengerId;
                        ticketCmd.Parameters.Add("@issuedBy", SqlDbType.Int).Value = (object?)issuedBy ?? DBNull.Value;
                        ticketCmd.Parameters.Add("@tripId", SqlDbType.Int).Value = tripId;
                        ticketCmd.Parameters.Add("@seatId", SqlDbType.Int).Value = seatId;
                        SqlParameter fareParam = ticketCmd.Parameters.Add("@fare", SqlDbType.Decimal);
                        fareParam.Precision = 10;
                        fareParam.Scale = 2;
                        fareParam.Value = farePerSeat;

                        ticketId = Convert.ToInt32(ticketCmd.ExecuteScalar());
                    }

                    int paymentId;
                    DateTime paidAt;
                    using (var paymentCmd = new SqlCommand(insertPaymentSql, conn, transaction))
                    {
                        paymentCmd.Parameters.Add("@ticketId", SqlDbType.Int).Value = ticketId;
                        SqlParameter amountParam = paymentCmd.Parameters.Add("@amount", SqlDbType.Decimal);
                        amountParam.Precision = 10;
                        amountParam.Scale = 2;
                        amountParam.Value = farePerSeat;
                        paymentCmd.Parameters.Add("@method", SqlDbType.VarChar, 20).Value = paymentMethod;

                        using SqlDataReader reader = paymentCmd.ExecuteReader();
                        if (!reader.Read())
                        {
                            throw new InvalidOperationException("Payment record could not be created.");
                        }

                        paymentId = Convert.ToInt32(reader["payment_id"]);
                        paidAt = Convert.ToDateTime(reader["paid_at"]);
                    }

                    if (ticketLines.Count == 0)
                    {
                        firstTicketId = ticketId;
                        firstPaymentId = paymentId;
                        firstPaidAt = paidAt;
                    }

                    ticketLines.Add($"Ticket #{ticketId} | Seat {seatNo} | BDT {farePerSeat:N2} | Payment #{paymentId}");
                }
            });

            var payment = new Payment(
                firstPaymentId,
                firstTicketId,
                seats.Count * farePerSeat,
                paymentMethod,
                "Paid",
                firstPaidAt,
                passengerInfo,
                routeSummary,
                coachNo,
                string.Join(", ", seats.Select(s => s.SeatNo)),
                departureTime);

            return (payment, ticketLines);
        }
    }
}
