namespace BusTicketingSystem.Forms
{
    partial class BoardingManifestForm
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
            pnlFooter = new Panel();
            btnCheckIn = new Button();
            btnPrintManifest = new Button();
            lblHint = new Label();
            pnlMain = new Panel();
            dgvManifest = new DataGridView();
            lblManifestSummary = new Label();
            lblManifestHeader = new Label();
            dgvTrips = new DataGridView();
            pnlSearchBar = new Panel();
            btnShowAll = new Button();
            btnSearch = new Button();
            txtSearch = new TextBox();
            pnlHeader.SuspendLayout();
            pnlFooter.SuspendLayout();
            pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvManifest).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvTrips).BeginInit();
            pnlSearchBar.SuspendLayout();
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
            pnlHeader.Size = new Size(1140, 72);
            pnlHeader.TabIndex = 0;
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.BackColor = Color.FromArgb(51, 65, 85);
            btnClose.Cursor = Cursors.Hand;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(71, 85, 105);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(1008, 17);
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
            lblUserInfo.Size = new Size(132, 25);
            lblUserInfo.TabIndex = 1;
            lblUserInfo.Text = "Signed in user";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 15.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(24, 8);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(562, 42);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Boarding Check-in && Passenger Manifest";
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.White;
            pnlFooter.BorderStyle = BorderStyle.FixedSingle;
            pnlFooter.Controls.Add(btnCheckIn);
            pnlFooter.Controls.Add(btnPrintManifest);
            pnlFooter.Controls.Add(lblHint);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(0, 652);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(1140, 68);
            pnlFooter.TabIndex = 2;
            // 
            // btnCheckIn
            // 
            btnCheckIn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCheckIn.BackColor = Color.FromArgb(22, 163, 74);
            btnCheckIn.Cursor = Cursors.Hand;
            btnCheckIn.FlatAppearance.BorderSize = 0;
            btnCheckIn.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 128, 61);
            btnCheckIn.FlatStyle = FlatStyle.Flat;
            btnCheckIn.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCheckIn.ForeColor = Color.White;
            btnCheckIn.Location = new Point(738, 13);
            btnCheckIn.Name = "btnCheckIn";
            btnCheckIn.Size = new Size(190, 40);
            btnCheckIn.TabIndex = 1;
            btnCheckIn.Text = "Check In Selected";
            btnCheckIn.UseVisualStyleBackColor = false;
            btnCheckIn.Click += btnCheckIn_Click;
            // 
            // btnPrintManifest
            // 
            btnPrintManifest.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnPrintManifest.BackColor = Color.FromArgb(226, 232, 240);
            btnPrintManifest.Cursor = Cursors.Hand;
            btnPrintManifest.FlatAppearance.BorderSize = 0;
            btnPrintManifest.FlatStyle = FlatStyle.Flat;
            btnPrintManifest.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPrintManifest.ForeColor = Color.FromArgb(30, 41, 59);
            btnPrintManifest.Location = new Point(940, 13);
            btnPrintManifest.Name = "btnPrintManifest";
            btnPrintManifest.Size = new Size(180, 40);
            btnPrintManifest.TabIndex = 2;
            btnPrintManifest.Text = "Print Manifest";
            btnPrintManifest.UseVisualStyleBackColor = false;
            btnPrintManifest.Click += btnPrintManifest_Click;
            // 
            // lblHint
            // 
            lblHint.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblHint.AutoSize = false;
            lblHint.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHint.ForeColor = Color.FromArgb(71, 85, 105);
            lblHint.Location = new Point(24, 21);
            lblHint.Name = "lblHint";
            lblHint.Size = new Size(690, 26);
            lblHint.TabIndex = 0;
            lblHint.Text = "Select a ticket, click Check In. No refund after boarding.";
            // 
            // pnlMain
            // 
            pnlMain.BackColor = Color.FromArgb(241, 245, 249);
            pnlMain.Controls.Add(dgvManifest);
            pnlMain.Controls.Add(lblManifestSummary);
            pnlMain.Controls.Add(lblManifestHeader);
            pnlMain.Controls.Add(dgvTrips);
            pnlMain.Controls.Add(pnlSearchBar);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(0, 72);
            pnlMain.Name = "pnlMain";
            pnlMain.Size = new Size(1140, 580);
            pnlMain.TabIndex = 1;
            // 
            // dgvManifest
            // 
            dgvManifest.AllowUserToAddRows = false;
            dgvManifest.AllowUserToDeleteRows = false;
            dgvManifest.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvManifest.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvManifest.BackgroundColor = Color.White;
            dgvManifest.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvManifest.Location = new Point(20, 318);
            dgvManifest.MultiSelect = false;
            dgvManifest.Name = "dgvManifest";
            dgvManifest.ReadOnly = true;
            dgvManifest.RowHeadersVisible = false;
            dgvManifest.RowHeadersWidth = 62;
            dgvManifest.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvManifest.Size = new Size(1100, 242);
            dgvManifest.TabIndex = 4;
            // 
            // lblManifestSummary
            // 
            lblManifestSummary.AutoSize = true;
            lblManifestSummary.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblManifestSummary.ForeColor = Color.FromArgb(71, 85, 105);
            lblManifestSummary.Location = new Point(20, 286);
            lblManifestSummary.Name = "lblManifestSummary";
            lblManifestSummary.Size = new Size(354, 25);
            lblManifestSummary.TabIndex = 3;
            lblManifestSummary.Text = "Select a trip to view its passenger manifest.";
            // 
            // lblManifestHeader
            // 
            lblManifestHeader.AutoSize = true;
            lblManifestHeader.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblManifestHeader.ForeColor = Color.FromArgb(15, 23, 42);
            lblManifestHeader.Location = new Point(20, 250);
            lblManifestHeader.Name = "lblManifestHeader";
            lblManifestHeader.Size = new Size(222, 32);
            lblManifestHeader.TabIndex = 2;
            lblManifestHeader.Text = "Passenger Manifest";
            // 
            // dgvTrips
            // 
            dgvTrips.AllowUserToAddRows = false;
            dgvTrips.AllowUserToDeleteRows = false;
            dgvTrips.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvTrips.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTrips.BackgroundColor = Color.White;
            dgvTrips.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTrips.Location = new Point(20, 78);
            dgvTrips.MultiSelect = false;
            dgvTrips.Name = "dgvTrips";
            dgvTrips.ReadOnly = true;
            dgvTrips.RowHeadersVisible = false;
            dgvTrips.RowHeadersWidth = 62;
            dgvTrips.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTrips.Size = new Size(1100, 162);
            dgvTrips.TabIndex = 1;
            dgvTrips.SelectionChanged += dgvTrips_SelectionChanged;
            // 
            // pnlSearchBar
            // 
            pnlSearchBar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlSearchBar.BackColor = Color.White;
            pnlSearchBar.BorderStyle = BorderStyle.FixedSingle;
            pnlSearchBar.Controls.Add(btnShowAll);
            pnlSearchBar.Controls.Add(btnSearch);
            pnlSearchBar.Controls.Add(txtSearch);
            pnlSearchBar.Location = new Point(20, 16);
            pnlSearchBar.Name = "pnlSearchBar";
            pnlSearchBar.Size = new Size(1100, 52);
            pnlSearchBar.TabIndex = 0;
            // 
            // btnShowAll
            // 
            btnShowAll.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnShowAll.BackColor = Color.FromArgb(226, 232, 240);
            btnShowAll.Cursor = Cursors.Hand;
            btnShowAll.FlatAppearance.BorderSize = 0;
            btnShowAll.FlatStyle = FlatStyle.Flat;
            btnShowAll.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnShowAll.ForeColor = Color.FromArgb(30, 41, 59);
            btnShowAll.Location = new Point(986, 10);
            btnShowAll.Name = "btnShowAll";
            btnShowAll.Size = new Size(102, 30);
            btnShowAll.TabIndex = 2;
            btnShowAll.Text = "Show All";
            btnShowAll.UseVisualStyleBackColor = false;
            btnShowAll.Click += btnShowAll_Click;
            // 
            // btnSearch
            // 
            btnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSearch.BackColor = Color.FromArgb(37, 99, 235);
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(874, 10);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(102, 30);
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
            txtSearch.Location = new Point(12, 8);
            txtSearch.MaxLength = 100;
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search by Trip ID, route, coach, bus type, or date...";
            txtSearch.Size = new Size(852, 35);
            txtSearch.TabIndex = 0;
            // 
            // BoardingManifestForm
            // 
            AcceptButton = btnSearch;
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1140, 755);
            Controls.Add(pnlMain);
            Controls.Add(pnlFooter);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimumSize = new Size(1140, 755);
            Name = "BoardingManifestForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Boarding Check-in & Passenger Manifest - Bus Ticketing System";
            Load += BoardingManifestForm_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlFooter.ResumeLayout(false);
            pnlFooter.PerformLayout();
            pnlMain.ResumeLayout(false);
            pnlMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvManifest).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvTrips).EndInit();
            pnlSearchBar.ResumeLayout(false);
            pnlSearchBar.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblUserInfo;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Button btnCheckIn;
        private System.Windows.Forms.Button btnPrintManifest;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Panel pnlSearchBar;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnShowAll;
        private System.Windows.Forms.DataGridView dgvTrips;
        private System.Windows.Forms.Label lblManifestHeader;
        private System.Windows.Forms.Label lblManifestSummary;
        private System.Windows.Forms.DataGridView dgvManifest;
    }
}
