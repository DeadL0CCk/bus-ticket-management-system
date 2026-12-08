using System;

namespace BusTicketingSystem.Entities
{
    /// <summary>
    /// Abstract base class representing a bus coach and its fare calculation behavior.
    /// </summary>
    public abstract class Bus
    {
        public int BusId { get; }
        public int TypeId { get; }
        public string CoachNo { get; }
        public int TotalSeats { get; }
        public string TypeName { get; }
        public decimal FareMultiplier { get; }

        protected Bus(
            int busId,
            int typeId,
            string coachNo,
            int totalSeats,
            string typeName,
            decimal fareMultiplier)
        {
            BusId = busId;
            TypeId = typeId;
            CoachNo = coachNo;
            TotalSeats = totalSeats;
            TypeName = typeName;
            FareMultiplier = fareMultiplier;
        }

        /// <summary>
        /// Computes the final ticket fare from a route's base fare.
        /// </summary>
        public abstract decimal CalculateFare(decimal baseFare);

        public static Bus Create(
            int busId,
            int typeId,
            string coachNo,
            int totalSeats,
            string typeName,
            decimal fareMultiplier)
        {
            if (typeName.Contains("Non", StringComparison.OrdinalIgnoreCase) || fareMultiplier <= 1.00m)
            {
                return new NonACBus(busId, typeId, coachNo, totalSeats, typeName, fareMultiplier);
            }

            return new ACBus(busId, typeId, coachNo, totalSeats, typeName, fareMultiplier);
        }
    }

    public sealed class ACBus : Bus
    {
        public ACBus(
            int busId,
            int typeId,
            string coachNo,
            int totalSeats,
            string typeName = "AC",
            decimal fareMultiplier = 1.50m)
            : base(busId, typeId, coachNo, totalSeats, typeName, fareMultiplier)
        {
        }

        public override decimal CalculateFare(decimal baseFare)
        {
            decimal multiplier = FareMultiplier > 0m ? FareMultiplier : 1.50m;
            return Math.Round(baseFare * multiplier, 2, MidpointRounding.AwayFromZero);
        }
    }

    public sealed class NonACBus : Bus
    {
        public NonACBus(
            int busId,
            int typeId,
            string coachNo,
            int totalSeats,
            string typeName = "Non-AC",
            decimal fareMultiplier = 1.00m)
            : base(busId, typeId, coachNo, totalSeats, typeName, fareMultiplier)
        {
        }

        public override decimal CalculateFare(decimal baseFare)
        {
            decimal multiplier = FareMultiplier > 0m ? FareMultiplier : 1.00m;
            return Math.Round(baseFare * multiplier, 2, MidpointRounding.AwayFromZero);
        }
    }
}
