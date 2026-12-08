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
            pnlHeader = new System.Windows.Forms.Panel();
            btnClose = new System.Windows.Forms.Button();
            lblUserInfo = new System.Windows.Forms.Label();
            lblTitle = new System.Windows.Forms.Label();
            pnlMain = new System.Windows.Forms.Panel();
            dgvHistory = new System.Windows.Forms.DataGridView();
            lblResultCount = new System.Windows.Forms.Label();
            pnlSearchBar = new System.Windows.Forms.Panel();
            btnShowAll = new System.Windows.Forms.Button();
            btnSearch = new System.Windows.Forms.Button();
            txtSearch = new System.Windows.Forms.TextBox();
            pnlFooter = new System.Windows.Forms.Panel();
            btnCancelRefund = new System.Windows.Forms.Button();
            btnReprintReceipt = new System.Windows.Forms.Button();
            lblHint = new System.Windows.Forms.Label();
            pnlHeader.SuspendLayout();
            pnlMain.SuspendLayout();
            pnlSearchBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistory).BeginInit();
            pnlFooter.SuspendLayout();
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
            lblTitle.Text = "Booking History & Refunds";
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
            btnClose.Location = new System.Drawing.Point(944, 17);
            btnClose.Name = "btnClose";
            btnClose.Size = new System.Drawing.Size(112, 38);
            btnClose.TabIndex = 2;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = System.Drawing.Color.White;
            pnlFooter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlFooter.Controls.Add(btnCancelRefund);
            pnlFooter.Controls.Add(btnReprintReceipt);
            pnlFooter.Controls.Add(lblHint);
            pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            pnlFooter.Location = new System.Drawing.Point(0, 588);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new System.Drawing.Size(1080, 72);
            pnlFooter.TabIndex = 1;
            // 
            // lblHint
            // 
            lblHint.AutoSize = true;
            lblHint.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblHint.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblHint.Location = new System.Drawing.Point(24, 26);
            lblHint.Name = "lblHint";
            lblHint.Size = new System.Drawing.Size(447, 17);
            lblHint.TabIndex = 0;
            lblHint.Text = "Only active 'Booked' tickets whose departure time is in the future can be refunded.";
            // 
            // btnCancelRefund
            // 
            btnCancelRefund.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnCancelRefund.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            btnCancelRefund.Cursor = System.Windows.Forms.Cursors.Hand;
            btnCancelRefund.FlatAppearance.BorderSize = 0;
            btnCancelRefund.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(185, 28, 28);
            btnCancelRefund.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnCancelRefund.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnCancelRefund.ForeColor = System.Drawing.Color.White;
            btnCancelRefund.Location = new System.Drawing.Point(856, 15);
            btnCancelRefund.Name = "btnCancelRefund";
            btnCancelRefund.Size = new System.Drawing.Size(200, 40);
            btnCancelRefund.TabIndex = 1;
            btnCancelRefund.Text = "Cancel / Refund Ticket";
            btnCancelRefund.UseVisualStyleBackColor = false;
            btnCancelRefund.Click += btnCancelRefund_Click;
            // 
            // btnReprintReceipt
            // 
            btnReprintReceipt.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnReprintReceipt.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            btnReprintReceipt.Cursor = System.Windows.Forms.Cursors.Hand;
            btnReprintReceipt.FlatAppearance.BorderSize = 0;
            btnReprintReceipt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnReprintReceipt.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnReprintReceipt.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            btnReprintReceipt.Location = new System.Drawing.Point(640, 15);
            btnReprintReceipt.Name = "btnReprintReceipt";
            btnReprintReceipt.Size = new System.Drawing.Size(200, 40);
            btnReprintReceipt.TabIndex = 2;
            btnReprintReceipt.Text = "Reprint Receipt";
            btnReprintReceipt.UseVisualStyleBackColor = false;
            btnReprintReceipt.Click += btnReprintReceipt_Click;
            // 
            // pnlMain
            // 
            pnlMain.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            pnlMain.Controls.Add(dgvHistory);
            pnlMain.Controls.Add(lblResultCount);
            pnlMain.Controls.Add(pnlSearchBar);
            pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlMain.Location = new System.Drawing.Point(0, 72);
            pnlMain.Name = "pnlMain";
            pnlMain.Size = new System.Drawing.Size(1080, 516);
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
            pnlSearchBar.Location = new System.Drawing.Point(24, 18);
            pnlSearchBar.Name = "pnlSearchBar";
            pnlSearchBar.Size = new System.Drawing.Size(1032, 54);
            pnlSearchBar.TabIndex = 0;
            // 
            // txtSearch
            // 
            txtSearch.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtSearch.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtSearch.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txtSearch.Location = new System.Drawing.Point(14, 13);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search by Ticket ID, passenger name/ID, route, coach, seat, or status...";
            txtSearch.Size = new System.Drawing.Size(768, 26);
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
            btnSearch.Location = new System.Drawing.Point(796, 11);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new System.Drawing.Size(110, 31);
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
            btnShowAll.Location = new System.Drawing.Point(914, 11);
            btnShowAll.Name = "btnShowAll";
            btnShowAll.Size = new System.Drawing.Size(102, 31);
            btnShowAll.TabIndex = 2;
            btnShowAll.Text = "Show All";
            btnShowAll.UseVisualStyleBackColor = false;
            btnShowAll.Click += btnShowAll_Click;
            // 
            // lblResultCount
            // 
            lblResultCount.AutoSize = true;
            lblResultCount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblResultCount.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            lblResultCount.Location = new System.Drawing.Point(24, 82);
            lblResultCount.Name = "lblResultCount";
            lblResultCount.Size = new System.Drawing.Size(108, 15);
            lblResultCount.TabIndex = 1;
            lblResultCount.Text = "Loading tickets...";
            // 
            // dgvHistory
            // 
            dgvHistory.AllowUserToAddRows = false;
            dgvHistory.AllowUserToDeleteRows = false;
            dgvHistory.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvHistory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvHistory.BackgroundColor = System.Drawing.Color.White;
            dgvHistory.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            dgvHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHistory.Location = new System.Drawing.Point(24, 104);
            dgvHistory.MultiSelect = false;
            dgvHistory.Name = "dgvHistory";
            dgvHistory.ReadOnly = true;
            dgvHistory.RowHeadersVisible = false;
            dgvHistory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvHistory.Size = new System.Drawing.Size(1032, 392);
            dgvHistory.TabIndex = 2;
            // 
            // HistoryForm
            // 
            AcceptButton = btnSearch;
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            ClientSize = new System.Drawing.Size(1080, 660);
            Controls.Add(pnlMain);
            Controls.Add(pnlFooter);
            Controls.Add(pnlHeader);
            Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            MinimumSize = new System.Drawing.Size(900, 560);
            Name = "HistoryForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Booking History & Refunds - Bus Ticketing System";
            Load += HistoryForm_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlMain.ResumeLayout(false);
            pnlMain.PerformLayout();
            pnlSearchBar.ResumeLayout(false);
            pnlSearchBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistory).EndInit();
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
