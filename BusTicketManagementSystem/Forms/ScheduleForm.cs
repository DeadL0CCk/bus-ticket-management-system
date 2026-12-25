using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;
using BusTicketingSystem.Entities;
using BusTicketingSystem.Services;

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
                // Backend call: TripService.GetRoutes runs the SELECT on ROUTE.
                DataTable dt = TripService.GetRoutes();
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
                // Backend call: TripService.GetBuses runs the SELECT on BUS and BUS_TYPE.
                DataTable dt = TripService.GetBuses();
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
                // Backend call: TripService.SearchTrips runs the SELECT on TRIP, ROUTE, BUS, and BUS_TYPE.
                DataTable dt = TripService.SearchTrips(txtSearch.Text);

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
                // Backend call: TripService.AddTrip runs the INSERT on TRIP.
                TripService.AddTrip(routeId, busId, departure, arrival);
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
                // Backend call: TripService.UpdateTrip runs the UPDATE on TRIP.
                TripService.UpdateTrip(_selectedTripId, routeId, busId, departure, arrival);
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
                // Backend call: TripService.DeleteTrip runs the DELETE on TRIP.
                TripService.DeleteTrip(_selectedTripId);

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

    }
}
