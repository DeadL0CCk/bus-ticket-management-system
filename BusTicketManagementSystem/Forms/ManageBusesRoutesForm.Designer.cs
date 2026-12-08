namespace BusTicketingSystem.Forms
{
    partial class ManageBusesRoutesForm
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
            tabMain = new System.Windows.Forms.TabControl();
            tabBuses = new System.Windows.Forms.TabPage();
            dgvBuses = new System.Windows.Forms.DataGridView();
            pnlBusSearch = new System.Windows.Forms.Panel();
            btnBusShowAll = new System.Windows.Forms.Button();
            btnBusSearch = new System.Windows.Forms.Button();
            txtBusSearch = new System.Windows.Forms.TextBox();
            pnlBusEditor = new System.Windows.Forms.Panel();
            btnBusClear = new System.Windows.Forms.Button();
            btnBusDelete = new System.Windows.Forms.Button();
            btnBusUpdate = new System.Windows.Forms.Button();
            btnBusAdd = new System.Windows.Forms.Button();
            txtTotalSeats = new System.Windows.Forms.TextBox();
            lblTotalSeats = new System.Windows.Forms.Label();
            txtCoachNo = new System.Windows.Forms.TextBox();
            lblCoachNo = new System.Windows.Forms.Label();
            cmbBusType = new System.Windows.Forms.ComboBox();
            lblBusType = new System.Windows.Forms.Label();
            lblBusFormTitle = new System.Windows.Forms.Label();
            tabRoutes = new System.Windows.Forms.TabPage();
            dgvRoutes = new System.Windows.Forms.DataGridView();
            pnlRouteSearch = new System.Windows.Forms.Panel();
            btnRouteShowAll = new System.Windows.Forms.Button();
            btnRouteSearch = new System.Windows.Forms.Button();
            txtRouteSearch = new System.Windows.Forms.TextBox();
            pnlRouteEditor = new System.Windows.Forms.Panel();
            btnRouteClear = new System.Windows.Forms.Button();
            btnRouteDelete = new System.Windows.Forms.Button();
            btnRouteUpdate = new System.Windows.Forms.Button();
            btnRouteAdd = new System.Windows.Forms.Button();
            txtBaseFare = new System.Windows.Forms.TextBox();
            lblBaseFare = new System.Windows.Forms.Label();
            txtDistanceKm = new System.Windows.Forms.TextBox();
            lblDistanceKm = new System.Windows.Forms.Label();
            txtDestination = new System.Windows.Forms.TextBox();
            lblDestination = new System.Windows.Forms.Label();
            txtOrigin = new System.Windows.Forms.TextBox();
            lblOrigin = new System.Windows.Forms.Label();
            lblRouteFormTitle = new System.Windows.Forms.Label();
            pnlHeader.SuspendLayout();
            tabMain.SuspendLayout();
            tabBuses.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBuses).BeginInit();
            pnlBusSearch.SuspendLayout();
            pnlBusEditor.SuspendLayout();
            tabRoutes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRoutes).BeginInit();
            pnlRouteSearch.SuspendLayout();
            pnlRouteEditor.SuspendLayout();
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
            pnlHeader.Size = new System.Drawing.Size(1080, 72);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 15.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblTitle.ForeColor = System.Drawing.Color.White;
            lblTitle.Location = new System.Drawing.Point(24, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(262, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Manage Buses & Routes";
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
            btnClose.Location = new System.Drawing.Point(944, 17);
            btnClose.Name = "btnClose";
            btnClose.Size = new System.Drawing.Size(112, 38);
            btnClose.TabIndex = 2;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // tabMain
            // 
            tabMain.Controls.Add(tabBuses);
            tabMain.Controls.Add(tabRoutes);
            tabMain.Dock = System.Windows.Forms.DockStyle.Fill;
            tabMain.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            tabMain.Location = new System.Drawing.Point(0, 72);
            tabMain.Name = "tabMain";
            tabMain.Padding = new System.Drawing.Point(14, 6);
            tabMain.SelectedIndex = 0;
            tabMain.Size = new System.Drawing.Size(1080, 588);
            tabMain.TabIndex = 1;
            // 
            // tabBuses
            // 
            tabBuses.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            tabBuses.Controls.Add(dgvBuses);
            tabBuses.Controls.Add(pnlBusSearch);
            tabBuses.Controls.Add(pnlBusEditor);
            tabBuses.Location = new System.Drawing.Point(4, 31);
            tabBuses.Name = "tabBuses";
            tabBuses.Padding = new System.Windows.Forms.Padding(16);
            tabBuses.Size = new System.Drawing.Size(1072, 553);
            tabBuses.TabIndex = 0;
            tabBuses.Text = "Buses";
            // 
            // pnlBusEditor
            // 
            pnlBusEditor.BackColor = System.Drawing.Color.White;
            pnlBusEditor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlBusEditor.Controls.Add(btnBusClear);
            pnlBusEditor.Controls.Add(btnBusDelete);
            pnlBusEditor.Controls.Add(btnBusUpdate);
            pnlBusEditor.Controls.Add(btnBusAdd);
            pnlBusEditor.Controls.Add(txtTotalSeats);
            pnlBusEditor.Controls.Add(lblTotalSeats);
            pnlBusEditor.Controls.Add(txtCoachNo);
            pnlBusEditor.Controls.Add(lblCoachNo);
            pnlBusEditor.Controls.Add(cmbBusType);
            pnlBusEditor.Controls.Add(lblBusType);
            pnlBusEditor.Controls.Add(lblBusFormTitle);
            pnlBusEditor.Dock = System.Windows.Forms.DockStyle.Left;
            pnlBusEditor.Location = new System.Drawing.Point(16, 16);
            pnlBusEditor.Name = "pnlBusEditor";
            pnlBusEditor.Size = new System.Drawing.Size(320, 521);
            pnlBusEditor.TabIndex = 0;
            // 
            // lblBusFormTitle
            // 
            lblBusFormTitle.AutoSize = true;
            lblBusFormTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblBusFormTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            lblBusFormTitle.Location = new System.Drawing.Point(20, 20);
            lblBusFormTitle.Name = "lblBusFormTitle";
            lblBusFormTitle.Size = new System.Drawing.Size(96, 21);
            lblBusFormTitle.TabIndex = 0;
            lblBusFormTitle.Text = "Bus Details";
            // 
            // lblBusType
            // 
            lblBusType.AutoSize = true;
            lblBusType.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblBusType.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            lblBusType.Location = new System.Drawing.Point(20, 62);
            lblBusType.Name = "lblBusType";
            lblBusType.Size = new System.Drawing.Size(65, 17);
            lblBusType.TabIndex = 1;
            lblBusType.Text = "Bus Type";
            // 
            // cmbBusType
            // 
            cmbBusType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbBusType.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            cmbBusType.FormattingEnabled = true;
            cmbBusType.Location = new System.Drawing.Point(20, 84);
            cmbBusType.Name = "cmbBusType";
            cmbBusType.Size = new System.Drawing.Size(276, 27);
            cmbBusType.TabIndex = 0;
            // 
            // lblCoachNo
            // 
            lblCoachNo.AutoSize = true;
            lblCoachNo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblCoachNo.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            lblCoachNo.Location = new System.Drawing.Point(20, 128);
            lblCoachNo.Name = "lblCoachNo";
            lblCoachNo.Size = new System.Drawing.Size(70, 17);
            lblCoachNo.TabIndex = 2;
            lblCoachNo.Text = "Coach No";
            // 
            // txtCoachNo
            // 
            txtCoachNo.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            txtCoachNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtCoachNo.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txtCoachNo.Location = new System.Drawing.Point(20, 150);
            txtCoachNo.Name = "txtCoachNo";
            txtCoachNo.PlaceholderText = "e.g. DH-AC-105";
            txtCoachNo.Size = new System.Drawing.Size(276, 26);
            txtCoachNo.TabIndex = 1;
            // 
            // lblTotalSeats
            // 
            lblTotalSeats.AutoSize = true;
            lblTotalSeats.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblTotalSeats.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            lblTotalSeats.Location = new System.Drawing.Point(20, 194);
            lblTotalSeats.Name = "lblTotalSeats";
            lblTotalSeats.Size = new System.Drawing.Size(80, 17);
            lblTotalSeats.TabIndex = 3;
            lblTotalSeats.Text = "Total Seats";
            // 
            // txtTotalSeats
            // 
            txtTotalSeats.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            txtTotalSeats.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtTotalSeats.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txtTotalSeats.Location = new System.Drawing.Point(20, 216);
            txtTotalSeats.Name = "txtTotalSeats";
            txtTotalSeats.PlaceholderText = "e.g. 12, 24, 36";
            txtTotalSeats.Size = new System.Drawing.Size(276, 26);
            txtTotalSeats.TabIndex = 2;
            // 
            // btnBusAdd
            // 
            btnBusAdd.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            btnBusAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            btnBusAdd.FlatAppearance.BorderSize = 0;
            btnBusAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnBusAdd.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnBusAdd.ForeColor = System.Drawing.Color.White;
            btnBusAdd.Location = new System.Drawing.Point(20, 272);
            btnBusAdd.Name = "btnBusAdd";
            btnBusAdd.Size = new System.Drawing.Size(132, 38);
            btnBusAdd.TabIndex = 3;
            btnBusAdd.Text = "Add Bus";
            btnBusAdd.UseVisualStyleBackColor = false;
            btnBusAdd.Click += btnBusAdd_Click;
            // 
            // btnBusUpdate
            // 
            btnBusUpdate.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            btnBusUpdate.Cursor = System.Windows.Forms.Cursors.Hand;
            btnBusUpdate.FlatAppearance.BorderSize = 0;
            btnBusUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnBusUpdate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnBusUpdate.ForeColor = System.Drawing.Color.White;
            btnBusUpdate.Location = new System.Drawing.Point(164, 272);
            btnBusUpdate.Name = "btnBusUpdate";
            btnBusUpdate.Size = new System.Drawing.Size(132, 38);
            btnBusUpdate.TabIndex = 4;
            btnBusUpdate.Text = "Update";
            btnBusUpdate.UseVisualStyleBackColor = false;
            btnBusUpdate.Click += btnBusUpdate_Click;
            // 
            // btnBusDelete
            // 
            btnBusDelete.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            btnBusDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            btnBusDelete.FlatAppearance.BorderSize = 0;
            btnBusDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnBusDelete.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnBusDelete.ForeColor = System.Drawing.Color.White;
            btnBusDelete.Location = new System.Drawing.Point(20, 322);
            btnBusDelete.Name = "btnBusDelete";
            btnBusDelete.Size = new System.Drawing.Size(132, 38);
            btnBusDelete.TabIndex = 5;
            btnBusDelete.Text = "Delete";
            btnBusDelete.UseVisualStyleBackColor = false;
            btnBusDelete.Click += btnBusDelete_Click;
            // 
            // btnBusClear
            // 
            btnBusClear.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            btnBusClear.Cursor = System.Windows.Forms.Cursors.Hand;
            btnBusClear.FlatAppearance.BorderSize = 0;
            btnBusClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnBusClear.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnBusClear.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            btnBusClear.Location = new System.Drawing.Point(164, 322);
            btnBusClear.Name = "btnBusClear";
            btnBusClear.Size = new System.Drawing.Size(132, 38);
            btnBusClear.TabIndex = 6;
            btnBusClear.Text = "Clear";
            btnBusClear.UseVisualStyleBackColor = false;
            btnBusClear.Click += btnBusClear_Click;
            // 
            // pnlBusSearch
            // 
            pnlBusSearch.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            pnlBusSearch.BackColor = System.Drawing.Color.White;
            pnlBusSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlBusSearch.Controls.Add(btnBusShowAll);
            pnlBusSearch.Controls.Add(btnBusSearch);
            pnlBusSearch.Controls.Add(txtBusSearch);
            pnlBusSearch.Location = new System.Drawing.Point(354, 16);
            pnlBusSearch.Name = "pnlBusSearch";
            pnlBusSearch.Size = new System.Drawing.Size(700, 52);
            pnlBusSearch.TabIndex = 1;
            // 
            // txtBusSearch
            // 
            txtBusSearch.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtBusSearch.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            txtBusSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtBusSearch.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txtBusSearch.Location = new System.Drawing.Point(12, 12);
            txtBusSearch.Name = "txtBusSearch";
            txtBusSearch.PlaceholderText = "Search buses by coach number or bus type...";
            txtBusSearch.Size = new System.Drawing.Size(454, 26);
            txtBusSearch.TabIndex = 0;
            // 
            // btnBusSearch
            // 
            btnBusSearch.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnBusSearch.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            btnBusSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            btnBusSearch.FlatAppearance.BorderSize = 0;
            btnBusSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnBusSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnBusSearch.ForeColor = System.Drawing.Color.White;
            btnBusSearch.Location = new System.Drawing.Point(478, 10);
            btnBusSearch.Name = "btnBusSearch";
            btnBusSearch.Size = new System.Drawing.Size(102, 30);
            btnBusSearch.TabIndex = 1;
            btnBusSearch.Text = "Search";
            btnBusSearch.UseVisualStyleBackColor = false;
            btnBusSearch.Click += btnBusSearch_Click;
            // 
            // btnBusShowAll
            // 
            btnBusShowAll.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnBusShowAll.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            btnBusShowAll.Cursor = System.Windows.Forms.Cursors.Hand;
            btnBusShowAll.FlatAppearance.BorderSize = 0;
            btnBusShowAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnBusShowAll.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnBusShowAll.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            btnBusShowAll.Location = new System.Drawing.Point(588, 10);
            btnBusShowAll.Name = "btnBusShowAll";
            btnBusShowAll.Size = new System.Drawing.Size(98, 30);
            btnBusShowAll.TabIndex = 2;
            btnBusShowAll.Text = "Show All";
            btnBusShowAll.UseVisualStyleBackColor = false;
            btnBusShowAll.Click += btnBusShowAll_Click;
            // 
            // dgvBuses
            // 
            dgvBuses.AllowUserToAddRows = false;
            dgvBuses.AllowUserToDeleteRows = false;
            dgvBuses.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvBuses.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvBuses.BackgroundColor = System.Drawing.Color.White;
            dgvBuses.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            dgvBuses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBuses.Location = new System.Drawing.Point(354, 82);
            dgvBuses.MultiSelect = false;
            dgvBuses.Name = "dgvBuses";
            dgvBuses.ReadOnly = true;
            dgvBuses.RowHeadersVisible = false;
            dgvBuses.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvBuses.Size = new System.Drawing.Size(700, 455);
            dgvBuses.TabIndex = 2;
            dgvBuses.SelectionChanged += dgvBuses_SelectionChanged;
            // 
            // tabRoutes
            // 
            tabRoutes.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            tabRoutes.Controls.Add(dgvRoutes);
            tabRoutes.Controls.Add(pnlRouteSearch);
            tabRoutes.Controls.Add(pnlRouteEditor);
            tabRoutes.Location = new System.Drawing.Point(4, 31);
            tabRoutes.Name = "tabRoutes";
            tabRoutes.Padding = new System.Windows.Forms.Padding(16);
            tabRoutes.Size = new System.Drawing.Size(1072, 553);
            tabRoutes.TabIndex = 1;
            tabRoutes.Text = "Routes";
            // 
            // pnlRouteEditor
            // 
            pnlRouteEditor.BackColor = System.Drawing.Color.White;
            pnlRouteEditor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlRouteEditor.Controls.Add(btnRouteClear);
            pnlRouteEditor.Controls.Add(btnRouteDelete);
            pnlRouteEditor.Controls.Add(btnRouteUpdate);
            pnlRouteEditor.Controls.Add(btnRouteAdd);
            pnlRouteEditor.Controls.Add(txtBaseFare);
            pnlRouteEditor.Controls.Add(lblBaseFare);
            pnlRouteEditor.Controls.Add(txtDistanceKm);
            pnlRouteEditor.Controls.Add(lblDistanceKm);
            pnlRouteEditor.Controls.Add(txtDestination);
            pnlRouteEditor.Controls.Add(lblDestination);
            pnlRouteEditor.Controls.Add(txtOrigin);
            pnlRouteEditor.Controls.Add(lblOrigin);
            pnlRouteEditor.Controls.Add(lblRouteFormTitle);
            pnlRouteEditor.Dock = System.Windows.Forms.DockStyle.Left;
            pnlRouteEditor.Location = new System.Drawing.Point(16, 16);
            pnlRouteEditor.Name = "pnlRouteEditor";
            pnlRouteEditor.Size = new System.Drawing.Size(320, 521);
            pnlRouteEditor.TabIndex = 0;
            // 
            // lblRouteFormTitle
            // 
            lblRouteFormTitle.AutoSize = true;
            lblRouteFormTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblRouteFormTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            lblRouteFormTitle.Location = new System.Drawing.Point(20, 20);
            lblRouteFormTitle.Name = "lblRouteFormTitle";
            lblRouteFormTitle.Size = new System.Drawing.Size(111, 21);
            lblRouteFormTitle.TabIndex = 0;
            lblRouteFormTitle.Text = "Route Details";
            // 
            // lblOrigin
            // 
            lblOrigin.AutoSize = true;
            lblOrigin.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblOrigin.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            lblOrigin.Location = new System.Drawing.Point(20, 62);
            lblOrigin.Name = "lblOrigin";
            lblOrigin.Size = new System.Drawing.Size(47, 17);
            lblOrigin.TabIndex = 1;
            lblOrigin.Text = "Origin";
            // 
            // txtOrigin
            // 
            txtOrigin.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            txtOrigin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtOrigin.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txtOrigin.Location = new System.Drawing.Point(20, 84);
            txtOrigin.Name = "txtOrigin";
            txtOrigin.PlaceholderText = "e.g. Dhaka";
            txtOrigin.Size = new System.Drawing.Size(276, 26);
            txtOrigin.TabIndex = 0;
            // 
            // lblDestination
            // 
            lblDestination.AutoSize = true;
            lblDestination.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblDestination.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            lblDestination.Location = new System.Drawing.Point(20, 124);
            lblDestination.Name = "lblDestination";
            lblDestination.Size = new System.Drawing.Size(81, 17);
            lblDestination.TabIndex = 2;
            lblDestination.Text = "Destination";
            // 
            // txtDestination
            // 
            txtDestination.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            txtDestination.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtDestination.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txtDestination.Location = new System.Drawing.Point(20, 146);
            txtDestination.Name = "txtDestination";
            txtDestination.PlaceholderText = "e.g. Chattogram";
            txtDestination.Size = new System.Drawing.Size(276, 26);
            txtDestination.TabIndex = 1;
            // 
            // lblDistanceKm
            // 
            lblDistanceKm.AutoSize = true;
            lblDistanceKm.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblDistanceKm.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            lblDistanceKm.Location = new System.Drawing.Point(20, 186);
            lblDistanceKm.Name = "lblDistanceKm";
            lblDistanceKm.Size = new System.Drawing.Size(96, 17);
            lblDistanceKm.TabIndex = 3;
            lblDistanceKm.Text = "Distance (km)";
            // 
            // txtDistanceKm
            // 
            txtDistanceKm.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            txtDistanceKm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtDistanceKm.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txtDistanceKm.Location = new System.Drawing.Point(20, 208);
            txtDistanceKm.Name = "txtDistanceKm";
            txtDistanceKm.PlaceholderText = "e.g. 250";
            txtDistanceKm.Size = new System.Drawing.Size(276, 26);
            txtDistanceKm.TabIndex = 2;
            // 
            // lblBaseFare
            // 
            lblBaseFare.AutoSize = true;
            lblBaseFare.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblBaseFare.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            lblBaseFare.Location = new System.Drawing.Point(20, 248);
            lblBaseFare.Name = "lblBaseFare";
            lblBaseFare.Size = new System.Drawing.Size(107, 17);
            lblBaseFare.TabIndex = 4;
            lblBaseFare.Text = "Base Fare (BDT)";
            // 
            // txtBaseFare
            // 
            txtBaseFare.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            txtBaseFare.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtBaseFare.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txtBaseFare.Location = new System.Drawing.Point(20, 270);
            txtBaseFare.Name = "txtBaseFare";
            txtBaseFare.PlaceholderText = "e.g. 800";
            txtBaseFare.Size = new System.Drawing.Size(276, 26);
            txtBaseFare.TabIndex = 3;
            // 
            // btnRouteAdd
            // 
            btnRouteAdd.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            btnRouteAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            btnRouteAdd.FlatAppearance.BorderSize = 0;
            btnRouteAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnRouteAdd.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnRouteAdd.ForeColor = System.Drawing.Color.White;
            btnRouteAdd.Location = new System.Drawing.Point(20, 326);
            btnRouteAdd.Name = "btnRouteAdd";
            btnRouteAdd.Size = new System.Drawing.Size(132, 38);
            btnRouteAdd.TabIndex = 4;
            btnRouteAdd.Text = "Add Route";
            btnRouteAdd.UseVisualStyleBackColor = false;
            btnRouteAdd.Click += btnRouteAdd_Click;
            // 
            // btnRouteUpdate
            // 
            btnRouteUpdate.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            btnRouteUpdate.Cursor = System.Windows.Forms.Cursors.Hand;
            btnRouteUpdate.FlatAppearance.BorderSize = 0;
            btnRouteUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnRouteUpdate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnRouteUpdate.ForeColor = System.Drawing.Color.White;
            btnRouteUpdate.Location = new System.Drawing.Point(164, 326);
            btnRouteUpdate.Name = "btnRouteUpdate";
            btnRouteUpdate.Size = new System.Drawing.Size(132, 38);
            btnRouteUpdate.TabIndex = 5;
            btnRouteUpdate.Text = "Update";
            btnRouteUpdate.UseVisualStyleBackColor = false;
            btnRouteUpdate.Click += btnRouteUpdate_Click;
            // 
            // btnRouteDelete
            // 
            btnRouteDelete.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            btnRouteDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            btnRouteDelete.FlatAppearance.BorderSize = 0;
            btnRouteDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnRouteDelete.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnRouteDelete.ForeColor = System.Drawing.Color.White;
            btnRouteDelete.Location = new System.Drawing.Point(20, 376);
            btnRouteDelete.Name = "btnRouteDelete";
            btnRouteDelete.Size = new System.Drawing.Size(132, 38);
            btnRouteDelete.TabIndex = 6;
            btnRouteDelete.Text = "Delete";
            btnRouteDelete.UseVisualStyleBackColor = false;
            btnRouteDelete.Click += btnRouteDelete_Click;
            // 
            // btnRouteClear
            // 
            btnRouteClear.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            btnRouteClear.Cursor = System.Windows.Forms.Cursors.Hand;
            btnRouteClear.FlatAppearance.BorderSize = 0;
            btnRouteClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnRouteClear.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnRouteClear.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            btnRouteClear.Location = new System.Drawing.Point(164, 376);
            btnRouteClear.Name = "btnRouteClear";
            btnRouteClear.Size = new System.Drawing.Size(132, 38);
            btnRouteClear.TabIndex = 7;
            btnRouteClear.Text = "Clear";
            btnRouteClear.UseVisualStyleBackColor = false;
            btnRouteClear.Click += btnRouteClear_Click;
            // 
            // pnlRouteSearch
            // 
            pnlRouteSearch.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            pnlRouteSearch.BackColor = System.Drawing.Color.White;
            pnlRouteSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlRouteSearch.Controls.Add(btnRouteShowAll);
            pnlRouteSearch.Controls.Add(btnRouteSearch);
            pnlRouteSearch.Controls.Add(txtRouteSearch);
            pnlRouteSearch.Location = new System.Drawing.Point(354, 16);
            pnlRouteSearch.Name = "pnlRouteSearch";
            pnlRouteSearch.Size = new System.Drawing.Size(700, 52);
            pnlRouteSearch.TabIndex = 1;
            // 
            // txtRouteSearch
            // 
            txtRouteSearch.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtRouteSearch.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            txtRouteSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtRouteSearch.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txtRouteSearch.Location = new System.Drawing.Point(12, 12);
            txtRouteSearch.Name = "txtRouteSearch";
            txtRouteSearch.PlaceholderText = "Search routes by origin or destination...";
            txtRouteSearch.Size = new System.Drawing.Size(454, 26);
            txtRouteSearch.TabIndex = 0;
            // 
            // btnRouteSearch
            // 
            btnRouteSearch.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnRouteSearch.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            btnRouteSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            btnRouteSearch.FlatAppearance.BorderSize = 0;
            btnRouteSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnRouteSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnRouteSearch.ForeColor = System.Drawing.Color.White;
            btnRouteSearch.Location = new System.Drawing.Point(478, 10);
            btnRouteSearch.Name = "btnRouteSearch";
            btnRouteSearch.Size = new System.Drawing.Size(102, 30);
            btnRouteSearch.TabIndex = 1;
            btnRouteSearch.Text = "Search";
            btnRouteSearch.UseVisualStyleBackColor = false;
            btnRouteSearch.Click += btnRouteSearch_Click;
            // 
            // btnRouteShowAll
            // 
            btnRouteShowAll.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnRouteShowAll.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            btnRouteShowAll.Cursor = System.Windows.Forms.Cursors.Hand;
            btnRouteShowAll.FlatAppearance.BorderSize = 0;
            btnRouteShowAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnRouteShowAll.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnRouteShowAll.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            btnRouteShowAll.Location = new System.Drawing.Point(588, 10);
            btnRouteShowAll.Name = "btnRouteShowAll";
            btnRouteShowAll.Size = new System.Drawing.Size(98, 30);
            btnRouteShowAll.TabIndex = 2;
            btnRouteShowAll.Text = "Show All";
            btnRouteShowAll.UseVisualStyleBackColor = false;
            btnRouteShowAll.Click += btnRouteShowAll_Click;
            // 
            // dgvRoutes
            // 
            dgvRoutes.AllowUserToAddRows = false;
            dgvRoutes.AllowUserToDeleteRows = false;
            dgvRoutes.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvRoutes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvRoutes.BackgroundColor = System.Drawing.Color.White;
            dgvRoutes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            dgvRoutes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRoutes.Location = new System.Drawing.Point(354, 82);
            dgvRoutes.MultiSelect = false;
            dgvRoutes.Name = "dgvRoutes";
            dgvRoutes.ReadOnly = true;
            dgvRoutes.RowHeadersVisible = false;
            dgvRoutes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvRoutes.Size = new System.Drawing.Size(700, 455);
            dgvRoutes.TabIndex = 2;
            dgvRoutes.SelectionChanged += dgvRoutes_SelectionChanged;
            // 
            // ManageBusesRoutesForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            ClientSize = new System.Drawing.Size(1080, 660);
            Controls.Add(tabMain);
            Controls.Add(pnlHeader);
            Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            MinimumSize = new System.Drawing.Size(940, 580);
            Name = "ManageBusesRoutesForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Manage Buses & Routes - Bus Ticketing System";
            Load += ManageBusesRoutesForm_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            tabMain.ResumeLayout(false);
            tabBuses.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBuses).EndInit();
            pnlBusSearch.ResumeLayout(false);
            pnlBusSearch.PerformLayout();
            pnlBusEditor.ResumeLayout(false);
            pnlBusEditor.PerformLayout();
            tabRoutes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRoutes).EndInit();
            pnlRouteSearch.ResumeLayout(false);
            pnlRouteSearch.PerformLayout();
            pnlRouteEditor.ResumeLayout(false);
            pnlRouteEditor.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblUserInfo;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage tabBuses;
        private System.Windows.Forms.Panel pnlBusEditor;
        private System.Windows.Forms.Label lblBusFormTitle;
        private System.Windows.Forms.Label lblBusType;
        private System.Windows.Forms.ComboBox cmbBusType;
        private System.Windows.Forms.Label lblCoachNo;
        private System.Windows.Forms.TextBox txtCoachNo;
        private System.Windows.Forms.Label lblTotalSeats;
        private System.Windows.Forms.TextBox txtTotalSeats;
        private System.Windows.Forms.Button btnBusAdd;
        private System.Windows.Forms.Button btnBusUpdate;
        private System.Windows.Forms.Button btnBusDelete;
        private System.Windows.Forms.Button btnBusClear;
        private System.Windows.Forms.Panel pnlBusSearch;
        private System.Windows.Forms.TextBox txtBusSearch;
        private System.Windows.Forms.Button btnBusSearch;
        private System.Windows.Forms.Button btnBusShowAll;
        private System.Windows.Forms.DataGridView dgvBuses;
        private System.Windows.Forms.TabPage tabRoutes;
        private System.Windows.Forms.Panel pnlRouteEditor;
        private System.Windows.Forms.Label lblRouteFormTitle;
        private System.Windows.Forms.Label lblOrigin;
        private System.Windows.Forms.TextBox txtOrigin;
        private System.Windows.Forms.Label lblDestination;
        private System.Windows.Forms.TextBox txtDestination;
        private System.Windows.Forms.Label lblDistanceKm;
        private System.Windows.Forms.TextBox txtDistanceKm;
        private System.Windows.Forms.Label lblBaseFare;
        private System.Windows.Forms.TextBox txtBaseFare;
        private System.Windows.Forms.Button btnRouteAdd;
        private System.Windows.Forms.Button btnRouteUpdate;
        private System.Windows.Forms.Button btnRouteDelete;
        private System.Windows.Forms.Button btnRouteClear;
        private System.Windows.Forms.Panel pnlRouteSearch;
        private System.Windows.Forms.TextBox txtRouteSearch;
        private System.Windows.Forms.Button btnRouteSearch;
        private System.Windows.Forms.Button btnRouteShowAll;
        private System.Windows.Forms.DataGridView dgvRoutes;
    }
}
