namespace CoffeeShopChain.Forms
{
    partial class CustomerProfileForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.headerPanel = new System.Windows.Forms.Panel();
            this.lblHeaderTitle = new System.Windows.Forms.Label();
            this.lblHeaderSubtitle = new System.Windows.Forms.Label();
            this.btnHeaderBack = new System.Windows.Forms.Button();
            this.profileCard = new System.Windows.Forms.Panel();
            this.lblProfileHeader = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmailReadOnly = new System.Windows.Forms.TextBox();
            this.lblFullName = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblAddress = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.lblProfileError = new System.Windows.Forms.Label();
            this.btnSaveProfile = new System.Windows.Forms.Button();
            this.passwordCard = new System.Windows.Forms.Panel();
            this.lblPasswordHeader = new System.Windows.Forms.Label();
            this.lblCurrentPwd = new System.Windows.Forms.Label();
            this.txtCurrentPassword = new System.Windows.Forms.TextBox();
            this.lblNewPwd = new System.Windows.Forms.Label();
            this.txtNewPassword = new System.Windows.Forms.TextBox();
            this.lblConfirmPwd = new System.Windows.Forms.Label();
            this.txtConfirmPassword = new System.Windows.Forms.TextBox();
            this.lblPasswordError = new System.Windows.Forms.Label();
            this.btnChangePassword = new System.Windows.Forms.Button();
            this.btnBottomBack = new System.Windows.Forms.Button();
            this.headerPanel.SuspendLayout();
            this.profileCard.SuspendLayout();
            this.passwordCard.SuspendLayout();
            this.SuspendLayout();

            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.headerPanel.Controls.Add(this.lblHeaderTitle);
            this.headerPanel.Controls.Add(this.lblHeaderSubtitle);
            this.headerPanel.Controls.Add(this.btnHeaderBack);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Padding = new System.Windows.Forms.Padding(24, 14, 24, 14);
            this.headerPanel.Size = new System.Drawing.Size(880, 86);
            this.headerPanel.TabIndex = 0;

            this.lblHeaderTitle.AutoSize = true;
            this.lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblHeaderTitle.Location = new System.Drawing.Point(24, 14);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.Size = new System.Drawing.Size(339, 30);
            this.lblHeaderTitle.TabIndex = 0;
            this.lblHeaderTitle.Text = "My Profile & Account Security";

            this.lblHeaderSubtitle.AutoSize = true;
            this.lblHeaderSubtitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.lblHeaderSubtitle.ForeColor = System.Drawing.Color.FromArgb(248, 243, 238);
            this.lblHeaderSubtitle.Location = new System.Drawing.Point(26, 48);
            this.lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            this.lblHeaderSubtitle.Size = new System.Drawing.Size(427, 19);
            this.lblHeaderSubtitle.TabIndex = 1;
            this.lblHeaderSubtitle.Text = "Update your contact details or change your account password";

            this.btnHeaderBack.BackColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.btnHeaderBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHeaderBack.FlatAppearance.BorderSize = 0;
            this.btnHeaderBack.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnHeaderBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHeaderBack.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnHeaderBack.ForeColor = System.Drawing.Color.White;
            this.btnHeaderBack.Location = new System.Drawing.Point(735, 24);
            this.btnHeaderBack.Name = "btnHeaderBack";
            this.btnHeaderBack.Size = new System.Drawing.Size(115, 38);
            this.btnHeaderBack.TabIndex = 2;
            this.btnHeaderBack.Text = "Back";
            this.btnHeaderBack.UseVisualStyleBackColor = false;
            this.btnHeaderBack.Click += new System.EventHandler(this.BtnBack_Click);

            this.profileCard.BackColor = System.Drawing.Color.White;
            this.profileCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.profileCard.Controls.Add(this.lblProfileHeader);
            this.profileCard.Controls.Add(this.lblEmail);
            this.profileCard.Controls.Add(this.txtEmailReadOnly);
            this.profileCard.Controls.Add(this.lblFullName);
            this.profileCard.Controls.Add(this.txtFullName);
            this.profileCard.Controls.Add(this.lblPhone);
            this.profileCard.Controls.Add(this.txtPhone);
            this.profileCard.Controls.Add(this.lblAddress);
            this.profileCard.Controls.Add(this.txtAddress);
            this.profileCard.Controls.Add(this.lblProfileError);
            this.profileCard.Controls.Add(this.btnSaveProfile);
            this.profileCard.Location = new System.Drawing.Point(28, 106);
            this.profileCard.Name = "profileCard";
            this.profileCard.Size = new System.Drawing.Size(400, 426);
            this.profileCard.TabIndex = 1;

            this.lblProfileHeader.AutoSize = true;
            this.lblProfileHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblProfileHeader.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.lblProfileHeader.Location = new System.Drawing.Point(22, 16);
            this.lblProfileHeader.Name = "lblProfileHeader";
            this.lblProfileHeader.Size = new System.Drawing.Size(193, 21);
            this.lblProfileHeader.TabIndex = 0;
            this.lblProfileHeader.Text = "1. Personal Information";

            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.lblEmail.Location = new System.Drawing.Point(22, 54);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(185, 19);
            this.lblEmail.TabIndex = 1;
            this.lblEmail.Text = "Email Address (Read-Only)";

            this.txtEmailReadOnly.BackColor = System.Drawing.Color.FromArgb(248, 243, 238);
            this.txtEmailReadOnly.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.txtEmailReadOnly.Location = new System.Drawing.Point(22, 76);
            this.txtEmailReadOnly.Name = "txtEmailReadOnly";
            this.txtEmailReadOnly.ReadOnly = true;
            this.txtEmailReadOnly.Size = new System.Drawing.Size(354, 26);
            this.txtEmailReadOnly.TabIndex = 2;

            this.lblFullName.AutoSize = true;
            this.lblFullName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblFullName.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.lblFullName.Location = new System.Drawing.Point(22, 114);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new System.Drawing.Size(74, 19);
            this.lblFullName.TabIndex = 3;
            this.lblFullName.Text = "Full Name";

            this.txtFullName.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.txtFullName.Location = new System.Drawing.Point(22, 136);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Size = new System.Drawing.Size(354, 26);
            this.txtFullName.TabIndex = 4;

            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.lblPhone.Location = new System.Drawing.Point(22, 174);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(107, 19);
            this.lblPhone.TabIndex = 5;
            this.lblPhone.Text = "Phone Number";

            this.txtPhone.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.txtPhone.Location = new System.Drawing.Point(22, 196);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(354, 26);
            this.txtPhone.TabIndex = 6;

            this.lblAddress.AutoSize = true;
            this.lblAddress.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblAddress.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.lblAddress.Location = new System.Drawing.Point(22, 234);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(173, 19);
            this.lblAddress.TabIndex = 7;
            this.lblAddress.Text = "Delivery / Home Address";

            this.txtAddress.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.txtAddress.Location = new System.Drawing.Point(22, 256);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(354, 26);
            this.txtAddress.TabIndex = 8;

            this.lblProfileError.BackColor = System.Drawing.Color.Transparent;
            this.lblProfileError.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblProfileError.ForeColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.lblProfileError.Location = new System.Drawing.Point(22, 298);
            this.lblProfileError.Name = "lblProfileError";
            this.lblProfileError.Size = new System.Drawing.Size(354, 38);
            this.lblProfileError.TabIndex = 9;
            this.lblProfileError.Visible = false;

            this.btnSaveProfile.BackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnSaveProfile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveProfile.FlatAppearance.BorderSize = 0;
            this.btnSaveProfile.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.btnSaveProfile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveProfile.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnSaveProfile.ForeColor = System.Drawing.Color.White;
            this.btnSaveProfile.Location = new System.Drawing.Point(22, 354);
            this.btnSaveProfile.Name = "btnSaveProfile";
            this.btnSaveProfile.Size = new System.Drawing.Size(354, 42);
            this.btnSaveProfile.TabIndex = 10;
            this.btnSaveProfile.Text = "Save Profile Changes";
            this.btnSaveProfile.UseVisualStyleBackColor = false;
            this.btnSaveProfile.Click += new System.EventHandler(this.BtnSaveProfile_Click);

            this.passwordCard.BackColor = System.Drawing.Color.White;
            this.passwordCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.passwordCard.Controls.Add(this.lblPasswordHeader);
            this.passwordCard.Controls.Add(this.lblCurrentPwd);
            this.passwordCard.Controls.Add(this.txtCurrentPassword);
            this.passwordCard.Controls.Add(this.lblNewPwd);
            this.passwordCard.Controls.Add(this.txtNewPassword);
            this.passwordCard.Controls.Add(this.lblConfirmPwd);
            this.passwordCard.Controls.Add(this.txtConfirmPassword);
            this.passwordCard.Controls.Add(this.lblPasswordError);
            this.passwordCard.Controls.Add(this.btnChangePassword);
            this.passwordCard.Controls.Add(this.btnBottomBack);
            this.passwordCard.Location = new System.Drawing.Point(452, 106);
            this.passwordCard.Name = "passwordCard";
            this.passwordCard.Size = new System.Drawing.Size(400, 426);
            this.passwordCard.TabIndex = 2;

            this.lblPasswordHeader.AutoSize = true;
            this.lblPasswordHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblPasswordHeader.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.lblPasswordHeader.Location = new System.Drawing.Point(22, 16);
            this.lblPasswordHeader.Name = "lblPasswordHeader";
            this.lblPasswordHeader.Size = new System.Drawing.Size(160, 21);
            this.lblPasswordHeader.TabIndex = 0;
            this.lblPasswordHeader.Text = "2. Change Password";

            this.lblCurrentPwd.AutoSize = true;
            this.lblCurrentPwd.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCurrentPwd.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.lblCurrentPwd.Location = new System.Drawing.Point(22, 54);
            this.lblCurrentPwd.Name = "lblCurrentPwd";
            this.lblCurrentPwd.Size = new System.Drawing.Size(124, 19);
            this.lblCurrentPwd.TabIndex = 1;
            this.lblCurrentPwd.Text = "Current Password";

            this.txtCurrentPassword.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.txtCurrentPassword.Location = new System.Drawing.Point(22, 76);
            this.txtCurrentPassword.Name = "txtCurrentPassword";
            this.txtCurrentPassword.Size = new System.Drawing.Size(354, 26);
            this.txtCurrentPassword.TabIndex = 2;
            this.txtCurrentPassword.UseSystemPasswordChar = true;

            this.lblNewPwd.AutoSize = true;
            this.lblNewPwd.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblNewPwd.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.lblNewPwd.Location = new System.Drawing.Point(22, 114);
            this.lblNewPwd.Name = "lblNewPwd";
            this.lblNewPwd.Size = new System.Drawing.Size(222, 19);
            this.lblNewPwd.TabIndex = 3;
            this.lblNewPwd.Text = "New Password (min 6 characters)";

            this.txtNewPassword.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.txtNewPassword.Location = new System.Drawing.Point(22, 136);
            this.txtNewPassword.Name = "txtNewPassword";
            this.txtNewPassword.Size = new System.Drawing.Size(354, 26);
            this.txtNewPassword.TabIndex = 4;
            this.txtNewPassword.UseSystemPasswordChar = true;

            this.lblConfirmPwd.AutoSize = true;
            this.lblConfirmPwd.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblConfirmPwd.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.lblConfirmPwd.Location = new System.Drawing.Point(22, 174);
            this.lblConfirmPwd.Name = "lblConfirmPwd";
            this.lblConfirmPwd.Size = new System.Drawing.Size(160, 19);
            this.lblConfirmPwd.TabIndex = 5;
            this.lblConfirmPwd.Text = "Confirm New Password";

            this.txtConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.txtConfirmPassword.Location = new System.Drawing.Point(22, 196);
            this.txtConfirmPassword.Name = "txtConfirmPassword";
            this.txtConfirmPassword.Size = new System.Drawing.Size(354, 26);
            this.txtConfirmPassword.TabIndex = 6;
            this.txtConfirmPassword.UseSystemPasswordChar = true;

            this.lblPasswordError.BackColor = System.Drawing.Color.Transparent;
            this.lblPasswordError.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPasswordError.ForeColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.lblPasswordError.Location = new System.Drawing.Point(22, 248);
            this.lblPasswordError.Name = "lblPasswordError";
            this.lblPasswordError.Size = new System.Drawing.Size(354, 38);
            this.lblPasswordError.TabIndex = 7;
            this.lblPasswordError.Visible = false;

            this.btnChangePassword.BackColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.btnChangePassword.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnChangePassword.FlatAppearance.BorderSize = 0;
            this.btnChangePassword.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnChangePassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChangePassword.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnChangePassword.ForeColor = System.Drawing.Color.White;
            this.btnChangePassword.Location = new System.Drawing.Point(22, 304);
            this.btnChangePassword.Name = "btnChangePassword";
            this.btnChangePassword.Size = new System.Drawing.Size(354, 42);
            this.btnChangePassword.TabIndex = 8;
            this.btnChangePassword.Text = "Update Password";
            this.btnChangePassword.UseVisualStyleBackColor = false;
            this.btnChangePassword.Click += new System.EventHandler(this.BtnChangePassword_Click);

            this.btnBottomBack.BackColor = System.Drawing.Color.White;
            this.btnBottomBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBottomBack.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnBottomBack.FlatAppearance.BorderSize = 1;
            this.btnBottomBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBottomBack.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnBottomBack.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnBottomBack.Location = new System.Drawing.Point(22, 358);
            this.btnBottomBack.Name = "btnBottomBack";
            this.btnBottomBack.Size = new System.Drawing.Size(354, 38);
            this.btnBottomBack.TabIndex = 9;
            this.btnBottomBack.Text = "Back to Customer Dashboard";
            this.btnBottomBack.UseVisualStyleBackColor = false;
            this.btnBottomBack.Click += new System.EventHandler(this.BtnBack_Click);

            this.BackColor = System.Drawing.Color.FromArgb(248, 243, 238);
            this.ClientSize = new System.Drawing.Size(880, 560);
            this.Controls.Add(this.profileCard);
            this.Controls.Add(this.passwordCard);
            this.Controls.Add(this.headerPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "CustomerProfileForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "My Profile & Password Settings";
            this.Load += new System.EventHandler(this.CustomerProfileForm_Load);
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.profileCard.ResumeLayout(false);
            this.profileCard.PerformLayout();
            this.passwordCard.ResumeLayout(false);
            this.passwordCard.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblHeaderSubtitle;
        private System.Windows.Forms.Button btnHeaderBack;
        private System.Windows.Forms.Panel profileCard;
        private System.Windows.Forms.Label lblProfileHeader;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmailReadOnly;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Label lblProfileError;
        private System.Windows.Forms.Button btnSaveProfile;
        private System.Windows.Forms.Panel passwordCard;
        private System.Windows.Forms.Label lblPasswordHeader;
        private System.Windows.Forms.Label lblCurrentPwd;
        private System.Windows.Forms.TextBox txtCurrentPassword;
        private System.Windows.Forms.Label lblNewPwd;
        private System.Windows.Forms.TextBox txtNewPassword;
        private System.Windows.Forms.Label lblConfirmPwd;
        private System.Windows.Forms.TextBox txtConfirmPassword;
        private System.Windows.Forms.Label lblPasswordError;
        private System.Windows.Forms.Button btnChangePassword;
        private System.Windows.Forms.Button btnBottomBack;
    }
}
