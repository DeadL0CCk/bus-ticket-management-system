namespace BusTicketingSystem.Forms
{
    partial class ManageStaffForm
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
            lblPasswordHint = new System.Windows.Forms.Label();
            txtPassword = new System.Windows.Forms.TextBox();
            lblPassword = new System.Windows.Forms.Label();
            txtEmail = new System.Windows.Forms.TextBox();
            lblEmail = new System.Windows.Forms.Label();
            txtPhone = new System.Windows.Forms.TextBox();
            lblPhone = new System.Windows.Forms.Label();
            txtFullName = new System.Windows.Forms.TextBox();
            lblFullName = new System.Windows.Forms.Label();
            txtUserId = new System.Windows.Forms.TextBox();
            lblUserId = new System.Windows.Forms.Label();
            lblFormTitle = new System.Windows.Forms.Label();
            pnlMain = new System.Windows.Forms.Panel();
            dgvStaff = new System.Windows.Forms.DataGridView();
            pnlSearchBar = new System.Windows.Forms.Panel();
            btnShowAll = new System.Windows.Forms.Button();
            btnSearch = new System.Windows.Forms.Button();
            txtSearch = new System.Windows.Forms.TextBox();
            pnlHeader.SuspendLayout();
            pnlEditor.SuspendLayout();
            pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStaff).BeginInit();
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
            lblTitle.Size = new System.Drawing.Size(242, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Manage Counter Staff";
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
            // pnlEditor
            // 
            pnlEditor.BackColor = System.Drawing.Color.White;
            pnlEditor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlEditor.Controls.Add(btnClear);
            pnlEditor.Controls.Add(btnDelete);
            pnlEditor.Controls.Add(btnUpdate);
            pnlEditor.Controls.Add(btnAdd);
            pnlEditor.Controls.Add(lblPasswordHint);
            pnlEditor.Controls.Add(txtPassword);
            pnlEditor.Controls.Add(lblPassword);
            pnlEditor.Controls.Add(txtEmail);
            pnlEditor.Controls.Add(lblEmail);
            pnlEditor.Controls.Add(txtPhone);
            pnlEditor.Controls.Add(lblPhone);
            pnlEditor.Controls.Add(txtFullName);
            pnlEditor.Controls.Add(lblFullName);
            pnlEditor.Controls.Add(txtUserId);
            pnlEditor.Controls.Add(lblUserId);
            pnlEditor.Controls.Add(lblFormTitle);
            pnlEditor.Dock = System.Windows.Forms.DockStyle.Left;
            pnlEditor.Location = new System.Drawing.Point(0, 72);
            pnlEditor.Name = "pnlEditor";
            pnlEditor.Size = new System.Drawing.Size(340, 588);
            pnlEditor.TabIndex = 1;
            // 
            // lblFormTitle
            // 
            lblFormTitle.AutoSize = true;
            lblFormTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblFormTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            lblFormTitle.Location = new System.Drawing.Point(22, 22);
            lblFormTitle.Name = "lblFormTitle";
            lblFormTitle.Size = new System.Drawing.Size(172, 21);
            lblFormTitle.TabIndex = 0;
            lblFormTitle.Text = "Staff Account Details";
            // 
            // lblUserId
            // 
            lblUserId.AutoSize = true;
            lblUserId.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblUserId.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            lblUserId.Location = new System.Drawing.Point(22, 60);
            lblUserId.Name = "lblUserId";
            lblUserId.Size = new System.Drawing.Size(53, 17);
            lblUserId.TabIndex = 1;
            lblUserId.Text = "User ID";
            // 
            // txtUserId
            // 
            txtUserId.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            txtUserId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtUserId.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txtUserId.Location = new System.Drawing.Point(22, 82);
            txtUserId.Name = "txtUserId";
            txtUserId.PlaceholderText = "Numeric Staff ID (e.g. 2002)";
            txtUserId.Size = new System.Drawing.Size(294, 26);
            txtUserId.TabIndex = 0;
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblFullName.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            lblFullName.Location = new System.Drawing.Point(22, 120);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new System.Drawing.Size(70, 17);
            lblFullName.TabIndex = 2;
            lblFullName.Text = "Full Name";
            // 
            // txtFullName
            // 
            txtFullName.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            txtFullName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtFullName.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txtFullName.Location = new System.Drawing.Point(22, 142);
            txtFullName.Name = "txtFullName";
            txtFullName.PlaceholderText = "Enter full name";
            txtFullName.Size = new System.Drawing.Size(294, 26);
            txtFullName.TabIndex = 1;
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblPhone.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            lblPhone.Location = new System.Drawing.Point(22, 180);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new System.Drawing.Size(47, 17);
            lblPhone.TabIndex = 3;
            lblPhone.Text = "Phone";
            // 
            // txtPhone
            // 
            txtPhone.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            txtPhone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtPhone.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txtPhone.Location = new System.Drawing.Point(22, 202);
            txtPhone.Name = "txtPhone";
            txtPhone.PlaceholderText = "e.g. 017XXXXXXXX";
            txtPhone.Size = new System.Drawing.Size(294, 26);
            txtPhone.TabIndex = 2;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblEmail.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            lblEmail.Location = new System.Drawing.Point(22, 240);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new System.Drawing.Size(107, 17);
            lblEmail.TabIndex = 4;
            lblEmail.Text = "Email (Optional)";
            // 
            // txtEmail
            // 
            txtEmail.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtEmail.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txtEmail.Location = new System.Drawing.Point(22, 262);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "staff@busapp.com (optional)";
            txtEmail.Size = new System.Drawing.Size(294, 26);
            txtEmail.TabIndex = 3;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblPassword.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            lblPassword.Location = new System.Drawing.Point(22, 300);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new System.Drawing.Size(68, 17);
            lblPassword.TabIndex = 5;
            lblPassword.Text = "Password";
            // 
            // txtPassword
            // 
            txtPassword.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtPassword.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txtPassword.Location = new System.Drawing.Point(22, 322);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Enter password";
            txtPassword.Size = new System.Drawing.Size(294, 26);
            txtPassword.TabIndex = 4;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblPasswordHint
            // 
            lblPasswordHint.AutoSize = true;
            lblPasswordHint.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
            lblPasswordHint.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            lblPasswordHint.Location = new System.Drawing.Point(22, 352);
            lblPasswordHint.Name = "lblPasswordHint";
            lblPasswordHint.Size = new System.Drawing.Size(258, 15);
            lblPasswordHint.TabIndex = 6;
            lblPasswordHint.Text = "Leave blank on Update to keep existing password.";
            // 
            // btnAdd
            // 
            btnAdd.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnAdd.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnAdd.ForeColor = System.Drawing.Color.White;
            btnAdd.Location = new System.Drawing.Point(22, 386);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new System.Drawing.Size(140, 38);
            btnAdd.TabIndex = 5;
            btnAdd.Text = "Add Staff";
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
            btnUpdate.Location = new System.Drawing.Point(176, 386);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new System.Drawing.Size(140, 38);
            btnUpdate.TabIndex = 6;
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
            btnDelete.Location = new System.Drawing.Point(22, 436);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new System.Drawing.Size(140, 38);
            btnDelete.TabIndex = 7;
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
            btnClear.Location = new System.Drawing.Point(176, 436);
            btnClear.Name = "btnClear";
            btnClear.Size = new System.Drawing.Size(140, 38);
            btnClear.TabIndex = 8;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // pnlMain
            // 
            pnlMain.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            pnlMain.Controls.Add(dgvStaff);
            pnlMain.Controls.Add(pnlSearchBar);
            pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlMain.Location = new System.Drawing.Point(340, 72);
            pnlMain.Name = "pnlMain";
            pnlMain.Size = new System.Drawing.Size(740, 588);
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
            pnlSearchBar.Size = new System.Drawing.Size(700, 52);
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
            txtSearch.PlaceholderText = "Search counter staff by ID, name, phone, or email...";
            txtSearch.Size = new System.Drawing.Size(454, 26);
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
            btnSearch.Location = new System.Drawing.Point(478, 10);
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
            btnShowAll.Location = new System.Drawing.Point(588, 10);
            btnShowAll.Name = "btnShowAll";
            btnShowAll.Size = new System.Drawing.Size(98, 30);
            btnShowAll.TabIndex = 2;
            btnShowAll.Text = "Show All";
            btnShowAll.UseVisualStyleBackColor = false;
            btnShowAll.Click += btnShowAll_Click;
            // 
            // dgvStaff
            // 
            dgvStaff.AllowUserToAddRows = false;
            dgvStaff.AllowUserToDeleteRows = false;
            dgvStaff.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvStaff.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvStaff.BackgroundColor = System.Drawing.Color.White;
            dgvStaff.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            dgvStaff.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStaff.Location = new System.Drawing.Point(20, 86);
            dgvStaff.MultiSelect = false;
            dgvStaff.Name = "dgvStaff";
            dgvStaff.ReadOnly = true;
            dgvStaff.RowHeadersVisible = false;
            dgvStaff.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvStaff.Size = new System.Drawing.Size(700, 480);
            dgvStaff.TabIndex = 1;
            dgvStaff.SelectionChanged += dgvStaff_SelectionChanged;
            // 
            // ManageStaffForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            ClientSize = new System.Drawing.Size(1080, 660);
            Controls.Add(pnlMain);
            Controls.Add(pnlEditor);
            Controls.Add(pnlHeader);
            Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            MinimumSize = new System.Drawing.Size(920, 580);
            Name = "ManageStaffForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Manage Counter Staff - Bus Ticketing System";
            Load += ManageStaffForm_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlEditor.ResumeLayout(false);
            pnlEditor.PerformLayout();
            pnlMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvStaff).EndInit();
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
        private System.Windows.Forms.Label lblUserId;
        private System.Windows.Forms.TextBox txtUserId;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblPasswordHint;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Panel pnlSearchBar;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnShowAll;
        private System.Windows.Forms.DataGridView dgvStaff;
    }
}
