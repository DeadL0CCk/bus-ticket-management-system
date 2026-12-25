using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using BusTicketingSystem.Controls;
using BusTicketingSystem.Entities;
using BusTicketingSystem.Services;

namespace BusTicketingSystem.Forms
{
    public partial class BookingForm : Form
    {
        private readonly User _currentUser;
        private readonly List<(int SeatId, string SeatNo)> _selectedSeats = new();

        private bool _isLoadingTrips;
        private int _selectedTripId;
        private string _selectedRouteSummary = string.Empty;
        private DateTime _selectedDeparture;
        private Bus? _selectedBus;
        private decimal _computedFare;

        /// <summary>
        /// Designer-only constructor. Visual Studio needs one to open the form in
        /// the designer. It is never used by the running application.
        /// </summary>
        public BookingForm()
            : this(new CounterStaff(0, "Designer Preview", "-", null))
        {
        }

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
                btnBookPrint.Text = "Book && Print";
            }

            UpdateSelectionSummary();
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

                DashboardHelper.SelectTripRow(dgvTrips, previousTripId);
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
            HideDesignerSeatButtons();
            pnlSeatMap.ClearSeats();

            object? selectedTripIdValue = dgvTrips.SelectedRows.Count == 0
                ? null
                : dgvTrips.SelectedRows[0].Cells["Trip ID"].Value;

            if (selectedTripIdValue == null || selectedTripIdValue == DBNull.Value)
            {
                _selectedTripId = 0;
                _selectedBus = null;
                _computedFare = 0m;
                lblSelectedTrip.Text = "Select a trip from the list to load available seats.";
                UpdateSelectionSummary();
                return;
            }

            int tripId = Convert.ToInt32(selectedTripIdValue);

            try
            {
                // Backend call: BookingService.GetTripDetails runs the SELECT on TRIP, ROUTE, BUS, and BUS_TYPE.
                TripDetails? details = BookingService.GetTripDetails(tripId);
                if (details is null)
                {
                    lblSelectedTrip.Text = "Trip details could not be found.";
                    return;
                }

                _selectedTripId = tripId;
                _selectedBus = details.Bus;
                _computedFare = details.Fare;
                _selectedDeparture = details.DepartureTime;
                _selectedRouteSummary = details.RouteSummary;

                lblSelectedTrip.Text = $"Trip #{tripId}: {_selectedRouteSummary} ({_selectedBus.CoachNo}, {_selectedBus.TypeName}) | {_selectedDeparture:dd MMM, hh:mm tt}";
                UpdateSelectionSummary();

                // Backend call: BookingService.GetSeats runs the SELECT on SEAT and TICKET.
                List<Seat> seats = BookingService.GetSeats(tripId, _selectedBus.BusId);

                RenderSeatMap(seats);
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

        /// <summary>
        /// Renders fetched seats in a 1+2 layout for AC buses and a 2+2 layout for
        /// Non-AC buses.
        /// </summary>
        private void RenderSeatMap(List<Seat> seats)
        {
            bool useThreeColumns = _selectedBus is ACBus;

            HideDesignerSeatButtons();
            pnlSeatMap.Height = useThreeColumns ? 294 : 236;
            pnlSeatMap.RenderSeats(
                seats,
                useThreeColumns ? 3 : 4,
                useThreeColumns ? 1 : 2,
                useThreeColumns ? "1+2" : "2+2");
        }

        private SeatButton[] GetDesignerSeatButtons()
        {
            return new[]
            {
                btnSeatA1, btnSeatA2, btnSeatA3, btnSeatA4,
                btnSeatB1, btnSeatB2, btnSeatB3, btnSeatB4,
                btnSeatC1, btnSeatC2, btnSeatC3, btnSeatC4
            };
        }

        private void HideDesignerSeatButtons()
        {
            foreach (SeatButton btn in GetDesignerSeatButtons())
            {
                btn.Tag = null;
                btn.Visible = false;
            }
        }

        private void SeatButton_Click(object? sender, EventArgs e)
        {
            if (sender is not SeatButton seatButton || seatButton.Tag is not Seat seat)
            {
                return;
            }

            ToggleSeatSelection(seatButton, seat);
        }

        private void pnlSeatMap_SeatClicked(object? sender, SeatClickedEventArgs e)
        {
            ToggleSeatSelection(e.SeatButton, e.Seat);
        }

        private void ToggleSeatSelection(SeatButton seatButton, Seat seat)
        {
            if (seat.IsBooked)
            {
                return;
            }

            if (seatButton.SeatState == SeatState.Selected)
            {
                seatButton.SeatState = SeatState.Available;
                _selectedSeats.RemoveAll(s => s.SeatId == seat.SeatId);
            }
            else
            {
                seatButton.SeatState = SeatState.Selected;
                _selectedSeats.Add((seat.SeatId, seat.SeatNo));
            }

            UpdateSelectionSummary();
        }

        private void UpdateSelectionSummary()
        {
            int count = _selectedSeats.Count;

            lblTicketCount.Text = $"No. of Tickets: {count}";
            lblSelectedSeats.Text = count == 0
                ? "Selected Seats: None"
                : $"Selected Seats: {string.Join(", ", _selectedSeats.Select(s => s.SeatNo))}";
            lblComputedFare.Text = $"Total Fare: BDT {_computedFare * count:N2}";
        }

        private void ClearSeatSelection()
        {
            _selectedSeats.Clear();
            UpdateSelectionSummary();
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

            if (_selectedSeats.Count == 0)
            {
                MessageBox.Show(
                    "Please click at least one available seat from the seat map.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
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
            List<(int SeatId, string SeatNo)> seatsToBook = _selectedSeats.ToList();
            string seatListText = string.Join(", ", seatsToBook.Select(s => s.SeatNo));

            btnBookPrint.Enabled = false;
            Cursor = Cursors.WaitCursor;

            try
            {
                // Backend call: BookingService.BookSeats inserts TICKET and PAYMENT rows in one transaction.
                (Payment payment, List<string> ticketLines) = BookingService.BookSeats(
                    passengerId,
                    issuedBy,
                    _selectedTripId,
                    seatsToBook,
                    _computedFare,
                    paymentMethod,
                    passengerInfo,
                    _selectedRouteSummary,
                    _selectedBus.CoachNo,
                    _selectedDeparture);

                var receipt = new StringBuilder();
                receipt.AppendLine(payment.PrintReceipt());
                receipt.AppendLine("Tickets in this booking:");
                foreach (string line in ticketLines)
                {
                    receipt.AppendLine("  " + line);
                }

                MessageBox.Show(
                    receipt.ToString(),
                    "Tickets Booked & Receipt Printed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadTrips();
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                MessageBox.Show(
                    $"One of the selected seats ({seatListText}) has already been booked for this trip.\nNo tickets were issued. Refreshing seat availability.",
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
                // Backend call: BookingService.LookupPassenger runs the SELECT on USERS and LOGINS.
                PassengerLookupResult user = BookingService.LookupPassenger(passengerId);

                if (!user.Found)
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

                if (!string.Equals(user.Role, "Passenger", StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show(
                        $"User ID {passengerId} belongs to role '{user.Role}', not Passenger.",
                        "Invalid Passenger ID",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtPassengerId.Focus();
                    txtPassengerId.SelectAll();
                    return false;
                }

                passengerInfo = $"{user.FullName} (ID: {passengerId})";
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to verify passenger ID:\n\n{ex.Message}", "Lookup Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

    }
}

