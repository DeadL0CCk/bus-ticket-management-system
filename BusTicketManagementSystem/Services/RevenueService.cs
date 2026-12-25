using System;
using System.Data;
using Microsoft.Data.SqlClient;
using BusTicketingSystem.Database;

namespace BusTicketingSystem.Services
{
    /// <summary>
    /// Summary numbers shown at the top of the revenue report.
    /// </summary>
    public sealed class RevenueSummary
    {
        public decimal TotalRevenue { get; }
        public int TotalBookedTickets { get; }
        public int CancelledRefundedCount { get; }

        public RevenueSummary(decimal totalRevenue, int totalBookedTickets, int cancelledRefundedCount)
        {
            TotalRevenue = totalRevenue;
            TotalBookedTickets = totalBookedTickets;
            CancelledRefundedCount = cancelledRefundedCount;
        }
    }

    /// <summary>
    /// Database logic for the revenue report (TICKET, PAYMENT, TRIP, ROUTE, BUS tables).
    /// </summary>
    public static class RevenueService
    {
        /// <summary>
        /// Returns total revenue, booked tickets, and cancelled/refunded tickets.
        /// Pass allTime = true to ignore the date range.
        /// </summary>
        public static RevenueSummary GetSummary(bool allTime, DateTime fromDate, DateTime toDateExclusive)
        {
            const string kpiSql = @"
                SELECT
                    ISNULL(SUM(CASE WHEN p.status = 'Paid' THEN p.amount ELSE 0 END), 0) AS TotalRevenue,
                    COUNT(DISTINCT CASE WHEN tk.status = 'Booked' THEN tk.ticket_id END) AS TotalBookedTickets,
                    COUNT(DISTINCT CASE WHEN tk.status = 'Cancelled' OR p.status = 'Refunded' THEN tk.ticket_id END) AS CancelledRefundedCount
                FROM TICKET tk
                LEFT JOIN PAYMENT p ON tk.ticket_id = p.ticket_id
                WHERE (@allTime = 1 OR (tk.booked_at >= @fromDate AND tk.booked_at < @toDateExclusive))";

            var db = new DbConnection();
            DataTable kpiTable = db.ExecuteQuery(kpiSql, BuildRangeParameters(allTime, fromDate, toDateExclusive));

            if (kpiTable.Rows.Count == 0)
            {
                return new RevenueSummary(0m, 0, 0);
            }

            DataRow kpi = kpiTable.Rows[0];
            return new RevenueSummary(
                Convert.ToDecimal(kpi["TotalRevenue"]),
                Convert.ToInt32(kpi["TotalBookedTickets"]),
                Convert.ToInt32(kpi["CancelledRefundedCount"]));
        }

        /// <summary>
        /// Returns revenue grouped by route, coach, and bus type.
        /// </summary>
        public static DataTable GetBreakdown(bool allTime, DateTime fromDate, DateTime toDateExclusive)
        {
            const string breakdownSql = @"
                SELECT
                    r.origin + ' -> ' + r.destination AS [Route],
                    b.coach_no AS [Coach No],
                    bt.type_name AS [Bus Type],
                    COUNT(DISTINCT t.trip_id) AS [Trips],
                    COUNT(DISTINCT CASE WHEN tk.status = 'Booked' THEN tk.ticket_id END) AS [Booked Tickets],
                    COUNT(DISTINCT CASE WHEN tk.status = 'Cancelled' OR p.status = 'Refunded' THEN tk.ticket_id END) AS [Cancelled / Refunded],
                    ISNULL(SUM(CASE WHEN p.status = 'Paid' THEN p.amount ELSE 0 END), 0) AS [Total Revenue]
                FROM TRIP t
                INNER JOIN ROUTE r ON t.route_id = r.route_id
                INNER JOIN BUS b ON t.bus_id = b.bus_id
                INNER JOIN BUS_TYPE bt ON b.type_id = bt.type_id
                LEFT JOIN TICKET tk ON tk.trip_id = t.trip_id
                LEFT JOIN PAYMENT p ON tk.ticket_id = p.ticket_id
                WHERE (@allTime = 1 OR (tk.booked_at >= @fromDate AND tk.booked_at < @toDateExclusive))
                GROUP BY r.origin, r.destination, b.coach_no, bt.type_name
                ORDER BY [Total Revenue] DESC, [Route] ASC, [Coach No] ASC";

            var db = new DbConnection();
            return db.ExecuteQuery(breakdownSql, BuildRangeParameters(allTime, fromDate, toDateExclusive));
        }

        private static SqlParameter[] BuildRangeParameters(bool allTime, DateTime fromDate, DateTime toDateExclusive)
        {
            return new[]
            {
                new SqlParameter("@allTime", SqlDbType.Bit) { Value = allTime },
                new SqlParameter("@fromDate", SqlDbType.DateTime) { Value = fromDate },
                new SqlParameter("@toDateExclusive", SqlDbType.DateTime) { Value = toDateExclusive }
            };
        }
    }
}
