using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using BusTicketingSystem.Entities;

namespace BusTicketingSystem.Forms
{
    internal static class DashboardHelper
    {
        public static string FormatUserHeader(User user)
        {
            return $"Signed in as {user.FullName}  |  Role: {user.Role}  |  ID: {user.UserId}";
        }

        public static void LoadTrips(User user, string? searchKeyword, DataGridView grid, Label? resultLabel = null, bool futureOnly = true)
        {
            try
            {
                DataTable trips = user.SearchTrips(searchKeyword, futureOnly);
                grid.DataSource = trips;
                StyleGrid(grid);

                FormatColumnIfPresent(grid, "Departure", "dd MMM HH:mm");
                FormatColumnIfPresent(grid, "Arrival", "dd MMM HH:mm");
                FormatColumnIfPresent(grid, "Fare", "N2");
                StyleCompactGrid(grid);
                SetColumnWeights(grid,
                    ("Trip ID", 46f), ("Origin", 100f), ("Destination", 102f),
                    ("Coach No", 110f), ("Bus Type", 68f),
                    ("Departure", 106f), ("Arrival", 106f),
                    ("Fare", 74f), ("Available Seats", 84f));

                if (resultLabel != null)
                {
                    resultLabel.Text = trips.Rows.Count == 0
                        ? "No matching trips found."
                        : $"Showing {trips.Rows.Count} trip(s)";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to load trip schedule:\n\n{ex.Message}",
                    "Trip Search Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        public static void OpenModalAndRefreshTrips(
            Form owner,
            Form dialog,
            User user,
            string? searchKeyword,
            DataGridView grid,
            Label? resultLabel = null)
        {
            using (dialog)
            {
                dialog.ShowDialog(owner);
            }

            LoadTrips(user, searchKeyword, grid, resultLabel);
        }

        public static void SelectTripRow(DataGridView grid, int tripId)
        {
            if (grid.Rows.Count == 0)
            {
                return;
            }

            DataGridViewRow targetRow = grid.Rows[0];
            foreach (DataGridViewRow row in grid.Rows)
            {
                object? value = row.Cells["Trip ID"].Value;
                if (value != null && value != DBNull.Value && Convert.ToInt32(value) == tripId)
                {
                    targetRow = row;
                    break;
                }
            }

            targetRow.Selected = true;
            grid.CurrentCell = targetRow.Cells[0];
        }

        public static void StyleGrid(DataGridView grid)
        {
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 23, 42);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grid.ColumnHeadersHeight = 36;

            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            grid.DefaultCellStyle.ForeColor = Color.FromArgb(15, 23, 42);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            grid.RowTemplate.Height = 32;
        }

        public static void StyleCompactGrid(DataGridView grid)
        {
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 8F, FontStyle.Regular);
            grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            grid.ColumnHeadersHeight = 42;
        }

        public static void SetColumnWeights(DataGridView grid, params (string ColumnName, float Weight)[] weights)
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

        public static void FormatColumnIfPresent(DataGridView grid, string columnName, string format)
        {
            DataGridViewColumn? column = grid.Columns[columnName];
            if (column != null)
            {
                column.DefaultCellStyle.Format = format;
            }
        }

        public static void HideColumnIfPresent(DataGridView grid, string columnName)
        {
            DataGridViewColumn? column = grid.Columns[columnName];
            if (column != null)
            {
                column.Visible = false;
            }
        }
    }
}
