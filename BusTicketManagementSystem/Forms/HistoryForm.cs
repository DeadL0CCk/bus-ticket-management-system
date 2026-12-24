using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;
using BusTicketingSystem.Database;
using BusTicketingSystem.Entities;

namespace BusTicketingSystem.Forms
{
    public partial class HistoryForm : Form
    {
        private readonly User _currentUser;

        public HistoryForm(User currentUser)
        {
            _currentUser = currentUser ?? throw new ArgumentNullException(nameof(currentUser));
            InitializeComponent();

            lblUserInfo.Text = DashboardHelper.FormatUserHeader(_currentUser);
            if (_currentUser is Passenger)
            {
                lblTitle.Text = "My Booking History";
                Text = "My Booking History - Bus Ticketing System";
            }
        }

        private void HistoryForm_Load(object? sender, EventArgs e)
        {
            LoadHistory();
        }

        private void btnSearch_Click(object? sender, EventArgs e)
        {
            LoadHistory();
        }

        private void btnShowAll_Click(object? sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadHistory();
            txtSearch.Focus();
        }

        private void btnClose_Click(object? sender, EventArgs e)
        {
            this.Close();
        }

        private void LoadHistory()
        {
            try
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

                string keyword = txtSearch.Text.Trim();
                var db = new DbConnection();
                DataTable dt = db.ExecuteQuery(query, new[]
                {
                    new SqlParameter("@isPassenger", SqlDbType.Bit) { Value = _currentUser is Passenger },
                    new SqlParameter("@currentUserId", SqlDbType.Int) { Value = _currentUser.UserId },
                    new SqlParameter("@keyword", SqlDbType.VarChar, 100) { Value = keyword },
                    new SqlParameter("@pattern", SqlDbType.VarChar, 102) { Value = $"%{keyword}%" }
                });

                dgvHistory.DataSource = dt;
                DashboardHelper.StyleGrid(dgvHistory);
                DashboardHelper.FormatColumnIfPresent(dgvHistory, "Departure", "dd MMM HH:mm");
                DashboardHelper.FormatColumnIfPresent(dgvHistory, "Booked At", "dd MMM HH:mm");
                DashboardHelper.FormatColumnIfPresent(dgvHistory, "Fare", "N2");
                DashboardHelper.HideColumnIfPresent(dgvHistory, "Boarded At");
                DashboardHelper.StyleCompactGrid(dgvHistory);
                dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                dgvHistory.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
                dgvHistory.ColumnHeadersHeight = 36;

                lblResultCount.Text = dt.Rows.Count == 0
                    ? "No ticket records found."
                    : $"Showing {dt.Rows.Count} ticket(s)";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to load booking history:\n\n{ex.Message}",
                    "History Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnCancelRefund_Click(object? sender, EventArgs e)
        {
            if (dgvHistory.SelectedRows.Count == 0 || dgvHistory.SelectedRows[0].Cells["Ticket ID"].Value == null)
            {
                MessageBox.Show("Please select a ticket to cancel and refund.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow row = dgvHistory.SelectedRows[0];
            int ticketId = Convert.ToInt32(row.Cells["Ticket ID"].Value);
            string status = Convert.ToString(row.Cells["Status"].Value) ?? string.Empty;
            DateTime departureTime = Convert.ToDateTime(row.Cells["Departure"].Value);

            if (!string.Equals(status, "Booked", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(
                    $"Ticket #{ticketId} cannot be cancelled because its status is '{status}'.",
                    "Cancellation Not Allowed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            object? boardedAtValue = row.Cells["Boarded At"].Value;
            if (boardedAtValue != null && boardedAtValue != DBNull.Value)
            {
                MessageBox.Show(
                    $"Ticket #{ticketId} has already been boarded and cannot be cancelled.",
                    "Boarding Complete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (departureTime <= DateTime.Now)
            {
                MessageBox.Show(
                    $"Ticket #{ticketId} cannot be cancelled because the trip has already departed ({departureTime:dd MMM yyyy, hh:mm tt}).",
                    "Departure Passed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Cancel Ticket #{ticketId} and mark its payment as Refunded?",
                "Confirm Cancel / Refund",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                CancelAndRefundTicket(ticketId);
                MessageBox.Show(
                    $"Ticket #{ticketId} has been cancelled and refunded.",
                    "Refund Complete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                LoadHistory();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Unable to cancel and refund ticket:\n\n{ex.Message}",
                    "Refund Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnReprintReceipt_Click(object? sender, EventArgs e)
        {
            if (dgvHistory.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a ticket to reprint its receipt.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow selectedRow = dgvHistory.SelectedRows[0];
            object? ticketIdValue = selectedRow.Cells["Ticket ID"].Value;
            if (ticketIdValue == null || ticketIdValue == DBNull.Value)
            {
                MessageBox.Show("Please select a ticket to reprint its receipt.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int ticketId = Convert.ToInt32(ticketIdValue);

            try
            {
                var db = new DbConnection();
                const string paymentSql = @"
                    SELECT TOP 1 payment_id, amount, method, status, paid_at
                    FROM PAYMENT
                    WHERE ticket_id = @ticketId
                    ORDER BY payment_id DESC";

                DataTable dt = db.ExecuteQuery(paymentSql, new[]
                {
                    new SqlParameter("@ticketId", SqlDbType.Int) { Value = ticketId }
                });

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show(
                        $"No payment record exists for Ticket #{ticketId}, so its receipt cannot be reprinted.",
                        "Receipt Unavailable",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                DataRow paymentRow = dt.Rows[0];

                string passengerName = Convert.ToString(selectedRow.Cells["Passenger"].Value) ?? string.Empty;
                string passengerId = Convert.ToString(selectedRow.Cells["Passenger ID"].Value) ?? string.Empty;
                string passengerInfo = string.IsNullOrWhiteSpace(passengerId)
                    ? passengerName
                    : $"{passengerName} (ID: {passengerId})";

                string origin = Convert.ToString(selectedRow.Cells["Origin"].Value) ?? string.Empty;
                string destination = Convert.ToString(selectedRow.Cells["Destination"].Value) ?? string.Empty;

                IBillable payment = new Payment(
                    Convert.ToInt32(paymentRow["payment_id"]),
                    ticketId,
                    Convert.ToDecimal(paymentRow["amount"]),
                    Convert.ToString(paymentRow["method"]) ?? "N/A",
                    Convert.ToString(paymentRow["status"]) ?? "N/A",
                    Convert.ToDateTime(paymentRow["paid_at"]),
                    passengerInfo,
                    $"{origin} -> {destination}",
                    Convert.ToString(selectedRow.Cells["Coach No"].Value) ?? string.Empty,
                    Convert.ToString(selectedRow.Cells["Seat"].Value) ?? string.Empty,
                    Convert.ToDateTime(selectedRow.Cells["Departure"].Value));

                MessageBox.Show(
                    payment.PrintReceipt(),
                    $"Receipt - Ticket #{ticketId}",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to reprint receipt for Ticket #{ticketId}:\n\n{ex.Message}",
                    "Reprint Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void CancelAndRefundTicket(int ticketId)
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
            using SqlConnection conn = db.GetConnection();
            conn.Open();

            using SqlTransaction transaction = conn.BeginTransaction();
            try
            {
                using (var verifyCmd = new SqlCommand(verifySql, conn, transaction))
                {
                    verifyCmd.Parameters.Add("@ticketId", SqlDbType.Int).Value = ticketId;
                    verifyCmd.Parameters.Add("@isPassenger", SqlDbType.Bit).Value = _currentUser is Passenger;
                    verifyCmd.Parameters.Add("@currentUserId", SqlDbType.Int).Value = _currentUser.UserId;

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

                using (var cancelCmd = new SqlCommand(cancelTicketSql, conn, transaction))
                {
                    cancelCmd.Parameters.Add("@ticketId", SqlDbType.Int).Value = ticketId;
                    cancelCmd.ExecuteNonQuery();
                }

                using (var refundCmd = new SqlCommand(refundPaymentSql, conn, transaction))
                {
                    refundCmd.Parameters.Add("@ticketId", SqlDbType.Int).Value = ticketId;
                    refundCmd.ExecuteNonQuery();
                }

                transaction.Commit();
            }
            catch
            {
                try
                {
                    transaction.Rollback();
                }
                catch
                {
                    // Preserve original error.
                }

                throw;
            }
        }
    }
}
