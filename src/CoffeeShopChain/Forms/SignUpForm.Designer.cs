namespace CoffeeShopChain.Forms
{
    partial class SignUpForm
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
            this.accountCard = new System.Windows.Forms.Panel();
            this.lblAccountHeader = new System.Windows.Forms.Label();
            this.lblRole = new System.Windows.Forms.Label();
            this.cmbRole = new System.Windows.Forms.ComboBox();
            this.lblFullName = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblConfirmPassword = new System.Windows.Forms.Label();
            this.txtConfirmPassword = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblAddress = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.pnlShopDetails = new System.Windows.Forms.Panel();
            this.lblShopHeader = new System.Windows.Forms.Label();
            this.lblShopName = new System.Windows.Forms.Label();
            this.txtShopName = new System.Windows.Forms.TextBox();
            this.lblLocation = new System.Windows.Forms.Label();
            this.txtLocation = new System.Windows.Forms.TextBox();
            this.lblShopAddress = new System.Windows.Forms.Label();
            this.txtShopAddress = new System.Windows.Forms.TextBox();
            this.lblShopPhone = new System.Windows.Forms.Label();
            this.txtShopPhone = new System.Windows.Forms.TextBox();
            this.lblPendingNotice = new System.Windows.Forms.Label();
            this.lblError = new System.Windows.Forms.Label();
            this.btnRegister = new System.Windows.Forms.Button();
            this.btnBackToLogin = new System.Windows.Forms.Button();
            this.headerPanel.SuspendLayout();
            this.accountCard.SuspendLayout();
            this.pnlShopDetails.SuspendLayout();
            this.SuspendLayout();

            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.headerPanel.Controls.Add(this.lblHeaderTitle);
            this.headerPanel.Controls.Add(this.lblHeaderSubtitle);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Padding = new System.Windows.Forms.Padding(24, 14, 24, 14);
            this.headerPanel.Size = new System.Drawing.Size(540, 82);
            this.headerPanel.TabIndex = 0;

            this.lblHeaderTitle.AutoSize = true;
            this.lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblHeaderTitle.Location = new System.Drawing.Point(24, 14);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.Size = new System.Drawing.Size(201, 30);
            this.lblHeaderTitle.TabIndex = 0;
            this.lblHeaderTitle.Text = "Create an Account";

            this.lblHeaderSubtitle.AutoSize = true;
            this.lblHeaderSubtitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.lblHeaderSubtitle.ForeColor = System.Drawing.Color.FromArgb(248, 243, 238);
            this.lblHeaderSubtitle.Location = new System.Drawing.Point(26, 48);
            this.lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            this.lblHeaderSubtitle.Size = new System.Drawing.Size(377, 19);
            this.lblHeaderSubtitle.TabIndex = 1;
            this.lblHeaderSubtitle.Text = "Register as a Customer or apply as a Branch Shop Owner";

            this.accountCard.BackColor = System.Drawing.Color.White;
            this.accountCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.accountCard.Controls.Add(this.lblAccountHeader);
            this.accountCard.Controls.Add(this.lblRole);
            this.accountCard.Controls.Add(this.cmbRole);
            this.accountCard.Controls.Add(this.lblFullName);
            this.accountCard.Controls.Add(this.txtFullName);
            this.accountCard.Controls.Add(this.lblEmail);
            this.accountCard.Controls.Add(this.txtEmail);
            this.accountCard.Controls.Add(this.lblPassword);
            this.accountCard.Controls.Add(this.txtPassword);
            this.accountCard.Controls.Add(this.lblConfirmPassword);
            this.accountCard.Controls.Add(this.txtConfirmPassword);
            this.accountCard.Controls.Add(this.lblPhone);
            this.accountCard.Controls.Add(this.txtPhone);
            this.accountCard.Controls.Add(this.lblAddress);
            this.accountCard.Controls.Add(this.txtAddress);
            this.accountCard.Location = new System.Drawing.Point(30, 100);
            this.accountCard.Name = "accountCard";
            this.accountCard.Size = new System.Drawing.Size(480, 415);
            this.accountCard.TabIndex = 1;

            this.lblAccountHeader.AutoSize = true;
            this.lblAccountHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblAccountHeader.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.lblAccountHeader.Location = new System.Drawing.Point(22, 14);
            this.lblAccountHeader.Name = "lblAccountHeader";
            this.lblAccountHeader.Size = new System.Drawing.Size(201, 21);
            this.lblAccountHeader.TabIndex = 0;
            this.lblAccountHeader.Text = "Personal & Login Details";

            this.lblRole.AutoSize = true;
            this.lblRole.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblRole.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.lblRole.Location = new System.Drawing.Point(22, 48);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(124, 19);
            this.lblRole.TabIndex = 1;
            this.lblRole.Text = "Register As (Role)";

            this.cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRole.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.cmbRole.Items.AddRange(new object[] { "Customer", "Shop Owner" });
            this.cmbRole.Location = new System.Drawing.Point(22, 70);
            this.cmbRole.Name = "cmbRole";
            this.cmbRole.Size = new System.Drawing.Size(434, 27);
            this.cmbRole.TabIndex = 2;
            this.cmbRole.SelectedIndexChanged += new System.EventHandler(this.CmbRole_SelectedIndexChanged);

            this.lblFullName.AutoSize = true;
            this.lblFullName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblFullName.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.lblFullName.Location = new System.Drawing.Point(22, 106);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new System.Drawing.Size(74, 19);
            this.lblFullName.TabIndex = 3;
            this.lblFullName.Text = "Full Name";

            this.txtFullName.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.txtFullName.Location = new System.Drawing.Point(22, 128);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Size = new System.Drawing.Size(434, 26);
            this.txtFullName.TabIndex = 4;

            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.lblEmail.Location = new System.Drawing.Point(22, 162);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(99, 19);
            this.lblEmail.TabIndex = 5;
            this.lblEmail.Text = "Email Address";

            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.txtEmail.Location = new System.Drawing.Point(22, 184);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(434, 26);
            this.txtEmail.TabIndex = 6;

            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.lblPassword.Location = new System.Drawing.Point(22, 218);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(162, 19);
            this.lblPassword.TabIndex = 7;
            this.lblPassword.Text = "Password (min 6 chars)";

            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.txtPassword.Location = new System.Drawing.Point(22, 240);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(204, 26);
            this.txtPassword.TabIndex = 8;
            this.txtPassword.UseSystemPasswordChar = true;

            this.lblConfirmPassword.AutoSize = true;
            this.lblConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblConfirmPassword.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.lblConfirmPassword.Location = new System.Drawing.Point(252, 218);
            this.lblConfirmPassword.Name = "lblConfirmPassword";
            this.lblConfirmPassword.Size = new System.Drawing.Size(126, 19);
            this.lblConfirmPassword.TabIndex = 9;
            this.lblConfirmPassword.Text = "Confirm Password";

            this.txtConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.txtConfirmPassword.Location = new System.Drawing.Point(252, 240);
            this.txtConfirmPassword.Name = "txtConfirmPassword";
            this.txtConfirmPassword.Size = new System.Drawing.Size(204, 26);
            this.txtConfirmPassword.TabIndex = 10;
            this.txtConfirmPassword.UseSystemPasswordChar = true;

            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.lblPhone.Location = new System.Drawing.Point(22, 276);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(107, 19);
            this.lblPhone.TabIndex = 11;
            this.lblPhone.Text = "Phone Number";

            this.txtPhone.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.txtPhone.Location = new System.Drawing.Point(22, 298);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(434, 26);
            this.txtPhone.TabIndex = 12;

            this.lblAddress.AutoSize = true;
            this.lblAddress.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblAddress.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.lblAddress.Location = new System.Drawing.Point(22, 334);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(60, 19);
            this.lblAddress.TabIndex = 13;
            this.lblAddress.Text = "Address";

            this.txtAddress.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.txtAddress.Location = new System.Drawing.Point(22, 356);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(434, 26);
            this.txtAddress.TabIndex = 14;

            this.pnlShopDetails.BackColor = System.Drawing.Color.White;
            this.pnlShopDetails.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlShopDetails.Controls.Add(this.lblShopHeader);
            this.pnlShopDetails.Controls.Add(this.lblShopName);
            this.pnlShopDetails.Controls.Add(this.txtShopName);
            this.pnlShopDetails.Controls.Add(this.lblLocation);
            this.pnlShopDetails.Controls.Add(this.txtLocation);
            this.pnlShopDetails.Controls.Add(this.lblShopAddress);
            this.pnlShopDetails.Controls.Add(this.txtShopAddress);
            this.pnlShopDetails.Controls.Add(this.lblShopPhone);
            this.pnlShopDetails.Controls.Add(this.txtShopPhone);
            this.pnlShopDetails.Controls.Add(this.lblPendingNotice);
            this.pnlShopDetails.Location = new System.Drawing.Point(530, 100);
            this.pnlShopDetails.Name = "pnlShopDetails";
            this.pnlShopDetails.Size = new System.Drawing.Size(420, 415);
            this.pnlShopDetails.TabIndex = 2;
            this.pnlShopDetails.Visible = false;

            this.lblShopHeader.AutoSize = true;
            this.lblShopHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblShopHeader.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.lblShopHeader.Location = new System.Drawing.Point(22, 14);
            this.lblShopHeader.Name = "lblShopHeader";
            this.lblShopHeader.Size = new System.Drawing.Size(226, 21);
            this.lblShopHeader.TabIndex = 0;
            this.lblShopHeader.Text = "Coffee Shop Branch Details";

            this.lblShopName.AutoSize = true;
            this.lblShopName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblShopName.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.lblShopName.Location = new System.Drawing.Point(22, 48);
            this.lblShopName.Name = "lblShopName";
            this.lblShopName.Size = new System.Drawing.Size(143, 19);
            this.lblShopName.TabIndex = 1;
            this.lblShopName.Text = "Shop / Branch Name";

            this.txtShopName.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.txtShopName.Location = new System.Drawing.Point(22, 70);
            this.txtShopName.Name = "txtShopName";
            this.txtShopName.PlaceholderText = "e.g. Bean & Brew - Mirpur Branch";
            this.txtShopName.Size = new System.Drawing.Size(374, 26);
            this.txtShopName.TabIndex = 2;

            this.lblLocation.AutoSize = true;
            this.lblLocation.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblLocation.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.lblLocation.Location = new System.Drawing.Point(22, 106);
            this.lblLocation.Name = "lblLocation";
            this.lblLocation.Size = new System.Drawing.Size(193, 19);
            this.lblLocation.TabIndex = 3;
            this.lblLocation.Text = "Branch Location (Area/City)";

            this.txtLocation.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.txtLocation.Location = new System.Drawing.Point(22, 128);
            this.txtLocation.Name = "txtLocation";
            this.txtLocation.PlaceholderText = "e.g. Mirpur, Dhaka";
            this.txtLocation.Size = new System.Drawing.Size(374, 26);
            this.txtLocation.TabIndex = 4;

            this.lblShopAddress.AutoSize = true;
            this.lblShopAddress.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblShopAddress.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.lblShopAddress.Location = new System.Drawing.Point(22, 162);
            this.lblShopAddress.Name = "lblShopAddress";
            this.lblShopAddress.Size = new System.Drawing.Size(128, 19);
            this.lblShopAddress.TabIndex = 5;
            this.lblShopAddress.Text = "Full Shop Address";

            this.txtShopAddress.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.txtShopAddress.Location = new System.Drawing.Point(22, 184);
            this.txtShopAddress.Name = "txtShopAddress";
            this.txtShopAddress.Size = new System.Drawing.Size(374, 26);
            this.txtShopAddress.TabIndex = 6;

            this.lblShopPhone.AutoSize = true;
            this.lblShopPhone.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblShopPhone.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.lblShopPhone.Location = new System.Drawing.Point(22, 218);
            this.lblShopPhone.Name = "lblShopPhone";
            this.lblShopPhone.Size = new System.Drawing.Size(142, 19);
            this.lblShopPhone.TabIndex = 7;
            this.lblShopPhone.Text = "Shop Contact Phone";

            this.txtShopPhone.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.txtShopPhone.Location = new System.Drawing.Point(22, 240);
            this.txtShopPhone.Name = "txtShopPhone";
            this.txtShopPhone.Size = new System.Drawing.Size(374, 26);
            this.txtShopPhone.TabIndex = 8;

            this.lblPendingNotice.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.lblPendingNotice.ForeColor = System.Drawing.Color.FromArgb(111, 91, 83);
            this.lblPendingNotice.Location = new System.Drawing.Point(22, 295);
            this.lblPendingNotice.Name = "lblPendingNotice";
            this.lblPendingNotice.Size = new System.Drawing.Size(374, 80);
            this.lblPendingNotice.TabIndex = 9;
            this.lblPendingNotice.Text = "Shop Owner registrations are created with 'Pending' status. You will be able to log in once the Super Admin approves your branch.";

            this.lblError.BackColor = System.Drawing.Color.Transparent;
            this.lblError.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.lblError.Location = new System.Drawing.Point(30, 524);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(480, 38);
            this.lblError.TabIndex = 3;
            this.lblError.Visible = false;

            this.btnRegister.BackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnRegister.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegister.FlatAppearance.BorderSize = 0;
            this.btnRegister.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegister.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnRegister.ForeColor = System.Drawing.Color.White;
            this.btnRegister.Location = new System.Drawing.Point(30, 572);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(232, 40);
            this.btnRegister.TabIndex = 4;
            this.btnRegister.Text = "Sign Up";
            this.btnRegister.UseVisualStyleBackColor = false;
            this.btnRegister.Click += new System.EventHandler(this.BtnRegister_Click);

            this.btnBackToLogin.BackColor = System.Drawing.Color.White;
            this.btnBackToLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBackToLogin.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnBackToLogin.FlatAppearance.BorderSize = 1;
            this.btnBackToLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBackToLogin.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnBackToLogin.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnBackToLogin.Location = new System.Drawing.Point(278, 572);
            this.btnBackToLogin.Name = "btnBackToLogin";
            this.btnBackToLogin.Size = new System.Drawing.Size(232, 40);
            this.btnBackToLogin.TabIndex = 5;
            this.btnBackToLogin.Text = "Back to Login";
            this.btnBackToLogin.UseVisualStyleBackColor = false;
            this.btnBackToLogin.Click += new System.EventHandler(this.BtnBackToLogin_Click);

            this.BackColor = System.Drawing.Color.FromArgb(248, 243, 238);
            this.ClientSize = new System.Drawing.Size(540, 640);
            this.Controls.Add(this.accountCard);
            this.Controls.Add(this.pnlShopDetails);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.btnRegister);
            this.Controls.Add(this.btnBackToLogin);
            this.Controls.Add(this.headerPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "SignUpForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Coffee Shop Chain Management System - Sign Up";
            this.Load += new System.EventHandler(this.SignUpForm_Load);
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.accountCard.ResumeLayout(false);
            this.accountCard.PerformLayout();
            this.pnlShopDetails.ResumeLayout(false);
            this.pnlShopDetails.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblHeaderSubtitle;
        private System.Windows.Forms.Panel accountCard;
        private System.Windows.Forms.Label lblAccountHeader;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.ComboBox cmbRole;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblConfirmPassword;
        private System.Windows.Forms.TextBox txtConfirmPassword;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Panel pnlShopDetails;
        private System.Windows.Forms.Label lblShopHeader;
        private System.Windows.Forms.Label lblShopName;
        private System.Windows.Forms.TextBox txtShopName;
        private System.Windows.Forms.Label lblLocation;
        private System.Windows.Forms.TextBox txtLocation;
        private System.Windows.Forms.Label lblShopAddress;
        private System.Windows.Forms.TextBox txtShopAddress;
        private System.Windows.Forms.Label lblShopPhone;
        private System.Windows.Forms.TextBox txtShopPhone;
        private System.Windows.Forms.Label lblPendingNotice;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Button btnBackToLogin;
    }
}
