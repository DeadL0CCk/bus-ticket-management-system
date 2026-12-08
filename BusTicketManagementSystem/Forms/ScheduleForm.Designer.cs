namespace BusTicketingSystem.Forms
{
    partial class ScheduleForm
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
            pnlEditor = new System.Windows.Forms.Panel();
            btnClear = new System.Windows.Forms.Button();
            btnDelete = new System.Windows.Forms.Button();
            btnUpdate = new System.Windows.Forms.Button();
            btnAdd = new System.Windows.Forms.Button();
            dtpArrival = new System.Windows.Forms.DateTimePicker();
            lblArrival = new System.Windows.Forms.Label();
            dtpDeparture = new System.Windows.Forms.DateTimePicker();
            lblDeparture = new System.Windows.Forms.Label();
            cmbBus = new System.Windows.Forms.ComboBox();
            lblBus = new System.Windows.Forms.Label();
            cmbRoute = new System.Windows.Forms.ComboBox();
            lblRoute = new System.Windows.Forms.Label();
            lblFormTitle = new System.Windows.Forms.Label();
            pnlMain = new System.Windows.Forms.Panel();
            dgvTrips = new System.Windows.Forms.DataGridView();
            pnlSearchBar = new System.Windows.Forms.Panel();
            btnShowAll = new System.Windows.Forms.Button();
            btnSearch = new System.Windows.Forms.Button();
            txtSearch = new System.Windows.Forms.TextBox();
            pnlHeader.SuspendLayout();
            pnlEditor.SuspendLayout();
            pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTrips).BeginInit();
            pnlSearchBar.SuspendLayout();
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
            pnlHeader.Size = new System.Drawing.Size(1100, 72);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 15.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblTitle.ForeColor = System.Drawing.Color.White;
            lblTitle.Location = new System.Drawing.Point(24, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(248, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Manage Trip Schedules";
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
            btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnClose.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnClose.ForeColor = System.Drawing.Color.White;
            btnClose.Location = new System.Drawing.Point(964, 17);
            btnClose.Name = "btnClose";
            btnClose.Size = new System.Drawing.Size(112, 38);
            btnClose.TabIndex = 2;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // pnlEditor
            // 
            pnlEditor.BackColor = System.Drawing.Color.White;
            pnlEditor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlEditor.Controls.Add(btnClear);
            pnlEditor.Controls.Add(btnDelete);
            pnlEditor.Controls.Add(btnUpdate);
            pnlEditor.Controls.Add(btnAdd);
            pnlEditor.Controls.Add(dtpArrival);
            pnlEditor.Controls.Add(lblArrival);
            pnlEditor.Controls.Add(dtpDeparture);
            pnlEditor.Controls.Add(lblDeparture);
            pnlEditor.Controls.Add(cmbBus);
            pnlEditor.Controls.Add(lblBus);
            pnlEditor.Controls.Add(cmbRoute);
            pnlEditor.Controls.Add(lblRoute);
            pnlEditor.Controls.Add(lblFormTitle);
            pnlEditor.Dock = System.Windows.Forms.DockStyle.Left;
            pnlEditor.Location = new System.Drawing.Point(0, 72);
            pnlEditor.Name = "pnlEditor";
            pnlEditor.Size = new System.Drawing.Size(348, 588);
            pnlEditor.TabIndex = 1;
            // 
            // lblFormTitle
            // 
            lblFormTitle.AutoSize = true;
            lblFormTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblFormTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            lblFormTitle.Location = new System.Drawing.Point(22, 22);
            lblFormTitle.Name = "lblFormTitle";
            lblFormTitle.Size = new System.Drawing.Size(147, 21);
            lblFormTitle.TabIndex = 0;
            lblFormTitle.Text = "Trip Schedule Details";
            // 
            // lblRoute
            // 
            lblRoute.AutoSize = true;
            lblRoute.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblRoute.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            lblRoute.Location = new System.Drawing.Point(22, 62);
            lblRoute.Name = "lblRoute";
            lblRoute.Size = new System.Drawing.Size(45, 17);
            lblRoute.TabIndex = 1;
            lblRoute.Text = "Route";
            // 
            // cmbRoute
            // 
            cmbRoute.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbRoute.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            cmbRoute.FormattingEnabled = true;
            cmbRoute.Location = new System.Drawing.Point(22, 84);
            cmbRoute.Name = "cmbRoute";
            cmbRoute.Size = new System.Drawing.Size(302, 25);
            cmbRoute.TabIndex = 0;
            // 
            // lblBus
            // 
            lblBus.AutoSize = true;
            lblBus.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblBus.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            lblBus.Location = new System.Drawing.Point(22, 126);
            lblBus.Name = "lblBus";
            lblBus.Size = new System.Drawing.Size(80, 17);
            lblBus.TabIndex = 2;
            lblBus.Text = "Bus / Coach";
            // 
            // cmbBus
            // 
            cmbBus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbBus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            cmbBus.FormattingEnabled = true;
            cmbBus.Location = new System.Drawing.Point(22, 148);
            cmbBus.Name = "cmbBus";
            cmbBus.Size = new System.Drawing.Size(302, 25);
            cmbBus.TabIndex = 1;
            // 
            // lblDeparture
            // 
            lblDeparture.AutoSize = true;
            lblDeparture.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblDeparture.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            lblDeparture.Location = new System.Drawing.Point(22, 190);
            lblDeparture.Name = "lblDeparture";
            lblDeparture.Size = new System.Drawing.Size(108, 17);
            lblDeparture.TabIndex = 3;
            lblDeparture.Text = "Departure Time";
            // 
            // dtpDeparture
            // 
            dtpDeparture.CustomFormat = "dd MMM yyyy  hh:mm tt";
            dtpDeparture.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            dtpDeparture.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            dtpDeparture.Location = new System.Drawing.Point(22, 212);
            dtpDeparture.Name = "dtpDeparture";
            dtpDeparture.Size = new System.Drawing.Size(302, 25);
            dtpDeparture.TabIndex = 2;
            // 
            // lblArrival
            // 
            lblArrival.AutoSize = true;
            lblArrival.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblArrival.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            lblArrival.Location = new System.Drawing.Point(22, 254);
            lblArrival.Name = "lblArrival";
            lblArrival.Size = new System.Drawing.Size(87, 17);
            lblArrival.TabIndex = 4;
            lblArrival.Text = "Arrival Time";
            // 
            // dtpArrival
            // 
            dtpArrival.CustomFormat = "dd MMM yyyy  hh:mm tt";
            dtpArrival.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            dtpArrival.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            dtpArrival.Location = new System.Drawing.Point(22, 276);
            dtpArrival.Name = "dtpArrival";
            dtpArrival.Size = new System.Drawing.Size(302, 25);
            dtpArrival.TabIndex = 3;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnAdd.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnAdd.ForeColor = System.Drawing.Color.White;
            btnAdd.Location = new System.Drawing.Point(22, 332);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new System.Drawing.Size(144, 38);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "Add Trip";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            btnUpdate.Cursor = System.Windows.Forms.Cursors.Hand;
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnUpdate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnUpdate.ForeColor = System.Drawing.Color.White;
            btnUpdate.Location = new System.Drawing.Point(180, 332);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new System.Drawing.Size(144, 38);
            btnUpdate.TabIndex = 5;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnDelete.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnDelete.ForeColor = System.Drawing.Color.White;
            btnDelete.Location = new System.Drawing.Point(22, 382);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new System.Drawing.Size(144, 38);
            btnDelete.TabIndex = 6;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnClear.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnClear.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            btnClear.Location = new System.Drawing.Point(180, 382);
            btnClear.Name = "btnClear";
            btnClear.Size = new System.Drawing.Size(144, 38);
            btnClear.TabIndex = 7;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // pnlMain
            // 
            pnlMain.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            pnlMain.Controls.Add(dgvTrips);
            pnlMain.Controls.Add(pnlSearchBar);
            pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlMain.Location = new System.Drawing.Point(348, 72);
            pnlMain.Name = "pnlMain";
            pnlMain.Size = new System.Drawing.Size(752, 588);
            pnlMain.TabIndex = 2;
            // 
            // pnlSearchBar
            // 
            pnlSearchBar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            pnlSearchBar.BackColor = System.Drawing.Color.White;
            pnlSearchBar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlSearchBar.Controls.Add(btnShowAll);
            pnlSearchBar.Controls.Add(btnSearch);
            pnlSearchBar.Controls.Add(txtSearch);
            pnlSearchBar.Location = new System.Drawing.Point(20, 20);
            pnlSearchBar.Name = "pnlSearchBar";
            pnlSearchBar.Size = new System.Drawing.Size(712, 52);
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
            txtSearch.PlaceholderText = "Search trips by Trip ID, origin, destination, coach, or bus type...";
            txtSearch.Size = new System.Drawing.Size(466, 26);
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
            btnSearch.Location = new System.Drawing.Point(490, 10);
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
            btnShowAll.Location = new System.Drawing.Point(600, 10);
            btnShowAll.Name = "btnShowAll";
            btnShowAll.Size = new System.Drawing.Size(98, 30);
            btnShowAll.TabIndex = 2;
            btnShowAll.Text = "Show All";
            btnShowAll.UseVisualStyleBackColor = false;
            btnShowAll.Click += btnShowAll_Click;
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
            dgvTrips.Location = new System.Drawing.Point(20, 86);
            dgvTrips.MultiSelect = false;
            dgvTrips.Name = "dgvTrips";
            dgvTrips.ReadOnly = true;
            dgvTrips.RowHeadersVisible = false;
            dgvTrips.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvTrips.Size = new System.Drawing.Size(712, 480);
            dgvTrips.TabIndex = 1;
            dgvTrips.SelectionChanged += dgvTrips_SelectionChanged;
            // 
            // ScheduleForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            ClientSize = new System.Drawing.Size(1100, 660);
            Controls.Add(pnlMain);
            Controls.Add(pnlEditor);
            Controls.Add(pnlHeader);
            Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            MinimumSize = new System.Drawing.Size(940, 580);
            Name = "ScheduleForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Manage Trip Schedules - Bus Ticketing System";
            Load += ScheduleForm_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlEditor.ResumeLayout(false);
            pnlEditor.PerformLayout();
            pnlMain.ResumeLayout(false);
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
        private System.Windows.Forms.Panel pnlEditor;
        private System.Windows.Forms.Label lblFormTitle;
        private System.Windows.Forms.Label lblRoute;
        private System.Windows.Forms.ComboBox cmbRoute;
        private System.Windows.Forms.Label lblBus;
        private System.Windows.Forms.ComboBox cmbBus;
        private System.Windows.Forms.Label lblDeparture;
        private System.Windows.Forms.DateTimePicker dtpDeparture;
        private System.Windows.Forms.Label lblArrival;
        private System.Windows.Forms.DateTimePicker dtpArrival;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Panel pnlSearchBar;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnShowAll;
        private System.Windows.Forms.DataGridView dgvTrips;
    }
}
