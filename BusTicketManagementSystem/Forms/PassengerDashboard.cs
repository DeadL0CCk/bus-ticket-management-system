using System;
using System.Windows.Forms;
using BusTicketingSystem.Entities;

namespace BusTicketingSystem.Forms
{
    public partial class PassengerDashboard : Form
    {
        private readonly User _user;

        public PassengerDashboard(User user)
        {
            _user = user ?? throw new ArgumentNullException(nameof(user));
            InitializeComponent();
            lblUserInfo.Text = DashboardHelper.FormatUserHeader(_user);
        }

        private void PassengerDashboard_Load(object? sender, EventArgs e)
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

        private void btnBookSeat_Click(object? sender, EventArgs e)
        {
            DashboardHelper.OpenModalAndRefreshTrips(
                this,
                new BookingForm(_user),
                _user,
                txtSearch.Text,
                dgvTrips,
                lblResultCount);
        }

        private void btnBookingHistory_Click(object? sender, EventArgs e)
        {
            DashboardHelper.OpenModalAndRefreshTrips(
                this,
                new HistoryForm(_user),
                _user,
                txtSearch.Text,
                dgvTrips,
                lblResultCount);
        }
    }
}
