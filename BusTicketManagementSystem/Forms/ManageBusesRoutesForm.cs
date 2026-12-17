using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;
using BusTicketingSystem.Database;
using BusTicketingSystem.Entities;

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
                var db = new DbConnection();
                const string sql = @"
                    SELECT type_id, type_name, fare_multiplier,
                           type_name + ' (' + CAST(fare_multiplier AS VARCHAR(10)) + 'x)' AS display_name
                    FROM BUS_TYPE
                    ORDER BY type_id ASC";

                DataTable dt = db.ExecuteQuery(sql);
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
                var db = new DbConnection();
                const string sql = @"
                    SELECT
                        b.bus_id AS [Bus ID],
                        b.type_id AS [type_id],
                        b.coach_no AS [Coach No],
                        bt.type_name AS [Bus Type],
                        bt.fare_multiplier AS [Multiplier],
                        b.total_seats AS [Total Seats]
                    FROM BUS b
                    INNER JOIN BUS_TYPE bt ON b.type_id = bt.type_id
                    WHERE (@keyword = ''
                        OR b.coach_no LIKE @pattern
                        OR bt.type_name LIKE @pattern
                        OR CAST(b.bus_id AS VARCHAR(20)) LIKE @pattern)
                    ORDER BY b.bus_id ASC";

                string keyword = txtBusSearch.Text.Trim();
                DataTable dt = db.ExecuteQuery(sql, new[]
                {
                    new SqlParameter("@keyword", SqlDbType.VarChar, 100) { Value = keyword },
                    new SqlParameter("@pattern", SqlDbType.VarChar, 102) { Value = $"%{keyword}%" }
                });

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

        /// <summary>
        /// Every coach uses 3 seats per row, so the seat map shows 3 columns:
        /// A1, B1, C1, D1 in the first column, then the A2 and A3 seats.
        /// </summary>
        private static int GetSeatsPerRow() => SeatsPerRow;

        private const int SeatsPerRow = 3;

        /// <summary>
        /// Builds row-first seat names: A1, A2, A3, B1, B2, B3, ...
        /// </summary>
        private static IReadOnlyList<string> GenerateSeatLabels(int totalSeats, int seatsPerRow)
        {
            var labels = new List<string>(totalSeats);
            for (int i = 0; i < totalSeats; i++)
            {
                int rowIndex = i / seatsPerRow;
                int colIndex = i % seatsPerRow;
                string rowPrefix = rowIndex < 26
                    ? ((char)('A' + rowIndex)).ToString()
                    : $"R{rowIndex + 1}-";
                labels.Add($"{rowPrefix}{colIndex + 1}");
            }

            return labels;
        }

        private void btnBusAdd_Click(object? sender, EventArgs e)
        {
            if (!TryValidateBusInputs(out int typeId, out string coachNo, out int totalSeats))
            {
                return;
            }

            try
            {
                const string insertBusSql = @"
                    INSERT INTO BUS (type_id, coach_no, total_seats)
                    OUTPUT INSERTED.bus_id
                    VALUES (@typeId, @coachNo, @totalSeats)";

                const string insertSeatSql = @"
                    INSERT INTO SEAT (bus_id, seat_no)
                    VALUES (@busId, @seatNo)";

                var db = new DbConnection();
                using SqlConnection conn = db.GetConnection();
                conn.Open();

                using SqlTransaction transaction = conn.BeginTransaction();
                try
                {
                    int newBusId;
                    using (var busCmd = new SqlCommand(insertBusSql, conn, transaction))
                    {
                        busCmd.Parameters.Add("@typeId", SqlDbType.Int).Value = typeId;
                        busCmd.Parameters.Add("@coachNo", SqlDbType.VarChar, 50).Value = coachNo;
                        busCmd.Parameters.Add("@totalSeats", SqlDbType.Int).Value = totalSeats;
                        newBusId = Convert.ToInt32(busCmd.ExecuteScalar());
                    }

                    IReadOnlyList<string> seatLabels = GenerateSeatLabels(totalSeats, GetSeatsPerRow());
                    using (var seatCmd = new SqlCommand(insertSeatSql, conn, transaction))
                    {
                        seatCmd.Parameters.Add("@busId", SqlDbType.Int).Value = newBusId;
                        SqlParameter seatNoParam = seatCmd.Parameters.Add("@seatNo", SqlDbType.VarChar, 10);

                        foreach (string label in seatLabels)
                        {
                            seatNoParam.Value = label;
                            seatCmd.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                }
                catch
                {
                    try { transaction.Rollback(); } catch { }
                    throw;
                }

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
                var db = new DbConnection();
                object? currentSeats = db.ExecuteScalar(
                    "SELECT total_seats FROM BUS WHERE bus_id = @busId",
                    new[] { new SqlParameter("@busId", SqlDbType.Int) { Value = _selectedBusId } });

                currentTotalSeats = currentSeats == null || currentSeats == DBNull.Value
                    ? 0
                    : Convert.ToInt32(currentSeats);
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
                var db = new DbConnection();
                using SqlConnection conn = db.GetConnection();
                conn.Open();

                using SqlTransaction transaction = conn.BeginTransaction();
                try
                {
                    const string updateBusSql = @"
                        UPDATE BUS
                        SET type_id = @typeId, coach_no = @coachNo, total_seats = @totalSeats
                        WHERE bus_id = @busId";

                    using (var cmd = new SqlCommand(updateBusSql, conn, transaction))
                    {
                        cmd.Parameters.Add("@typeId", SqlDbType.Int).Value = typeId;
                        cmd.Parameters.Add("@coachNo", SqlDbType.VarChar, 50).Value = coachNo;
                        cmd.Parameters.Add("@totalSeats", SqlDbType.Int).Value = totalSeats;
                        cmd.Parameters.Add("@busId", SqlDbType.Int).Value = _selectedBusId;
                        cmd.ExecuteNonQuery();
                    }

                    const string countSeatsSql = "SELECT COUNT(1) FROM SEAT WHERE bus_id = @busId";
                    int existingSeats;
                    using (var countCmd = new SqlCommand(countSeatsSql, conn, transaction))
                    {
                        countCmd.Parameters.Add("@busId", SqlDbType.Int).Value = _selectedBusId;
                        existingSeats = Convert.ToInt32(countCmd.ExecuteScalar());
                    }

                    if (totalSeats > existingSeats)
                    {
                        IReadOnlyList<string> allLabels = GenerateSeatLabels(totalSeats, GetSeatsPerRow());
                        const string insertMissingSeatSql = @"
                            IF NOT EXISTS (SELECT 1 FROM SEAT WHERE bus_id = @busId AND seat_no = @seatNo)
                                INSERT INTO SEAT (bus_id, seat_no) VALUES (@busId, @seatNo)";

                        using var seatCmd = new SqlCommand(insertMissingSeatSql, conn, transaction);
                        seatCmd.Parameters.Add("@busId", SqlDbType.Int).Value = _selectedBusId;
                        SqlParameter seatNoParam = seatCmd.Parameters.Add("@seatNo", SqlDbType.VarChar, 10);

                        for (int i = existingSeats; i < allLabels.Count; i++)
                        {
                            seatNoParam.Value = allLabels[i];
                            seatCmd.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                }
                catch
                {
                    try { transaction.Rollback(); } catch { }
                    throw;
                }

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
                var db = new DbConnection();
                using SqlConnection conn = db.GetConnection();
                conn.Open();

                using SqlTransaction transaction = conn.BeginTransaction();
                try
                {
                    using (var seatCmd = new SqlCommand("DELETE FROM SEAT WHERE bus_id = @busId", conn, transaction))
                    {
                        seatCmd.Parameters.Add("@busId", SqlDbType.Int).Value = _selectedBusId;
                        seatCmd.ExecuteNonQuery();
                    }

                    using (var busCmd = new SqlCommand("DELETE FROM BUS WHERE bus_id = @busId", conn, transaction))
                    {
                        busCmd.Parameters.Add("@busId", SqlDbType.Int).Value = _selectedBusId;
                        busCmd.ExecuteNonQuery();
                    }

                    transaction.Commit();
                }
                catch
                {
                    try { transaction.Rollback(); } catch { }
                    throw;
                }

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
                var db = new DbConnection();
                const string sql = @"
                    SELECT
                        route_id AS [Route ID],
                        origin AS [Origin],
                        destination AS [Destination],
                        distance_km AS [Distance (km)],
                        base_fare AS [Base Fare]
                    FROM ROUTE
                    WHERE (@keyword = ''
                        OR origin LIKE @pattern
                        OR destination LIKE @pattern
                        OR CAST(route_id AS VARCHAR(20)) LIKE @pattern)
                    ORDER BY route_id ASC";

                string keyword = txtRouteSearch.Text.Trim();
                DataTable dt = db.ExecuteQuery(sql, new[]
                {
                    new SqlParameter("@keyword", SqlDbType.VarChar, 100) { Value = keyword },
                    new SqlParameter("@pattern", SqlDbType.VarChar, 102) { Value = $"%{keyword}%" }
                });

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
                var db = new DbConnection();
                const string sql = @"
                    INSERT INTO ROUTE (origin, destination, distance_km, base_fare)
                    VALUES (@origin, @destination, @distanceKm, @baseFare)";

                db.ExecuteNonQuery(sql, BuildRouteParameters(origin, destination, distanceKm, baseFare));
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
                var db = new DbConnection();
                const string sql = @"
                    UPDATE ROUTE
                    SET origin = @origin, destination = @destination, distance_km = @distanceKm, base_fare = @baseFare
                    WHERE route_id = @routeId";

                SqlParameter[] parameters = BuildRouteParameters(origin, destination, distanceKm, baseFare, _selectedRouteId);
                db.ExecuteNonQuery(sql, parameters);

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
                var db = new DbConnection();
                db.ExecuteNonQuery("DELETE FROM ROUTE WHERE route_id = @routeId", new[]
                {
                    new SqlParameter("@routeId", SqlDbType.Int) { Value = _selectedRouteId }
                });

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

        private static SqlParameter[] BuildRouteParameters(
            string origin,
            string destination,
            decimal distanceKm,
            decimal baseFare,
            int? routeId = null)
        {
            var list = new List<SqlParameter>
            {
                new SqlParameter("@origin", SqlDbType.VarChar, 100) { Value = origin },
                new SqlParameter("@destination", SqlDbType.VarChar, 100) { Value = destination },
                new SqlParameter("@distanceKm", SqlDbType.Decimal) { Precision = 10, Scale = 2, Value = distanceKm },
                new SqlParameter("@baseFare", SqlDbType.Decimal) { Precision = 10, Scale = 2, Value = baseFare }
            };

            if (routeId.HasValue)
            {
                list.Add(new SqlParameter("@routeId", SqlDbType.Int) { Value = routeId.Value });
            }

            return list.ToArray();
        }
    }
}
