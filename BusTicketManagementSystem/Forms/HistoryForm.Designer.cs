namespace BusTicketingSystem.Forms
{
    partial class HistoryForm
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
            dgvHistory = new DataGridView();
            lblResultCount = new Label();
            pnlSearchBar = new Panel();
            btnShowAll = new Button();
            btnSearch = new Button();
            txtSearch = new TextBox();
            pnlFooter = new Panel();
            btnCancelRefund = new Button();
            btnReprintReceipt = new Button();
            lblHint = new Label();
            pnlHeader.SuspendLayout();
            pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistory).BeginInit();
            pnlSearchBar.SuspendLayout();
            pnlFooter.SuspendLayout();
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
            btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(71, 85, 105);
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
            lblTitle.Size = new Size(394, 42);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Booking History && Refunds";
            // 
            // pnlMain
            // 
            pnlMain.BackColor = Color.FromArgb(241, 245, 249);
            pnlMain.Controls.Add(dgvHistory);
            pnlMain.Controls.Add(lblResultCount);
            pnlMain.Controls.Add(pnlSearchBar);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(0, 72);
            pnlMain.Name = "pnlMain";
            pnlMain.Size = new Size(1080, 516);
            pnlMain.TabIndex = 2;
            // 
            // dgvHistory
            // 
            dgvHistory.AllowUserToAddRows = false;
            dgvHistory.AllowUserToDeleteRows = false;
            dgvHistory.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHistory.BackgroundColor = Color.White;
            dgvHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHistory.Location = new Point(24, 104);
            dgvHistory.MultiSelect = false;
            dgvHistory.Name = "dgvHistory";
            dgvHistory.ReadOnly = true;
            dgvHistory.RowHeadersVisible = false;
            dgvHistory.RowHeadersWidth = 62;
            dgvHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHistory.Size = new Size(1032, 392);
            dgvHistory.TabIndex = 2;
            // 
            // lblResultCount
            // 
            lblResultCount.AutoSize = true;
            lblResultCount.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblResultCount.ForeColor = Color.FromArgb(71, 85, 105);
            lblResultCount.Location = new Point(24, 77);
            lblResultCount.Name = "lblResultCount";
            lblResultCount.Size = new Size(156, 25);
            lblResultCount.TabIndex = 1;
            lblResultCount.Text = "Loading tickets...";
            // 
            // pnlSearchBar
            // 
            pnlSearchBar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlSearchBar.BackColor = Color.White;
            pnlSearchBar.BorderStyle = BorderStyle.FixedSingle;
            pnlSearchBar.Controls.Add(btnShowAll);
            pnlSearchBar.Controls.Add(btnSearch);
            pnlSearchBar.Controls.Add(txtSearch);
            pnlSearchBar.Location = new Point(24, 18);
            pnlSearchBar.Name = "pnlSearchBar";
            pnlSearchBar.Size = new Size(1032, 54);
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
            btnShowAll.Location = new Point(914, 11);
            btnShowAll.Name = "btnShowAll";
            btnShowAll.Size = new Size(102, 31);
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
            btnSearch.Location = new Point(796, 11);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(110, 31);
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
            txtSearch.Location = new Point(14, 9);
            txtSearch.MaxLength = 100;
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search by Ticket ID, passenger name/ID, route, coach, seat, or status...";
            txtSearch.Size = new Size(768, 35);
            txtSearch.TabIndex = 0;
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.White;
            pnlFooter.BorderStyle = BorderStyle.FixedSingle;
            pnlFooter.Controls.Add(btnCancelRefund);
            pnlFooter.Controls.Add(btnReprintReceipt);
            pnlFooter.Controls.Add(lblHint);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(0, 588);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(1080, 72);
            pnlFooter.TabIndex = 1;
            // 
            // btnCancelRefund
            // 
            btnCancelRefund.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCancelRefund.BackColor = Color.FromArgb(220, 38, 38);
            btnCancelRefund.Cursor = Cursors.Hand;
            btnCancelRefund.FlatAppearance.BorderSize = 0;
            btnCancelRefund.FlatAppearance.MouseOverBackColor = Color.FromArgb(185, 28, 28);
            btnCancelRefund.FlatStyle = FlatStyle.Flat;
            btnCancelRefund.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancelRefund.ForeColor = Color.White;
            btnCancelRefund.Location = new Point(856, 15);
            btnCancelRefund.Name = "btnCancelRefund";
            btnCancelRefund.Size = new Size(200, 40);
            btnCancelRefund.TabIndex = 1;
            btnCancelRefund.Text = "Cancel / Refund Ticket";
            btnCancelRefund.UseVisualStyleBackColor = false;
            btnCancelRefund.Click += btnCancelRefund_Click;
            // 
            // btnReprintReceipt
            // 
            btnReprintReceipt.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnReprintReceipt.BackColor = Color.FromArgb(226, 232, 240);
            btnReprintReceipt.Cursor = Cursors.Hand;
            btnReprintReceipt.FlatAppearance.BorderSize = 0;
            btnReprintReceipt.FlatStyle = FlatStyle.Flat;
            btnReprintReceipt.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReprintReceipt.ForeColor = Color.FromArgb(30, 41, 59);
            btnReprintReceipt.Location = new Point(640, 15);
            btnReprintReceipt.Name = "btnReprintReceipt";
            btnReprintReceipt.Size = new Size(200, 40);
            btnReprintReceipt.TabIndex = 2;
            btnReprintReceipt.Text = "Reprint Receipt";
            btnReprintReceipt.UseVisualStyleBackColor = false;
            btnReprintReceipt.Click += btnReprintReceipt_Click;
            // 
            // lblHint
            // 
            lblHint.AutoSize = true;
            lblHint.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHint.ForeColor = Color.FromArgb(71, 85, 105);
            lblHint.Location = new Point(24, 26);
            lblHint.Name = "lblHint";
            lblHint.Size = new Size(702, 25);
            lblHint.TabIndex = 0;
            lblHint.Text = "Only 'Booked' tickets with a future departure can be refunded.";
            // 
            // HistoryForm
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
            Name = "HistoryForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Booking History & Refunds - Bus Ticketing System";
            Load += HistoryForm_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlMain.ResumeLayout(false);
            pnlMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistory).EndInit();
            pnlSearchBar.ResumeLayout(false);
            pnlSearchBar.PerformLayout();
            pnlFooter.ResumeLayout(false);
            pnlFooter.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblUserInfo;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Button btnCancelRefund;
        private System.Windows.Forms.Button btnReprintReceipt;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Panel pnlSearchBar;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnShowAll;
        private System.Windows.Forms.Label lblResultCount;
        private System.Windows.Forms.DataGridView dgvHistory;
    }
}
