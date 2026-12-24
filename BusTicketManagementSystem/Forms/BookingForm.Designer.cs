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
            pnlHeader = new Panel();
            btnClose = new Button();
            lblUserInfo = new Label();
            lblTitle = new Label();
            pnlRight = new Panel();
            btnBookPrint = new Button();
            cmbPaymentMethod = new ComboBox();
            lblPaymentMethod = new Label();
            pnlPassengerInput = new Panel();
            txtPassengerId = new TextBox();
            lblPassengerId = new Label();
            lblComputedFare = new Label();
            lblSelectedSeats = new Label();
            lblTicketCount = new Label();
            pnlLegend = new Panel();
            lblLegendAvailable = new Label();
            lblLegendSelected = new Label();
            lblLegendTaken = new Label();
            swatchAvailable = new BusTicketingSystem.Controls.SeatButton();
            swatchSelected = new BusTicketingSystem.Controls.SeatButton();
            swatchTaken = new BusTicketingSystem.Controls.SeatButton();
            pnlSeatMap = new BusTicketingSystem.Controls.SeatMapPanel();
            btnSeatA1 = new BusTicketingSystem.Controls.SeatButton();
            btnSeatA2 = new BusTicketingSystem.Controls.SeatButton();
            btnSeatA3 = new BusTicketingSystem.Controls.SeatButton();
            btnSeatB1 = new BusTicketingSystem.Controls.SeatButton();
            btnSeatB2 = new BusTicketingSystem.Controls.SeatButton();
            btnSeatB3 = new BusTicketingSystem.Controls.SeatButton();
            btnSeatC1 = new BusTicketingSystem.Controls.SeatButton();
            btnSeatC2 = new BusTicketingSystem.Controls.SeatButton();
            btnSeatC3 = new BusTicketingSystem.Controls.SeatButton();
            btnSeatD1 = new BusTicketingSystem.Controls.SeatButton();
            btnSeatD2 = new BusTicketingSystem.Controls.SeatButton();
            btnSeatD3 = new BusTicketingSystem.Controls.SeatButton();
            lblSelectedTrip = new Label();
            lblSeatMapHeader = new Label();
            pnlTrips = new Panel();
            dgvTrips = new DataGridView();
            lblTripsTitle = new Label();
            pnlSearchBar = new Panel();
            btnShowAll = new Button();
            btnSearch = new Button();
            txtSearch = new TextBox();
            pnlHeader.SuspendLayout();
            pnlRight.SuspendLayout();
            pnlLegend.SuspendLayout();
            pnlSeatMap.SuspendLayout();
            pnlTrips.SuspendLayout();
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
            btnClose.Location = new Point(1004, 17);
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
            lblTitle.Location = new Point(24, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(364, 42);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Seat Selection && Booking";
            // 
            // pnlRight
            // 
            pnlRight.AutoSize = true;
            pnlRight.BackColor = Color.White;
            pnlRight.BorderStyle = BorderStyle.FixedSingle;
            pnlRight.Controls.Add(txtPassengerId);
            pnlRight.Controls.Add(btnBookPrint);
            pnlRight.Controls.Add(lblPassengerId);
            pnlRight.Controls.Add(cmbPaymentMethod);
            pnlRight.Controls.Add(lblPaymentMethod);
            pnlRight.Controls.Add(pnlPassengerInput);
            pnlRight.Controls.Add(lblComputedFare);
            pnlRight.Controls.Add(lblSelectedSeats);
            pnlRight.Controls.Add(lblTicketCount);
            pnlRight.Controls.Add(pnlLegend);
            pnlRight.Controls.Add(pnlSeatMap);
            pnlRight.Controls.Add(lblSelectedTrip);
            pnlRight.Controls.Add(lblSeatMapHeader);
            pnlRight.Dock = DockStyle.Right;
            pnlRight.Location = new Point(739, 72);
            pnlRight.Name = "pnlRight";
            pnlRight.Padding = new Padding(16);
            pnlRight.Size = new Size(401, 683);
            pnlRight.TabIndex = 1;
            pnlRight.Paint += pnlRight_Paint;
            // 
            // btnBookPrint
            // 
            btnBookPrint.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnBookPrint.BackColor = Color.FromArgb(37, 99, 235);
            btnBookPrint.Cursor = Cursors.Hand;
            btnBookPrint.FlatAppearance.BorderSize = 0;
            btnBookPrint.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            btnBookPrint.FlatStyle = FlatStyle.Flat;
            btnBookPrint.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBookPrint.ForeColor = Color.White;
            btnBookPrint.Location = new Point(18, 624);
            btnBookPrint.Name = "btnBookPrint";
            btnBookPrint.Size = new Size(363, 44);
            btnBookPrint.TabIndex = 9;
            btnBookPrint.Text = "Book && Print";
            btnBookPrint.UseVisualStyleBackColor = false;
            btnBookPrint.Click += btnBookPrint_Click;
            // 
            // cmbPaymentMethod
            // 
            cmbPaymentMethod.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            cmbPaymentMethod.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPaymentMethod.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbPaymentMethod.FormattingEnabled = true;
            cmbPaymentMethod.Items.AddRange(new object[] { "Cash", "Card", "bKash", "Nagad" });
            cmbPaymentMethod.Location = new Point(18, 581);
            cmbPaymentMethod.Name = "cmbPaymentMethod";
            cmbPaymentMethod.Size = new Size(363, 38);
            cmbPaymentMethod.TabIndex = 8;
            // 
            // lblPaymentMethod
            // 
            lblPaymentMethod.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblPaymentMethod.AutoSize = true;
            lblPaymentMethod.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPaymentMethod.ForeColor = Color.FromArgb(51, 65, 85);
            lblPaymentMethod.Location = new Point(18, 557);
            lblPaymentMethod.Name = "lblPaymentMethod";
            lblPaymentMethod.Size = new Size(165, 25);
            lblPaymentMethod.TabIndex = 7;
            lblPaymentMethod.Text = "Payment Method";
            // 
            // pnlPassengerInput
            // 
            pnlPassengerInput.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlPassengerInput.AutoSize = true;
            pnlPassengerInput.Location = new Point(18, 488);
            pnlPassengerInput.Name = "pnlPassengerInput";
            pnlPassengerInput.Size = new Size(363, 69);
            pnlPassengerInput.TabIndex = 6;
            // 
            // txtPassengerId
            // 
            txtPassengerId.BackColor = Color.FromArgb(248, 250, 252);
            txtPassengerId.BorderStyle = BorderStyle.FixedSingle;
            txtPassengerId.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPassengerId.Location = new Point(19, 517);
            txtPassengerId.Name = "txtPassengerId";
            txtPassengerId.PlaceholderText = "Enter Passenger User ID (e.g. 3001)";
            txtPassengerId.Size = new Size(360, 35);
            txtPassengerId.TabIndex = 1;
            // 
            // lblPassengerId
            // 
            lblPassengerId.AutoSize = true;
            lblPassengerId.BackColor = Color.Transparent;
            lblPassengerId.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPassengerId.ForeColor = Color.FromArgb(51, 65, 85);
            lblPassengerId.Location = new Point(20, 489);
            lblPassengerId.Name = "lblPassengerId";
            lblPassengerId.Size = new Size(172, 25);
            lblPassengerId.TabIndex = 0;
            lblPassengerId.Text = "Passenger User ID";
            lblPassengerId.Click += lblPassengerId_Click;
            // 
            // lblComputedFare
            // 
            lblComputedFare.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblComputedFare.AutoSize = true;
            lblComputedFare.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblComputedFare.ForeColor = Color.FromArgb(37, 99, 235);
            lblComputedFare.Location = new Point(18, 455);
            lblComputedFare.Name = "lblComputedFare";
            lblComputedFare.Size = new Size(218, 30);
            lblComputedFare.TabIndex = 6;
            lblComputedFare.Text = "Total Fare: BDT 0.00";
            // 
            // lblSelectedSeats
            // 
            lblSelectedSeats.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblSelectedSeats.AutoEllipsis = true;
            lblSelectedSeats.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSelectedSeats.ForeColor = Color.FromArgb(71, 85, 105);
            lblSelectedSeats.Location = new Point(18, 433);
            lblSelectedSeats.Name = "lblSelectedSeats";
            lblSelectedSeats.Size = new Size(363, 20);
            lblSelectedSeats.TabIndex = 5;
            lblSelectedSeats.Text = "Selected Seats: None";
            // 
            // lblTicketCount
            // 
            lblTicketCount.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTicketCount.AutoSize = true;
            lblTicketCount.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTicketCount.ForeColor = Color.FromArgb(15, 23, 42);
            lblTicketCount.Location = new Point(18, 405);
            lblTicketCount.Name = "lblTicketCount";
            lblTicketCount.Size = new Size(167, 28);
            lblTicketCount.TabIndex = 4;
            lblTicketCount.Text = "No. of Tickets: 0";
            // 
            // pnlLegend
            // 
            pnlLegend.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlLegend.AutoSize = true;
            pnlLegend.Controls.Add(lblLegendAvailable);
            pnlLegend.Controls.Add(lblLegendSelected);
            pnlLegend.Controls.Add(lblLegendTaken);
            pnlLegend.Controls.Add(swatchAvailable);
            pnlLegend.Controls.Add(swatchSelected);
            pnlLegend.Controls.Add(swatchTaken);
            pnlLegend.Location = new Point(18, 70);
            pnlLegend.Name = "pnlLegend";
            pnlLegend.Size = new Size(363, 26);
            pnlLegend.TabIndex = 2;
            // 
            // lblLegendAvailable
            // 
            lblLegendAvailable.AutoSize = true;
            lblLegendAvailable.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLegendAvailable.ForeColor = Color.FromArgb(71, 85, 105);
            lblLegendAvailable.Location = new Point(32, 2);
            lblLegendAvailable.Name = "lblLegendAvailable";
            lblLegendAvailable.Size = new Size(78, 23);
            lblLegendAvailable.TabIndex = 1;
            lblLegendAvailable.Text = "Available";
            // 
            // lblLegendSelected
            // 
            lblLegendSelected.AutoSize = true;
            lblLegendSelected.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLegendSelected.ForeColor = Color.FromArgb(71, 85, 105);
            lblLegendSelected.Location = new Point(152, 2);
            lblLegendSelected.Name = "lblLegendSelected";
            lblLegendSelected.Size = new Size(74, 23);
            lblLegendSelected.TabIndex = 3;
            lblLegendSelected.Text = "Selected";
            // 
            // lblLegendTaken
            // 
            lblLegendTaken.AutoSize = true;
            lblLegendTaken.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLegendTaken.ForeColor = Color.FromArgb(71, 85, 105);
            lblLegendTaken.Location = new Point(267, 2);
            lblLegendTaken.Name = "lblLegendTaken";
            lblLegendTaken.Size = new Size(53, 23);
            lblLegendTaken.TabIndex = 5;
            lblLegendTaken.Text = "Taken";
            // 
            // swatchAvailable
            // 
            swatchAvailable.BackColor = Color.Transparent;
            swatchAvailable.FlatStyle = FlatStyle.Flat;
            swatchAvailable.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            swatchAvailable.Location = new Point(4, 1);
            swatchAvailable.Name = "swatchAvailable";
            swatchAvailable.Size = new Size(26, 22);
            swatchAvailable.TabIndex = 0;
            swatchAvailable.TabStop = false;
            swatchAvailable.UseVisualStyleBackColor = false;
            // 
            // swatchSelected
            // 
            swatchSelected.BackColor = Color.Transparent;
            swatchSelected.FlatStyle = FlatStyle.Flat;
            swatchSelected.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            swatchSelected.Location = new Point(120, 1);
            swatchSelected.Name = "swatchSelected";
            swatchSelected.SeatState = BusTicketingSystem.Controls.SeatState.Selected;
            swatchSelected.Size = new Size(26, 22);
            swatchSelected.TabIndex = 2;
            swatchSelected.TabStop = false;
            swatchSelected.UseVisualStyleBackColor = false;
            // 
            // swatchTaken
            // 
            swatchTaken.BackColor = Color.Transparent;
            swatchTaken.Enabled = false;
            swatchTaken.FlatStyle = FlatStyle.Flat;
            swatchTaken.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            swatchTaken.Location = new Point(233, 1);
            swatchTaken.Name = "swatchTaken";
            swatchTaken.SeatState = BusTicketingSystem.Controls.SeatState.Taken;
            swatchTaken.Size = new Size(26, 22);
            swatchTaken.TabIndex = 4;
            swatchTaken.TabStop = false;
            swatchTaken.UseVisualStyleBackColor = false;
            // 
            // pnlSeatMap
            // 
            pnlSeatMap.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlSeatMap.AutoScroll = true;
            pnlSeatMap.BackColor = Color.White;
            pnlSeatMap.BorderStyle = BorderStyle.FixedSingle;
            pnlSeatMap.Controls.Add(btnSeatA1);
            pnlSeatMap.Controls.Add(btnSeatA2);
            pnlSeatMap.Controls.Add(btnSeatA3);
            pnlSeatMap.Controls.Add(btnSeatB1);
            pnlSeatMap.Controls.Add(btnSeatB2);
            pnlSeatMap.Controls.Add(btnSeatB3);
            pnlSeatMap.Controls.Add(btnSeatC1);
            pnlSeatMap.Controls.Add(btnSeatC2);
            pnlSeatMap.Controls.Add(btnSeatC3);
            pnlSeatMap.Controls.Add(btnSeatD1);
            pnlSeatMap.Controls.Add(btnSeatD2);
            pnlSeatMap.Controls.Add(btnSeatD3);
            pnlSeatMap.Location = new Point(18, 98);
            pnlSeatMap.Name = "pnlSeatMap";
            pnlSeatMap.Size = new Size(363, 294);
            pnlSeatMap.TabIndex = 3;
            pnlSeatMap.SeatClicked += pnlSeatMap_SeatClicked;
            // 
            // btnSeatA1
            // 
            btnSeatA1.BackColor = Color.Transparent;
            btnSeatA1.FlatStyle = FlatStyle.Flat;
            btnSeatA1.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnSeatA1.Location = new Point(93, 40);
            btnSeatA1.Name = "btnSeatA1";
            btnSeatA1.Size = new Size(46, 54);
            btnSeatA1.TabIndex = 0;
            btnSeatA1.TabStop = false;
            btnSeatA1.Text = "A1";
            btnSeatA1.UseVisualStyleBackColor = false;
            btnSeatA1.Click += SeatButton_Click;
            // 
            // btnSeatA2
            // 
            btnSeatA2.BackColor = Color.Transparent;
            btnSeatA2.FlatStyle = FlatStyle.Flat;
            btnSeatA2.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnSeatA2.Location = new Point(167, 40);
            btnSeatA2.Name = "btnSeatA2";
            btnSeatA2.Size = new Size(46, 54);
            btnSeatA2.TabIndex = 1;
            btnSeatA2.TabStop = false;
            btnSeatA2.Text = "A2";
            btnSeatA2.UseVisualStyleBackColor = false;
            btnSeatA2.Click += SeatButton_Click;
            // 
            // btnSeatA3
            // 
            btnSeatA3.BackColor = Color.Transparent;
            btnSeatA3.FlatStyle = FlatStyle.Flat;
            btnSeatA3.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnSeatA3.Location = new Point(221, 40);
            btnSeatA3.Name = "btnSeatA3";
            btnSeatA3.Size = new Size(46, 54);
            btnSeatA3.TabIndex = 2;
            btnSeatA3.TabStop = false;
            btnSeatA3.Text = "A3";
            btnSeatA3.UseVisualStyleBackColor = false;
            btnSeatA3.Click += SeatButton_Click;
            // 
            // btnSeatB1
            // 
            btnSeatB1.BackColor = Color.Transparent;
            btnSeatB1.FlatStyle = FlatStyle.Flat;
            btnSeatB1.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnSeatB1.Location = new Point(93, 102);
            btnSeatB1.Name = "btnSeatB1";
            btnSeatB1.Size = new Size(46, 54);
            btnSeatB1.TabIndex = 3;
            btnSeatB1.TabStop = false;
            btnSeatB1.Text = "B1";
            btnSeatB1.UseVisualStyleBackColor = false;
            btnSeatB1.Click += SeatButton_Click;
            // 
            // btnSeatB2
            // 
            btnSeatB2.BackColor = Color.Transparent;
            btnSeatB2.FlatStyle = FlatStyle.Flat;
            btnSeatB2.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnSeatB2.Location = new Point(167, 102);
            btnSeatB2.Name = "btnSeatB2";
            btnSeatB2.SeatState = BusTicketingSystem.Controls.SeatState.Selected;
            btnSeatB2.Size = new Size(46, 54);
            btnSeatB2.TabIndex = 4;
            btnSeatB2.TabStop = false;
            btnSeatB2.Text = "B2";
            btnSeatB2.UseVisualStyleBackColor = false;
            btnSeatB2.Click += SeatButton_Click;
            // 
            // btnSeatB3
            // 
            btnSeatB3.BackColor = Color.Transparent;
            btnSeatB3.Enabled = false;
            btnSeatB3.FlatStyle = FlatStyle.Flat;
            btnSeatB3.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnSeatB3.Location = new Point(221, 102);
            btnSeatB3.Name = "btnSeatB3";
            btnSeatB3.SeatState = BusTicketingSystem.Controls.SeatState.Taken;
            btnSeatB3.Size = new Size(46, 54);
            btnSeatB3.TabIndex = 5;
            btnSeatB3.TabStop = false;
            btnSeatB3.Text = "B3";
            btnSeatB3.UseVisualStyleBackColor = false;
            btnSeatB3.Click += SeatButton_Click;
            // 
            // btnSeatC1
            // 
            btnSeatC1.BackColor = Color.Transparent;
            btnSeatC1.FlatStyle = FlatStyle.Flat;
            btnSeatC1.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnSeatC1.Location = new Point(93, 164);
            btnSeatC1.Name = "btnSeatC1";
            btnSeatC1.Size = new Size(46, 54);
            btnSeatC1.TabIndex = 6;
            btnSeatC1.TabStop = false;
            btnSeatC1.Text = "C1";
            btnSeatC1.UseVisualStyleBackColor = false;
            btnSeatC1.Click += SeatButton_Click;
            // 
            // btnSeatC2
            // 
            btnSeatC2.BackColor = Color.Transparent;
            btnSeatC2.FlatStyle = FlatStyle.Flat;
            btnSeatC2.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnSeatC2.Location = new Point(167, 164);
            btnSeatC2.Name = "btnSeatC2";
            btnSeatC2.Size = new Size(46, 54);
            btnSeatC2.TabIndex = 7;
            btnSeatC2.TabStop = false;
            btnSeatC2.Text = "C2";
            btnSeatC2.UseVisualStyleBackColor = false;
            btnSeatC2.Click += SeatButton_Click;
            // 
            // btnSeatC3
            // 
            btnSeatC3.BackColor = Color.Transparent;
            btnSeatC3.FlatStyle = FlatStyle.Flat;
            btnSeatC3.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnSeatC3.Location = new Point(221, 164);
            btnSeatC3.Name = "btnSeatC3";
            btnSeatC3.Size = new Size(46, 54);
            btnSeatC3.TabIndex = 8;
            btnSeatC3.TabStop = false;
            btnSeatC3.Text = "C3";
            btnSeatC3.UseVisualStyleBackColor = false;
            btnSeatC3.Click += SeatButton_Click;
            // 
            // btnSeatD1
            // 
            btnSeatD1.BackColor = Color.Transparent;
            btnSeatD1.Enabled = false;
            btnSeatD1.FlatStyle = FlatStyle.Flat;
            btnSeatD1.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnSeatD1.Location = new Point(93, 226);
            btnSeatD1.Name = "btnSeatD1";
            btnSeatD1.SeatState = BusTicketingSystem.Controls.SeatState.Taken;
            btnSeatD1.Size = new Size(46, 54);
            btnSeatD1.TabIndex = 9;
            btnSeatD1.TabStop = false;
            btnSeatD1.Text = "D1";
            btnSeatD1.UseVisualStyleBackColor = false;
            btnSeatD1.Click += SeatButton_Click;
            // 
            // btnSeatD2
            // 
            btnSeatD2.BackColor = Color.Transparent;
            btnSeatD2.FlatStyle = FlatStyle.Flat;
            btnSeatD2.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnSeatD2.Location = new Point(167, 226);
            btnSeatD2.Name = "btnSeatD2";
            btnSeatD2.Size = new Size(46, 54);
            btnSeatD2.TabIndex = 10;
            btnSeatD2.TabStop = false;
            btnSeatD2.Text = "D2";
            btnSeatD2.UseVisualStyleBackColor = false;
            btnSeatD2.Click += SeatButton_Click;
            // 
            // btnSeatD3
            // 
            btnSeatD3.BackColor = Color.Transparent;
            btnSeatD3.FlatStyle = FlatStyle.Flat;
            btnSeatD3.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnSeatD3.Location = new Point(221, 226);
            btnSeatD3.Name = "btnSeatD3";
            btnSeatD3.Size = new Size(46, 54);
            btnSeatD3.TabIndex = 11;
            btnSeatD3.TabStop = false;
            btnSeatD3.Text = "D3";
            btnSeatD3.UseVisualStyleBackColor = false;
            btnSeatD3.Click += SeatButton_Click;
            // 
            // lblSelectedTrip
            // 
            lblSelectedTrip.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSelectedTrip.ForeColor = Color.FromArgb(71, 85, 105);
            lblSelectedTrip.Location = new Point(18, 36);
            lblSelectedTrip.Name = "lblSelectedTrip";
            lblSelectedTrip.Size = new Size(362, 32);
            lblSelectedTrip.TabIndex = 1;
            lblSelectedTrip.Text = "Select a trip from the list to load available seats.";
            // 
            // lblSeatMapHeader
            // 
            lblSeatMapHeader.AutoSize = true;
            lblSeatMapHeader.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSeatMapHeader.ForeColor = Color.FromArgb(15, 23, 42);
            lblSeatMapHeader.Location = new Point(18, 7);
            lblSeatMapHeader.Name = "lblSeatMapHeader";
            lblSeatMapHeader.Size = new Size(196, 32);
            lblSeatMapHeader.TabIndex = 0;
            lblSeatMapHeader.Text = "Coach Seat Map";
            lblSeatMapHeader.Click += lblSeatMapHeader_Click;
            // 
            // pnlTrips
            // 
            pnlTrips.BackColor = Color.FromArgb(241, 245, 249);
            pnlTrips.Controls.Add(dgvTrips);
            pnlTrips.Controls.Add(lblTripsTitle);
            pnlTrips.Controls.Add(pnlSearchBar);
            pnlTrips.Dock = DockStyle.Fill;
            pnlTrips.Location = new Point(0, 72);
            pnlTrips.Name = "pnlTrips";
            pnlTrips.Size = new Size(739, 683);
            pnlTrips.TabIndex = 2;
            // 
            // dgvTrips
            // 
            dgvTrips.AllowUserToAddRows = false;
            dgvTrips.AllowUserToDeleteRows = false;
            dgvTrips.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvTrips.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTrips.BackgroundColor = Color.White;
            dgvTrips.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTrips.Location = new Point(20, 114);
            dgvTrips.MultiSelect = false;
            dgvTrips.Name = "dgvTrips";
            dgvTrips.ReadOnly = true;
            dgvTrips.RowHeadersVisible = false;
            dgvTrips.RowHeadersWidth = 62;
            dgvTrips.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTrips.Size = new Size(699, 547);
            dgvTrips.TabIndex = 2;
            dgvTrips.SelectionChanged += dgvTrips_SelectionChanged;
            // 
            // lblTripsTitle
            // 
            lblTripsTitle.AllowDrop = true;
            lblTripsTitle.AutoSize = true;
            lblTripsTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTripsTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblTripsTitle.Location = new Point(23, 14);
            lblTripsTitle.Name = "lblTripsTitle";
            lblTripsTitle.Size = new Size(180, 32);
            lblTripsTitle.TabIndex = 1;
            lblTripsTitle.Text = "Available Trips";
            lblTripsTitle.Click += lblTripsTitle_Click;
            // 
            // pnlSearchBar
            // 
            pnlSearchBar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlSearchBar.BackColor = Color.White;
            pnlSearchBar.BorderStyle = BorderStyle.FixedSingle;
            pnlSearchBar.Controls.Add(btnShowAll);
            pnlSearchBar.Controls.Add(btnSearch);
            pnlSearchBar.Controls.Add(txtSearch);
            pnlSearchBar.Location = new Point(20, 48);
            pnlSearchBar.Name = "pnlSearchBar";
            pnlSearchBar.Size = new Size(699, 52);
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
            btnShowAll.Location = new Point(587, 10);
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
            btnSearch.Location = new Point(477, 10);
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
            txtSearch.Location = new Point(8, 8);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search origin, destination, coach, bus type, or Trip ID...";
            txtSearch.Size = new Size(453, 35);
            txtSearch.TabIndex = 0;
            // 
            // BookingForm
            // 
            AcceptButton = btnSearch;
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1140, 755);
            Controls.Add(pnlTrips);
            Controls.Add(pnlRight);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimumSize = new Size(1140, 755);
            Name = "BookingForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Book Seat & Issue Ticket - Bus Ticketing System";
            Load += BookingForm_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlRight.ResumeLayout(false);
            pnlRight.PerformLayout();
            pnlLegend.ResumeLayout(false);
            pnlLegend.PerformLayout();
            pnlSeatMap.ResumeLayout(false);
            pnlTrips.ResumeLayout(false);
            pnlTrips.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTrips).EndInit();
            pnlSearchBar.ResumeLayout(false);
            pnlSearchBar.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblUserInfo;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Label lblSeatMapHeader;
        private System.Windows.Forms.Label lblSelectedTrip;
        private System.Windows.Forms.Panel pnlLegend;
        private System.Windows.Forms.Label lblLegendAvailable;
        private System.Windows.Forms.Label lblLegendSelected;
        private System.Windows.Forms.Label lblLegendTaken;
        private BusTicketingSystem.Controls.SeatButton swatchAvailable;
        private BusTicketingSystem.Controls.SeatButton swatchSelected;
        private BusTicketingSystem.Controls.SeatButton swatchTaken;
        private BusTicketingSystem.Controls.SeatMapPanel pnlSeatMap;
        private BusTicketingSystem.Controls.SeatButton btnSeatA1;
        private BusTicketingSystem.Controls.SeatButton btnSeatA2;
        private BusTicketingSystem.Controls.SeatButton btnSeatA3;
        private BusTicketingSystem.Controls.SeatButton btnSeatB1;
        private BusTicketingSystem.Controls.SeatButton btnSeatB2;
        private BusTicketingSystem.Controls.SeatButton btnSeatB3;
        private BusTicketingSystem.Controls.SeatButton btnSeatC1;
        private BusTicketingSystem.Controls.SeatButton btnSeatC2;
        private BusTicketingSystem.Controls.SeatButton btnSeatC3;
        private BusTicketingSystem.Controls.SeatButton btnSeatD1;
        private BusTicketingSystem.Controls.SeatButton btnSeatD2;
        private BusTicketingSystem.Controls.SeatButton btnSeatD3;
        private System.Windows.Forms.Label lblTicketCount;
        private System.Windows.Forms.Label lblSelectedSeats;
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
