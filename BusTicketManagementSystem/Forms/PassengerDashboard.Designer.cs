namespace BusTicketingSystem.Forms
{
    partial class PassengerDashboard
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
            btnLogout = new System.Windows.Forms.Button();
            lblUserInfo = new System.Windows.Forms.Label();
            lblTitle = new System.Windows.Forms.Label();
            pnlSidebar = new System.Windows.Forms.Panel();
            btnBookingHistory = new System.Windows.Forms.Button();
            btnBookSeat = new System.Windows.Forms.Button();
            lblNavHeader = new System.Windows.Forms.Label();
            pnlMain = new System.Windows.Forms.Panel();
            dgvTrips = new System.Windows.Forms.DataGridView();
            lblResultCount = new System.Windows.Forms.Label();
            pnlSearchBar = new System.Windows.Forms.Panel();
            btnReset = new System.Windows.Forms.Button();
            btnSearch = new System.Windows.Forms.Button();
            txtSearch = new System.Windows.Forms.TextBox();
            lblSearchHint = new System.Windows.Forms.Label();
            lblSearchSection = new System.Windows.Forms.Label();
            pnlHeader.SuspendLayout();
            pnlSidebar.SuspendLayout();
            pnlMain.SuspendLayout();
            pnlSearchBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTrips).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            pnlHeader.Controls.Add(btnLogout);
            pnlHeader.Controls.Add(lblUserInfo);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            pnlHeader.Location = new System.Drawing.Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new System.Drawing.Size(1040, 76);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblTitle.ForeColor = System.Drawing.Color.White;
            lblTitle.Location = new System.Drawing.Point(24, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(226, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Passenger Dashboard";
            // 
            // lblUserInfo
            // 
            lblUserInfo.AutoSize = true;
            lblUserInfo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblUserInfo.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            lblUserInfo.Location = new System.Drawing.Point(26, 45);
            lblUserInfo.Name = "lblUserInfo";
            lblUserInfo.Size = new System.Drawing.Size(192, 17);
            lblUserInfo.TabIndex = 1;
            lblUserInfo.Text = "Signed in as Passenger";
            // 
            // btnLogout
            // 
            btnLogout.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnLogout.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(185, 28, 28);
            btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnLogout.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnLogout.ForeColor = System.Drawing.Color.White;
            btnLogout.Location = new System.Drawing.Point(904, 19);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new System.Drawing.Size(112, 38);
            btnLogout.TabIndex = 2;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            pnlSidebar.Controls.Add(btnBookingHistory);
            pnlSidebar.Controls.Add(btnBookSeat);
            pnlSidebar.Controls.Add(lblNavHeader);
            pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            pnlSidebar.Location = new System.Drawing.Point(0, 76);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new System.Drawing.Size(240, 564);
            pnlSidebar.TabIndex = 1;
            // 
            // lblNavHeader
            // 
            lblNavHeader.AutoSize = true;
            lblNavHeader.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblNavHeader.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            lblNavHeader.Location = new System.Drawing.Point(20, 22);
            lblNavHeader.Name = "lblNavHeader";
            lblNavHeader.Size = new System.Drawing.Size(124, 15);
            lblNavHeader.TabIndex = 0;
            lblNavHeader.Text = "PASSENGER MENU";
            // 
            // btnBookSeat
            // 
            btnBookSeat.BackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            btnBookSeat.Cursor = System.Windows.Forms.Cursors.Hand;
            btnBookSeat.FlatAppearance.BorderSize = 0;
            btnBookSeat.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            btnBookSeat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnBookSeat.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnBookSeat.ForeColor = System.Drawing.Color.White;
            btnBookSeat.Location = new System.Drawing.Point(16, 52);
            btnBookSeat.Name = "btnBookSeat";
            btnBookSeat.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            btnBookSeat.Size = new System.Drawing.Size(208, 42);
            btnBookSeat.TabIndex = 1;
            btnBookSeat.Text = "Book Available Seat";
            btnBookSeat.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnBookSeat.UseVisualStyleBackColor = false;
            btnBookSeat.Click += btnBookSeat_Click;
            // 
            // btnBookingHistory
            // 
            btnBookingHistory.BackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            btnBookingHistory.Cursor = System.Windows.Forms.Cursors.Hand;
            btnBookingHistory.FlatAppearance.BorderSize = 0;
            btnBookingHistory.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            btnBookingHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnBookingHistory.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnBookingHistory.ForeColor = System.Drawing.Color.White;
            btnBookingHistory.Location = new System.Drawing.Point(16, 104);
            btnBookingHistory.Name = "btnBookingHistory";
            btnBookingHistory.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            btnBookingHistory.Size = new System.Drawing.Size(208, 42);
            btnBookingHistory.TabIndex = 2;
            btnBookingHistory.Text = "View My Booking History";
            btnBookingHistory.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnBookingHistory.UseVisualStyleBackColor = false;
            btnBookingHistory.Click += btnBookingHistory_Click;
            // 
            // pnlMain
            // 
            pnlMain.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            pnlMain.Controls.Add(dgvTrips);
            pnlMain.Controls.Add(lblResultCount);
            pnlMain.Controls.Add(pnlSearchBar);
            pnlMain.Controls.Add(lblSearchHint);
            pnlMain.Controls.Add(lblSearchSection);
            pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlMain.Location = new System.Drawing.Point(240, 76);
            pnlMain.Name = "pnlMain";
            pnlMain.Size = new System.Drawing.Size(800, 564);
            pnlMain.TabIndex = 2;
            // 
            // lblSearchSection
            // 
            lblSearchSection.AutoSize = true;
            lblSearchSection.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblSearchSection.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            lblSearchSection.Location = new System.Drawing.Point(24, 20);
            lblSearchSection.Name = "lblSearchSection";
            lblSearchSection.Size = new System.Drawing.Size(187, 25);
            lblSearchSection.TabIndex = 0;
            lblSearchSection.Text = "Universal Trip Search";
            // 
            // lblSearchHint
            // 
            lblSearchHint.AutoSize = true;
            lblSearchHint.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblSearchHint.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblSearchHint.Location = new System.Drawing.Point(24, 46);
            lblSearchHint.Name = "lblSearchHint";
            lblSearchHint.Size = new System.Drawing.Size(371, 15);
            lblSearchHint.TabIndex = 1;
            lblSearchHint.Text = "Search by Trip ID, origin, destination, coach number, bus type, or date";
            // 
            // pnlSearchBar
            // 
            pnlSearchBar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            pnlSearchBar.BackColor = System.Drawing.Color.White;
            pnlSearchBar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlSearchBar.Controls.Add(btnReset);
            pnlSearchBar.Controls.Add(btnSearch);
            pnlSearchBar.Controls.Add(txtSearch);
            pnlSearchBar.Location = new System.Drawing.Point(24, 74);
            pnlSearchBar.Name = "pnlSearchBar";
            pnlSearchBar.Size = new System.Drawing.Size(752, 54);
            pnlSearchBar.TabIndex = 2;
            // 
            // txtSearch
            // 
            txtSearch.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtSearch.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtSearch.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txtSearch.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            txtSearch.Location = new System.Drawing.Point(14, 13);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Type origin, destination, coach, bus type, or Trip ID...";
            txtSearch.Size = new System.Drawing.Size(490, 26);
            txtSearch.TabIndex = 0;
            // 
            // btnSearch
            // 
            btnSearch.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnSearch.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(29, 78, 216);
            btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnSearch.ForeColor = System.Drawing.Color.White;
            btnSearch.Location = new System.Drawing.Point(516, 11);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new System.Drawing.Size(112, 31);
            btnSearch.TabIndex = 1;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnReset
            // 
            btnReset.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnReset.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            btnReset.Cursor = System.Windows.Forms.Cursors.Hand;
            btnReset.FlatAppearance.BorderSize = 0;
            btnReset.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(203, 213, 225);
            btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnReset.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnReset.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            btnReset.Location = new System.Drawing.Point(636, 11);
            btnReset.Name = "btnReset";
            btnReset.Size = new System.Drawing.Size(100, 31);
            btnReset.TabIndex = 2;
            btnReset.Text = "Show All";
            btnReset.UseVisualStyleBackColor = false;
            btnReset.Click += btnReset_Click;
            // 
            // lblResultCount
            // 
            lblResultCount.AutoSize = true;
            lblResultCount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblResultCount.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblResultCount.Location = new System.Drawing.Point(24, 136);
            lblResultCount.Name = "lblResultCount";
            lblResultCount.Size = new System.Drawing.Size(101, 15);
            lblResultCount.TabIndex = 3;
            lblResultCount.Text = "Loading trips...";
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
            dgvTrips.Location = new System.Drawing.Point(24, 160);
            dgvTrips.MultiSelect = false;
            dgvTrips.Name = "dgvTrips";
            dgvTrips.ReadOnly = true;
            dgvTrips.RowHeadersVisible = false;
            dgvTrips.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvTrips.Size = new System.Drawing.Size(752, 380);
            dgvTrips.TabIndex = 4;
            // 
            // PassengerDashboard
            // 
            AcceptButton = btnSearch;
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            ClientSize = new System.Drawing.Size(1040, 640);
            Controls.Add(pnlMain);
            Controls.Add(pnlSidebar);
            Controls.Add(pnlHeader);
            Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            MinimumSize = new System.Drawing.Size(920, 560);
            Name = "PassengerDashboard";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Passenger Dashboard - Bus Ticketing System";
            Load += PassengerDashboard_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
            pnlMain.ResumeLayout(false);
            pnlMain.PerformLayout();
            pnlSearchBar.ResumeLayout(false);
            pnlSearchBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTrips).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblUserInfo;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblNavHeader;
        private System.Windows.Forms.Button btnBookSeat;
        private System.Windows.Forms.Button btnBookingHistory;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Label lblSearchSection;
        private System.Windows.Forms.Label lblSearchHint;
        private System.Windows.Forms.Panel pnlSearchBar;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Label lblResultCount;
        private System.Windows.Forms.DataGridView dgvTrips;
    }
}
