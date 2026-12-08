namespace BusTicketingSystem.Forms
{
    partial class RegisterForm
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
            lblSubtitle = new System.Windows.Forms.Label();
            lblTitle = new System.Windows.Forms.Label();
            lblBrand = new System.Windows.Forms.Label();
            pnlCard = new System.Windows.Forms.Panel();
            btnBackToLogin = new System.Windows.Forms.Button();
            btnRegister = new System.Windows.Forms.Button();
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
            lblCardHeader = new System.Windows.Forms.Label();
            pnlHeader.SuspendLayout();
            pnlCard.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblBrand);
            pnlHeader.Location = new System.Drawing.Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new System.Drawing.Size(460, 115);
            pnlHeader.TabIndex = 0;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            lblSubtitle.Location = new System.Drawing.Point(36, 78);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new System.Drawing.Size(277, 17);
            lblSubtitle.TabIndex = 2;
            lblSubtitle.Text = "Create your passenger account to book tickets";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblTitle.ForeColor = System.Drawing.Color.White;
            lblTitle.Location = new System.Drawing.Point(33, 42);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(222, 32);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Passenger Sign Up";
            // 
            // lblBrand
            // 
            lblBrand.AutoSize = true;
            lblBrand.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblBrand.ForeColor = System.Drawing.Color.FromArgb(56, 189, 248);
            lblBrand.Location = new System.Drawing.Point(36, 22);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new System.Drawing.Size(147, 15);
            lblBrand.TabIndex = 0;
            lblBrand.Text = "BUS TICKETING SYSTEM";
            // 
            // pnlCard
            // 
            pnlCard.BackColor = System.Drawing.Color.White;
            pnlCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlCard.Controls.Add(btnBackToLogin);
            pnlCard.Controls.Add(btnRegister);
            pnlCard.Controls.Add(txtPassword);
            pnlCard.Controls.Add(lblPassword);
            pnlCard.Controls.Add(txtEmail);
            pnlCard.Controls.Add(lblEmail);
            pnlCard.Controls.Add(txtPhone);
            pnlCard.Controls.Add(lblPhone);
            pnlCard.Controls.Add(txtFullName);
            pnlCard.Controls.Add(lblFullName);
            pnlCard.Controls.Add(txtUserId);
            pnlCard.Controls.Add(lblUserId);
            pnlCard.Controls.Add(lblCardHeader);
            pnlCard.Location = new System.Drawing.Point(36, 136);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new System.Drawing.Size(388, 496);
            pnlCard.TabIndex = 1;
            // 
            // lblCardHeader
            // 
            lblCardHeader.AutoSize = true;
            lblCardHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblCardHeader.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            lblCardHeader.Location = new System.Drawing.Point(32, 20);
            lblCardHeader.Name = "lblCardHeader";
            lblCardHeader.Size = new System.Drawing.Size(134, 21);
            lblCardHeader.TabIndex = 0;
            lblCardHeader.Text = "Account Details";
            // 
            // lblUserId
            // 
            lblUserId.AutoSize = true;
            lblUserId.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblUserId.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            lblUserId.Location = new System.Drawing.Point(32, 56);
            lblUserId.Name = "lblUserId";
            lblUserId.Size = new System.Drawing.Size(53, 17);
            lblUserId.TabIndex = 1;
            lblUserId.Text = "User ID";
            // 
            // txtUserId
            // 
            txtUserId.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            txtUserId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtUserId.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txtUserId.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            txtUserId.Location = new System.Drawing.Point(32, 78);
            txtUserId.Name = "txtUserId";
            txtUserId.PlaceholderText = "Enter numeric User ID (e.g. 3003)";
            txtUserId.Size = new System.Drawing.Size(324, 27);
            txtUserId.TabIndex = 0;
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblFullName.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            lblFullName.Location = new System.Drawing.Point(32, 118);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new System.Drawing.Size(70, 17);
            lblFullName.TabIndex = 2;
            lblFullName.Text = "Full Name";
            // 
            // txtFullName
            // 
            txtFullName.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            txtFullName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtFullName.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txtFullName.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            txtFullName.Location = new System.Drawing.Point(32, 140);
            txtFullName.Name = "txtFullName";
            txtFullName.PlaceholderText = "Enter your full name";
            txtFullName.Size = new System.Drawing.Size(324, 27);
            txtFullName.TabIndex = 1;
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblPhone.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            lblPhone.Location = new System.Drawing.Point(32, 180);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new System.Drawing.Size(47, 17);
            lblPhone.TabIndex = 3;
            lblPhone.Text = "Phone";
            // 
            // txtPhone
            // 
            txtPhone.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            txtPhone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtPhone.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txtPhone.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            txtPhone.Location = new System.Drawing.Point(32, 202);
            txtPhone.Name = "txtPhone";
            txtPhone.PlaceholderText = "e.g. 017XXXXXXXX";
            txtPhone.Size = new System.Drawing.Size(324, 27);
            txtPhone.TabIndex = 2;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblEmail.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            lblEmail.Location = new System.Drawing.Point(32, 242);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new System.Drawing.Size(107, 17);
            lblEmail.TabIndex = 4;
            lblEmail.Text = "Email (Optional)";
            // 
            // txtEmail
            // 
            txtEmail.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtEmail.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txtEmail.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            txtEmail.Location = new System.Drawing.Point(32, 264);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "name@example.com (optional)";
            txtEmail.Size = new System.Drawing.Size(324, 27);
            txtEmail.TabIndex = 3;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblPassword.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            lblPassword.Location = new System.Drawing.Point(32, 304);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new System.Drawing.Size(68, 17);
            lblPassword.TabIndex = 5;
            lblPassword.Text = "Password";
            // 
            // txtPassword
            // 
            txtPassword.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtPassword.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txtPassword.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            txtPassword.Location = new System.Drawing.Point(32, 326);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Choose a password";
            txtPassword.Size = new System.Drawing.Size(324, 27);
            txtPassword.TabIndex = 4;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            btnRegister.Cursor = System.Windows.Forms.Cursors.Hand;
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(30, 64, 175);
            btnRegister.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(29, 78, 216);
            btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnRegister.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnRegister.ForeColor = System.Drawing.Color.White;
            btnRegister.Location = new System.Drawing.Point(32, 376);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new System.Drawing.Size(324, 42);
            btnRegister.TabIndex = 5;
            btnRegister.Text = "Create Passenger Account";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // btnBackToLogin
            // 
            btnBackToLogin.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            btnBackToLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            btnBackToLogin.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            btnBackToLogin.FlatAppearance.BorderSize = 1;
            btnBackToLogin.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            btnBackToLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnBackToLogin.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnBackToLogin.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            btnBackToLogin.Location = new System.Drawing.Point(32, 430);
            btnBackToLogin.Name = "btnBackToLogin";
            btnBackToLogin.Size = new System.Drawing.Size(324, 38);
            btnBackToLogin.TabIndex = 6;
            btnBackToLogin.Text = "Back to Login";
            btnBackToLogin.UseVisualStyleBackColor = false;
            btnBackToLogin.Click += btnBackToLogin_Click;
            // 
            // RegisterForm
            // 
            AcceptButton = btnRegister;
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            ClientSize = new System.Drawing.Size(460, 660);
            Controls.Add(pnlCard);
            Controls.Add(pnlHeader);
            Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "RegisterForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Bus Ticketing System - Passenger Sign Up";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.Label lblCardHeader;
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
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Button btnBackToLogin;
    }
}
