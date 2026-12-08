namespace BusTicketingSystem.Forms
{
    partial class RevenueReportForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlHeader = new System.Windows.Forms.Panel();
            btnClose = new System.Windows.Forms.Button();
            lblUserInfo = new System.Windows.Forms.Label();
            lblTitle = new System.Windows.Forms.Label();
            pnlMain = new System.Windows.Forms.Panel();
            dgvBreakdown = new System.Windows.Forms.DataGridView();
            lblBreakdownTitle = new System.Windows.Forms.Label();
            pnlKpis = new System.Windows.Forms.Panel();
            pnlKpiCancelled = new System.Windows.Forms.Panel();
            lblCancelledValue = new System.Windows.Forms.Label();
            lblCancelledTitle = new System.Windows.Forms.Label();
            pnlKpiBooked = new System.Windows.Forms.Panel();
            lblBookedValue = new System.Windows.Forms.Label();
            lblBookedTitle = new System.Windows.Forms.Label();
            pnlKpiRevenue = new System.Windows.Forms.Panel();
            lblRevenueValue = new System.Windows.Forms.Label();
            lblRevenueTitle = new System.Windows.Forms.Label();
            pnlFilterBar = new System.Windows.Forms.Panel();
            btnAllTime = new System.Windows.Forms.Button();
            btnApplyFilter = new System.Windows.Forms.Button();
            dtpTo = new System.Windows.Forms.DateTimePicker();
            lblTo = new System.Windows.Forms.Label();
            dtpFrom = new System.Windows.Forms.DateTimePicker();
            lblFrom = new System.Windows.Forms.Label();
            pnlHeader.SuspendLayout();
            pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBreakdown).BeginInit();
            pnlKpis.SuspendLayout();
            pnlKpiCancelled.SuspendLayout();
            pnlKpiBooked.SuspendLayout();
            pnlKpiRevenue.SuspendLayout();
            pnlFilterBar.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            pnlHeader.Controls.Add(btnClose);
            pnlHeader.Controls.Add(lblUserInfo);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            pnlHeader.Location = new System.Drawing.Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new System.Drawing.Size(1060, 72);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 15.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblTitle.ForeColor = System.Drawing.Color.White;
            lblTitle.Location = new System.Drawing.Point(24, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(185, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Revenue Reports";
            // 
            // lblUserInfo
            // 
            lblUserInfo.AutoSize = true;
            lblUserInfo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblUserInfo.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            lblUserInfo.Location = new System.Drawing.Point(26, 44);
            lblUserInfo.Name = "lblUserInfo";
            lblUserInfo.Size = new System.Drawing.Size(150, 17);
            lblUserInfo.TabIndex = 1;
            lblUserInfo.Text = "Signed in as Admin";
            // 
            // btnClose
            // 
            btnClose.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnClose.BackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnClose.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnClose.ForeColor = System.Drawing.Color.White;
            btnClose.Location = new System.Drawing.Point(924, 17);
            btnClose.Name = "btnClose";
            btnClose.Size = new System.Drawing.Size(112, 38);
            btnClose.TabIndex = 2;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // pnlMain
            // 
            pnlMain.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            pnlMain.Controls.Add(dgvBreakdown);
            pnlMain.Controls.Add(lblBreakdownTitle);
            pnlMain.Controls.Add(pnlKpis);
            pnlMain.Controls.Add(pnlFilterBar);
            pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlMain.Location = new System.Drawing.Point(0, 72);
            pnlMain.Name = "pnlMain";
            pnlMain.Size = new System.Drawing.Size(1060, 588);
            pnlMain.TabIndex = 1;
            // 
            // pnlFilterBar
            // 
            pnlFilterBar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            pnlFilterBar.BackColor = System.Drawing.Color.White;
            pnlFilterBar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlFilterBar.Controls.Add(btnAllTime);
            pnlFilterBar.Controls.Add(btnApplyFilter);
            pnlFilterBar.Controls.Add(dtpTo);
            pnlFilterBar.Controls.Add(lblTo);
            pnlFilterBar.Controls.Add(dtpFrom);
            pnlFilterBar.Controls.Add(lblFrom);
            pnlFilterBar.Location = new System.Drawing.Point(24, 20);
            pnlFilterBar.Name = "pnlFilterBar";
            pnlFilterBar.Size = new System.Drawing.Size(1012, 58);
            pnlFilterBar.TabIndex = 0;
            // 
            // lblFrom
            // 
            lblFrom.AutoSize = true;
            lblFrom.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblFrom.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            lblFrom.Location = new System.Drawing.Point(16, 19);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new System.Drawing.Size(42, 17);
            lblFrom.TabIndex = 0;
            lblFrom.Text = "From:";
            // 
            // dtpFrom
            // 
            dtpFrom.CustomFormat = "dd MMM yyyy";
            dtpFrom.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            dtpFrom.Location = new System.Drawing.Point(68, 15);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new System.Drawing.Size(160, 25);
            dtpFrom.TabIndex = 0;
            // 
            // lblTo
            // 
            lblTo.AutoSize = true;
            lblTo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblTo.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            lblTo.Location = new System.Drawing.Point(248, 19);
            lblTo.Name = "lblTo";
            lblTo.Size = new System.Drawing.Size(25, 17);
            lblTo.TabIndex = 1;
            lblTo.Text = "To:";
            // 
            // dtpTo
            // 
            dtpTo.CustomFormat = "dd MMM yyyy";
            dtpTo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            dtpTo.Location = new System.Drawing.Point(284, 15);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new System.Drawing.Size(160, 25);
            dtpTo.TabIndex = 1;
            // 
            // btnApplyFilter
            // 
            btnApplyFilter.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            btnApplyFilter.Cursor = System.Windows.Forms.Cursors.Hand;
            btnApplyFilter.FlatAppearance.BorderSize = 0;
            btnApplyFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnApplyFilter.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnApplyFilter.ForeColor = System.Drawing.Color.White;
            btnApplyFilter.Location = new System.Drawing.Point(468, 12);
            btnApplyFilter.Name = "btnApplyFilter";
            btnApplyFilter.Size = new System.Drawing.Size(148, 32);
            btnApplyFilter.TabIndex = 2;
            btnApplyFilter.Text = "Generate Report";
            btnApplyFilter.UseVisualStyleBackColor = false;
            btnApplyFilter.Click += btnApplyFilter_Click;
            // 
            // btnAllTime
            // 
            btnAllTime.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            btnAllTime.Cursor = System.Windows.Forms.Cursors.Hand;
            btnAllTime.FlatAppearance.BorderSize = 0;
            btnAllTime.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnAllTime.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnAllTime.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            btnAllTime.Location = new System.Drawing.Point(626, 12);
            btnAllTime.Name = "btnAllTime";
            btnAllTime.Size = new System.Drawing.Size(112, 32);
            btnAllTime.TabIndex = 3;
            btnAllTime.Text = "All Time";
            btnAllTime.UseVisualStyleBackColor = false;
            btnAllTime.Click += btnAllTime_Click;
            // 
            // pnlKpis
            // 
            pnlKpis.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            pnlKpis.Controls.Add(pnlKpiCancelled);
            pnlKpis.Controls.Add(pnlKpiBooked);
            pnlKpis.Controls.Add(pnlKpiRevenue);
            pnlKpis.Location = new System.Drawing.Point(24, 96);
            pnlKpis.Name = "pnlKpis";
            pnlKpis.Size = new System.Drawing.Size(1012, 108);
            pnlKpis.TabIndex = 1;
            // 
            // pnlKpiRevenue
            // 
            pnlKpiRevenue.BackColor = System.Drawing.Color.White;
            pnlKpiRevenue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlKpiRevenue.Controls.Add(lblRevenueValue);
            pnlKpiRevenue.Controls.Add(lblRevenueTitle);
            pnlKpiRevenue.Location = new System.Drawing.Point(0, 0);
            pnlKpiRevenue.Name = "pnlKpiRevenue";
            pnlKpiRevenue.Size = new System.Drawing.Size(324, 104);
            pnlKpiRevenue.TabIndex = 0;
            // 
            // lblRevenueTitle
            // 
            lblRevenueTitle.AutoSize = true;
            lblRevenueTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblRevenueTitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblRevenueTitle.Location = new System.Drawing.Point(20, 18);
            lblRevenueTitle.Name = "lblRevenueTitle";
            lblRevenueTitle.Size = new System.Drawing.Size(102, 17);
            lblRevenueTitle.TabIndex = 0;
            lblRevenueTitle.Text = "TOTAL REVENUE";
            // 
            // lblRevenueValue
            // 
            lblRevenueValue.AutoSize = true;
            lblRevenueValue.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblRevenueValue.ForeColor = System.Drawing.Color.FromArgb(22, 163, 74);
            lblRevenueValue.Location = new System.Drawing.Point(20, 44);
            lblRevenueValue.Name = "lblRevenueValue";
            lblRevenueValue.Size = new System.Drawing.Size(134, 37);
            lblRevenueValue.TabIndex = 1;
            lblRevenueValue.Text = "BDT 0.00";
            // 
            // pnlKpiBooked
            // 
            pnlKpiBooked.BackColor = System.Drawing.Color.White;
            pnlKpiBooked.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlKpiBooked.Controls.Add(lblBookedValue);
            pnlKpiBooked.Controls.Add(lblBookedTitle);
            pnlKpiBooked.Location = new System.Drawing.Point(344, 0);
            pnlKpiBooked.Name = "pnlKpiBooked";
            pnlKpiBooked.Size = new System.Drawing.Size(324, 104);
            pnlKpiBooked.TabIndex = 1;
            // 
            // lblBookedTitle
            // 
            lblBookedTitle.AutoSize = true;
            lblBookedTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblBookedTitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblBookedTitle.Location = new System.Drawing.Point(20, 18);
            lblBookedTitle.Name = "lblBookedTitle";
            lblBookedTitle.Size = new System.Drawing.Size(156, 17);
            lblBookedTitle.TabIndex = 0;
            lblBookedTitle.Text = "TOTAL BOOKED TICKETS";
            // 
            // lblBookedValue
            // 
            lblBookedValue.AutoSize = true;
            lblBookedValue.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblBookedValue.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            lblBookedValue.Location = new System.Drawing.Point(20, 44);
            lblBookedValue.Name = "lblBookedValue";
            lblBookedValue.Size = new System.Drawing.Size(32, 37);
            lblBookedValue.TabIndex = 1;
            lblBookedValue.Text = "0";
            // 
            // pnlKpiCancelled
            // 
            pnlKpiCancelled.BackColor = System.Drawing.Color.White;
            pnlKpiCancelled.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlKpiCancelled.Controls.Add(lblCancelledValue);
            pnlKpiCancelled.Controls.Add(lblCancelledTitle);
            pnlKpiCancelled.Location = new System.Drawing.Point(688, 0);
            pnlKpiCancelled.Name = "pnlKpiCancelled";
            pnlKpiCancelled.Size = new System.Drawing.Size(324, 104);
            pnlKpiCancelled.TabIndex = 2;
            // 
            // lblCancelledTitle
            // 
            lblCancelledTitle.AutoSize = true;
            lblCancelledTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblCancelledTitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblCancelledTitle.Location = new System.Drawing.Point(20, 18);
            lblCancelledTitle.Name = "lblCancelledTitle";
            lblCancelledTitle.Size = new System.Drawing.Size(166, 17);
            lblCancelledTitle.TabIndex = 0;
            lblCancelledTitle.Text = "CANCELLED / REFUNDED";
            // 
            // lblCancelledValue
            // 
            lblCancelledValue.AutoSize = true;
            lblCancelledValue.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblCancelledValue.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            lblCancelledValue.Location = new System.Drawing.Point(20, 44);
            lblCancelledValue.Name = "lblCancelledValue";
            lblCancelledValue.Size = new System.Drawing.Size(32, 37);
            lblCancelledValue.TabIndex = 1;
            lblCancelledValue.Text = "0";
            // 
            // lblBreakdownTitle
            // 
            lblBreakdownTitle.AutoSize = true;
            lblBreakdownTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblBreakdownTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            lblBreakdownTitle.Location = new System.Drawing.Point(24, 218);
            lblBreakdownTitle.Name = "lblBreakdownTitle";
            lblBreakdownTitle.Size = new System.Drawing.Size(252, 21);
            lblBreakdownTitle.TabIndex = 2;
            lblBreakdownTitle.Text = "Revenue Breakdown by Route & Coach";
            // 
            // dgvBreakdown
            // 
            dgvBreakdown.AllowUserToAddRows = false;
            dgvBreakdown.AllowUserToDeleteRows = false;
            dgvBreakdown.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvBreakdown.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvBreakdown.BackgroundColor = System.Drawing.Color.White;
            dgvBreakdown.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            dgvBreakdown.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBreakdown.Location = new System.Drawing.Point(24, 248);
            dgvBreakdown.MultiSelect = false;
            dgvBreakdown.Name = "dgvBreakdown";
            dgvBreakdown.ReadOnly = true;
            dgvBreakdown.RowHeadersVisible = false;
            dgvBreakdown.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvBreakdown.Size = new System.Drawing.Size(1012, 318);
            dgvBreakdown.TabIndex = 3;
            // 
            // RevenueReportForm
            // 
            AcceptButton = btnApplyFilter;
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            ClientSize = new System.Drawing.Size(1060, 660);
            Controls.Add(pnlMain);
            Controls.Add(pnlHeader);
            Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            MinimumSize = new System.Drawing.Size(920, 560);
            Name = "RevenueReportForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Revenue Reports - Bus Ticketing System";
            Load += RevenueReportForm_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlMain.ResumeLayout(false);
            pnlMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBreakdown).EndInit();
            pnlKpis.ResumeLayout(false);
            pnlKpiCancelled.ResumeLayout(false);
            pnlKpiCancelled.PerformLayout();
            pnlKpiBooked.ResumeLayout(false);
            pnlKpiBooked.PerformLayout();
            pnlKpiRevenue.ResumeLayout(false);
            pnlKpiRevenue.PerformLayout();
            pnlFilterBar.ResumeLayout(false);
            pnlFilterBar.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblUserInfo;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Panel pnlFilterBar;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Button btnApplyFilter;
        private System.Windows.Forms.Button btnAllTime;
        private System.Windows.Forms.Panel pnlKpis;
        private System.Windows.Forms.Panel pnlKpiRevenue;
        private System.Windows.Forms.Label lblRevenueTitle;
        private System.Windows.Forms.Label lblRevenueValue;
        private System.Windows.Forms.Panel pnlKpiBooked;
        private System.Windows.Forms.Label lblBookedTitle;
        private System.Windows.Forms.Label lblBookedValue;
        private System.Windows.Forms.Panel pnlKpiCancelled;
        private System.Windows.Forms.Label lblCancelledTitle;
        private System.Windows.Forms.Label lblCancelledValue;
        private System.Windows.Forms.Label lblBreakdownTitle;
        private System.Windows.Forms.DataGridView dgvBreakdown;
    }
}
