using System;
using System.Data;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using BusTicketingSystem.Database;
using BusTicketingSystem.Entities;

namespace BusTicketingSystem.Forms
{
    public partial class BoardingManifestForm : Form
    {
        private readonly User _currentUser;
        private int _selectedTripId;
        private bool _isLoadingTrips;
        private string _selectedRouteSummary = string.Empty;
        private DateTime _selectedDeparture;

        /// <summary>
        /// Designer-only constructor. Visual Studio needs one to open the form in
        /// the designer. It is never used by the running application.
        /// </summary>
        public BoardingManifestForm()
            : this(new CounterStaff(0, "Designer Preview", "-", null))
        {
        }

        public BoardingManifestForm(User currentUser)
        {
            if (currentUser == null)
            {
                throw new ArgumentNullException(nameof(currentUser));
            }

            if (!currentUser.CanBoardPassengers)
            {
                throw new InvalidOperationException("Boarding check-in is only available to Counter Staff.");
            }

            _currentUser = currentUser;
            InitializeComponent();
            lblUserInfo.Text = DashboardHelper.FormatUserHeader(_currentUser);
        }

        private void BoardingManifestForm_Load(object? sender, EventArgs e)
        {
            LoadTrips();
        }

        private void btnSearch_Click(object? sender, EventArgs e)
        {
            LoadTrips();
        }

        private void btnShowAll_Click(object? sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadTrips();
            txtSearch.Focus();
        }

        private void btnClose_Click(object? sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvTrips_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isLoadingTrips)
            {
                return;
            }

            LoadManifestForSelectedTrip();
        }

        private void LoadTrips()
        {
            int previousTripId = _selectedTripId;
            _isLoadingTrips = true;

            try
            {
                DashboardHelper.LoadTrips(_currentUser, txtSearch.Text, dgvTrips);
                DashboardHelper.HideColumnIfPresent(dgvTrips, "Arrival");
                SetColumnWeights(dgvTrips,
                    ("Trip ID", 48f),
                    ("Origin", 90f),
                    ("Destination", 100f),
                    ("Coach No", 105f),
                    ("Bus Type", 70f),
                    ("Departure", 180f),
                    ("Fare", 78f),
                    ("Available Seats", 86f));

                if (dgvTrips.Rows.Count > 0)
                {
                    DataGridViewRow targetRow = dgvTrips.Rows[0];
                    foreach (DataGridViewRow row in dgvTrips.Rows)
                    {
                        object? tripIdValue = row.Cells["Trip ID"].Value;
                        if (tripIdValue == null || tripIdValue == DBNull.Value)
                        {
                            continue;
                        }

                        if (Convert.ToInt32(tripIdValue) == previousTripId)
                        {
                            targetRow = row;
                            break;
                        }
                    }

                    targetRow.Selected = true;
                    dgvTrips.CurrentCell = targetRow.Cells[0];
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to load trips:\n\n{ex.Message}",
                    "Trip Load Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                _isLoadingTrips = false;
            }

            LoadManifestForSelectedTrip();
        }

        private void LoadManifestForSelectedTrip()
        {
            dgvManifest.DataSource = null;

            if (dgvTrips.SelectedRows.Count == 0)
            {
                _selectedTripId = 0;
                lblManifestSummary.Text = "Select a trip to view its passenger manifest.";
                return;
            }

            DataGridViewRow tripRow = dgvTrips.SelectedRows[0];
            object? tripIdValue = tripRow.Cells["Trip ID"].Value;
            if (tripIdValue == null || tripIdValue == DBNull.Value)
            {
                _selectedTripId = 0;
                lblManifestSummary.Text = "Select a trip to view its passenger manifest.";
                return;
            }

            int tripId = Convert.ToInt32(tripIdValue);
            _selectedTripId = tripId;

            string origin = Convert.ToString(tripRow.Cells["Origin"].Value) ?? string.Empty;
            string destination = Convert.ToString(tripRow.Cells["Destination"].Value) ?? string.Empty;
            string coachNo = Convert.ToString(tripRow.Cells["Coach No"].Value) ?? string.Empty;
            object? departureValue = tripRow.Cells["Departure"].Value;
            _selectedDeparture = departureValue is DateTime departure ? departure : DateTime.MinValue;
            _selectedRouteSummary = $"{origin} -> {destination}";

            try
            {
                const string manifestSql = @"
                    SELECT
                        tk.ticket_id AS [Ticket ID],
                        tk.passenger_id AS [Passenger ID],
                        tk.issued_by AS [Issued By],
                        tk.seat_id AS [Seat ID],
                        u.full_name AS [Passenger],
                        u.phone AS [Phone],
                        s.seat_no AS [Seat],
                        tk.fare AS [Fare],
                        ISNULL(p.method, 'N/A') AS [Payment],
                        tk.status AS [Status],
                        tk.booked_at AS [Booked At],
                        CASE WHEN tk.boarded_at IS NULL THEN 'Waiting' ELSE 'Boarded' END AS [Boarding],
                        tk.boarded_at AS [Boarded At],
                        ISNULL(bu.full_name, '') AS [Boarded By]
                    FROM TICKET tk
                    INNER JOIN USERS u ON tk.passenger_id = u.user_id
                    INNER JOIN SEAT s ON tk.seat_id = s.seat_id
                    LEFT JOIN PAYMENT p ON tk.ticket_id = p.ticket_id
                    LEFT JOIN USERS bu ON tk.boarded_by = bu.user_id
                    WHERE tk.trip_id = @tripId
                      AND tk.status = 'Booked'
                    ORDER BY s.seat_no ASC, tk.ticket_id ASC";

                var db = new DbConnection();
                DataTable manifest = db.ExecuteQuery(manifestSql, new[]
                {
                    new SqlParameter("@tripId", SqlDbType.Int) { Value = tripId }
                });

                dgvManifest.DataSource = manifest;
                DashboardHelper.StyleGrid(dgvManifest);
                DashboardHelper.FormatColumnIfPresent(dgvManifest, "Fare", "N2");
                DashboardHelper.FormatColumnIfPresent(dgvManifest, "Boarded At", "dd MMM, hh:mm tt");

                DashboardHelper.HideColumnIfPresent(dgvManifest, "Passenger ID");
                DashboardHelper.HideColumnIfPresent(dgvManifest, "Issued By");
                DashboardHelper.HideColumnIfPresent(dgvManifest, "Seat ID");
                DashboardHelper.HideColumnIfPresent(dgvManifest, "Status");
                DashboardHelper.HideColumnIfPresent(dgvManifest, "Booked At");
                DashboardHelper.HideColumnIfPresent(dgvManifest, "Boarded By");
                SetColumnWeights(dgvManifest,
                    ("Ticket ID", 95f),
                    ("Passenger", 160f),
                    ("Phone", 160f),
                    ("Seat", 70f),
                    ("Fare", 90f),
                    ("Payment", 118f),
                    ("Boarding", 118f),
                    ("Boarded At", 175f));

                int totalBooked = manifest.Rows.Count;
                int boardedCount = 0;
                foreach (DataRow manifestRow in manifest.Rows)
                {
                    if (string.Equals(Convert.ToString(manifestRow["Boarding"]), "Boarded", StringComparison.OrdinalIgnoreCase))
                    {
                        boardedCount++;
                    }
                }

                lblManifestSummary.Text = totalBooked == 0
                    ? $"Trip #{tripId}: {_selectedRouteSummary} ({coachNo}) | {_selectedDeparture:dd MMM yyyy, hh:mm tt} | No booked passengers."
                    : $"Trip #{tripId}: {_selectedRouteSummary} ({coachNo}) | {_selectedDeparture:dd MMM yyyy, hh:mm tt} | Booked: {totalBooked} | Boarded: {boardedCount} | Waiting: {totalBooked - boardedCount}";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to load passenger manifest:\n\n{ex.Message}\n\nIf the TICKET table has no boarding columns yet, run script.sql to set up the database.",
                    "Manifest Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private static void SetColumnWeights(DataGridView grid, params (string ColumnName, float Weight)[] weights)
        {
            foreach ((string columnName, float weight) in weights)
            {
                DataGridViewColumn? column = grid.Columns[columnName];
                if (column != null)
                {
                    column.FillWeight = weight;
                }
            }
        }

        private void btnCheckIn_Click(object? sender, EventArgs e)
        {
            if (dgvManifest.SelectedRows.Count == 0 || dgvManifest.SelectedRows[0].Cells["Ticket ID"].Value == null)
            {
                MessageBox.Show("Please select a booked passenger to check in.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow row = dgvManifest.SelectedRows[0];
            int ticketId = Convert.ToInt32(row.Cells["Ticket ID"].Value);
            string passengerName = Convert.ToString(row.Cells["Passenger"].Value) ?? string.Empty;
            string seatNo = Convert.ToString(row.Cells["Seat"].Value) ?? string.Empty;

            object? boardedAtValue = row.Cells["Boarded At"].Value;
            DateTime? boardedAt = boardedAtValue is DateTime value ? value : null;

            object? passengerIdValue = row.Cells["Passenger ID"].Value;
            object? issuedByValue = row.Cells["Issued By"].Value;
            object? seatIdValue = row.Cells["Seat ID"].Value;
            object? bookedAtValue = row.Cells["Booked At"].Value;

            var ticket = new Ticket(
                ticketId,
                passengerIdValue == null || passengerIdValue == DBNull.Value ? 0 : Convert.ToInt32(passengerIdValue),
                issuedByValue == null || issuedByValue == DBNull.Value ? null : Convert.ToInt32(issuedByValue),
                _selectedTripId,
                seatIdValue == null || seatIdValue == DBNull.Value ? 0 : Convert.ToInt32(seatIdValue),
                Convert.ToDecimal(row.Cells["Fare"].Value),
                Convert.ToString(row.Cells["Status"].Value) ?? string.Empty,
                bookedAtValue is DateTime bookedAt ? bookedAt : DateTime.Now,
                boardedAt);

            try
            {
                ticket.Board(_currentUser);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Check-in Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Check in Ticket #{ticketId} - {passengerName} (Seat {seatNo})?",
                "Confirm Boarding Check-in",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                const string updateSql = @"
                    UPDATE TICKET
                    SET boarded_at = @boardedAt, boarded_by = @boardedBy
                    WHERE ticket_id = @ticketId
                      AND status = 'Booked'
                      AND boarded_at IS NULL";

                var db = new DbConnection();
                int affected = db.ExecuteNonQuery(updateSql, new[]
                {
                    new SqlParameter("@boardedAt", SqlDbType.DateTime2) { Value = ticket.BoardedAt!.Value },
                    new SqlParameter("@boardedBy", SqlDbType.Int) { Value = ticket.BoardedBy!.Value },
                    new SqlParameter("@ticketId", SqlDbType.Int) { Value = ticketId }
                });

                if (affected == 0)
                {
                    MessageBox.Show(
                        $"Ticket #{ticketId} was already checked in or is no longer active.",
                        "Check-in Skipped",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show(
                        $"Ticket #{ticketId} - {passengerName} (Seat {seatNo}) is checked in for boarding.",
                        "Boarding Complete",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }

                LoadManifestForSelectedTrip();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Unable to check in ticket:\n\n{ex.Message}",
                    "Check-in Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnPrintManifest_Click(object? sender, EventArgs e)
        {
            if (dgvManifest.Rows.Count == 0)
            {
                MessageBox.Show(
                    "There are no booked passengers to print for this trip.",
                    "Manifest Empty",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            var report = new StringBuilder();
            report.AppendLine("==================================================");
            report.AppendLine("          PASSENGER BOARDING MANIFEST             ");
            report.AppendLine("==================================================");
            report.AppendLine($"Trip ID       : {_selectedTripId}");
            report.AppendLine($"Route         : {_selectedRouteSummary}");
            report.AppendLine($"Departure     : {_selectedDeparture:dd MMM yyyy, hh:mm tt}");
            report.AppendLine($"Printed At    : {DateTime.Now:dd MMM yyyy, hh:mm tt}");
            report.AppendLine($"Counter Staff : {_currentUser.FullName} (ID: {_currentUser.UserId})");
            report.AppendLine("--------------------------------------------------");
            report.AppendLine("Seat  Ticket  Passenger                  Boarding");
            report.AppendLine("--------------------------------------------------");

            int boardedCount = 0;
            foreach (DataGridViewRow row in dgvManifest.Rows)
            {
                string seatNo = Convert.ToString(row.Cells["Seat"].Value) ?? string.Empty;
                string ticketId = Convert.ToString(row.Cells["Ticket ID"].Value) ?? string.Empty;
                string passengerName = Convert.ToString(row.Cells["Passenger"].Value) ?? string.Empty;
                string boarding = Convert.ToString(row.Cells["Boarding"].Value) ?? string.Empty;

                if (passengerName.Length > 24)
                {
                    passengerName = passengerName.Substring(0, 24);
                }

                if (string.Equals(boarding, "Boarded", StringComparison.OrdinalIgnoreCase))
                {
                    boardedCount++;
                }

                report.AppendLine($"{seatNo,-5} {ticketId,-6} {passengerName,-25} {boarding}");
            }

            report.AppendLine("--------------------------------------------------");
            report.AppendLine($"Total Booked: {dgvManifest.Rows.Count}  |  Boarded: {boardedCount}  |  Waiting: {dgvManifest.Rows.Count - boardedCount}");
            report.AppendLine("==================================================");

            MessageBox.Show(
                report.ToString(),
                $"Passenger Manifest - Trip #{_selectedTripId}",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}
