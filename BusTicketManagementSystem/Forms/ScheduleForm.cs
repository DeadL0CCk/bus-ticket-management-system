using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;
using BusTicketingSystem.Database;
using BusTicketingSystem.Entities;

namespace BusTicketingSystem.Forms
{
    public partial class ScheduleForm : Form
    {
        private readonly User _currentUser;
        private bool _isLoading;
        private int _selectedTripId;

        public ScheduleForm(User currentUser)
        {
            _currentUser = currentUser ?? throw new ArgumentNullException(nameof(currentUser));
            InitializeComponent();
            lblUserInfo.Text = DashboardHelper.FormatUserHeader(_currentUser);

            dtpDeparture.Value = DateTime.Now.AddHours(2);
            dtpArrival.Value = DateTime.Now.AddHours(7);
        }

        private void ScheduleForm_Load(object? sender, EventArgs e)
        {
            LoadRoutesCombo();
            LoadBusesCombo();
            LoadTrips();
        }

        private void btnClose_Click(object? sender, EventArgs e)
        {
            this.Close();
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

        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearForm();
        }

        private void LoadRoutesCombo()
        {
            try
            {
                var db = new DbConnection();
                const string sql = @"
                    SELECT
                        route_id,
                        origin + ' -> ' + destination AS display_name
                    FROM ROUTE
                    ORDER BY origin ASC, destination ASC";

                DataTable dt = db.ExecuteQuery(sql);
                cmbRoute.DataSource = dt;
                cmbRoute.DisplayMember = "display_name";
                cmbRoute.ValueMember = "route_id";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load routes:\n\n{ex.Message}", "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadBusesCombo()
        {
            try
            {
                var db = new DbConnection();
                const string sql = @"
                    SELECT
                        b.bus_id,
                        b.coach_no + ' - ' + bt.type_name + ' (' + CAST(b.total_seats AS VARCHAR(10)) + ' seats)' AS display_name
                    FROM BUS b
                    INNER JOIN BUS_TYPE bt ON b.type_id = bt.type_id
                    ORDER BY b.coach_no ASC";

                DataTable dt = db.ExecuteQuery(sql);
                cmbBus.DataSource = dt;
                cmbBus.DisplayMember = "display_name";
                cmbBus.ValueMember = "bus_id";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load buses:\n\n{ex.Message}", "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadTrips()
        {
            _isLoading = true;
            try
            {
                const string sql = @"
                    SELECT
                        t.trip_id AS [Trip ID],
                        t.route_id AS [route_id],
                        t.bus_id AS [bus_id],
                        r.origin AS [Origin],
                        r.destination AS [Destination],
                        b.coach_no AS [Coach No],
                        bt.type_name AS [Bus Type],
                        t.departure_time AS [Departure],
                        t.arrival_time AS [Arrival]
                    FROM TRIP t
                    INNER JOIN ROUTE r ON t.route_id = r.route_id
                    INNER JOIN BUS b ON t.bus_id = b.bus_id
                    INNER JOIN BUS_TYPE bt ON b.type_id = bt.type_id
                    WHERE (@keyword = ''
                        OR CAST(t.trip_id AS VARCHAR(20)) LIKE @pattern
                        OR r.origin LIKE @pattern
                        OR r.destination LIKE @pattern
                        OR b.coach_no LIKE @pattern
                        OR bt.type_name LIKE @pattern)
                    ORDER BY t.departure_time ASC, t.trip_id ASC";

                string keyword = txtSearch.Text.Trim();
                var db = new DbConnection();
                DataTable dt = db.ExecuteQuery(sql, new[]
                {
                    new SqlParameter("@keyword", SqlDbType.VarChar, 100) { Value = keyword },
                    new SqlParameter("@pattern", SqlDbType.VarChar, 102) { Value = $"%{keyword}%" }
                });

                dgvTrips.DataSource = dt;
                DashboardHelper.StyleGrid(dgvTrips);
                DashboardHelper.HideColumnIfPresent(dgvTrips, "route_id");
                DashboardHelper.HideColumnIfPresent(dgvTrips, "bus_id");
                DashboardHelper.FormatColumnIfPresent(dgvTrips, "Departure", "dd MMM HH:mm");
                DashboardHelper.FormatColumnIfPresent(dgvTrips, "Arrival", "dd MMM HH:mm");
                DashboardHelper.StyleCompactGrid(dgvTrips);
                DashboardHelper.SetColumnWeights(dgvTrips,
                    ("Trip ID", 46f), ("Origin", 100f), ("Destination", 102f),
                    ("Coach No", 110f), ("Bus Type", 68f),
                    ("Departure", 106f), ("Arrival", 106f));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load trip schedules:\n\n{ex.Message}", "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isLoading = false;
            }
        }

        private void dgvTrips_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isLoading || dgvTrips.SelectedRows.Count == 0)
            {
                return;
            }

            DataGridViewRow row = dgvTrips.SelectedRows[0];
            if (row.Cells["Trip ID"].Value == null)
            {
                return;
            }

            _selectedTripId = Convert.ToInt32(row.Cells["Trip ID"].Value);
            cmbRoute.SelectedValue = Convert.ToInt32(row.Cells["route_id"].Value);
            cmbBus.SelectedValue = Convert.ToInt32(row.Cells["bus_id"].Value);
            dtpDeparture.Value = Convert.ToDateTime(row.Cells["Departure"].Value);
            dtpArrival.Value = Convert.ToDateTime(row.Cells["Arrival"].Value);
        }

        private void ClearForm()
        {
            _selectedTripId = 0;
            dgvTrips.ClearSelection();
            if (cmbRoute.Items.Count > 0) cmbRoute.SelectedIndex = 0;
            if (cmbBus.Items.Count > 0) cmbBus.SelectedIndex = 0;
            dtpDeparture.Value = DateTime.Now.AddHours(2);
            dtpArrival.Value = DateTime.Now.AddHours(7);
        }

        private bool TryValidateInputs(out int routeId, out int busId, out DateTime departure, out DateTime arrival, bool isNewTrip = false)
        {
            routeId = 0;
            busId = 0;
            departure = dtpDeparture.Value;
            arrival = dtpArrival.Value;

            if (cmbRoute.SelectedValue == null)
            {
                MessageBox.Show("Please select a route.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cmbBus.SelectedValue == null)
            {
                MessageBox.Show("Please select a bus.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            routeId = Convert.ToInt32(cmbRoute.SelectedValue);
            busId = Convert.ToInt32(cmbBus.SelectedValue);

            if (arrival <= departure)
            {
                MessageBox.Show(
                    "Arrival time must be later than departure time.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                dtpArrival.Focus();
                return false;
            }

            if (isNewTrip && departure <= DateTime.Now)
            {
                MessageBox.Show(
                    $"Departure time must be in the future.\n\nSelected: {departure:dd MMM yyyy, hh:mm tt}\nCurrent:  {DateTime.Now:dd MMM yyyy, hh:mm tt}",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                dtpDeparture.Focus();
                return false;
            }

            return true;
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (!TryValidateInputs(out int routeId, out int busId, out DateTime departure, out DateTime arrival, isNewTrip: true))
            {
                return;
            }

            try
            {
                var db = new DbConnection();
                const string sql = @"
                    INSERT INTO TRIP (route_id, bus_id, departure_time, arrival_time)
                    VALUES (@routeId, @busId, @departureTime, @arrivalTime)";

                db.ExecuteNonQuery(sql, BuildTripParameters(routeId, busId, departure, arrival));
                MessageBox.Show("Trip scheduled successfully.", "Trip Added", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadTrips();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to add trip:\n\n{ex.Message}", "Add Trip Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (_selectedTripId <= 0)
            {
                MessageBox.Show("Please select a trip from the table to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TryValidateInputs(out int routeId, out int busId, out DateTime departure, out DateTime arrival))
            {
                return;
            }

            try
            {
                (int currentBusId, DateTime currentDeparture, int ticketCount)? state = GetTripState(_selectedTripId);
                if (state == null)
                {
                    MessageBox.Show("The selected trip no longer exists. The list will be refreshed.", "Update Trip Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    LoadTrips();
                    ClearForm();
                    return;
                }

                if (busId != state.Value.currentBusId && state.Value.ticketCount > 0)
                {
                    MessageBox.Show(
                        "This trip cannot change its bus because tickets have already been issued for it.\n\nThe seat numbers on the sold tickets belong to the current bus.",
                        "Cannot Update Trip",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    cmbBus.Focus();
                    return;
                }

                DateTime now = DateTime.Now;
                if (state.Value.currentDeparture > now && departure <= now)
                {
                    MessageBox.Show(
                        "A trip that has not departed yet cannot be moved to a past time. Choose a departure time in the future.",
                        "Validation Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    dtpDeparture.Focus();
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to check the trip before update:\n\n{ex.Message}", "Update Trip Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                var db = new DbConnection();
                const string sql = @"
                    UPDATE TRIP
                    SET route_id = @routeId,
                        bus_id = @busId,
                        departure_time = @departureTime,
                        arrival_time = @arrivalTime
                    WHERE trip_id = @tripId";

                db.ExecuteNonQuery(sql, BuildTripParameters(routeId, busId, departure, arrival, _selectedTripId));
                MessageBox.Show("Trip updated successfully.", "Trip Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadTrips();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to update trip:\n\n{ex.Message}", "Update Trip Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (_selectedTripId <= 0)
            {
                MessageBox.Show("Please select a trip from the table to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Delete Trip #{_selectedTripId}?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                var db = new DbConnection();
                db.ExecuteNonQuery("DELETE FROM TRIP WHERE trip_id = @tripId", new[]
                {
                    new SqlParameter("@tripId", SqlDbType.Int) { Value = _selectedTripId }
                });

                MessageBox.Show("Trip deleted successfully.", "Trip Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadTrips();
                ClearForm();
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show(
                    "This trip cannot be deleted because tickets have already been issued for it.",
                    "Cannot Delete Trip",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to delete trip:\n\n{ex.Message}", "Delete Trip Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Returns the current bus, departure time, and number of tickets of a trip.
        /// Returns null if the trip no longer exists.
        /// </summary>
        private static (int BusId, DateTime Departure, int TicketCount)? GetTripState(int tripId)
        {
            const string sql = @"
                SELECT
                    t.bus_id,
                    t.departure_time,
                    (SELECT COUNT(*) FROM TICKET tk WHERE tk.trip_id = t.trip_id) AS ticket_count
                FROM TRIP t
                WHERE t.trip_id = @tripId";

            var db = new DbConnection();
            DataTable dt = db.ExecuteQuery(sql, new[]
            {
                new SqlParameter("@tripId", SqlDbType.Int) { Value = tripId }
            });

            if (dt.Rows.Count == 0)
            {
                return null;
            }

            DataRow row = dt.Rows[0];
            return (
                Convert.ToInt32(row["bus_id"]),
                Convert.ToDateTime(row["departure_time"]),
                Convert.ToInt32(row["ticket_count"]));
        }

        private static SqlParameter[] BuildTripParameters(
            int routeId,
            int busId,
            DateTime departure,
            DateTime arrival,
            int? tripId = null)
        {
            var list = new List<SqlParameter>
            {
                new SqlParameter("@routeId", SqlDbType.Int) { Value = routeId },
                new SqlParameter("@busId", SqlDbType.Int) { Value = busId },
                new SqlParameter("@departureTime", SqlDbType.DateTime) { Value = departure },
                new SqlParameter("@arrivalTime", SqlDbType.DateTime) { Value = arrival }
            };

            if (tripId.HasValue)
            {
                list.Add(new SqlParameter("@tripId", SqlDbType.Int) { Value = tripId.Value });
            }

            return list.ToArray();
        }
    }
}
