using System;
using System.Windows.Forms;
using BusTicketingSystem.Entities;

namespace BusTicketingSystem.Forms
{
    public partial class StaffDashboard : Form
    {
        private readonly User _user;

        public StaffDashboard(User user)
        {
            _user = user ?? throw new ArgumentNullException(nameof(user));
            InitializeComponent();
            lblUserInfo.Text = DashboardHelper.FormatUserHeader(_user);
        }

        private void StaffDashboard_Load(object? sender, EventArgs e)
        {
            DashboardHelper.LoadTrips(_user, txtSearch.Text, dgvTrips, lblResultCount);
        }

        private void btnSearch_Click(object? sender, EventArgs e)
        {
            DashboardHelper.LoadTrips(_user, txtSearch.Text, dgvTrips, lblResultCount);
        }

        private void btnReset_Click(object? sender, EventArgs e)
        {
            txtSearch.Clear();
            DashboardHelper.LoadTrips(_user, string.Empty, dgvTrips, lblResultCount);
            txtSearch.Focus();
        }

        private void btnChangePassword_Click(object? sender, EventArgs e)
        {
            using var form = new ChangePasswordForm(_user);
            form.ShowDialog(this);
        }

        private void btnLogout_Click(object? sender, EventArgs e)
        {
            this.Close();
        }

        private void btnBookTicket_Click(object? sender, EventArgs e)
        {
            DashboardHelper.OpenModalAndRefreshTrips(
                this,
                new BookingForm(_user),
                _user,
                txtSearch.Text,
                dgvTrips,
                lblResultCount);
        }

        private void btnManageTrips_Click(object? sender, EventArgs e)
        {
            DashboardHelper.OpenModalAndRefreshTrips(
                this,
                new ScheduleForm(_user),
                _user,
                txtSearch.Text,
                dgvTrips,
                lblResultCount);
        }

        private void btnCancelRefund_Click(object? sender, EventArgs e)
        {
            DashboardHelper.OpenModalAndRefreshTrips(
                this,
                new HistoryForm(_user),
                _user,
                txtSearch.Text,
                dgvTrips,
                lblResultCount);
        }

        private void btnBoarding_Click(object? sender, EventArgs e)
        {
            if (_user is not CounterStaff)
            {
                MessageBox.Show(
                    "Boarding check-in is only available to Counter Staff.",
                    "Access Denied",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            DashboardHelper.OpenModalAndRefreshTrips(
                this,
                new BoardingManifestForm(_user),
                _user,
                txtSearch.Text,
                dgvTrips,
                lblResultCount);
        }
    }
}
