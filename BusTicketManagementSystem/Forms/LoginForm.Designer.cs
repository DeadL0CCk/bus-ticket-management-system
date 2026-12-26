namespace BusTicketingSystem.Forms
{
    partial class LoginForm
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
            lnkRegister = new LinkLabel();
            lnkForgotPassword = new LinkLabel();
            chkShowPassword = new CheckBox();
            btnSignIn = new Button();
            txtPassword = new TextBox();
            lblPassword = new Label();
            txtUserId = new TextBox();
            lblUserId = new Label();
            lblCardHeader = new Label();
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
            pnlHeader.Size = new Size(1140, 115);
            pnlHeader.TabIndex = 0;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitle.ForeColor = Color.FromArgb(148, 163, 184);
            lblSubtitle.Location = new Point(36, 82);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(342, 25);
            lblSubtitle.TabIndex = 2;
            lblSubtitle.Text = "Sign in with your User ID and password";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(33, 38);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(264, 48);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Welcome Back";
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
            pnlCard.Controls.Add(lnkRegister);
            pnlCard.Controls.Add(lnkForgotPassword);
            pnlCard.Controls.Add(chkShowPassword);
            pnlCard.Controls.Add(btnSignIn);
            pnlCard.Controls.Add(txtPassword);
            pnlCard.Controls.Add(lblPassword);
            pnlCard.Controls.Add(txtUserId);
            pnlCard.Controls.Add(lblUserId);
            pnlCard.Controls.Add(lblCardHeader);
            pnlCard.Location = new Point(330, 235);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new Size(480, 448);
            pnlCard.TabIndex = 1;
            // 
            // lblLockout
            // 
            lblLockout.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLockout.ForeColor = Color.FromArgb(220, 38, 38);
            lblLockout.Location = new Point(44, 398);
            lblLockout.Name = "lblLockout";
            lblLockout.Size = new Size(392, 23);
            lblLockout.TabIndex = 8;
            lblLockout.Text = "Too many failed tries. Wait 30 seconds.";
            lblLockout.TextAlign = ContentAlignment.MiddleCenter;
            lblLockout.Visible = false;
            // 
            // lnkRegister
            // 
            lnkRegister.ActiveLinkColor = Color.FromArgb(29, 78, 216);
            lnkRegister.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lnkRegister.LinkBehavior = LinkBehavior.HoverUnderline;
            lnkRegister.LinkColor = Color.FromArgb(37, 99, 235);
            lnkRegister.Location = new Point(44, 366);
            lnkRegister.Name = "lnkRegister";
            lnkRegister.Size = new Size(392, 26);
            lnkRegister.TabIndex = 7;
            lnkRegister.TabStop = true;
            lnkRegister.Text = "New Passenger? Sign Up";
            lnkRegister.TextAlign = ContentAlignment.MiddleCenter;
            lnkRegister.VisitedLinkColor = Color.FromArgb(37, 99, 235);
            lnkRegister.LinkClicked += lnkRegister_LinkClicked;
            // 
            // lnkForgotPassword
            // 
            lnkForgotPassword.ActiveLinkColor = Color.FromArgb(29, 78, 216);
            lnkForgotPassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lnkForgotPassword.LinkBehavior = LinkBehavior.HoverUnderline;
            lnkForgotPassword.LinkColor = Color.FromArgb(37, 99, 235);
            lnkForgotPassword.Location = new Point(44, 330);
            lnkForgotPassword.Name = "lnkForgotPassword";
            lnkForgotPassword.Size = new Size(392, 26);
            lnkForgotPassword.TabIndex = 6;
            lnkForgotPassword.TabStop = true;
            lnkForgotPassword.Text = "Forgot Password?";
            lnkForgotPassword.TextAlign = ContentAlignment.MiddleCenter;
            lnkForgotPassword.VisitedLinkColor = Color.FromArgb(37, 99, 235);
            lnkForgotPassword.LinkClicked += lnkForgotPassword_LinkClicked;
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.Cursor = Cursors.Hand;
            chkShowPassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkShowPassword.ForeColor = Color.FromArgb(51, 65, 85);
            chkShowPassword.Location = new Point(44, 234);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(169, 29);
            chkShowPassword.TabIndex = 4;
            chkShowPassword.Text = "Show password";
            chkShowPassword.UseVisualStyleBackColor = true;
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
            // 
            // btnSignIn
            // 
            btnSignIn.BackColor = Color.FromArgb(37, 99, 235);
            btnSignIn.Cursor = Cursors.Hand;
            btnSignIn.FlatAppearance.BorderSize = 0;
            btnSignIn.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 64, 175);
            btnSignIn.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            btnSignIn.FlatStyle = FlatStyle.Flat;
            btnSignIn.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSignIn.ForeColor = Color.White;
            btnSignIn.Location = new Point(44, 272);
            btnSignIn.Name = "btnSignIn";
            btnSignIn.Size = new Size(392, 46);
            btnSignIn.TabIndex = 5;
            btnSignIn.Text = "Sign In";
            btnSignIn.UseVisualStyleBackColor = false;
            btnSignIn.Click += btnSignIn_Click;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.FromArgb(248, 250, 252);
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPassword.ForeColor = Color.FromArgb(15, 23, 42);
            txtPassword.Location = new Point(44, 186);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Enter your password";
            txtPassword.Size = new Size(392, 37);
            txtPassword.TabIndex = 3;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPassword.ForeColor = Color.FromArgb(51, 65, 85);
            lblPassword.Location = new Point(44, 158);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(97, 25);
            lblPassword.TabIndex = 2;
            lblPassword.Text = "Password";
            // 
            // txtUserId
            // 
            txtUserId.BackColor = Color.FromArgb(248, 250, 252);
            txtUserId.BorderStyle = BorderStyle.FixedSingle;
            txtUserId.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUserId.ForeColor = Color.FromArgb(15, 23, 42);
            txtUserId.Location = new Point(44, 102);
            txtUserId.MaxLength = 10;
            txtUserId.Name = "txtUserId";
            txtUserId.PlaceholderText = "Enter numeric User ID (e.g. 1001)";
            txtUserId.Size = new Size(392, 37);
            txtUserId.TabIndex = 1;
            // 
            // lblUserId
            // 
            lblUserId.AutoSize = true;
            lblUserId.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUserId.ForeColor = Color.FromArgb(51, 65, 85);
            lblUserId.Location = new Point(44, 74);
            lblUserId.Name = "lblUserId";
            lblUserId.Size = new Size(77, 25);
            lblUserId.TabIndex = 0;
            lblUserId.Text = "User ID";
            // 
            // lblCardHeader
            // 
            lblCardHeader.AutoSize = true;
            lblCardHeader.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCardHeader.ForeColor = Color.FromArgb(15, 23, 42);
            lblCardHeader.Location = new Point(44, 28);
            lblCardHeader.Name = "lblCardHeader";
            lblCardHeader.Size = new Size(196, 32);
            lblCardHeader.TabIndex = 0;
            lblCardHeader.Text = "Account Sign In";
            // 
            // timerLockout
            // 
            timerLockout.Interval = 250;
            timerLockout.Tick += timerLockout_Tick;
            // 
            // LoginForm
            // 
            AcceptButton = btnSignIn;
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1140, 755);
            Controls.Add(pnlCard);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimumSize = new Size(1140, 755);
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bus Ticketing System - Sign In";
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
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnSignIn;
        private System.Windows.Forms.LinkLabel lnkRegister;
        private System.Windows.Forms.LinkLabel lnkForgotPassword;
        private System.Windows.Forms.CheckBox chkShowPassword;
        private System.Windows.Forms.Label lblLockout;
        private System.Windows.Forms.Timer timerLockout;
    }
}
