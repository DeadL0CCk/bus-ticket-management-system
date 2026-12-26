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
            pnlHeader = new Panel();
            btnClose = new Button();
            lblUserInfo = new Label();
            lblTitle = new Label();
            pnlEditor = new Panel();
            btnClear = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            btnAdd = new Button();
            dtpArrival = new DateTimePicker();
            lblArrival = new Label();
            dtpDeparture = new DateTimePicker();
            lblDeparture = new Label();
            cmbBus = new ComboBox();
            lblBus = new Label();
            cmbRoute = new ComboBox();
            lblRoute = new Label();
            lblFormTitle = new Label();
            pnlMain = new Panel();
            dgvTrips = new DataGridView();
            pnlSearchBar = new Panel();
            btnShowAll = new Button();
            btnSearch = new Button();
            txtSearch = new TextBox();
            pnlHeader.SuspendLayout();
            pnlEditor.SuspendLayout();
            pnlMain.SuspendLayout();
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
            pnlHeader.Size = new Size(1100, 72);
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
            btnClose.Location = new Point(964, 17);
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
            lblTitle.Size = new Size(357, 42);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Manage Trip Schedules";
            // 
            // pnlEditor
            // 
            pnlEditor.BackColor = Color.White;
            pnlEditor.BorderStyle = BorderStyle.FixedSingle;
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
            pnlEditor.Dock = DockStyle.Left;
            pnlEditor.Location = new Point(0, 72);
            pnlEditor.Name = "pnlEditor";
            pnlEditor.Size = new Size(348, 588);
            pnlEditor.TabIndex = 1;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(226, 232, 240);
            btnClear.Cursor = Cursors.Hand;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.ForeColor = Color.FromArgb(30, 41, 59);
            btnClear.Location = new Point(180, 382);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(144, 38);
            btnClear.TabIndex = 7;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(220, 38, 38);
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(22, 382);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(144, 38);
            btnDelete.TabIndex = 6;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.FromArgb(15, 23, 42);
            btnUpdate.Cursor = Cursors.Hand;
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(180, 332);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(144, 38);
            btnUpdate.TabIndex = 5;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(37, 99, 235);
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(22, 332);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(144, 38);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "Add Trip";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // dtpArrival
            // 
            dtpArrival.CustomFormat = "dd MMM yyyy  hh:mm tt";
            dtpArrival.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpArrival.Format = DateTimePickerFormat.Custom;
            dtpArrival.Location = new Point(22, 276);
            dtpArrival.Name = "dtpArrival";
            dtpArrival.Size = new Size(302, 34);
            dtpArrival.TabIndex = 3;
            // 
            // lblArrival
            // 
            lblArrival.AutoSize = true;
            lblArrival.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblArrival.ForeColor = Color.FromArgb(51, 65, 85);
            lblArrival.Location = new Point(22, 254);
            lblArrival.Name = "lblArrival";
            lblArrival.Size = new Size(119, 25);
            lblArrival.TabIndex = 4;
            lblArrival.Text = "Arrival Time";
            // 
            // dtpDeparture
            // 
            dtpDeparture.CustomFormat = "dd MMM yyyy  hh:mm tt";
            dtpDeparture.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpDeparture.Format = DateTimePickerFormat.Custom;
            dtpDeparture.Location = new Point(22, 212);
            dtpDeparture.Name = "dtpDeparture";
            dtpDeparture.Size = new Size(302, 34);
            dtpDeparture.TabIndex = 2;
            // 
            // lblDeparture
            // 
            lblDeparture.AutoSize = true;
            lblDeparture.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDeparture.ForeColor = Color.FromArgb(51, 65, 85);
            lblDeparture.Location = new Point(22, 190);
            lblDeparture.Name = "lblDeparture";
            lblDeparture.Size = new Size(152, 25);
            lblDeparture.TabIndex = 3;
            lblDeparture.Text = "Departure Time";
            // 
            // cmbBus
            // 
            cmbBus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBus.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbBus.FormattingEnabled = true;
            cmbBus.Location = new Point(22, 148);
            cmbBus.Name = "cmbBus";
            cmbBus.Size = new Size(302, 36);
            cmbBus.TabIndex = 1;
            // 
            // lblBus
            // 
            lblBus.AutoSize = true;
            lblBus.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBus.ForeColor = Color.FromArgb(51, 65, 85);
            lblBus.Location = new Point(22, 126);
            lblBus.Name = "lblBus";
            lblBus.Size = new Size(116, 25);
            lblBus.TabIndex = 2;
            lblBus.Text = "Bus / Coach";
            // 
            // cmbRoute
            // 
            cmbRoute.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRoute.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbRoute.FormattingEnabled = true;
            cmbRoute.Location = new Point(22, 84);
            cmbRoute.Name = "cmbRoute";
            cmbRoute.Size = new Size(302, 36);
            cmbRoute.TabIndex = 0;
            // 
            // lblRoute
            // 
            lblRoute.AutoSize = true;
            lblRoute.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRoute.ForeColor = Color.FromArgb(51, 65, 85);
            lblRoute.Location = new Point(22, 62);
            lblRoute.Name = "lblRoute";
            lblRoute.Size = new Size(65, 25);
            lblRoute.TabIndex = 1;
            lblRoute.Text = "Route";
            // 
            // lblFormTitle
            // 
            lblFormTitle.AutoSize = true;
            lblFormTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFormTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblFormTitle.Location = new Point(22, 22);
            lblFormTitle.Name = "lblFormTitle";
            lblFormTitle.Size = new Size(252, 32);
            lblFormTitle.TabIndex = 0;
            lblFormTitle.Text = "Trip Schedule Details";
            // 
            // pnlMain
            // 
            pnlMain.BackColor = Color.FromArgb(241, 245, 249);
            pnlMain.Controls.Add(dgvTrips);
            pnlMain.Controls.Add(pnlSearchBar);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(348, 72);
            pnlMain.Name = "pnlMain";
            pnlMain.Size = new Size(752, 588);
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
            dgvTrips.Location = new Point(20, 86);
            dgvTrips.MultiSelect = false;
            dgvTrips.Name = "dgvTrips";
            dgvTrips.ReadOnly = true;
            dgvTrips.RowHeadersVisible = false;
            dgvTrips.RowHeadersWidth = 62;
            dgvTrips.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTrips.Size = new Size(712, 480);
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
            pnlSearchBar.Location = new Point(20, 20);
            pnlSearchBar.Name = "pnlSearchBar";
            pnlSearchBar.Size = new Size(712, 52);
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
            btnShowAll.Location = new Point(600, 10);
            btnShowAll.Name = "btnShowAll";
            btnShowAll.Size = new Size(98, 30);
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
            btnSearch.Location = new Point(490, 10);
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
            txtSearch.Location = new Point(12, 12);
            txtSearch.MaxLength = 100;
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search trips by Trip ID, origin, destination, coach, or bus type...";
            txtSearch.Size = new Size(466, 35);
            txtSearch.TabIndex = 0;
            // 
            // ScheduleForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1140, 755);
            Controls.Add(pnlMain);
            Controls.Add(pnlEditor);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimumSize = new Size(1140, 755);
            Name = "ScheduleForm";
            StartPosition = FormStartPosition.CenterScreen;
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
