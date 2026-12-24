using System;
using System.Text;

namespace BusTicketingSystem.Entities
{
    public class Route
    {
        public int RouteId { get; }
        public string Origin { get; }
        public string Destination { get; }
        public decimal DistanceKm { get; }
        public decimal BaseFare { get; }

        public Route(int routeId, string origin, string destination, decimal distanceKm, decimal baseFare)
        {
            RouteId = routeId;
            Origin = origin;
            Destination = destination;
            DistanceKm = distanceKm;
            BaseFare = baseFare;
        }

        public override string ToString() => $"{Origin} -> {Destination}";
    }

    public class Trip
    {
        public int TripId { get; }
        public int RouteId { get; }
        public int BusId { get; }
        public DateTime DepartureTime { get; }
        public DateTime ArrivalTime { get; }

        public Trip(int tripId, int routeId, int busId, DateTime departureTime, DateTime arrivalTime)
        {
            TripId = tripId;
            RouteId = routeId;
            BusId = busId;
            DepartureTime = departureTime;
            ArrivalTime = arrivalTime;
        }
    }

    public class Seat
    {
        public int SeatId { get; }
        public int BusId { get; }
        public string SeatNo { get; }
        public bool IsBooked { get; set; }

        public Seat(int seatId, int busId, string seatNo, bool isBooked = false)
        {
            SeatId = seatId;
            BusId = busId;
            SeatNo = seatNo;
            IsBooked = isBooked;
        }
    }

    public class Ticket
    {
        public int TicketId { get; }
        public int PassengerId { get; }
        public int? IssuedBy { get; }
        public int TripId { get; }
        public int SeatId { get; }
        public decimal Fare { get; }
        public string Status { get; }
        public DateTime BookedAt { get; }
        public DateTime? BoardedAt { get; private set; }
        public int? BoardedBy { get; private set; }
        public bool IsBoarded => BoardedAt.HasValue;

        public Ticket(
            int ticketId,
            int passengerId,
            int? issuedBy,
            int tripId,
            int seatId,
            decimal fare,
            string status,
            DateTime bookedAt,
            DateTime? boardedAt = null,
            int? boardedBy = null)
        {
            TicketId = ticketId;
            PassengerId = passengerId;
            IssuedBy = issuedBy;
            TripId = tripId;
            SeatId = seatId;
            Fare = fare;
            Status = status;
            BookedAt = bookedAt;
            BoardedAt = boardedAt;
            BoardedBy = boardedBy;
        }

        /// <summary>
        /// Checks in the passenger for boarding. Only Counter Staff can board a ticket,
        /// and only an active 'Booked' ticket that has not been boarded yet.
        /// </summary>
        public void Board(User staff)
        {
            if (staff == null)
            {
                throw new ArgumentNullException(nameof(staff));
            }

            if (!staff.CanBoardPassengers)
            {
                throw new InvalidOperationException("Only Counter Staff can check in a passenger.");
            }

            if (!string.Equals(Status, "Booked", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException($"Ticket #{TicketId} is '{Status}' and cannot be checked in.");
            }

            if (IsBoarded)
            {
                throw new InvalidOperationException($"Ticket #{TicketId} is already checked in.");
            }

            BoardedAt = DateTime.Now;
            BoardedBy = staff.UserId;
        }
    }

    public class Payment : IBillable
    {
        public int PaymentId { get; }
        public int TicketId { get; }
        public decimal Amount { get; }
        public string Method { get; }
        public string Status { get; }
        public DateTime PaidAt { get; }

        public string PassengerInfo { get; }
        public string RouteSummary { get; }
        public string CoachNo { get; }
        public string SeatNo { get; }
        public DateTime? DepartureTime { get; }

        public Payment(
            int paymentId,
            int ticketId,
            decimal amount,
            string method,
            string status,
            DateTime paidAt,
            string passengerInfo = "",
            string routeSummary = "",
            string coachNo = "",
            string seatNo = "",
            DateTime? departureTime = null)
        {
            PaymentId = paymentId;
            TicketId = ticketId;
            Amount = amount;
            Method = method;
            Status = status;
            PaidAt = paidAt;
            PassengerInfo = passengerInfo;
            RouteSummary = routeSummary;
            CoachNo = coachNo;
            SeatNo = seatNo;
            DepartureTime = departureTime;
        }

        public string PrintReceipt()
        {
            var sb = new StringBuilder();
            sb.AppendLine("======================================");
            sb.AppendLine("      BUS TICKETING SYSTEM RECEIPT    ");
            sb.AppendLine("======================================");
            sb.AppendLine($"Payment ID   : {PaymentId}");
            sb.AppendLine($"Ticket ID    : {TicketId}");
            if (!string.IsNullOrWhiteSpace(PassengerInfo))
            {
                sb.AppendLine($"Passenger    : {PassengerInfo}");
            }
            if (!string.IsNullOrWhiteSpace(RouteSummary))
            {
                sb.AppendLine($"Route        : {RouteSummary}");
            }
            if (!string.IsNullOrWhiteSpace(CoachNo))
            {
                sb.AppendLine($"Coach / Seat : {CoachNo} | Seat {SeatNo}");
            }
            if (DepartureTime.HasValue)
            {
                sb.AppendLine($"Departure    : {DepartureTime.Value:dd MMM yyyy, hh:mm tt}");
            }
            sb.AppendLine($"Amount Paid  : BDT {Amount:N2}");
            sb.AppendLine($"Method       : {Method}");
            sb.AppendLine($"Status       : {Status}");
            sb.AppendLine($"Paid At      : {PaidAt:dd MMM yyyy, hh:mm tt}");
            sb.AppendLine("======================================");
            return sb.ToString();
        }
    }
}
