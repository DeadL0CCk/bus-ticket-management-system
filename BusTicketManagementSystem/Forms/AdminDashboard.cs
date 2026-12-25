using System;
using System.Windows.Forms;
using BusTicketingSystem.Entities;

namespace BusTicketingSystem.Forms
{
    public partial class AdminDashboard : Form
    {
        private readonly User _user;

        public AdminDashboard(User user)
        {
            _user = user ?? throw new ArgumentNullException(nameof(user));
            InitializeComponent();
            lblUserInfo.Text = DashboardHelper.FormatUserHeader(_user);
        }

        private void AdminDashboard_Load(object? sender, EventArgs e)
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

        private void btnManageBuses_Click(object? sender, EventArgs e)
        {
            DashboardHelper.OpenModalAndRefreshTrips(
                this,
                new ManageBusesRoutesForm(_user, openRoutesTab: false),
                _user,
                txtSearch.Text,
                dgvTrips,
                lblResultCount);
        }

        private void btnManageRoutes_Click(object? sender, EventArgs e)
        {
            DashboardHelper.OpenModalAndRefreshTrips(
                this,
                new ManageBusesRoutesForm(_user, openRoutesTab: true),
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

        private void btnManageStaff_Click(object? sender, EventArgs e)
        {
            using var staffForm = new ManageStaffForm(_user);
            staffForm.ShowDialog(this);
        }

        private void btnRevenueReports_Click(object? sender, EventArgs e)
        {
            using var reportForm = new RevenueReportForm(_user);
            reportForm.ShowDialog(this);
        }
    }
}
