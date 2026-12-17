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
            pnlHeader = new Panel();
            lblSubtitle = new Label();
            lblTitle = new Label();
            lblBrand = new Label();
            pnlCard = new Panel();
            btnBackToLogin = new Button();
            btnRegister = new Button();
            txtPassword = new TextBox();
            lblPassword = new Label();
            txtEmail = new TextBox();
            lblEmail = new Label();
            txtPhone = new TextBox();
            lblPhone = new Label();
            txtFullName = new TextBox();
            lblFullName = new Label();
            txtUserId = new TextBox();
            lblUserId = new Label();
            lblCardHeader = new Label();
            pnlHeader.SuspendLayout();
            pnlCard.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(15, 23, 42);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblBrand);
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(460, 115);
            pnlHeader.TabIndex = 0;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitle.ForeColor = Color.FromArgb(148, 163, 184);
            lblSubtitle.Location = new Point(36, 78);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(400, 25);
            lblSubtitle.TabIndex = 2;
            lblSubtitle.Text = "Create your passenger account to book tickets";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(33, 33);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(330, 48);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Passenger Sign Up";
            // 
            // lblBrand
            // 
            lblBrand.AutoSize = true;
            lblBrand.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBrand.ForeColor = Color.FromArgb(56, 189, 248);
            lblBrand.Location = new Point(36, 9);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(220, 25);
            lblBrand.TabIndex = 0;
            lblBrand.Text = "BUS TICKETING SYSTEM";
            // 
            // pnlCard
            // 
            pnlCard.BackColor = Color.White;
            pnlCard.BorderStyle = BorderStyle.FixedSingle;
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
            pnlCard.Location = new Point(36, 136);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new Size(388, 496);
            pnlCard.TabIndex = 1;
            // 
            // btnBackToLogin
            // 
            btnBackToLogin.BackColor = Color.FromArgb(241, 245, 249);
            btnBackToLogin.Cursor = Cursors.Hand;
            btnBackToLogin.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnBackToLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(226, 232, 240);
            btnBackToLogin.FlatStyle = FlatStyle.Flat;
            btnBackToLogin.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBackToLogin.ForeColor = Color.FromArgb(51, 65, 85);
            btnBackToLogin.Location = new Point(32, 430);
            btnBackToLogin.Name = "btnBackToLogin";
            btnBackToLogin.Size = new Size(324, 38);
            btnBackToLogin.TabIndex = 6;
            btnBackToLogin.Text = "Back to Login";
            btnBackToLogin.UseVisualStyleBackColor = false;
            btnBackToLogin.Click += btnBackToLogin_Click;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.FromArgb(37, 99, 235);
            btnRegister.Cursor = Cursors.Hand;
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 64, 175);
            btnRegister.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegister.ForeColor = Color.White;
            btnRegister.Location = new Point(32, 376);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(324, 42);
            btnRegister.TabIndex = 5;
            btnRegister.Text = "Create Passenger Account";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.FromArgb(248, 250, 252);
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPassword.ForeColor = Color.FromArgb(15, 23, 42);
            txtPassword.Location = new Point(32, 326);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Choose a password";
            txtPassword.Size = new Size(324, 37);
            txtPassword.TabIndex = 4;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPassword.ForeColor = Color.FromArgb(51, 65, 85);
            lblPassword.Location = new Point(32, 304);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(97, 25);
            lblPassword.TabIndex = 5;
            lblPassword.Text = "Password";
            // 
            // txtEmail
            // 
            txtEmail.BackColor = Color.FromArgb(248, 250, 252);
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtEmail.ForeColor = Color.FromArgb(15, 23, 42);
            txtEmail.Location = new Point(32, 264);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "name@example.com (optional)";
            txtEmail.Size = new Size(324, 37);
            txtEmail.TabIndex = 3;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmail.ForeColor = Color.FromArgb(51, 65, 85);
            lblEmail.Location = new Point(32, 242);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(155, 25);
            lblEmail.TabIndex = 4;
            lblEmail.Text = "Email (Optional)";
            // 
            // txtPhone
            // 
            txtPhone.BackColor = Color.FromArgb(248, 250, 252);
            txtPhone.BorderStyle = BorderStyle.FixedSingle;
            txtPhone.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPhone.ForeColor = Color.FromArgb(15, 23, 42);
            txtPhone.Location = new Point(32, 202);
            txtPhone.Name = "txtPhone";
            txtPhone.PlaceholderText = "e.g. 017XXXXXXXX";
            txtPhone.Size = new Size(324, 37);
            txtPhone.TabIndex = 2;
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPhone.ForeColor = Color.FromArgb(51, 65, 85);
            lblPhone.Location = new Point(32, 180);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(69, 25);
            lblPhone.TabIndex = 3;
            lblPhone.Text = "Phone";
            // 
            // txtFullName
            // 
            txtFullName.BackColor = Color.FromArgb(248, 250, 252);
            txtFullName.BorderStyle = BorderStyle.FixedSingle;
            txtFullName.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFullName.ForeColor = Color.FromArgb(15, 23, 42);
            txtFullName.Location = new Point(32, 140);
            txtFullName.Name = "txtFullName";
            txtFullName.PlaceholderText = "Enter your full name";
            txtFullName.Size = new Size(324, 37);
            txtFullName.TabIndex = 1;
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFullName.ForeColor = Color.FromArgb(51, 65, 85);
            lblFullName.Location = new Point(32, 118);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(101, 25);
            lblFullName.TabIndex = 2;
            lblFullName.Text = "Full Name";
            // 
            // txtUserId
            // 
            txtUserId.BackColor = Color.FromArgb(248, 250, 252);
            txtUserId.BorderStyle = BorderStyle.FixedSingle;
            txtUserId.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUserId.ForeColor = Color.FromArgb(15, 23, 42);
            txtUserId.Location = new Point(32, 78);
            txtUserId.Name = "txtUserId";
            txtUserId.PlaceholderText = "Enter numeric User ID (e.g. 3003)";
            txtUserId.Size = new Size(324, 37);
            txtUserId.TabIndex = 0;
            // 
            // lblUserId
            // 
            lblUserId.AutoSize = true;
            lblUserId.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUserId.ForeColor = Color.FromArgb(51, 65, 85);
            lblUserId.Location = new Point(32, 56);
            lblUserId.Name = "lblUserId";
            lblUserId.Size = new Size(77, 25);
            lblUserId.TabIndex = 1;
            lblUserId.Text = "User ID";
            // 
            // lblCardHeader
            // 
            lblCardHeader.AutoSize = true;
            lblCardHeader.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCardHeader.ForeColor = Color.FromArgb(15, 23, 42);
            lblCardHeader.Location = new Point(32, 20);
            lblCardHeader.Name = "lblCardHeader";
            lblCardHeader.Size = new Size(194, 32);
            lblCardHeader.TabIndex = 0;
            lblCardHeader.Text = "Account Details";
            // 
            // RegisterForm
            // 
            AcceptButton = btnRegister;
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(460, 660);
            Controls.Add(pnlCard);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "RegisterForm";
            StartPosition = FormStartPosition.CenterScreen;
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
