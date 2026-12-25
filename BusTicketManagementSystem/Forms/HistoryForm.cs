using System;
using System.Data;
using System.Windows.Forms;
using BusTicketingSystem.Entities;
using BusTicketingSystem.Services;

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
                // Backend call: HistoryService.SearchHistory runs the SELECT on TICKET, PAYMENT, TRIP, ROUTE, BUS, SEAT, and USERS.
                DataTable dt = HistoryService.SearchHistory(
                    _currentUser.UserId,
                    _currentUser is Passenger,
                    txtSearch.Text);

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
                // Backend call: HistoryService.GetPayment runs the SELECT on PAYMENT.
                PaymentRecord? paymentRecord = HistoryService.GetPayment(ticketId);
                if (paymentRecord is null)
                {
                    MessageBox.Show(
                        $"No payment record exists for Ticket #{ticketId}, so its receipt cannot be reprinted.",
                        "Receipt Unavailable",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                string passengerName = Convert.ToString(selectedRow.Cells["Passenger"].Value) ?? string.Empty;
                string passengerId = Convert.ToString(selectedRow.Cells["Passenger ID"].Value) ?? string.Empty;
                string passengerInfo = string.IsNullOrWhiteSpace(passengerId)
                    ? passengerName
                    : $"{passengerName} (ID: {passengerId})";

                string origin = Convert.ToString(selectedRow.Cells["Origin"].Value) ?? string.Empty;
                string destination = Convert.ToString(selectedRow.Cells["Destination"].Value) ?? string.Empty;

                IBillable payment = new Payment(
                    paymentRecord.PaymentId,
                    ticketId,
                    paymentRecord.Amount,
                    paymentRecord.Method,
                    paymentRecord.Status,
                    paymentRecord.PaidAt,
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
            // Backend call: HistoryService.CancelAndRefund checks the ticket,
            // then updates TICKET and PAYMENT in one transaction.
            HistoryService.CancelAndRefund(
                ticketId,
                _currentUser.UserId,
                _currentUser is Passenger);
        }
    }
}
