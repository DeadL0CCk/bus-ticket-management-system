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
            pnlHeader = new Panel();
            btnClose = new Button();
            lblUserInfo = new Label();
            lblTitle = new Label();
            pnlMain = new Panel();
            dgvBreakdown = new DataGridView();
            lblBreakdownTitle = new Label();
            pnlKpis = new Panel();
            pnlKpiCancelled = new Panel();
            lblCancelledValue = new Label();
            lblCancelledTitle = new Label();
            pnlKpiBooked = new Panel();
            lblBookedValue = new Label();
            lblBookedTitle = new Label();
            pnlKpiRevenue = new Panel();
            lblRevenueValue = new Label();
            lblRevenueTitle = new Label();
            pnlFilterBar = new Panel();
            btnAllTime = new Button();
            btnApplyFilter = new Button();
            dtpTo = new DateTimePicker();
            lblTo = new Label();
            dtpFrom = new DateTimePicker();
            lblFrom = new Label();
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
            pnlHeader.BackColor = Color.FromArgb(15, 23, 42);
            pnlHeader.Controls.Add(btnClose);
            pnlHeader.Controls.Add(lblUserInfo);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1060, 72);
            pnlHeader.TabIndex = 0;
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.BackColor = Color.FromArgb(51, 65, 85);
            btnClose.Cursor = Cursors.Hand;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(924, 17);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(112, 38);
            btnClose.TabIndex = 2;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // lblUserInfo
            // 
            lblUserInfo.AutoSize = true;
            lblUserInfo.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUserInfo.ForeColor = Color.FromArgb(148, 163, 184);
            lblUserInfo.Location = new Point(26, 44);
            lblUserInfo.Name = "lblUserInfo";
            lblUserInfo.Size = new Size(174, 25);
            lblUserInfo.TabIndex = 1;
            lblUserInfo.Text = "Signed in as Admin";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 15.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(24, 4);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(265, 42);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Revenue Reports";
            // 
            // pnlMain
            // 
            pnlMain.BackColor = Color.FromArgb(241, 245, 249);
            pnlMain.Controls.Add(dgvBreakdown);
            pnlMain.Controls.Add(lblBreakdownTitle);
            pnlMain.Controls.Add(pnlKpis);
            pnlMain.Controls.Add(pnlFilterBar);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(0, 72);
            pnlMain.Name = "pnlMain";
            pnlMain.Size = new Size(1060, 588);
            pnlMain.TabIndex = 1;
            // 
            // dgvBreakdown
            // 
            dgvBreakdown.AllowUserToAddRows = false;
            dgvBreakdown.AllowUserToDeleteRows = false;
            dgvBreakdown.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvBreakdown.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBreakdown.BackgroundColor = Color.White;
            dgvBreakdown.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBreakdown.Location = new Point(24, 248);
            dgvBreakdown.MultiSelect = false;
            dgvBreakdown.Name = "dgvBreakdown";
            dgvBreakdown.ReadOnly = true;
            dgvBreakdown.RowHeadersVisible = false;
            dgvBreakdown.RowHeadersWidth = 62;
            dgvBreakdown.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBreakdown.Size = new Size(1012, 318);
            dgvBreakdown.TabIndex = 3;
            // 
            // lblBreakdownTitle
            // 
            lblBreakdownTitle.AutoSize = true;
            lblBreakdownTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBreakdownTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblBreakdownTitle.Location = new Point(24, 218);
            lblBreakdownTitle.Name = "lblBreakdownTitle";
            lblBreakdownTitle.Size = new Size(438, 32);
            lblBreakdownTitle.TabIndex = 2;
            lblBreakdownTitle.Text = "Revenue Breakdown by Route && Coach";
            // 
            // pnlKpis
            // 
            pnlKpis.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlKpis.Controls.Add(pnlKpiCancelled);
            pnlKpis.Controls.Add(pnlKpiBooked);
            pnlKpis.Controls.Add(pnlKpiRevenue);
            pnlKpis.Location = new Point(24, 96);
            pnlKpis.Name = "pnlKpis";
            pnlKpis.Size = new Size(1012, 108);
            pnlKpis.TabIndex = 1;
            // 
            // pnlKpiCancelled
            // 
            pnlKpiCancelled.BackColor = Color.White;
            pnlKpiCancelled.BorderStyle = BorderStyle.FixedSingle;
            pnlKpiCancelled.Controls.Add(lblCancelledValue);
            pnlKpiCancelled.Controls.Add(lblCancelledTitle);
            pnlKpiCancelled.Location = new Point(744, 0);
            pnlKpiCancelled.Name = "pnlKpiCancelled";
            pnlKpiCancelled.Size = new Size(348, 104);
            pnlKpiCancelled.TabIndex = 2;
            // 
            // lblCancelledValue
            // 
            lblCancelledValue.AutoSize = true;
            lblCancelledValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCancelledValue.ForeColor = Color.FromArgb(220, 38, 38);
            lblCancelledValue.Location = new Point(20, 44);
            lblCancelledValue.Name = "lblCancelledValue";
            lblCancelledValue.Size = new Size(46, 54);
            lblCancelledValue.TabIndex = 1;
            lblCancelledValue.Text = "0";
            // 
            // lblCancelledTitle
            // 
            lblCancelledTitle.AutoSize = true;
            lblCancelledTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCancelledTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblCancelledTitle.Location = new Point(20, 18);
            lblCancelledTitle.Name = "lblCancelledTitle";
            lblCancelledTitle.Size = new Size(235, 25);
            lblCancelledTitle.TabIndex = 0;
            lblCancelledTitle.Text = "CANCELLED / REFUNDED";
            // 
            // pnlKpiBooked
            // 
            pnlKpiBooked.BackColor = Color.White;
            pnlKpiBooked.BorderStyle = BorderStyle.FixedSingle;
            pnlKpiBooked.Controls.Add(lblBookedValue);
            pnlKpiBooked.Controls.Add(lblBookedTitle);
            pnlKpiBooked.Location = new Point(372, 0);
            pnlKpiBooked.Name = "pnlKpiBooked";
            pnlKpiBooked.Size = new Size(348, 104);
            pnlKpiBooked.TabIndex = 1;
            // 
            // lblBookedValue
            // 
            lblBookedValue.AutoSize = true;
            lblBookedValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBookedValue.ForeColor = Color.FromArgb(37, 99, 235);
            lblBookedValue.Location = new Point(20, 44);
            lblBookedValue.Name = "lblBookedValue";
            lblBookedValue.Size = new Size(46, 54);
            lblBookedValue.TabIndex = 1;
            lblBookedValue.Text = "0";
            // 
            // lblBookedTitle
            // 
            lblBookedTitle.AutoSize = true;
            lblBookedTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBookedTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblBookedTitle.Location = new Point(20, 18);
            lblBookedTitle.Name = "lblBookedTitle";
            lblBookedTitle.Size = new Size(227, 25);
            lblBookedTitle.TabIndex = 0;
            lblBookedTitle.Text = "TOTAL BOOKED TICKETS";
            // 
            // pnlKpiRevenue
            // 
            pnlKpiRevenue.BackColor = Color.White;
            pnlKpiRevenue.BorderStyle = BorderStyle.FixedSingle;
            pnlKpiRevenue.Controls.Add(lblRevenueValue);
            pnlKpiRevenue.Controls.Add(lblRevenueTitle);
            pnlKpiRevenue.Location = new Point(0, 0);
            pnlKpiRevenue.Name = "pnlKpiRevenue";
            pnlKpiRevenue.Size = new Size(348, 104);
            pnlKpiRevenue.TabIndex = 0;
            // 
            // lblRevenueValue
            // 
            lblRevenueValue.AutoSize = true;
            lblRevenueValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRevenueValue.ForeColor = Color.FromArgb(22, 163, 74);
            lblRevenueValue.Location = new Point(20, 44);
            lblRevenueValue.Name = "lblRevenueValue";
            lblRevenueValue.Size = new Size(192, 54);
            lblRevenueValue.TabIndex = 1;
            lblRevenueValue.Text = "BDT 0.00";
            // 
            // lblRevenueTitle
            // 
            lblRevenueTitle.AutoSize = true;
            lblRevenueTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRevenueTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblRevenueTitle.Location = new Point(20, 18);
            lblRevenueTitle.Name = "lblRevenueTitle";
            lblRevenueTitle.Size = new Size(157, 25);
            lblRevenueTitle.TabIndex = 0;
            lblRevenueTitle.Text = "TOTAL REVENUE";
            // 
            // pnlFilterBar
            // 
            pnlFilterBar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlFilterBar.BackColor = Color.White;
            pnlFilterBar.BorderStyle = BorderStyle.FixedSingle;
            pnlFilterBar.Controls.Add(btnAllTime);
            pnlFilterBar.Controls.Add(btnApplyFilter);
            pnlFilterBar.Controls.Add(dtpTo);
            pnlFilterBar.Controls.Add(lblTo);
            pnlFilterBar.Controls.Add(dtpFrom);
            pnlFilterBar.Controls.Add(lblFrom);
            pnlFilterBar.Location = new Point(24, 20);
            pnlFilterBar.Name = "pnlFilterBar";
            pnlFilterBar.Size = new Size(1012, 58);
            pnlFilterBar.TabIndex = 0;
            // 
            // btnAllTime
            // 
            btnAllTime.BackColor = Color.FromArgb(226, 232, 240);
            btnAllTime.Cursor = Cursors.Hand;
            btnAllTime.FlatAppearance.BorderSize = 0;
            btnAllTime.FlatStyle = FlatStyle.Flat;
            btnAllTime.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAllTime.ForeColor = Color.FromArgb(30, 41, 59);
            btnAllTime.Location = new Point(626, 12);
            btnAllTime.Name = "btnAllTime";
            btnAllTime.Size = new Size(112, 32);
            btnAllTime.TabIndex = 3;
            btnAllTime.Text = "All Time";
            btnAllTime.UseVisualStyleBackColor = false;
            btnAllTime.Click += btnAllTime_Click;
            // 
            // btnApplyFilter
            // 
            btnApplyFilter.BackColor = Color.FromArgb(37, 99, 235);
            btnApplyFilter.Cursor = Cursors.Hand;
            btnApplyFilter.FlatAppearance.BorderSize = 0;
            btnApplyFilter.FlatStyle = FlatStyle.Flat;
            btnApplyFilter.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnApplyFilter.ForeColor = Color.White;
            btnApplyFilter.Location = new Point(468, 12);
            btnApplyFilter.Name = "btnApplyFilter";
            btnApplyFilter.Size = new Size(148, 32);
            btnApplyFilter.TabIndex = 2;
            btnApplyFilter.Text = "Generate Report";
            btnApplyFilter.UseVisualStyleBackColor = false;
            btnApplyFilter.Click += btnApplyFilter_Click;
            // 
            // dtpTo
            // 
            dtpTo.CustomFormat = "dd MMM yyyy";
            dtpTo.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpTo.Format = DateTimePickerFormat.Custom;
            dtpTo.Location = new Point(284, 15);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(160, 34);
            dtpTo.TabIndex = 1;
            // 
            // lblTo
            // 
            lblTo.AutoSize = true;
            lblTo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTo.ForeColor = Color.FromArgb(51, 65, 85);
            lblTo.Location = new Point(248, 19);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(38, 25);
            lblTo.TabIndex = 1;
            lblTo.Text = "To:";
            // 
            // dtpFrom
            // 
            dtpFrom.CustomFormat = "dd MMM yyyy";
            dtpFrom.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpFrom.Format = DateTimePickerFormat.Custom;
            dtpFrom.Location = new Point(68, 15);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(160, 34);
            dtpFrom.TabIndex = 0;
            // 
            // lblFrom
            // 
            lblFrom.AutoSize = true;
            lblFrom.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFrom.ForeColor = Color.FromArgb(51, 65, 85);
            lblFrom.Location = new Point(16, 19);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new Size(64, 25);
            lblFrom.TabIndex = 0;
            lblFrom.Text = "From:";
            // 
            // RevenueReportForm
            // 
            AcceptButton = btnApplyFilter;
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1140, 755);
            Controls.Add(pnlMain);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimumSize = new Size(1140, 755);
            Name = "RevenueReportForm";
            StartPosition = FormStartPosition.CenterScreen;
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
