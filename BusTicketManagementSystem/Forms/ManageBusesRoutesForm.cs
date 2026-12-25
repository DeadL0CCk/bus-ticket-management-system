using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;
using BusTicketingSystem.Entities;
using BusTicketingSystem.Services;

namespace BusTicketingSystem.Forms
{
    public partial class ManageBusesRoutesForm : Form
    {
        private readonly User _currentUser;
        private bool _isLoadingBuses;
        private bool _isLoadingRoutes;
        private int _selectedBusId;
        private int _selectedRouteId;

        public ManageBusesRoutesForm(User currentUser, bool openRoutesTab = false)
        {
            _currentUser = currentUser ?? throw new ArgumentNullException(nameof(currentUser));
            InitializeComponent();
            lblUserInfo.Text = DashboardHelper.FormatUserHeader(_currentUser);
            tabMain.SelectedIndex = openRoutesTab ? 1 : 0;
        }

        private void ManageBusesRoutesForm_Load(object? sender, EventArgs e)
        {
            LoadBusTypes();
            LoadBuses();
            LoadRoutes();
        }

        private void btnClose_Click(object? sender, EventArgs e)
        {
            this.Close();
        }

        // ==================== BUSES TAB ====================

        private void LoadBusTypes()
        {
            try
            {
                // Backend call: BusRouteService.GetBusTypes runs the SELECT on BUS_TYPE.
                DataTable dt = BusRouteService.GetBusTypes();
                cmbBusType.DataSource = dt;
                cmbBusType.DisplayMember = "display_name";
                cmbBusType.ValueMember = "type_id";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load bus types:\n\n{ex.Message}", "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadBuses()
        {
            _isLoadingBuses = true;
            try
            {
                // Backend call: BusRouteService.SearchBuses runs the SELECT on BUS and BUS_TYPE.
                DataTable dt = BusRouteService.SearchBuses(txtBusSearch.Text);

                dgvBuses.DataSource = dt;
                DashboardHelper.StyleGrid(dgvBuses);
                DashboardHelper.HideColumnIfPresent(dgvBuses, "type_id");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load buses:\n\n{ex.Message}", "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isLoadingBuses = false;
            }
        }

        private void dgvBuses_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isLoadingBuses || dgvBuses.SelectedRows.Count == 0)
            {
                return;
            }

            DataGridViewRow row = dgvBuses.SelectedRows[0];
            if (row.Cells["Bus ID"].Value == null)
            {
                return;
            }

            _selectedBusId = Convert.ToInt32(row.Cells["Bus ID"].Value);
            cmbBusType.SelectedValue = Convert.ToInt32(row.Cells["type_id"].Value);
            txtCoachNo.Text = Convert.ToString(row.Cells["Coach No"].Value) ?? string.Empty;
            txtTotalSeats.Text = Convert.ToString(row.Cells["Total Seats"].Value) ?? string.Empty;
        }

        private void btnBusSearch_Click(object? sender, EventArgs e)
        {
            LoadBuses();
        }

        private void btnBusShowAll_Click(object? sender, EventArgs e)
        {
            txtBusSearch.Clear();
            LoadBuses();
            txtBusSearch.Focus();
        }

        private void btnBusClear_Click(object? sender, EventArgs e)
        {
            ClearBusForm();
        }

        private void ClearBusForm()
        {
            _selectedBusId = 0;
            dgvBuses.ClearSelection();
            if (cmbBusType.Items.Count > 0)
            {
                cmbBusType.SelectedIndex = 0;
            }
            txtCoachNo.Clear();
            txtTotalSeats.Clear();
            txtCoachNo.Focus();
        }

        private bool TryValidateBusInputs(out int typeId, out string coachNo, out int totalSeats)
        {
            typeId = 0;
            coachNo = txtCoachNo.Text.Trim();
            totalSeats = 0;

            if (cmbBusType.SelectedValue == null)
            {
                MessageBox.Show("Please select a Bus Type.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            typeId = Convert.ToInt32(cmbBusType.SelectedValue);

            if (string.IsNullOrWhiteSpace(coachNo))
            {
                MessageBox.Show("Please enter the Coach Number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCoachNo.Focus();
                return false;
            }

            if (!int.TryParse(txtTotalSeats.Text.Trim(), out totalSeats) || totalSeats <= 0)
            {
                MessageBox.Show("Total Seats must be a positive integer.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTotalSeats.Focus();
                txtTotalSeats.SelectAll();
                return false;
            }

            return true;
        }

        // AC buses use 3 seats per row (1+2); Non-AC buses use 4 seats per row (2+2).
        private int GetSeatsPerRow()
        {
            if (cmbBusType.SelectedItem is DataRowView row)
            {
                string typeName = Convert.ToString(row["type_name"]) ?? string.Empty;
                if (string.Equals(typeName.Trim(), "AC", StringComparison.OrdinalIgnoreCase))
                {
                    return 3;
                }
            }

            return 4;
        }

        private void btnBusAdd_Click(object? sender, EventArgs e)
        {
            if (!TryValidateBusInputs(out int typeId, out string coachNo, out int totalSeats))
            {
                return;
            }

            try
            {
                // Backend call: BusRouteService.AddBus inserts BUS and its SEAT rows in one transaction.
                int seatsPerRow = GetSeatsPerRow();
                BusRouteService.AddBus(typeId, coachNo, totalSeats, seatsPerRow);

                MessageBox.Show(
                    $"Bus '{coachNo}' added with {totalSeats} generated seats.",
                    "Bus Added",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadBuses();
                ClearBusForm();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show($"Coach number '{coachNo}' already exists.", "Duplicate Coach", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to add bus:\n\n{ex.Message}", "Add Bus Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBusUpdate_Click(object? sender, EventArgs e)
        {
            if (_selectedBusId <= 0)
            {
                MessageBox.Show("Please select a bus from the table to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TryValidateBusInputs(out int typeId, out string coachNo, out int totalSeats))
            {
                return;
            }

            int currentTotalSeats;
            try
            {
                // Backend call: BusRouteService.GetTotalSeats runs the SELECT on BUS.
                currentTotalSeats = BusRouteService.GetTotalSeats(_selectedBusId);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to read the current seat count:\n\n{ex.Message}", "Update Bus Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (totalSeats < currentTotalSeats)
            {
                MessageBox.Show(
                    $"Total Seats cannot be reduced from {currentTotalSeats} to {totalSeats}.\n\nReducing the seat count would leave SEAT records without a matching BUS.total_seats, so the seat map and the bus record would disagree.\n\nEnter {currentTotalSeats} or more (extra seats are generated automatically), or delete and re-create the bus.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtTotalSeats.Focus();
                txtTotalSeats.SelectAll();
                return;
            }

            try
            {
                // Backend call: BusRouteService.UpdateBus updates BUS and adds new SEAT rows in one transaction.
                int seatsPerRow = GetSeatsPerRow();
                BusRouteService.UpdateBus(_selectedBusId, typeId, coachNo, totalSeats, currentTotalSeats, seatsPerRow);

                MessageBox.Show("Bus updated successfully.", "Bus Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadBuses();
                ClearBusForm();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show($"Coach number '{coachNo}' already exists.", "Duplicate Coach", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to update bus:\n\n{ex.Message}", "Update Bus Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBusDelete_Click(object? sender, EventArgs e)
        {
            if (_selectedBusId <= 0)
            {
                MessageBox.Show("Please select a bus from the table to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Delete Bus #{_selectedBusId} ('{txtCoachNo.Text.Trim()}') and its seats?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                // Backend call: BusRouteService.DeleteBus deletes SEAT and BUS rows in one transaction.
                BusRouteService.DeleteBus(_selectedBusId);

                MessageBox.Show("Bus deleted successfully.", "Bus Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadBuses();
                ClearBusForm();
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show(
                    "This bus cannot be deleted because it is already referenced by scheduled trips or tickets.",
                    "Cannot Delete Bus",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to delete bus:\n\n{ex.Message}", "Delete Bus Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==================== ROUTES TAB ====================

        private void LoadRoutes()
        {
            _isLoadingRoutes = true;
            try
            {
                // Backend call: BusRouteService.SearchRoutes runs the SELECT on ROUTE.
                DataTable dt = BusRouteService.SearchRoutes(txtRouteSearch.Text);

                dgvRoutes.DataSource = dt;
                DashboardHelper.StyleGrid(dgvRoutes);
                DashboardHelper.FormatColumnIfPresent(dgvRoutes, "Base Fare", "N2");
                DashboardHelper.FormatColumnIfPresent(dgvRoutes, "Distance (km)", "N2");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load routes:\n\n{ex.Message}", "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isLoadingRoutes = false;
            }
        }

        private void dgvRoutes_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isLoadingRoutes || dgvRoutes.SelectedRows.Count == 0)
            {
                return;
            }

            DataGridViewRow row = dgvRoutes.SelectedRows[0];
            if (row.Cells["Route ID"].Value == null)
            {
                return;
            }

            _selectedRouteId = Convert.ToInt32(row.Cells["Route ID"].Value);
            txtOrigin.Text = Convert.ToString(row.Cells["Origin"].Value) ?? string.Empty;
            txtDestination.Text = Convert.ToString(row.Cells["Destination"].Value) ?? string.Empty;
            txtDistanceKm.Text = Convert.ToString(row.Cells["Distance (km)"].Value) ?? string.Empty;
            txtBaseFare.Text = Convert.ToString(row.Cells["Base Fare"].Value) ?? string.Empty;
        }

        private void btnRouteSearch_Click(object? sender, EventArgs e)
        {
            LoadRoutes();
        }

        private void btnRouteShowAll_Click(object? sender, EventArgs e)
        {
            txtRouteSearch.Clear();
            LoadRoutes();
            txtRouteSearch.Focus();
        }

        private void btnRouteClear_Click(object? sender, EventArgs e)
        {
            ClearRouteForm();
        }

        private void ClearRouteForm()
        {
            _selectedRouteId = 0;
            dgvRoutes.ClearSelection();
            txtOrigin.Clear();
            txtDestination.Clear();
            txtDistanceKm.Clear();
            txtBaseFare.Clear();
            txtOrigin.Focus();
        }

        private bool TryValidateRouteInputs(out string origin, out string destination, out decimal distanceKm, out decimal baseFare)
        {
            origin = txtOrigin.Text.Trim();
            destination = txtDestination.Text.Trim();
            distanceKm = 0m;
            baseFare = 0m;

            if (string.IsNullOrWhiteSpace(origin))
            {
                MessageBox.Show("Please enter the Origin city.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtOrigin.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(destination))
            {
                MessageBox.Show("Please enter the Destination city.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDestination.Focus();
                return false;
            }

            if (string.Equals(origin, destination, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Origin and Destination must be different.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDestination.Focus();
                return false;
            }

            if (!decimal.TryParse(txtDistanceKm.Text.Trim(), out distanceKm) || distanceKm <= 0m)
            {
                MessageBox.Show("Distance (km) must be a positive number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDistanceKm.Focus();
                txtDistanceKm.SelectAll();
                return false;
            }

            if (!decimal.TryParse(txtBaseFare.Text.Trim(), out baseFare) || baseFare <= 0m)
            {
                MessageBox.Show("Base Fare must be a positive amount.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBaseFare.Focus();
                txtBaseFare.SelectAll();
                return false;
            }

            return true;
        }

        private void btnRouteAdd_Click(object? sender, EventArgs e)
        {
            if (!TryValidateRouteInputs(out string origin, out string destination, out decimal distanceKm, out decimal baseFare))
            {
                return;
            }

            try
            {
                // Backend call: BusRouteService.AddRoute runs the INSERT on ROUTE.
                BusRouteService.AddRoute(origin, destination, distanceKm, baseFare);
                MessageBox.Show("Route added successfully.", "Route Added", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadRoutes();
                ClearRouteForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to add route:\n\n{ex.Message}", "Add Route Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRouteUpdate_Click(object? sender, EventArgs e)
        {
            if (_selectedRouteId <= 0)
            {
                MessageBox.Show("Please select a route from the table to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TryValidateRouteInputs(out string origin, out string destination, out decimal distanceKm, out decimal baseFare))
            {
                return;
            }

            try
            {
                // Backend call: BusRouteService.UpdateRoute runs the UPDATE on ROUTE.
                BusRouteService.UpdateRoute(_selectedRouteId, origin, destination, distanceKm, baseFare);

                MessageBox.Show("Route updated successfully.", "Route Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadRoutes();
                ClearRouteForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to update route:\n\n{ex.Message}", "Update Route Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRouteDelete_Click(object? sender, EventArgs e)
        {
            if (_selectedRouteId <= 0)
            {
                MessageBox.Show("Please select a route from the table to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Delete Route #{_selectedRouteId} ({txtOrigin.Text.Trim()} -> {txtDestination.Text.Trim()})?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                // Backend call: BusRouteService.DeleteRoute runs the DELETE on ROUTE.
                BusRouteService.DeleteRoute(_selectedRouteId);

                MessageBox.Show("Route deleted successfully.", "Route Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadRoutes();
                ClearRouteForm();
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show(
                    "This route cannot be deleted because it is already used by scheduled trips.",
                    "Cannot Delete Route",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to delete route:\n\n{ex.Message}", "Delete Route Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
