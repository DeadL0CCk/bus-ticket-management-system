using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using BusTicketingSystem.Database;
using BusTicketingSystem.Entities;

namespace BusTicketingSystem.Forms
{
    public partial class BookingForm : Form
    {
        private readonly User _currentUser;
        private bool _isLoadingTrips;
        private int _selectedTripId;
        private string _selectedRouteSummary = string.Empty;
        private DateTime _selectedDeparture;
        private Bus? _selectedBus;
        private decimal _computedFare;
        private Seat? _selectedSeat;
        private Button? _selectedSeatButton;

        public BookingForm(User currentUser)
        {
            _currentUser = currentUser ?? throw new ArgumentNullException(nameof(currentUser));
            InitializeComponent();

            lblUserInfo.Text = DashboardHelper.FormatUserHeader(_currentUser);
            pnlPassengerInput.Visible = _currentUser is CounterStaff;
            cmbPaymentMethod.SelectedIndex = 0;

            if (_currentUser is Passenger)
            {
                lblTitle.Text = "Book Available Seat";
                btnBookPrint.Text = "Book & Print";
            }
        }

        private void BookingForm_Load(object? sender, EventArgs e)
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

            LoadSeatsForSelectedTrip();
        }

        private void LoadTrips()
        {
            int previousTripId = _selectedTripId;
            _isLoadingTrips = true;
            try
            {
                DashboardHelper.LoadTrips(_currentUser, txtSearch.Text, dgvTrips);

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

                LoadSeatsForSelectedTrip();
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
        }

        private void LoadSeatsForSelectedTrip()
        {
            ClearSeatSelection();
            flpSeats.Controls.Clear();

            object? selectedTripIdValue = dgvTrips.SelectedRows.Count == 0
                ? null
                : dgvTrips.SelectedRows[0].Cells["Trip ID"].Value;

            if (selectedTripIdValue == null || selectedTripIdValue == DBNull.Value)
            {
                _selectedTripId = 0;
                _selectedBus = null;
                _computedFare = 0m;
                lblSelectedTrip.Text = "Select a trip from the list to load available seats.";
                lblComputedFare.Text = "Fare: BDT 0.00";
                return;
            }

            int tripId = Convert.ToInt32(selectedTripIdValue);

            try
            {
                var db = new DbConnection();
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

                DataTable tripTable = db.ExecuteQuery(tripSql, new[]
                {
                    new SqlParameter("@tripId", SqlDbType.Int) { Value = tripId }
                });

                if (tripTable.Rows.Count == 0)
                {
                    lblSelectedTrip.Text = "Trip details could not be found.";
                    return;
                }

                DataRow tripRow = tripTable.Rows[0];
                _selectedTripId = tripId;
                int busId = Convert.ToInt32(tripRow["bus_id"]);
                int typeId = Convert.ToInt32(tripRow["type_id"]);
                string coachNo = Convert.ToString(tripRow["coach_no"]) ?? string.Empty;
                int totalSeats = Convert.ToInt32(tripRow["total_seats"]);
                string typeName = Convert.ToString(tripRow["type_name"]) ?? string.Empty;
                decimal fareMultiplier = Convert.ToDecimal(tripRow["fare_multiplier"]);
                decimal baseFare = Convert.ToDecimal(tripRow["base_fare"]);
                string origin = Convert.ToString(tripRow["origin"]) ?? string.Empty;
                string destination = Convert.ToString(tripRow["destination"]) ?? string.Empty;
                _selectedDeparture = Convert.ToDateTime(tripRow["departure_time"]);
                _selectedRouteSummary = $"{origin} -> {destination}";

                _selectedBus = Bus.Create(busId, typeId, coachNo, totalSeats, typeName, fareMultiplier);
                _computedFare = _selectedBus.CalculateFare(baseFare);

                lblSelectedTrip.Text = $"Trip #{tripId}: {_selectedRouteSummary} ({_selectedBus.CoachNo}, {_selectedBus.TypeName}) | {_selectedDeparture:dd MMM, hh:mm tt}";
                lblComputedFare.Text = $"Fare: BDT {_computedFare:N2} ({_selectedBus.GetType().Name})";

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

                DataTable seatTable = db.ExecuteQuery(seatSql, new[]
                {
                    new SqlParameter("@tripId", SqlDbType.Int) { Value = tripId },
                    new SqlParameter("@busId", SqlDbType.Int) { Value = busId }
                });

                foreach (DataRow seatRow in seatTable.Rows)
                {
                    var seat = new Seat(
                        Convert.ToInt32(seatRow["seat_id"]),
                        busId,
                        Convert.ToString(seatRow["seat_no"]) ?? string.Empty,
                        Convert.ToInt32(seatRow["is_booked"]) == 1);

                    flpSeats.Controls.Add(CreateSeatButton(seat));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to load seat map:\n\n{ex.Message}",
                    "Seat Map Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private Button CreateSeatButton(Seat seat)
        {
            var btn = new Button
            {
                Text = seat.SeatNo,
                Tag = seat,
                Size = new Size(72, 42),
                Margin = new Padding(5),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                UseVisualStyleBackColor = false
            };

            if (seat.IsBooked)
            {
                btn.Enabled = false;
                btn.BackColor = Color.FromArgb(254, 202, 202);
                btn.ForeColor = Color.FromArgb(153, 27, 27);
                btn.FlatAppearance.BorderColor = Color.FromArgb(248, 113, 113);
                btn.FlatAppearance.BorderSize = 1;
            }
            else
            {
                btn.Enabled = true;
                btn.Cursor = Cursors.Hand;
                btn.BackColor = Color.FromArgb(241, 245, 249);
                btn.ForeColor = Color.FromArgb(15, 23, 42);
                btn.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
                btn.FlatAppearance.BorderSize = 1;
                btn.Click += SeatButton_Click;
            }

            return btn;
        }

        private void SeatButton_Click(object? sender, EventArgs e)
        {
            if (sender is not Button clickedButton || clickedButton.Tag is not Seat seat || seat.IsBooked)
            {
                return;
            }

            if (_selectedSeatButton != null)
            {
                _selectedSeatButton.BackColor = Color.FromArgb(241, 245, 249);
                _selectedSeatButton.ForeColor = Color.FromArgb(15, 23, 42);
                _selectedSeatButton.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            }

            _selectedSeat = seat;
            _selectedSeatButton = clickedButton;

            clickedButton.BackColor = Color.FromArgb(37, 99, 235);
            clickedButton.ForeColor = Color.White;
            clickedButton.FlatAppearance.BorderColor = Color.FromArgb(29, 78, 216);

            lblSelectedSeat.Text = $"Selected Seat: {seat.SeatNo}";
        }

        private void ClearSeatSelection()
        {
            _selectedSeat = null;
            _selectedSeatButton = null;
            lblSelectedSeat.Text = "Selected Seat: None";
        }

        private void btnBookPrint_Click(object? sender, EventArgs e)
        {
            if (_selectedTripId <= 0 || _selectedBus == null)
            {
                MessageBox.Show("Please select a trip first.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_selectedDeparture <= DateTime.Now)
            {
                MessageBox.Show(
                    $"Trip #{_selectedTripId} departs at {_selectedDeparture:dd MMM yyyy, hh:mm tt}, which is not in the future.\n\nBooking for a departed trip is not allowed.",
                    "Departure Passed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (_selectedSeat == null)
            {
                MessageBox.Show("Please click an available seat from the seat map.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbPaymentMethod.SelectedItem == null)
            {
                MessageBox.Show("Please select a payment method.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string paymentMethod = cmbPaymentMethod.SelectedItem.ToString() ?? "Cash";

            if (!TryResolvePassenger(out int passengerId, out string passengerInfo))
            {
                return;
            }

            int? issuedBy = _currentUser is CounterStaff ? _currentUser.UserId : null;

            btnBookPrint.Enabled = false;
            Cursor = Cursors.WaitCursor;

            try
            {
                IBillable payment = ExecuteBookingTransaction(
                    passengerId,
                    issuedBy,
                    _selectedTripId,
                    _selectedSeat,
                    _computedFare,
                    paymentMethod,
                    passengerInfo,
                    _selectedRouteSummary,
                    _selectedBus.CoachNo,
                    _selectedDeparture);

                MessageBox.Show(
                    payment.PrintReceipt(),
                    "Ticket Booked & Receipt Printed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadTrips();
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                MessageBox.Show(
                    $"Seat {_selectedSeat.SeatNo} has already been booked for this trip.\nRefreshing seat availability.",
                    "Seat Unavailable",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                LoadTrips();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Booking failed:\n\n{ex.Message}",
                    "Booking Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnBookPrint.Enabled = true;
                Cursor = Cursors.Default;
            }
        }

        private bool TryResolvePassenger(out int passengerId, out string passengerInfo)
        {
            passengerId = 0;
            passengerInfo = string.Empty;

            if (_currentUser is Passenger)
            {
                passengerId = _currentUser.UserId;
                passengerInfo = $"{_currentUser.FullName} (ID: {_currentUser.UserId})";
                return true;
            }

            string rawId = txtPassengerId.Text.Trim();
            if (string.IsNullOrWhiteSpace(rawId))
            {
                MessageBox.Show("Please enter the Passenger User ID.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassengerId.Focus();
                return false;
            }

            if (!int.TryParse(rawId, out passengerId) || passengerId <= 0)
            {
                MessageBox.Show("Passenger User ID must be a valid positive integer.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassengerId.Focus();
                txtPassengerId.SelectAll();
                return false;
            }

            try
            {
                var db = new DbConnection();
                const string lookupSql = @"
                    SELECT u.full_name, l.role
                    FROM USERS u
                    INNER JOIN LOGINS l ON u.user_id = l.user_id
                    WHERE u.user_id = @userId";

                DataTable dt = db.ExecuteQuery(lookupSql, new[]
                {
                    new SqlParameter("@userId", SqlDbType.Int) { Value = passengerId }
                });

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show(
                        $"No user found with ID {passengerId}. Please enter a registered Passenger ID.",
                        "Passenger Not Found",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtPassengerId.Focus();
                    txtPassengerId.SelectAll();
                    return false;
                }

                string role = (Convert.ToString(dt.Rows[0]["role"]) ?? string.Empty).Trim();
                if (!string.Equals(role, "Passenger", StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show(
                        $"User ID {passengerId} belongs to role '{role}', not Passenger.",
                        "Invalid Passenger ID",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtPassengerId.Focus();
                    txtPassengerId.SelectAll();
                    return false;
                }

                string fullName = Convert.ToString(dt.Rows[0]["full_name"]) ?? string.Empty;
                passengerInfo = $"{fullName} (ID: {passengerId})";
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to verify passenger ID:\n\n{ex.Message}", "Lookup Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private static IBillable ExecuteBookingTransaction(
            int passengerId,
            int? issuedBy,
            int tripId,
            Seat seat,
            decimal fare,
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
            using SqlConnection conn = db.GetConnection();
            conn.Open();

            using SqlTransaction transaction = conn.BeginTransaction();
            try
            {
                int ticketId;
                using (var ticketCmd = new SqlCommand(insertTicketSql, conn, transaction))
                {
                    ticketCmd.Parameters.Add("@passengerId", SqlDbType.Int).Value = passengerId;
                    ticketCmd.Parameters.Add("@issuedBy", SqlDbType.Int).Value = (object?)issuedBy ?? DBNull.Value;
                    ticketCmd.Parameters.Add("@tripId", SqlDbType.Int).Value = tripId;
                    ticketCmd.Parameters.Add("@seatId", SqlDbType.Int).Value = seat.SeatId;
                    SqlParameter fareParam = ticketCmd.Parameters.Add("@fare", SqlDbType.Decimal);
                    fareParam.Precision = 10;
                    fareParam.Scale = 2;
                    fareParam.Value = fare;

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
                    amountParam.Value = fare;
                    paymentCmd.Parameters.Add("@method", SqlDbType.VarChar, 20).Value = paymentMethod;

                    using SqlDataReader reader = paymentCmd.ExecuteReader();
                    if (!reader.Read())
                    {
                        throw new InvalidOperationException("Payment record could not be created.");
                    }

                    paymentId = Convert.ToInt32(reader["payment_id"]);
                    paidAt = Convert.ToDateTime(reader["paid_at"]);
                }

                transaction.Commit();

                return new Payment(
                    paymentId,
                    ticketId,
                    fare,
                    paymentMethod,
                    "Paid",
                    paidAt,
                    passengerInfo,
                    routeSummary,
                    coachNo,
                    seat.SeatNo,
                    departureTime);
            }
            catch
            {
                try
                {
                    transaction.Rollback();
                }
                catch
                {
                    // Preserve original booking error.
                }

                throw;
            }
        }
    }
}
