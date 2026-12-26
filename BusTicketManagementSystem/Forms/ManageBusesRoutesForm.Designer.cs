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
            pnlHeader = new Panel();
            btnClose = new Button();
            lblUserInfo = new Label();
            lblTitle = new Label();
            tabMain = new TabControl();
            tabBuses = new TabPage();
            dgvBuses = new DataGridView();
            pnlBusSearch = new Panel();
            btnBusShowAll = new Button();
            btnBusSearch = new Button();
            txtBusSearch = new TextBox();
            pnlBusEditor = new Panel();
            btnBusClear = new Button();
            btnBusDelete = new Button();
            btnBusUpdate = new Button();
            btnBusAdd = new Button();
            txtTotalSeats = new TextBox();
            lblTotalSeats = new Label();
            txtCoachNo = new TextBox();
            lblCoachNo = new Label();
            cmbBusType = new ComboBox();
            lblBusType = new Label();
            lblBusFormTitle = new Label();
            tabRoutes = new TabPage();
            dgvRoutes = new DataGridView();
            pnlRouteSearch = new Panel();
            btnRouteShowAll = new Button();
            btnRouteSearch = new Button();
            txtRouteSearch = new TextBox();
            pnlRouteEditor = new Panel();
            btnRouteClear = new Button();
            btnRouteDelete = new Button();
            btnRouteUpdate = new Button();
            btnRouteAdd = new Button();
            txtBaseFare = new TextBox();
            lblBaseFare = new Label();
            txtDistanceKm = new TextBox();
            lblDistanceKm = new Label();
            txtDestination = new TextBox();
            lblDestination = new Label();
            txtOrigin = new TextBox();
            lblOrigin = new Label();
            lblRouteFormTitle = new Label();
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
            pnlHeader.BackColor = Color.FromArgb(15, 23, 42);
            pnlHeader.Controls.Add(btnClose);
            pnlHeader.Controls.Add(lblUserInfo);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1080, 72);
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
            btnClose.Location = new Point(944, 17);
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
            lblTitle.Location = new Point(24, 7);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(339, 42);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Manage Buses && Routes";
            // 
            // tabMain
            // 
            tabMain.Controls.Add(tabBuses);
            tabMain.Controls.Add(tabRoutes);
            tabMain.Dock = DockStyle.Fill;
            tabMain.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tabMain.Location = new Point(0, 72);
            tabMain.Name = "tabMain";
            tabMain.Padding = new Point(14, 6);
            tabMain.SelectedIndex = 0;
            tabMain.Size = new Size(1080, 588);
            tabMain.TabIndex = 1;
            // 
            // tabBuses
            // 
            tabBuses.BackColor = Color.FromArgb(241, 245, 249);
            tabBuses.Controls.Add(dgvBuses);
            tabBuses.Controls.Add(pnlBusSearch);
            tabBuses.Controls.Add(pnlBusEditor);
            tabBuses.Location = new Point(4, 43);
            tabBuses.Name = "tabBuses";
            tabBuses.Padding = new Padding(16);
            tabBuses.Size = new Size(1072, 541);
            tabBuses.TabIndex = 0;
            tabBuses.Text = "Buses";
            // 
            // dgvBuses
            // 
            dgvBuses.AllowUserToAddRows = false;
            dgvBuses.AllowUserToDeleteRows = false;
            dgvBuses.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvBuses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBuses.BackgroundColor = Color.White;
            dgvBuses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBuses.Location = new Point(354, 82);
            dgvBuses.MultiSelect = false;
            dgvBuses.Name = "dgvBuses";
            dgvBuses.ReadOnly = true;
            dgvBuses.RowHeadersVisible = false;
            dgvBuses.RowHeadersWidth = 62;
            dgvBuses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBuses.Size = new Size(700, 455);
            dgvBuses.TabIndex = 2;
            dgvBuses.SelectionChanged += dgvBuses_SelectionChanged;
            // 
            // pnlBusSearch
            // 
            pnlBusSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlBusSearch.BackColor = Color.White;
            pnlBusSearch.BorderStyle = BorderStyle.FixedSingle;
            pnlBusSearch.Controls.Add(btnBusShowAll);
            pnlBusSearch.Controls.Add(btnBusSearch);
            pnlBusSearch.Controls.Add(txtBusSearch);
            pnlBusSearch.Location = new Point(354, 16);
            pnlBusSearch.Name = "pnlBusSearch";
            pnlBusSearch.Size = new Size(700, 52);
            pnlBusSearch.TabIndex = 1;
            // 
            // btnBusShowAll
            // 
            btnBusShowAll.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBusShowAll.BackColor = Color.FromArgb(226, 232, 240);
            btnBusShowAll.Cursor = Cursors.Hand;
            btnBusShowAll.FlatAppearance.BorderSize = 0;
            btnBusShowAll.FlatStyle = FlatStyle.Flat;
            btnBusShowAll.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBusShowAll.ForeColor = Color.FromArgb(30, 41, 59);
            btnBusShowAll.Location = new Point(588, 10);
            btnBusShowAll.Name = "btnBusShowAll";
            btnBusShowAll.Size = new Size(98, 30);
            btnBusShowAll.TabIndex = 2;
            btnBusShowAll.Text = "Show All";
            btnBusShowAll.UseVisualStyleBackColor = false;
            btnBusShowAll.Click += btnBusShowAll_Click;
            // 
            // btnBusSearch
            // 
            btnBusSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBusSearch.BackColor = Color.FromArgb(37, 99, 235);
            btnBusSearch.Cursor = Cursors.Hand;
            btnBusSearch.FlatAppearance.BorderSize = 0;
            btnBusSearch.FlatStyle = FlatStyle.Flat;
            btnBusSearch.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBusSearch.ForeColor = Color.White;
            btnBusSearch.Location = new Point(478, 10);
            btnBusSearch.Name = "btnBusSearch";
            btnBusSearch.Size = new Size(102, 30);
            btnBusSearch.TabIndex = 1;
            btnBusSearch.Text = "Search";
            btnBusSearch.UseVisualStyleBackColor = false;
            btnBusSearch.Click += btnBusSearch_Click;
            // 
            // txtBusSearch
            // 
            txtBusSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtBusSearch.BackColor = Color.FromArgb(248, 250, 252);
            txtBusSearch.BorderStyle = BorderStyle.FixedSingle;
            txtBusSearch.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtBusSearch.Location = new Point(12, 12);
            txtBusSearch.MaxLength = 100;
            txtBusSearch.Name = "txtBusSearch";
            txtBusSearch.PlaceholderText = "Search buses by coach number or bus type...";
            txtBusSearch.Size = new Size(454, 35);
            txtBusSearch.TabIndex = 0;
            // 
            // pnlBusEditor
            // 
            pnlBusEditor.BackColor = Color.White;
            pnlBusEditor.BorderStyle = BorderStyle.FixedSingle;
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
            pnlBusEditor.Dock = DockStyle.Left;
            pnlBusEditor.Location = new Point(16, 16);
            pnlBusEditor.Name = "pnlBusEditor";
            pnlBusEditor.Size = new Size(320, 509);
            pnlBusEditor.TabIndex = 0;
            // 
            // btnBusClear
            // 
            btnBusClear.BackColor = Color.FromArgb(226, 232, 240);
            btnBusClear.Cursor = Cursors.Hand;
            btnBusClear.FlatAppearance.BorderSize = 0;
            btnBusClear.FlatStyle = FlatStyle.Flat;
            btnBusClear.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBusClear.ForeColor = Color.FromArgb(30, 41, 59);
            btnBusClear.Location = new Point(164, 322);
            btnBusClear.Name = "btnBusClear";
            btnBusClear.Size = new Size(132, 38);
            btnBusClear.TabIndex = 6;
            btnBusClear.Text = "Clear";
            btnBusClear.UseVisualStyleBackColor = false;
            btnBusClear.Click += btnBusClear_Click;
            // 
            // btnBusDelete
            // 
            btnBusDelete.BackColor = Color.FromArgb(220, 38, 38);
            btnBusDelete.Cursor = Cursors.Hand;
            btnBusDelete.FlatAppearance.BorderSize = 0;
            btnBusDelete.FlatStyle = FlatStyle.Flat;
            btnBusDelete.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBusDelete.ForeColor = Color.White;
            btnBusDelete.Location = new Point(20, 322);
            btnBusDelete.Name = "btnBusDelete";
            btnBusDelete.Size = new Size(132, 38);
            btnBusDelete.TabIndex = 5;
            btnBusDelete.Text = "Delete";
            btnBusDelete.UseVisualStyleBackColor = false;
            btnBusDelete.Click += btnBusDelete_Click;
            // 
            // btnBusUpdate
            // 
            btnBusUpdate.BackColor = Color.FromArgb(15, 23, 42);
            btnBusUpdate.Cursor = Cursors.Hand;
            btnBusUpdate.FlatAppearance.BorderSize = 0;
            btnBusUpdate.FlatStyle = FlatStyle.Flat;
            btnBusUpdate.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBusUpdate.ForeColor = Color.White;
            btnBusUpdate.Location = new Point(164, 272);
            btnBusUpdate.Name = "btnBusUpdate";
            btnBusUpdate.Size = new Size(132, 38);
            btnBusUpdate.TabIndex = 4;
            btnBusUpdate.Text = "Update";
            btnBusUpdate.UseVisualStyleBackColor = false;
            btnBusUpdate.Click += btnBusUpdate_Click;
            // 
            // btnBusAdd
            // 
            btnBusAdd.BackColor = Color.FromArgb(37, 99, 235);
            btnBusAdd.Cursor = Cursors.Hand;
            btnBusAdd.FlatAppearance.BorderSize = 0;
            btnBusAdd.FlatStyle = FlatStyle.Flat;
            btnBusAdd.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBusAdd.ForeColor = Color.White;
            btnBusAdd.Location = new Point(20, 272);
            btnBusAdd.Name = "btnBusAdd";
            btnBusAdd.Size = new Size(132, 38);
            btnBusAdd.TabIndex = 3;
            btnBusAdd.Text = "Add Bus";
            btnBusAdd.UseVisualStyleBackColor = false;
            btnBusAdd.Click += btnBusAdd_Click;
            // 
            // txtTotalSeats
            // 
            txtTotalSeats.BackColor = Color.FromArgb(248, 250, 252);
            txtTotalSeats.BorderStyle = BorderStyle.FixedSingle;
            txtTotalSeats.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTotalSeats.Location = new Point(20, 216);
            txtTotalSeats.MaxLength = 3;
            txtTotalSeats.Name = "txtTotalSeats";
            txtTotalSeats.PlaceholderText = "e.g. 12, 24, 36";
            txtTotalSeats.Size = new Size(276, 35);
            txtTotalSeats.TabIndex = 2;
            // 
            // lblTotalSeats
            // 
            lblTotalSeats.AutoSize = true;
            lblTotalSeats.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalSeats.ForeColor = Color.FromArgb(51, 65, 85);
            lblTotalSeats.Location = new Point(20, 194);
            lblTotalSeats.Name = "lblTotalSeats";
            lblTotalSeats.Size = new Size(106, 25);
            lblTotalSeats.TabIndex = 3;
            lblTotalSeats.Text = "Total Seats";
            // 
            // txtCoachNo
            // 
            txtCoachNo.BackColor = Color.FromArgb(248, 250, 252);
            txtCoachNo.BorderStyle = BorderStyle.FixedSingle;
            txtCoachNo.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCoachNo.Location = new Point(20, 150);
            txtCoachNo.MaxLength = 20;
            txtCoachNo.Name = "txtCoachNo";
            txtCoachNo.PlaceholderText = "e.g. DH-AC-105";
            txtCoachNo.Size = new Size(276, 35);
            txtCoachNo.TabIndex = 1;
            // 
            // lblCoachNo
            // 
            lblCoachNo.AutoSize = true;
            lblCoachNo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCoachNo.ForeColor = Color.FromArgb(51, 65, 85);
            lblCoachNo.Location = new Point(20, 128);
            lblCoachNo.Name = "lblCoachNo";
            lblCoachNo.Size = new Size(98, 25);
            lblCoachNo.TabIndex = 2;
            lblCoachNo.Text = "Coach No";
            // 
            // cmbBusType
            // 
            cmbBusType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBusType.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbBusType.FormattingEnabled = true;
            cmbBusType.Location = new Point(20, 84);
            cmbBusType.Name = "cmbBusType";
            cmbBusType.Size = new Size(276, 38);
            cmbBusType.TabIndex = 0;
            // 
            // lblBusType
            // 
            lblBusType.AutoSize = true;
            lblBusType.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBusType.ForeColor = Color.FromArgb(51, 65, 85);
            lblBusType.Location = new Point(20, 62);
            lblBusType.Name = "lblBusType";
            lblBusType.Size = new Size(91, 25);
            lblBusType.TabIndex = 1;
            lblBusType.Text = "Bus Type";
            // 
            // lblBusFormTitle
            // 
            lblBusFormTitle.AutoSize = true;
            lblBusFormTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBusFormTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblBusFormTitle.Location = new Point(20, 20);
            lblBusFormTitle.Name = "lblBusFormTitle";
            lblBusFormTitle.Size = new Size(140, 32);
            lblBusFormTitle.TabIndex = 0;
            lblBusFormTitle.Text = "Bus Details";
            // 
            // tabRoutes
            // 
            tabRoutes.BackColor = Color.FromArgb(241, 245, 249);
            tabRoutes.Controls.Add(dgvRoutes);
            tabRoutes.Controls.Add(pnlRouteSearch);
            tabRoutes.Controls.Add(pnlRouteEditor);
            tabRoutes.Location = new Point(4, 43);
            tabRoutes.Name = "tabRoutes";
            tabRoutes.Padding = new Padding(16);
            tabRoutes.Size = new Size(1072, 541);
            tabRoutes.TabIndex = 1;
            tabRoutes.Text = "Routes";
            // 
            // dgvRoutes
            // 
            dgvRoutes.AllowUserToAddRows = false;
            dgvRoutes.AllowUserToDeleteRows = false;
            dgvRoutes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvRoutes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRoutes.BackgroundColor = Color.White;
            dgvRoutes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRoutes.Location = new Point(354, 82);
            dgvRoutes.MultiSelect = false;
            dgvRoutes.Name = "dgvRoutes";
            dgvRoutes.ReadOnly = true;
            dgvRoutes.RowHeadersVisible = false;
            dgvRoutes.RowHeadersWidth = 62;
            dgvRoutes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRoutes.Size = new Size(700, 455);
            dgvRoutes.TabIndex = 2;
            dgvRoutes.SelectionChanged += dgvRoutes_SelectionChanged;
            // 
            // pnlRouteSearch
            // 
            pnlRouteSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlRouteSearch.BackColor = Color.White;
            pnlRouteSearch.BorderStyle = BorderStyle.FixedSingle;
            pnlRouteSearch.Controls.Add(btnRouteShowAll);
            pnlRouteSearch.Controls.Add(btnRouteSearch);
            pnlRouteSearch.Controls.Add(txtRouteSearch);
            pnlRouteSearch.Location = new Point(354, 16);
            pnlRouteSearch.Name = "pnlRouteSearch";
            pnlRouteSearch.Size = new Size(700, 52);
            pnlRouteSearch.TabIndex = 1;
            // 
            // btnRouteShowAll
            // 
            btnRouteShowAll.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRouteShowAll.BackColor = Color.FromArgb(226, 232, 240);
            btnRouteShowAll.Cursor = Cursors.Hand;
            btnRouteShowAll.FlatAppearance.BorderSize = 0;
            btnRouteShowAll.FlatStyle = FlatStyle.Flat;
            btnRouteShowAll.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRouteShowAll.ForeColor = Color.FromArgb(30, 41, 59);
            btnRouteShowAll.Location = new Point(588, 10);
            btnRouteShowAll.Name = "btnRouteShowAll";
            btnRouteShowAll.Size = new Size(98, 30);
            btnRouteShowAll.TabIndex = 2;
            btnRouteShowAll.Text = "Show All";
            btnRouteShowAll.UseVisualStyleBackColor = false;
            btnRouteShowAll.Click += btnRouteShowAll_Click;
            // 
            // btnRouteSearch
            // 
            btnRouteSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRouteSearch.BackColor = Color.FromArgb(37, 99, 235);
            btnRouteSearch.Cursor = Cursors.Hand;
            btnRouteSearch.FlatAppearance.BorderSize = 0;
            btnRouteSearch.FlatStyle = FlatStyle.Flat;
            btnRouteSearch.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRouteSearch.ForeColor = Color.White;
            btnRouteSearch.Location = new Point(478, 10);
            btnRouteSearch.Name = "btnRouteSearch";
            btnRouteSearch.Size = new Size(102, 30);
            btnRouteSearch.TabIndex = 1;
            btnRouteSearch.Text = "Search";
            btnRouteSearch.UseVisualStyleBackColor = false;
            btnRouteSearch.Click += btnRouteSearch_Click;
            // 
            // txtRouteSearch
            // 
            txtRouteSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtRouteSearch.BackColor = Color.FromArgb(248, 250, 252);
            txtRouteSearch.BorderStyle = BorderStyle.FixedSingle;
            txtRouteSearch.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtRouteSearch.Location = new Point(12, 12);
            txtRouteSearch.MaxLength = 100;
            txtRouteSearch.Name = "txtRouteSearch";
            txtRouteSearch.PlaceholderText = "Search routes by origin or destination...";
            txtRouteSearch.Size = new Size(454, 35);
            txtRouteSearch.TabIndex = 0;
            // 
            // pnlRouteEditor
            // 
            pnlRouteEditor.BackColor = Color.White;
            pnlRouteEditor.BorderStyle = BorderStyle.FixedSingle;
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
            pnlRouteEditor.Dock = DockStyle.Left;
            pnlRouteEditor.Location = new Point(16, 16);
            pnlRouteEditor.Name = "pnlRouteEditor";
            pnlRouteEditor.Size = new Size(320, 509);
            pnlRouteEditor.TabIndex = 0;
            // 
            // btnRouteClear
            // 
            btnRouteClear.BackColor = Color.FromArgb(226, 232, 240);
            btnRouteClear.Cursor = Cursors.Hand;
            btnRouteClear.FlatAppearance.BorderSize = 0;
            btnRouteClear.FlatStyle = FlatStyle.Flat;
            btnRouteClear.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRouteClear.ForeColor = Color.FromArgb(30, 41, 59);
            btnRouteClear.Location = new Point(164, 376);
            btnRouteClear.Name = "btnRouteClear";
            btnRouteClear.Size = new Size(132, 38);
            btnRouteClear.TabIndex = 7;
            btnRouteClear.Text = "Clear";
            btnRouteClear.UseVisualStyleBackColor = false;
            btnRouteClear.Click += btnRouteClear_Click;
            // 
            // btnRouteDelete
            // 
            btnRouteDelete.BackColor = Color.FromArgb(220, 38, 38);
            btnRouteDelete.Cursor = Cursors.Hand;
            btnRouteDelete.FlatAppearance.BorderSize = 0;
            btnRouteDelete.FlatStyle = FlatStyle.Flat;
            btnRouteDelete.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRouteDelete.ForeColor = Color.White;
            btnRouteDelete.Location = new Point(20, 376);
            btnRouteDelete.Name = "btnRouteDelete";
            btnRouteDelete.Size = new Size(132, 38);
            btnRouteDelete.TabIndex = 6;
            btnRouteDelete.Text = "Delete";
            btnRouteDelete.UseVisualStyleBackColor = false;
            btnRouteDelete.Click += btnRouteDelete_Click;
            // 
            // btnRouteUpdate
            // 
            btnRouteUpdate.BackColor = Color.FromArgb(15, 23, 42);
            btnRouteUpdate.Cursor = Cursors.Hand;
            btnRouteUpdate.FlatAppearance.BorderSize = 0;
            btnRouteUpdate.FlatStyle = FlatStyle.Flat;
            btnRouteUpdate.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRouteUpdate.ForeColor = Color.White;
            btnRouteUpdate.Location = new Point(164, 326);
            btnRouteUpdate.Name = "btnRouteUpdate";
            btnRouteUpdate.Size = new Size(132, 38);
            btnRouteUpdate.TabIndex = 5;
            btnRouteUpdate.Text = "Update";
            btnRouteUpdate.UseVisualStyleBackColor = false;
            btnRouteUpdate.Click += btnRouteUpdate_Click;
            // 
            // btnRouteAdd
            // 
            btnRouteAdd.BackColor = Color.FromArgb(37, 99, 235);
            btnRouteAdd.Cursor = Cursors.Hand;
            btnRouteAdd.FlatAppearance.BorderSize = 0;
            btnRouteAdd.FlatStyle = FlatStyle.Flat;
            btnRouteAdd.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRouteAdd.ForeColor = Color.White;
            btnRouteAdd.Location = new Point(20, 326);
            btnRouteAdd.Name = "btnRouteAdd";
            btnRouteAdd.Size = new Size(132, 38);
            btnRouteAdd.TabIndex = 4;
            btnRouteAdd.Text = "Add Route";
            btnRouteAdd.UseVisualStyleBackColor = false;
            btnRouteAdd.Click += btnRouteAdd_Click;
            // 
            // txtBaseFare
            // 
            txtBaseFare.BackColor = Color.FromArgb(248, 250, 252);
            txtBaseFare.BorderStyle = BorderStyle.FixedSingle;
            txtBaseFare.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtBaseFare.Location = new Point(20, 270);
            txtBaseFare.MaxLength = 9;
            txtBaseFare.Name = "txtBaseFare";
            txtBaseFare.PlaceholderText = "e.g. 800";
            txtBaseFare.Size = new Size(276, 35);
            txtBaseFare.TabIndex = 3;
            // 
            // lblBaseFare
            // 
            lblBaseFare.AutoSize = true;
            lblBaseFare.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBaseFare.ForeColor = Color.FromArgb(51, 65, 85);
            lblBaseFare.Location = new Point(20, 248);
            lblBaseFare.Name = "lblBaseFare";
            lblBaseFare.Size = new Size(149, 25);
            lblBaseFare.TabIndex = 4;
            lblBaseFare.Text = "Base Fare (BDT)";
            // 
            // txtDistanceKm
            // 
            txtDistanceKm.BackColor = Color.FromArgb(248, 250, 252);
            txtDistanceKm.BorderStyle = BorderStyle.FixedSingle;
            txtDistanceKm.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDistanceKm.Location = new Point(20, 208);
            txtDistanceKm.MaxLength = 7;
            txtDistanceKm.Name = "txtDistanceKm";
            txtDistanceKm.PlaceholderText = "e.g. 250";
            txtDistanceKm.Size = new Size(276, 35);
            txtDistanceKm.TabIndex = 2;
            // 
            // lblDistanceKm
            // 
            lblDistanceKm.AutoSize = true;
            lblDistanceKm.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDistanceKm.ForeColor = Color.FromArgb(51, 65, 85);
            lblDistanceKm.Location = new Point(20, 186);
            lblDistanceKm.Name = "lblDistanceKm";
            lblDistanceKm.Size = new Size(134, 25);
            lblDistanceKm.TabIndex = 3;
            lblDistanceKm.Text = "Distance (km)";
            // 
            // txtDestination
            // 
            txtDestination.BackColor = Color.FromArgb(248, 250, 252);
            txtDestination.BorderStyle = BorderStyle.FixedSingle;
            txtDestination.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDestination.Location = new Point(20, 146);
            txtDestination.MaxLength = 50;
            txtDestination.Name = "txtDestination";
            txtDestination.PlaceholderText = "e.g. Chattogram";
            txtDestination.Size = new Size(276, 35);
            txtDestination.TabIndex = 1;
            // 
            // lblDestination
            // 
            lblDestination.AutoSize = true;
            lblDestination.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDestination.ForeColor = Color.FromArgb(51, 65, 85);
            lblDestination.Location = new Point(20, 124);
            lblDestination.Name = "lblDestination";
            lblDestination.Size = new Size(114, 25);
            lblDestination.TabIndex = 2;
            lblDestination.Text = "Destination";
            // 
            // txtOrigin
            // 
            txtOrigin.BackColor = Color.FromArgb(248, 250, 252);
            txtOrigin.BorderStyle = BorderStyle.FixedSingle;
            txtOrigin.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtOrigin.Location = new Point(20, 84);
            txtOrigin.MaxLength = 50;
            txtOrigin.Name = "txtOrigin";
            txtOrigin.PlaceholderText = "e.g. Dhaka";
            txtOrigin.Size = new Size(276, 35);
            txtOrigin.TabIndex = 0;
            // 
            // lblOrigin
            // 
            lblOrigin.AutoSize = true;
            lblOrigin.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOrigin.ForeColor = Color.FromArgb(51, 65, 85);
            lblOrigin.Location = new Point(20, 62);
            lblOrigin.Name = "lblOrigin";
            lblOrigin.Size = new Size(68, 25);
            lblOrigin.TabIndex = 1;
            lblOrigin.Text = "Origin";
            // 
            // lblRouteFormTitle
            // 
            lblRouteFormTitle.AutoSize = true;
            lblRouteFormTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRouteFormTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblRouteFormTitle.Location = new Point(20, 20);
            lblRouteFormTitle.Name = "lblRouteFormTitle";
            lblRouteFormTitle.Size = new Size(166, 32);
            lblRouteFormTitle.TabIndex = 0;
            lblRouteFormTitle.Text = "Route Details";
            // 
            // ManageBusesRoutesForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1140, 755);
            Controls.Add(tabMain);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimumSize = new Size(1140, 755);
            Name = "ManageBusesRoutesForm";
            StartPosition = FormStartPosition.CenterScreen;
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
