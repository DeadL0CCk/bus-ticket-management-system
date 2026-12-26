namespace BusTicketingSystem.Forms
{
    partial class ForgotPasswordForm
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
            components = new System.ComponentModel.Container();
            pnlHeader = new Panel();
            lblSubtitle = new Label();
            lblTitle = new Label();
            lblBrand = new Label();
            pnlCard = new Panel();
            lblLockout = new Label();
            btnCancel = new Button();
            btnReset = new Button();
            chkShowPassword = new CheckBox();
            txtConfirmPassword = new TextBox();
            lblConfirmPassword = new Label();
            txtNewPassword = new TextBox();
            lblNewPassword = new Label();
            txtPhone = new TextBox();
            lblPhone = new Label();
            txtUserId = new TextBox();
            lblUserId = new Label();
            lblInstruction = new Label();
            timerLockout = new System.Windows.Forms.Timer(components);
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
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(600, 110);
            pnlHeader.TabIndex = 0;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitle.ForeColor = Color.FromArgb(148, 163, 184);
            lblSubtitle.Location = new Point(36, 80);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(386, 25);
            lblSubtitle.TabIndex = 2;
            lblSubtitle.Text = "Confirm your account to set a new password";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(33, 38);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(302, 48);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Forgot Password";
            // 
            // lblBrand
            // 
            lblBrand.AutoSize = true;
            lblBrand.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBrand.ForeColor = Color.FromArgb(56, 189, 248);
            lblBrand.Location = new Point(36, 14);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(220, 25);
            lblBrand.TabIndex = 0;
            lblBrand.Text = "BUS TICKETING SYSTEM";
            // 
            // pnlCard
            // 
            pnlCard.BackColor = Color.White;
            pnlCard.BorderStyle = BorderStyle.FixedSingle;
            pnlCard.Controls.Add(lblLockout);
            pnlCard.Controls.Add(btnCancel);
            pnlCard.Controls.Add(btnReset);
            pnlCard.Controls.Add(chkShowPassword);
            pnlCard.Controls.Add(txtConfirmPassword);
            pnlCard.Controls.Add(lblConfirmPassword);
            pnlCard.Controls.Add(txtNewPassword);
            pnlCard.Controls.Add(lblNewPassword);
            pnlCard.Controls.Add(txtPhone);
            pnlCard.Controls.Add(lblPhone);
            pnlCard.Controls.Add(txtUserId);
            pnlCard.Controls.Add(lblUserId);
            pnlCard.Controls.Add(lblInstruction);
            pnlCard.Location = new Point(60, 130);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new Size(480, 560);
            pnlCard.TabIndex = 1;
            // 
            // lblLockout
            // 
            lblLockout.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLockout.ForeColor = Color.FromArgb(220, 38, 38);
            lblLockout.Location = new Point(44, 512);
            lblLockout.Name = "lblLockout";
            lblLockout.Size = new Size(392, 23);
            lblLockout.TabIndex = 11;
            lblLockout.Text = "Too many failed tries. Wait 30 seconds.";
            lblLockout.TextAlign = ContentAlignment.MiddleCenter;
            lblLockout.Visible = false;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(241, 245, 249);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnCancel.FlatAppearance.MouseOverBackColor = Color.FromArgb(226, 232, 240);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancel.ForeColor = Color.FromArgb(51, 65, 85);
            btnCancel.Location = new Point(44, 468);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(392, 38);
            btnCancel.TabIndex = 10;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnReset
            // 
            btnReset.BackColor = Color.FromArgb(37, 99, 235);
            btnReset.Cursor = Cursors.Hand;
            btnReset.FlatAppearance.BorderSize = 0;
            btnReset.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 64, 175);
            btnReset.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            btnReset.FlatStyle = FlatStyle.Flat;
            btnReset.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReset.ForeColor = Color.White;
            btnReset.Location = new Point(44, 414);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(392, 44);
            btnReset.TabIndex = 9;
            btnReset.Text = "Reset Password";
            btnReset.UseVisualStyleBackColor = false;
            btnReset.Click += btnReset_Click;
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.Cursor = Cursors.Hand;
            chkShowPassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkShowPassword.ForeColor = Color.FromArgb(51, 65, 85);
            chkShowPassword.Location = new Point(44, 376);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(169, 29);
            chkShowPassword.TabIndex = 8;
            chkShowPassword.Text = "Show password";
            chkShowPassword.UseVisualStyleBackColor = true;
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.BackColor = Color.FromArgb(248, 250, 252);
            txtConfirmPassword.BorderStyle = BorderStyle.FixedSingle;
            txtConfirmPassword.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtConfirmPassword.ForeColor = Color.FromArgb(15, 23, 42);
            txtConfirmPassword.Location = new Point(44, 328);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.PlaceholderText = "Enter the new password again";
            txtConfirmPassword.Size = new Size(392, 37);
            txtConfirmPassword.TabIndex = 7;
            txtConfirmPassword.UseSystemPasswordChar = true;
            // 
            // lblConfirmPassword
            // 
            lblConfirmPassword.AutoSize = true;
            lblConfirmPassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblConfirmPassword.ForeColor = Color.FromArgb(51, 65, 85);
            lblConfirmPassword.Location = new Point(44, 300);
            lblConfirmPassword.Name = "lblConfirmPassword";
            lblConfirmPassword.Size = new Size(220, 25);
            lblConfirmPassword.TabIndex = 6;
            lblConfirmPassword.Text = "Confirm New Password";
            // 
            // txtNewPassword
            // 
            txtNewPassword.BackColor = Color.FromArgb(248, 250, 252);
            txtNewPassword.BorderStyle = BorderStyle.FixedSingle;
            txtNewPassword.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNewPassword.ForeColor = Color.FromArgb(15, 23, 42);
            txtNewPassword.Location = new Point(44, 248);
            txtNewPassword.Name = "txtNewPassword";
            txtNewPassword.PlaceholderText = "At least 6 characters";
            txtNewPassword.Size = new Size(392, 37);
            txtNewPassword.TabIndex = 5;
            txtNewPassword.UseSystemPasswordChar = true;
            // 
            // lblNewPassword
            // 
            lblNewPassword.AutoSize = true;
            lblNewPassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNewPassword.ForeColor = Color.FromArgb(51, 65, 85);
            lblNewPassword.Location = new Point(44, 220);
            lblNewPassword.Name = "lblNewPassword";
            lblNewPassword.Size = new Size(142, 25);
            lblNewPassword.TabIndex = 4;
            lblNewPassword.Text = "New Password";
            // 
            // txtPhone
            // 
            txtPhone.BackColor = Color.FromArgb(248, 250, 252);
            txtPhone.BorderStyle = BorderStyle.FixedSingle;
            txtPhone.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPhone.ForeColor = Color.FromArgb(15, 23, 42);
            txtPhone.Location = new Point(44, 168);
            txtPhone.MaxLength = 20;
            txtPhone.Name = "txtPhone";
            txtPhone.PlaceholderText = "Phone number on your account";
            txtPhone.Size = new Size(392, 37);
            txtPhone.TabIndex = 3;
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPhone.ForeColor = Color.FromArgb(51, 65, 85);
            lblPhone.Location = new Point(44, 140);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(168, 25);
            lblPhone.TabIndex = 2;
            lblPhone.Text = "Registered Phone";
            // 
            // txtUserId
            // 
            txtUserId.BackColor = Color.FromArgb(248, 250, 252);
            txtUserId.BorderStyle = BorderStyle.FixedSingle;
            txtUserId.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUserId.ForeColor = Color.FromArgb(15, 23, 42);
            txtUserId.Location = new Point(44, 88);
            txtUserId.MaxLength = 10;
            txtUserId.Name = "txtUserId";
            txtUserId.PlaceholderText = "Enter your numeric User ID";
            txtUserId.Size = new Size(392, 37);
            txtUserId.TabIndex = 1;
            // 
            // lblUserId
            // 
            lblUserId.AutoSize = true;
            lblUserId.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUserId.ForeColor = Color.FromArgb(51, 65, 85);
            lblUserId.Location = new Point(44, 60);
            lblUserId.Name = "lblUserId";
            lblUserId.Size = new Size(77, 25);
            lblUserId.TabIndex = 0;
            lblUserId.Text = "User ID";
            // 
            // lblInstruction
            // 
            lblInstruction.AutoSize = true;
            lblInstruction.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblInstruction.ForeColor = Color.FromArgb(37, 99, 235);
            lblInstruction.Location = new Point(44, 20);
            lblInstruction.Name = "lblInstruction";
            lblInstruction.Size = new Size(372, 25);
            lblInstruction.TabIndex = 0;
            lblInstruction.Text = "Enter your User ID and registered phone";
            // 
            // timerLockout
            // 
            timerLockout.Interval = 250;
            timerLockout.Tick += timerLockout_Tick;
            // 
            // ForgotPasswordForm
            // 
            AcceptButton = btnReset;
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            CancelButton = btnCancel;
            ClientSize = new Size(600, 720);
            Controls.Add(pnlCard);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ForgotPasswordForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Forgot Password - Bus Ticketing System";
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
        private System.Windows.Forms.Label lblInstruction;
        private System.Windows.Forms.Label lblUserId;
        private System.Windows.Forms.TextBox txtUserId;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblNewPassword;
        private System.Windows.Forms.TextBox txtNewPassword;
        private System.Windows.Forms.Label lblConfirmPassword;
        private System.Windows.Forms.TextBox txtConfirmPassword;
        private System.Windows.Forms.CheckBox chkShowPassword;
        private System.Windows.Forms.Label lblLockout;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Timer timerLockout;
    }
}
