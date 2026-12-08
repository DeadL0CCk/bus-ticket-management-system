namespace BusTicketingSystem.Forms
{
    partial class BookingForm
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
            pnlRight = new System.Windows.Forms.Panel();
            btnBookPrint = new System.Windows.Forms.Button();
            cmbPaymentMethod = new System.Windows.Forms.ComboBox();
            lblPaymentMethod = new System.Windows.Forms.Label();
            pnlPassengerInput = new System.Windows.Forms.Panel();
            txtPassengerId = new System.Windows.Forms.TextBox();
            lblPassengerId = new System.Windows.Forms.Label();
            lblComputedFare = new System.Windows.Forms.Label();
            lblSelectedSeat = new System.Windows.Forms.Label();
            flpSeats = new System.Windows.Forms.FlowLayoutPanel();
            lblLegend = new System.Windows.Forms.Label();
            lblSelectedTrip = new System.Windows.Forms.Label();
            lblSeatMapHeader = new System.Windows.Forms.Label();
            pnlTrips = new System.Windows.Forms.Panel();
            dgvTrips = new System.Windows.Forms.DataGridView();
            lblTripsTitle = new System.Windows.Forms.Label();
            pnlSearchBar = new System.Windows.Forms.Panel();
            btnShowAll = new System.Windows.Forms.Button();
            btnSearch = new System.Windows.Forms.Button();
            txtSearch = new System.Windows.Forms.TextBox();
            pnlHeader.SuspendLayout();
            pnlRight.SuspendLayout();
            pnlPassengerInput.SuspendLayout();
            pnlTrips.SuspendLayout();
            pnlSearchBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTrips).BeginInit();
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
            pnlHeader.Size = new System.Drawing.Size(1140, 72);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 15.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblTitle.ForeColor = System.Drawing.Color.White;
            lblTitle.Location = new System.Drawing.Point(24, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(222, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Seat Selection & Booking";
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
            lblUserInfo.Text = "Signed in user";
            // 
            // btnClose
            // 
            btnClose.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnClose.BackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(71, 85, 105);
            btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnClose.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnClose.ForeColor = System.Drawing.Color.White;
            btnClose.Location = new System.Drawing.Point(1004, 17);
            btnClose.Name = "btnClose";
            btnClose.Size = new System.Drawing.Size(112, 38);
            btnClose.TabIndex = 2;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // pnlRight
            // 
            pnlRight.BackColor = System.Drawing.Color.White;
            pnlRight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlRight.Controls.Add(btnBookPrint);
            pnlRight.Controls.Add(cmbPaymentMethod);
            pnlRight.Controls.Add(lblPaymentMethod);
            pnlRight.Controls.Add(pnlPassengerInput);
            pnlRight.Controls.Add(lblComputedFare);
            pnlRight.Controls.Add(lblSelectedSeat);
            pnlRight.Controls.Add(flpSeats);
            pnlRight.Controls.Add(lblLegend);
            pnlRight.Controls.Add(lblSelectedTrip);
            pnlRight.Controls.Add(lblSeatMapHeader);
            pnlRight.Dock = System.Windows.Forms.DockStyle.Right;
            pnlRight.Location = new System.Drawing.Point(740, 72);
            pnlRight.Name = "pnlRight";
            pnlRight.Padding = new System.Windows.Forms.Padding(16);
            pnlRight.Size = new System.Drawing.Size(400, 628);
            pnlRight.TabIndex = 1;
            // 
            // lblSeatMapHeader
            // 
            lblSeatMapHeader.AutoSize = true;
            lblSeatMapHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblSeatMapHeader.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            lblSeatMapHeader.Location = new System.Drawing.Point(18, 16);
            lblSeatMapHeader.Name = "lblSeatMapHeader";
            lblSeatMapHeader.Size = new System.Drawing.Size(158, 21);
            lblSeatMapHeader.TabIndex = 0;
            lblSeatMapHeader.Text = "Coach Seat Map";
            // 
            // lblSelectedTrip
            // 
            lblSelectedTrip.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblSelectedTrip.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblSelectedTrip.Location = new System.Drawing.Point(18, 42);
            lblSelectedTrip.Name = "lblSelectedTrip";
            lblSelectedTrip.Size = new System.Drawing.Size(362, 34);
            lblSelectedTrip.TabIndex = 1;
            lblSelectedTrip.Text = "Select a trip from the list to load available seats.";
            // 
            // lblLegend
            // 
            lblLegend.AutoSize = true;
            lblLegend.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblLegend.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblLegend.Location = new System.Drawing.Point(18, 80);
            lblLegend.Name = "lblLegend";
            lblLegend.Size = new System.Drawing.Size(277, 15);
            lblLegend.TabIndex = 2;
            lblLegend.Text = "Light: Available   |   Blue: Selected   |   Red: Booked";
            // 
            // flpSeats
            // 
            flpSeats.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            flpSeats.AutoScroll = true;
            flpSeats.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            flpSeats.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            flpSeats.Location = new System.Drawing.Point(18, 102);
            flpSeats.Name = "flpSeats";
            flpSeats.Padding = new System.Windows.Forms.Padding(8);
            flpSeats.Size = new System.Drawing.Size(362, 268);
            flpSeats.TabIndex = 3;
            // 
            // lblSelectedSeat
            // 
            lblSelectedSeat.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            lblSelectedSeat.AutoSize = true;
            lblSelectedSeat.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblSelectedSeat.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            lblSelectedSeat.Location = new System.Drawing.Point(18, 382);
            lblSelectedSeat.Name = "lblSelectedSeat";
            lblSelectedSeat.Size = new System.Drawing.Size(134, 19);
            lblSelectedSeat.TabIndex = 4;
            lblSelectedSeat.Text = "Selected Seat: None";
            // 
            // lblComputedFare
            // 
            lblComputedFare.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            lblComputedFare.AutoSize = true;
            lblComputedFare.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblComputedFare.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            lblComputedFare.Location = new System.Drawing.Point(18, 408);
            lblComputedFare.Name = "lblComputedFare";
            lblComputedFare.Size = new System.Drawing.Size(136, 20);
            lblComputedFare.TabIndex = 5;
            lblComputedFare.Text = "Fare: BDT 0.00";
            // 
            // pnlPassengerInput
            // 
            pnlPassengerInput.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            pnlPassengerInput.Controls.Add(txtPassengerId);
            pnlPassengerInput.Controls.Add(lblPassengerId);
            pnlPassengerInput.Location = new System.Drawing.Point(18, 438);
            pnlPassengerInput.Name = "pnlPassengerInput";
            pnlPassengerInput.Size = new System.Drawing.Size(362, 54);
            pnlPassengerInput.TabIndex = 6;
            // 
            // lblPassengerId
            // 
            lblPassengerId.AutoSize = true;
            lblPassengerId.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblPassengerId.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            lblPassengerId.Location = new System.Drawing.Point(0, 2);
            lblPassengerId.Name = "lblPassengerId";
            lblPassengerId.Size = new System.Drawing.Size(122, 17);
            lblPassengerId.TabIndex = 0;
            lblPassengerId.Text = "Passenger User ID";
            // 
            // txtPassengerId
            // 
            txtPassengerId.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            txtPassengerId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtPassengerId.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txtPassengerId.Location = new System.Drawing.Point(0, 22);
            txtPassengerId.Name = "txtPassengerId";
            txtPassengerId.PlaceholderText = "Enter Passenger User ID (e.g. 3001)";
            txtPassengerId.Size = new System.Drawing.Size(360, 26);
            txtPassengerId.TabIndex = 1;
            // 
            // lblPaymentMethod
            // 
            lblPaymentMethod.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            lblPaymentMethod.AutoSize = true;
            lblPaymentMethod.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblPaymentMethod.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            lblPaymentMethod.Location = new System.Drawing.Point(18, 498);
            lblPaymentMethod.Name = "lblPaymentMethod";
            lblPaymentMethod.Size = new System.Drawing.Size(113, 17);
            lblPaymentMethod.TabIndex = 7;
            lblPaymentMethod.Text = "Payment Method";
            // 
            // cmbPaymentMethod
            // 
            cmbPaymentMethod.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            cmbPaymentMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbPaymentMethod.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            cmbPaymentMethod.FormattingEnabled = true;
            cmbPaymentMethod.Items.AddRange(new object[] { "Cash", "Card", "bKash", "Nagad" });
            cmbPaymentMethod.Location = new System.Drawing.Point(18, 520);
            cmbPaymentMethod.Name = "cmbPaymentMethod";
            cmbPaymentMethod.Size = new System.Drawing.Size(362, 27);
            cmbPaymentMethod.TabIndex = 8;
            // 
            // btnBookPrint
            // 
            btnBookPrint.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            btnBookPrint.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            btnBookPrint.Cursor = System.Windows.Forms.Cursors.Hand;
            btnBookPrint.FlatAppearance.BorderSize = 0;
            btnBookPrint.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(29, 78, 216);
            btnBookPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnBookPrint.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnBookPrint.ForeColor = System.Drawing.Color.White;
            btnBookPrint.Location = new System.Drawing.Point(18, 562);
            btnBookPrint.Name = "btnBookPrint";
            btnBookPrint.Size = new System.Drawing.Size(362, 44);
            btnBookPrint.TabIndex = 9;
            btnBookPrint.Text = "Book & Print";
            btnBookPrint.UseVisualStyleBackColor = false;
            btnBookPrint.Click += btnBookPrint_Click;
            // 
            // pnlTrips
            // 
            pnlTrips.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            pnlTrips.Controls.Add(dgvTrips);
            pnlTrips.Controls.Add(lblTripsTitle);
            pnlTrips.Controls.Add(pnlSearchBar);
            pnlTrips.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlTrips.Location = new System.Drawing.Point(0, 72);
            pnlTrips.Name = "pnlTrips";
            pnlTrips.Size = new System.Drawing.Size(740, 628);
            pnlTrips.TabIndex = 2;
            // 
            // pnlSearchBar
            // 
            pnlSearchBar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            pnlSearchBar.BackColor = System.Drawing.Color.White;
            pnlSearchBar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlSearchBar.Controls.Add(btnShowAll);
            pnlSearchBar.Controls.Add(btnSearch);
            pnlSearchBar.Controls.Add(txtSearch);
            pnlSearchBar.Location = new System.Drawing.Point(20, 48);
            pnlSearchBar.Name = "pnlSearchBar";
            pnlSearchBar.Size = new System.Drawing.Size(700, 52);
            pnlSearchBar.TabIndex = 0;
            // 
            // txtSearch
            // 
            txtSearch.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtSearch.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtSearch.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txtSearch.Location = new System.Drawing.Point(12, 12);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search origin, destination, coach, bus type, or Trip ID...";
            txtSearch.Size = new System.Drawing.Size(454, 26);
            txtSearch.TabIndex = 0;
            // 
            // btnSearch
            // 
            btnSearch.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnSearch.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnSearch.ForeColor = System.Drawing.Color.White;
            btnSearch.Location = new System.Drawing.Point(478, 10);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new System.Drawing.Size(102, 30);
            btnSearch.TabIndex = 1;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnShowAll
            // 
            btnShowAll.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnShowAll.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            btnShowAll.Cursor = System.Windows.Forms.Cursors.Hand;
            btnShowAll.FlatAppearance.BorderSize = 0;
            btnShowAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnShowAll.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnShowAll.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            btnShowAll.Location = new System.Drawing.Point(588, 10);
            btnShowAll.Name = "btnShowAll";
            btnShowAll.Size = new System.Drawing.Size(98, 30);
            btnShowAll.TabIndex = 2;
            btnShowAll.Text = "Show All";
            btnShowAll.UseVisualStyleBackColor = false;
            btnShowAll.Click += btnShowAll_Click;
            // 
            // lblTripsTitle
            // 
            lblTripsTitle.AutoSize = true;
            lblTripsTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblTripsTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            lblTripsTitle.Location = new System.Drawing.Point(20, 18);
            lblTripsTitle.Name = "lblTripsTitle";
            lblTripsTitle.Size = new System.Drawing.Size(140, 21);
            lblTripsTitle.TabIndex = 1;
            lblTripsTitle.Text = "Available Trips";
            // 
            // dgvTrips
            // 
            dgvTrips.AllowUserToAddRows = false;
            dgvTrips.AllowUserToDeleteRows = false;
            dgvTrips.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvTrips.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvTrips.BackgroundColor = System.Drawing.Color.White;
            dgvTrips.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            dgvTrips.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTrips.Location = new System.Drawing.Point(20, 114);
            dgvTrips.MultiSelect = false;
            dgvTrips.Name = "dgvTrips";
            dgvTrips.ReadOnly = true;
            dgvTrips.RowHeadersVisible = false;
            dgvTrips.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvTrips.Size = new System.Drawing.Size(700, 492);
            dgvTrips.TabIndex = 2;
            dgvTrips.SelectionChanged += dgvTrips_SelectionChanged;
            // 
            // BookingForm
            // 
            AcceptButton = btnSearch;
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            ClientSize = new System.Drawing.Size(1140, 700);
            Controls.Add(pnlTrips);
            Controls.Add(pnlRight);
            Controls.Add(pnlHeader);
            Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            MinimumSize = new System.Drawing.Size(980, 620);
            Name = "BookingForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Book Seat & Issue Ticket - Bus Ticketing System";
            Load += BookingForm_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlRight.ResumeLayout(false);
            pnlRight.PerformLayout();
            pnlPassengerInput.ResumeLayout(false);
            pnlPassengerInput.PerformLayout();
            pnlTrips.ResumeLayout(false);
            pnlTrips.PerformLayout();
            pnlSearchBar.ResumeLayout(false);
            pnlSearchBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTrips).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblUserInfo;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Label lblSeatMapHeader;
        private System.Windows.Forms.Label lblSelectedTrip;
        private System.Windows.Forms.Label lblLegend;
        private System.Windows.Forms.FlowLayoutPanel flpSeats;
        private System.Windows.Forms.Label lblSelectedSeat;
        private System.Windows.Forms.Label lblComputedFare;
        private System.Windows.Forms.Panel pnlPassengerInput;
        private System.Windows.Forms.Label lblPassengerId;
        private System.Windows.Forms.TextBox txtPassengerId;
        private System.Windows.Forms.Label lblPaymentMethod;
        private System.Windows.Forms.ComboBox cmbPaymentMethod;
        private System.Windows.Forms.Button btnBookPrint;
        private System.Windows.Forms.Panel pnlTrips;
        private System.Windows.Forms.Label lblTripsTitle;
        private System.Windows.Forms.Panel pnlSearchBar;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnShowAll;
        private System.Windows.Forms.DataGridView dgvTrips;
    }
}
