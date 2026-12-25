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
            pnlHeader = new Panel();
            btnLogout = new Button();
            lblUserInfo = new Label();
            lblTitle = new Label();
            pnlSidebar = new Panel();
            btnBookingHistory = new Button();
            btnChangePassword = new Button();
            btnBookSeat = new Button();
            lblNavHeader = new Label();
            pnlMain = new Panel();
            dgvTrips = new DataGridView();
            lblResultCount = new Label();
            pnlSearchBar = new Panel();
            btnReset = new Button();
            btnSearch = new Button();
            txtSearch = new TextBox();
            lblSearchHint = new Label();
            lblSearchSection = new Label();
            pnlHeader.SuspendLayout();
            pnlSidebar.SuspendLayout();
            pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTrips).BeginInit();
            pnlSearchBar.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(15, 23, 42);
            pnlHeader.Controls.Add(btnLogout);
            pnlHeader.Controls.Add(lblUserInfo);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1040, 76);
            pnlHeader.TabIndex = 0;
            // 
            // btnLogout
            // 
            btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLogout.BackColor = Color.FromArgb(220, 38, 38);
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(185, 28, 28);
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(904, 19);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(112, 38);
            btnLogout.TabIndex = 2;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // lblUserInfo
            // 
            lblUserInfo.AutoSize = true;
            lblUserInfo.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUserInfo.ForeColor = Color.FromArgb(148, 163, 184);
            lblUserInfo.Location = new Point(26, 45);
            lblUserInfo.Name = "lblUserInfo";
            lblUserInfo.Size = new Size(204, 25);
            lblUserInfo.TabIndex = 1;
            lblUserInfo.Text = "Signed in as Passenger";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(22, 6);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(343, 45);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Passenger Dashboard";
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(30, 41, 59);
            pnlSidebar.Controls.Add(btnChangePassword);
            pnlSidebar.Controls.Add(btnBookingHistory);
            pnlSidebar.Controls.Add(btnBookSeat);
            pnlSidebar.Controls.Add(lblNavHeader);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 76);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(280, 564);
            pnlSidebar.TabIndex = 1;
            // 
            // btnBookingHistory
            // 
            btnBookingHistory.BackColor = Color.FromArgb(51, 65, 85);
            btnBookingHistory.Cursor = Cursors.Hand;
            btnBookingHistory.FlatAppearance.BorderSize = 0;
            btnBookingHistory.FlatAppearance.MouseOverBackColor = Color.FromArgb(37, 99, 235);
            btnBookingHistory.FlatStyle = FlatStyle.Flat;
            btnBookingHistory.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBookingHistory.ForeColor = Color.White;
            btnBookingHistory.Location = new Point(16, 104);
            btnBookingHistory.Name = "btnBookingHistory";
            btnBookingHistory.Padding = new Padding(12, 0, 0, 0);
            btnBookingHistory.Size = new Size(248, 42);
            btnBookingHistory.TabIndex = 2;
            btnBookingHistory.Text = "View My Booking History";
            btnBookingHistory.TextAlign = ContentAlignment.MiddleLeft;
            btnBookingHistory.UseVisualStyleBackColor = false;
            btnBookingHistory.Click += btnBookingHistory_Click;
            // 
            // btnChangePassword
            // 
            btnChangePassword.BackColor = Color.FromArgb(51, 65, 85);
            btnChangePassword.Cursor = Cursors.Hand;
            btnChangePassword.FlatAppearance.BorderSize = 0;
            btnChangePassword.FlatAppearance.MouseOverBackColor = Color.FromArgb(37, 99, 235);
            btnChangePassword.FlatStyle = FlatStyle.Flat;
            btnChangePassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnChangePassword.ForeColor = Color.White;
            btnChangePassword.Location = new Point(16, 156);
            btnChangePassword.Name = "btnChangePassword";
            btnChangePassword.Padding = new Padding(12, 0, 0, 0);
            btnChangePassword.Size = new Size(248, 42);
            btnChangePassword.TabIndex = 3;
            btnChangePassword.Text = "Change Password";
            btnChangePassword.TextAlign = ContentAlignment.MiddleLeft;
            btnChangePassword.UseVisualStyleBackColor = false;
            btnChangePassword.Click += btnChangePassword_Click;
            // 
            // btnBookSeat
            // 
            btnBookSeat.BackColor = Color.FromArgb(51, 65, 85);
            btnBookSeat.Cursor = Cursors.Hand;
            btnBookSeat.FlatAppearance.BorderSize = 0;
            btnBookSeat.FlatAppearance.MouseOverBackColor = Color.FromArgb(37, 99, 235);
            btnBookSeat.FlatStyle = FlatStyle.Flat;
            btnBookSeat.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBookSeat.ForeColor = Color.White;
            btnBookSeat.Location = new Point(16, 52);
            btnBookSeat.Name = "btnBookSeat";
            btnBookSeat.Padding = new Padding(12, 0, 0, 0);
            btnBookSeat.Size = new Size(248, 42);
            btnBookSeat.TabIndex = 1;
            btnBookSeat.Text = "Book Available Seat";
            btnBookSeat.TextAlign = ContentAlignment.MiddleLeft;
            btnBookSeat.UseVisualStyleBackColor = false;
            btnBookSeat.Click += btnBookSeat_Click;
            // 
            // lblNavHeader
            // 
            lblNavHeader.AutoSize = true;
            lblNavHeader.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNavHeader.ForeColor = Color.FromArgb(148, 163, 184);
            lblNavHeader.Location = new Point(20, 22);
            lblNavHeader.Name = "lblNavHeader";
            lblNavHeader.Size = new Size(160, 23);
            lblNavHeader.TabIndex = 0;
            lblNavHeader.Text = "PASSENGER MENU";
            // 
            // pnlMain
            // 
            pnlMain.BackColor = Color.FromArgb(241, 245, 249);
            pnlMain.Controls.Add(dgvTrips);
            pnlMain.Controls.Add(lblResultCount);
            pnlMain.Controls.Add(pnlSearchBar);
            pnlMain.Controls.Add(lblSearchHint);
            pnlMain.Controls.Add(lblSearchSection);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(280, 76);
            pnlMain.Name = "pnlMain";
            pnlMain.Size = new Size(800, 564);
            pnlMain.TabIndex = 2;
            // 
            // dgvTrips
            // 
            dgvTrips.AllowUserToAddRows = false;
            dgvTrips.AllowUserToDeleteRows = false;
            dgvTrips.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvTrips.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTrips.BackgroundColor = Color.White;
            dgvTrips.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTrips.Location = new Point(24, 160);
            dgvTrips.MultiSelect = false;
            dgvTrips.Name = "dgvTrips";
            dgvTrips.ReadOnly = true;
            dgvTrips.RowHeadersVisible = false;
            dgvTrips.RowHeadersWidth = 62;
            dgvTrips.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTrips.Size = new Size(752, 380);
            dgvTrips.TabIndex = 4;
            // 
            // lblResultCount
            // 
            lblResultCount.AutoSize = true;
            lblResultCount.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblResultCount.ForeColor = Color.FromArgb(71, 85, 105);
            lblResultCount.Location = new Point(24, 136);
            lblResultCount.Name = "lblResultCount";
            lblResultCount.Size = new Size(138, 25);
            lblResultCount.TabIndex = 3;
            lblResultCount.Text = "Loading trips...";
            // 
            // pnlSearchBar
            // 
            pnlSearchBar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlSearchBar.BackColor = Color.White;
            pnlSearchBar.BorderStyle = BorderStyle.FixedSingle;
            pnlSearchBar.Controls.Add(btnReset);
            pnlSearchBar.Controls.Add(btnSearch);
            pnlSearchBar.Controls.Add(txtSearch);
            pnlSearchBar.Location = new Point(24, 74);
            pnlSearchBar.Name = "pnlSearchBar";
            pnlSearchBar.Size = new Size(752, 54);
            pnlSearchBar.TabIndex = 2;
            // 
            // btnReset
            // 
            btnReset.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnReset.BackColor = Color.FromArgb(226, 232, 240);
            btnReset.Cursor = Cursors.Hand;
            btnReset.FlatAppearance.BorderSize = 0;
            btnReset.FlatAppearance.MouseOverBackColor = Color.FromArgb(203, 213, 225);
            btnReset.FlatStyle = FlatStyle.Flat;
            btnReset.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReset.ForeColor = Color.FromArgb(30, 41, 59);
            btnReset.Location = new Point(636, 11);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(100, 31);
            btnReset.TabIndex = 2;
            btnReset.Text = "Show All";
            btnReset.UseVisualStyleBackColor = false;
            btnReset.Click += btnReset_Click;
            // 
            // btnSearch
            // 
            btnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSearch.BackColor = Color.FromArgb(37, 99, 235);
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(516, 11);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(112, 31);
            btnSearch.TabIndex = 1;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // txtSearch
            // 
            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSearch.BackColor = Color.FromArgb(248, 250, 252);
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSearch.ForeColor = Color.FromArgb(15, 23, 42);
            txtSearch.Location = new Point(14, 13);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Type origin, destination, coach, bus type, or Trip ID...";
            txtSearch.Size = new Size(490, 35);
            txtSearch.TabIndex = 0;
            // 
            // lblSearchHint
            // 
            lblSearchHint.AutoSize = true;
            lblSearchHint.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSearchHint.ForeColor = Color.FromArgb(100, 116, 139);
            lblSearchHint.Location = new Point(24, 46);
            lblSearchHint.Name = "lblSearchHint";
            lblSearchHint.Size = new Size(563, 25);
            lblSearchHint.TabIndex = 1;
            lblSearchHint.Text = "Search by Trip ID, origin, destination, coach number, bus type, or date";
            // 
            // lblSearchSection
            // 
            lblSearchSection.AutoSize = true;
            lblSearchSection.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSearchSection.ForeColor = Color.FromArgb(15, 23, 42);
            lblSearchSection.Location = new Point(24, 10);
            lblSearchSection.Name = "lblSearchSection";
            lblSearchSection.Size = new Size(268, 36);
            lblSearchSection.TabIndex = 0;
            lblSearchSection.Text = "Universal Trip Search";
            // 
            // PassengerDashboard
            // 
            AcceptButton = btnSearch;
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1140, 755);
            Controls.Add(pnlMain);
            Controls.Add(pnlSidebar);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimumSize = new Size(1140, 755);
            Name = "PassengerDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Passenger Dashboard - Bus Ticketing System";
            Load += PassengerDashboard_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
            pnlMain.ResumeLayout(false);
            pnlMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTrips).EndInit();
            pnlSearchBar.ResumeLayout(false);
            pnlSearchBar.PerformLayout();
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
        private System.Windows.Forms.Button btnChangePassword;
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
