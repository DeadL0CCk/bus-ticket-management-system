using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;
using BusTicketingSystem.Database;
using BusTicketingSystem.Entities;

namespace BusTicketingSystem.Forms
{
    public partial class RevenueReportForm : Form
    {
        private readonly User _currentUser;

        public RevenueReportForm(User currentUser)
        {
            _currentUser = currentUser ?? throw new ArgumentNullException(nameof(currentUser));
            InitializeComponent();
            lblUserInfo.Text = DashboardHelper.FormatUserHeader(_currentUser);

            dtpFrom.Value = DateTime.Today.AddDays(-30);
            dtpTo.Value = DateTime.Today;
        }

        private void RevenueReportForm_Load(object? sender, EventArgs e)
        {
            LoadReport(allTime: false);
        }

        private void btnApplyFilter_Click(object? sender, EventArgs e)
        {
            if (dtpTo.Value.Date < dtpFrom.Value.Date)
            {
                MessageBox.Show(
                    "The 'To' date must be on or after the 'From' date.",
                    "Invalid Date Range",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                dtpTo.Focus();
                return;
            }

            LoadReport(allTime: false);
        }

        private void btnAllTime_Click(object? sender, EventArgs e)
        {
            LoadReport(allTime: true);
        }

        private void btnClose_Click(object? sender, EventArgs e)
        {
            this.Close();
        }

        private void LoadReport(bool allTime)
        {
            try
            {
                DateTime fromDate = dtpFrom.Value.Date;
                DateTime toDateExclusive = dtpTo.Value.Date.AddDays(1);

                var db = new DbConnection();

                const string kpiSql = @"
                    SELECT
                        ISNULL(SUM(CASE WHEN p.status = 'Paid' THEN p.amount ELSE 0 END), 0) AS TotalRevenue,
                        COUNT(DISTINCT CASE WHEN tk.status = 'Booked' THEN tk.ticket_id END) AS TotalBookedTickets,
                        COUNT(DISTINCT CASE WHEN tk.status = 'Cancelled' OR p.status = 'Refunded' THEN tk.ticket_id END) AS CancelledRefundedCount
                    FROM TICKET tk
                    LEFT JOIN PAYMENT p ON tk.ticket_id = p.ticket_id
                    WHERE (@allTime = 1 OR (tk.booked_at >= @fromDate AND tk.booked_at < @toDateExclusive))";

                DataTable kpiTable = db.ExecuteQuery(kpiSql, BuildRangeParameters(allTime, fromDate, toDateExclusive));
                if (kpiTable.Rows.Count > 0)
                {
                    DataRow kpi = kpiTable.Rows[0];
                    decimal revenue = Convert.ToDecimal(kpi["TotalRevenue"]);
                    int booked = Convert.ToInt32(kpi["TotalBookedTickets"]);
                    int cancelled = Convert.ToInt32(kpi["CancelledRefundedCount"]);

                    lblRevenueValue.Text = $"BDT {revenue:N2}";
                    lblBookedValue.Text = booked.ToString("N0");
                    lblCancelledValue.Text = cancelled.ToString("N0");
                }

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
                    LEFT JOIN TICKET tk ON t.trip_id = tk.trip_id
                        AND (@allTime = 1 OR (tk.booked_at >= @fromDate AND tk.booked_at < @toDateExclusive))
                    LEFT JOIN PAYMENT p ON tk.ticket_id = p.ticket_id
                    GROUP BY r.origin, r.destination, b.coach_no, bt.type_name
                    ORDER BY [Total Revenue] DESC, [Route] ASC, [Coach No] ASC";

                DataTable breakdown = db.ExecuteQuery(breakdownSql, BuildRangeParameters(allTime, fromDate, toDateExclusive));
                dgvBreakdown.DataSource = breakdown;
                DashboardHelper.StyleGrid(dgvBreakdown);
                DashboardHelper.FormatColumnIfPresent(dgvBreakdown, "Total Revenue", "N2");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to generate revenue report:\n\n{ex.Message}",
                    "Report Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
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
