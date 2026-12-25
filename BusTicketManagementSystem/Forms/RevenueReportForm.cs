using System;
using System.Data;
using System.Windows.Forms;
using BusTicketingSystem.Entities;
using BusTicketingSystem.Services;

namespace BusTicketingSystem.Forms
{
    public partial class RevenueReportForm : Form
    {
        private readonly User _currentUser;

        public RevenueReportForm(User currentUser)
        {
            _currentUser = currentUser ?? throw new ArgumentNullException(nameof(currentUser));
            InitializeComponent();
            lblUserInfo.Text = DashboardHelper.FormatUserHeader(_currentUser);

            dtpFrom.Value = DateTime.Today.AddDays(-30);
            dtpTo.Value = DateTime.Today;
        }

        private void RevenueReportForm_Load(object? sender, EventArgs e)
        {
            LoadReport(allTime: false);
        }

        private void btnApplyFilter_Click(object? sender, EventArgs e)
        {
            if (dtpTo.Value.Date < dtpFrom.Value.Date)
            {
                MessageBox.Show(
                    "The 'To' date must be on or after the 'From' date.",
                    "Invalid Date Range",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                dtpTo.Focus();
                return;
            }

            LoadReport(allTime: false);
        }

        private void btnAllTime_Click(object? sender, EventArgs e)
        {
            LoadReport(allTime: true);
        }

        private void btnClose_Click(object? sender, EventArgs e)
        {
            this.Close();
        }

        private void LoadReport(bool allTime)
        {
            try
            {
                DateTime fromDate = dtpFrom.Value.Date;
                DateTime toDateExclusive = dtpTo.Value.Date.AddDays(1);

                // Backend call: RevenueService.GetSummary runs the summary SELECT on TICKET and PAYMENT.
                RevenueSummary summary = RevenueService.GetSummary(allTime, fromDate, toDateExclusive);
                lblRevenueValue.Text = $"BDT {summary.TotalRevenue:N2}";
                lblBookedValue.Text = summary.TotalBookedTickets.ToString("N0");
                lblCancelledValue.Text = summary.CancelledRefundedCount.ToString("N0");

                // Backend call: RevenueService.GetBreakdown runs the grouped SELECT on TRIP, ROUTE, BUS, and TICKET.
                DataTable breakdown = RevenueService.GetBreakdown(allTime, fromDate, toDateExclusive);
                dgvBreakdown.DataSource = breakdown;
                DashboardHelper.StyleGrid(dgvBreakdown);
                DashboardHelper.FormatColumnIfPresent(dgvBreakdown, "Total Revenue", "N2");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to generate revenue report:\n\n{ex.Message}",
                    "Report Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
