namespace CoffeeShopChain.Forms
{
    partial class AdminProfileForm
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
            this.btnBack = new System.Windows.Forms.Button();
            this.shopCard = new System.Windows.Forms.Panel();
            this.lblShopHeader = new System.Windows.Forms.Label();
            this.lblShopName = new System.Windows.Forms.Label();
            this.txtShopName = new System.Windows.Forms.TextBox();
            this.lblLocation = new System.Windows.Forms.Label();
            this.txtLocation = new System.Windows.Forms.TextBox();
            this.lblShopAddress = new System.Windows.Forms.Label();
            this.txtShopAddress = new System.Windows.Forms.TextBox();
            this.lblShopPhone = new System.Windows.Forms.Label();
            this.txtShopPhone = new System.Windows.Forms.TextBox();
            this.lblShopError = new System.Windows.Forms.Label();
            this.btnSaveShop = new System.Windows.Forms.Button();
            this.ownerCard = new System.Windows.Forms.Panel();
            this.lblOwnerHeader = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmailReadOnly = new System.Windows.Forms.TextBox();
            this.lblOwnerFullName = new System.Windows.Forms.Label();
            this.txtOwnerFullName = new System.Windows.Forms.TextBox();
            this.lblOwnerPhone = new System.Windows.Forms.Label();
            this.txtOwnerPhone = new System.Windows.Forms.TextBox();
            this.lblOwnerAddress = new System.Windows.Forms.Label();
            this.txtOwnerAddress = new System.Windows.Forms.TextBox();
            this.lblUserError = new System.Windows.Forms.Label();
            this.btnSaveUser = new System.Windows.Forms.Button();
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
            this.shopCard.SuspendLayout();
            this.ownerCard.SuspendLayout();
            this.passwordCard.SuspendLayout();
            this.SuspendLayout();

            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.headerPanel.Controls.Add(this.lblHeaderTitle);
            this.headerPanel.Controls.Add(this.lblHeaderSubtitle);
            this.headerPanel.Controls.Add(this.btnBack);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Padding = new System.Windows.Forms.Padding(24, 14, 24, 14);
            this.headerPanel.Size = new System.Drawing.Size(1020, 86);
            this.headerPanel.TabIndex = 0;

            this.lblHeaderTitle.AutoSize = true;
            this.lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblHeaderTitle.Location = new System.Drawing.Point(24, 14);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.Size = new System.Drawing.Size(371, 30);
            this.lblHeaderTitle.TabIndex = 0;
            this.lblHeaderTitle.Text = "Branch Profile & Account Security";

            this.lblHeaderSubtitle.AutoSize = true;
            this.lblHeaderSubtitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.lblHeaderSubtitle.ForeColor = System.Drawing.Color.FromArgb(248, 243, 238);
            this.lblHeaderSubtitle.Location = new System.Drawing.Point(26, 48);
            this.lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            this.lblHeaderSubtitle.Size = new System.Drawing.Size(492, 19);
            this.lblHeaderSubtitle.TabIndex = 1;
            this.lblHeaderSubtitle.Text = "Branch: Assigned Branch - Update branch details, owner info, or password";

            this.btnBack.BackColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.btnBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.Location = new System.Drawing.Point(875, 24);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(115, 38);
            this.btnBack.TabIndex = 2;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.BtnBack_Click);

            this.shopCard.BackColor = System.Drawing.Color.White;
            this.shopCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.shopCard.Controls.Add(this.lblShopHeader);
            this.shopCard.Controls.Add(this.lblShopName);
            this.shopCard.Controls.Add(this.txtShopName);
            this.shopCard.Controls.Add(this.lblLocation);
            this.shopCard.Controls.Add(this.txtLocation);
            this.shopCard.Controls.Add(this.lblShopAddress);
            this.shopCard.Controls.Add(this.txtShopAddress);
            this.shopCard.Controls.Add(this.lblShopPhone);
            this.shopCard.Controls.Add(this.txtShopPhone);
            this.shopCard.Controls.Add(this.lblShopError);
            this.shopCard.Controls.Add(this.btnSaveShop);
            this.shopCard.Location = new System.Drawing.Point(24, 106);
            this.shopCard.Name = "shopCard";
            this.shopCard.Size = new System.Drawing.Size(315, 486);
            this.shopCard.TabIndex = 1;

            this.lblShopHeader.AutoSize = true;
            this.lblShopHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblShopHeader.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.lblShopHeader.Location = new System.Drawing.Point(18, 16);
            this.lblShopHeader.Name = "lblShopHeader";
            this.lblShopHeader.Size = new System.Drawing.Size(179, 21);
            this.lblShopHeader.TabIndex = 0;
            this.lblShopHeader.Text = "1. Shop Branch Profile";

            this.lblShopName.AutoSize = true;
            this.lblShopName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblShopName.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.lblShopName.Location = new System.Drawing.Point(18, 56);
            this.lblShopName.Name = "lblShopName";
            this.lblShopName.Size = new System.Drawing.Size(143, 19);
            this.lblShopName.TabIndex = 1;
            this.lblShopName.Text = "Shop / Branch Name";

            this.txtShopName.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.txtShopName.Location = new System.Drawing.Point(18, 78);
            this.txtShopName.Name = "txtShopName";
            this.txtShopName.Size = new System.Drawing.Size(276, 26);
            this.txtShopName.TabIndex = 2;

            this.lblLocation.AutoSize = true;
            this.lblLocation.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblLocation.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.lblLocation.Location = new System.Drawing.Point(18, 118);
            this.lblLocation.Name = "lblLocation";
            this.lblLocation.Size = new System.Drawing.Size(141, 19);
            this.lblLocation.TabIndex = 3;
            this.lblLocation.Text = "Location (Area/City)";

            this.txtLocation.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.txtLocation.Location = new System.Drawing.Point(18, 140);
            this.txtLocation.Name = "txtLocation";
            this.txtLocation.Size = new System.Drawing.Size(276, 26);
            this.txtLocation.TabIndex = 4;

            this.lblShopAddress.AutoSize = true;
            this.lblShopAddress.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblShopAddress.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.lblShopAddress.Location = new System.Drawing.Point(18, 180);
            this.lblShopAddress.Name = "lblShopAddress";
            this.lblShopAddress.Size = new System.Drawing.Size(111, 19);
            this.lblShopAddress.TabIndex = 5;
            this.lblShopAddress.Text = "Branch Address";

            this.txtShopAddress.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.txtShopAddress.Location = new System.Drawing.Point(18, 202);
            this.txtShopAddress.Name = "txtShopAddress";
            this.txtShopAddress.Size = new System.Drawing.Size(276, 26);
            this.txtShopAddress.TabIndex = 6;

            this.lblShopPhone.AutoSize = true;
            this.lblShopPhone.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblShopPhone.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.lblShopPhone.Location = new System.Drawing.Point(18, 242);
            this.lblShopPhone.Name = "lblShopPhone";
            this.lblShopPhone.Size = new System.Drawing.Size(98, 19);
            this.lblShopPhone.TabIndex = 7;
            this.lblShopPhone.Text = "Branch Phone";

            this.txtShopPhone.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.txtShopPhone.Location = new System.Drawing.Point(18, 264);
            this.txtShopPhone.Name = "txtShopPhone";
            this.txtShopPhone.Size = new System.Drawing.Size(276, 26);
            this.txtShopPhone.TabIndex = 8;

            this.lblShopError.BackColor = System.Drawing.Color.Transparent;
            this.lblShopError.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblShopError.ForeColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.lblShopError.Location = new System.Drawing.Point(18, 310);
            this.lblShopError.Name = "lblShopError";
            this.lblShopError.Size = new System.Drawing.Size(276, 38);
            this.lblShopError.TabIndex = 9;
            this.lblShopError.Visible = false;

            this.btnSaveShop.BackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnSaveShop.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveShop.FlatAppearance.BorderSize = 0;
            this.btnSaveShop.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.btnSaveShop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveShop.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnSaveShop.ForeColor = System.Drawing.Color.White;
            this.btnSaveShop.Location = new System.Drawing.Point(18, 366);
            this.btnSaveShop.Name = "btnSaveShop";
            this.btnSaveShop.Size = new System.Drawing.Size(276, 40);
            this.btnSaveShop.TabIndex = 10;
            this.btnSaveShop.Text = "Save Shop Profile";
            this.btnSaveShop.UseVisualStyleBackColor = false;
            this.btnSaveShop.Click += new System.EventHandler(this.BtnSaveShop_Click);

            this.ownerCard.BackColor = System.Drawing.Color.White;
            this.ownerCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ownerCard.Controls.Add(this.lblOwnerHeader);
            this.ownerCard.Controls.Add(this.lblEmail);
            this.ownerCard.Controls.Add(this.txtEmailReadOnly);
            this.ownerCard.Controls.Add(this.lblOwnerFullName);
            this.ownerCard.Controls.Add(this.txtOwnerFullName);
            this.ownerCard.Controls.Add(this.lblOwnerPhone);
            this.ownerCard.Controls.Add(this.txtOwnerPhone);
            this.ownerCard.Controls.Add(this.lblOwnerAddress);
            this.ownerCard.Controls.Add(this.txtOwnerAddress);
            this.ownerCard.Controls.Add(this.lblUserError);
            this.ownerCard.Controls.Add(this.btnSaveUser);
            this.ownerCard.Location = new System.Drawing.Point(353, 106);
            this.ownerCard.Name = "ownerCard";
            this.ownerCard.Size = new System.Drawing.Size(315, 486);
            this.ownerCard.TabIndex = 2;

            this.lblOwnerHeader.AutoSize = true;
            this.lblOwnerHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblOwnerHeader.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.lblOwnerHeader.Location = new System.Drawing.Point(18, 16);
            this.lblOwnerHeader.Name = "lblOwnerHeader";
            this.lblOwnerHeader.Size = new System.Drawing.Size(208, 21);
            this.lblOwnerHeader.TabIndex = 0;
            this.lblOwnerHeader.Text = "2. Owner Personal Details";

            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.lblEmail.Location = new System.Drawing.Point(18, 56);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(166, 19);
            this.lblEmail.TabIndex = 1;
            this.lblEmail.Text = "Login Email (Read-Only)";

            this.txtEmailReadOnly.BackColor = System.Drawing.Color.FromArgb(248, 243, 238);
            this.txtEmailReadOnly.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.txtEmailReadOnly.Location = new System.Drawing.Point(18, 78);
            this.txtEmailReadOnly.Name = "txtEmailReadOnly";
            this.txtEmailReadOnly.ReadOnly = true;
            this.txtEmailReadOnly.Size = new System.Drawing.Size(276, 26);
            this.txtEmailReadOnly.TabIndex = 2;

            this.lblOwnerFullName.AutoSize = true;
            this.lblOwnerFullName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblOwnerFullName.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.lblOwnerFullName.Location = new System.Drawing.Point(18, 118);
            this.lblOwnerFullName.Name = "lblOwnerFullName";
            this.lblOwnerFullName.Size = new System.Drawing.Size(123, 19);
            this.lblOwnerFullName.TabIndex = 3;
            this.lblOwnerFullName.Text = "Owner Full Name";

            this.txtOwnerFullName.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.txtOwnerFullName.Location = new System.Drawing.Point(18, 140);
            this.txtOwnerFullName.Name = "txtOwnerFullName";
            this.txtOwnerFullName.Size = new System.Drawing.Size(276, 26);
            this.txtOwnerFullName.TabIndex = 4;

            this.lblOwnerPhone.AutoSize = true;
            this.lblOwnerPhone.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblOwnerPhone.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.lblOwnerPhone.Location = new System.Drawing.Point(18, 180);
            this.lblOwnerPhone.Name = "lblOwnerPhone";
            this.lblOwnerPhone.Size = new System.Drawing.Size(110, 19);
            this.lblOwnerPhone.TabIndex = 5;
            this.lblOwnerPhone.Text = "Personal Phone";

            this.txtOwnerPhone.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.txtOwnerPhone.Location = new System.Drawing.Point(18, 202);
            this.txtOwnerPhone.Name = "txtOwnerPhone";
            this.txtOwnerPhone.Size = new System.Drawing.Size(276, 26);
            this.txtOwnerPhone.TabIndex = 6;

            this.lblOwnerAddress.AutoSize = true;
            this.lblOwnerAddress.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblOwnerAddress.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.lblOwnerAddress.Location = new System.Drawing.Point(18, 242);
            this.lblOwnerAddress.Name = "lblOwnerAddress";
            this.lblOwnerAddress.Size = new System.Drawing.Size(123, 19);
            this.lblOwnerAddress.TabIndex = 7;
            this.lblOwnerAddress.Text = "Personal Address";

            this.txtOwnerAddress.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.txtOwnerAddress.Location = new System.Drawing.Point(18, 264);
            this.txtOwnerAddress.Name = "txtOwnerAddress";
            this.txtOwnerAddress.Size = new System.Drawing.Size(276, 26);
            this.txtOwnerAddress.TabIndex = 8;

            this.lblUserError.BackColor = System.Drawing.Color.Transparent;
            this.lblUserError.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblUserError.ForeColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.lblUserError.Location = new System.Drawing.Point(18, 310);
            this.lblUserError.Name = "lblUserError";
            this.lblUserError.Size = new System.Drawing.Size(276, 38);
            this.lblUserError.TabIndex = 9;
            this.lblUserError.Visible = false;

            this.btnSaveUser.BackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnSaveUser.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveUser.FlatAppearance.BorderSize = 0;
            this.btnSaveUser.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.btnSaveUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveUser.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnSaveUser.ForeColor = System.Drawing.Color.White;
            this.btnSaveUser.Location = new System.Drawing.Point(18, 366);
            this.btnSaveUser.Name = "btnSaveUser";
            this.btnSaveUser.Size = new System.Drawing.Size(276, 40);
            this.btnSaveUser.TabIndex = 10;
            this.btnSaveUser.Text = "Save Personal Profile";
            this.btnSaveUser.UseVisualStyleBackColor = false;
            this.btnSaveUser.Click += new System.EventHandler(this.BtnSaveUser_Click);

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
            this.passwordCard.Location = new System.Drawing.Point(682, 106);
            this.passwordCard.Name = "passwordCard";
            this.passwordCard.Size = new System.Drawing.Size(314, 486);
            this.passwordCard.TabIndex = 3;

            this.lblPasswordHeader.AutoSize = true;
            this.lblPasswordHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblPasswordHeader.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.lblPasswordHeader.Location = new System.Drawing.Point(18, 16);
            this.lblPasswordHeader.Name = "lblPasswordHeader";
            this.lblPasswordHeader.Size = new System.Drawing.Size(160, 21);
            this.lblPasswordHeader.TabIndex = 0;
            this.lblPasswordHeader.Text = "3. Change Password";

            this.lblCurrentPwd.AutoSize = true;
            this.lblCurrentPwd.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCurrentPwd.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.lblCurrentPwd.Location = new System.Drawing.Point(18, 56);
            this.lblCurrentPwd.Name = "lblCurrentPwd";
            this.lblCurrentPwd.Size = new System.Drawing.Size(124, 19);
            this.lblCurrentPwd.TabIndex = 1;
            this.lblCurrentPwd.Text = "Current Password";

            this.txtCurrentPassword.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.txtCurrentPassword.Location = new System.Drawing.Point(18, 78);
            this.txtCurrentPassword.Name = "txtCurrentPassword";
            this.txtCurrentPassword.Size = new System.Drawing.Size(276, 26);
            this.txtCurrentPassword.TabIndex = 2;
            this.txtCurrentPassword.UseSystemPasswordChar = true;

            this.lblNewPwd.AutoSize = true;
            this.lblNewPwd.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblNewPwd.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.lblNewPwd.Location = new System.Drawing.Point(18, 118);
            this.lblNewPwd.Name = "lblNewPwd";
            this.lblNewPwd.Size = new System.Drawing.Size(196, 19);
            this.lblNewPwd.TabIndex = 3;
            this.lblNewPwd.Text = "New Password (min 6 chars)";

            this.txtNewPassword.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.txtNewPassword.Location = new System.Drawing.Point(18, 140);
            this.txtNewPassword.Name = "txtNewPassword";
            this.txtNewPassword.Size = new System.Drawing.Size(276, 26);
            this.txtNewPassword.TabIndex = 4;
            this.txtNewPassword.UseSystemPasswordChar = true;

            this.lblConfirmPwd.AutoSize = true;
            this.lblConfirmPwd.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblConfirmPwd.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.lblConfirmPwd.Location = new System.Drawing.Point(18, 180);
            this.lblConfirmPwd.Name = "lblConfirmPwd";
            this.lblConfirmPwd.Size = new System.Drawing.Size(160, 19);
            this.lblConfirmPwd.TabIndex = 5;
            this.lblConfirmPwd.Text = "Confirm New Password";

            this.txtConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.txtConfirmPassword.Location = new System.Drawing.Point(18, 202);
            this.txtConfirmPassword.Name = "txtConfirmPassword";
            this.txtConfirmPassword.Size = new System.Drawing.Size(276, 26);
            this.txtConfirmPassword.TabIndex = 6;
            this.txtConfirmPassword.UseSystemPasswordChar = true;

            this.lblPasswordError.BackColor = System.Drawing.Color.Transparent;
            this.lblPasswordError.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPasswordError.ForeColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.lblPasswordError.Location = new System.Drawing.Point(18, 310);
            this.lblPasswordError.Name = "lblPasswordError";
            this.lblPasswordError.Size = new System.Drawing.Size(276, 38);
            this.lblPasswordError.TabIndex = 7;
            this.lblPasswordError.Visible = false;

            this.btnChangePassword.BackColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.btnChangePassword.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnChangePassword.FlatAppearance.BorderSize = 0;
            this.btnChangePassword.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnChangePassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChangePassword.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnChangePassword.ForeColor = System.Drawing.Color.White;
            this.btnChangePassword.Location = new System.Drawing.Point(18, 366);
            this.btnChangePassword.Name = "btnChangePassword";
            this.btnChangePassword.Size = new System.Drawing.Size(276, 40);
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
            this.btnBottomBack.Location = new System.Drawing.Point(18, 422);
            this.btnBottomBack.Name = "btnBottomBack";
            this.btnBottomBack.Size = new System.Drawing.Size(276, 38);
            this.btnBottomBack.TabIndex = 9;
            this.btnBottomBack.Text = "Back to Branch Dashboard";
            this.btnBottomBack.UseVisualStyleBackColor = false;
            this.btnBottomBack.Click += new System.EventHandler(this.BtnBack_Click);

            this.BackColor = System.Drawing.Color.FromArgb(248, 243, 238);
            this.ClientSize = new System.Drawing.Size(1020, 620);
            this.Controls.Add(this.shopCard);
            this.Controls.Add(this.ownerCard);
            this.Controls.Add(this.passwordCard);
            this.Controls.Add(this.headerPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "AdminProfileForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Branch Profile & Password";
            this.Load += new System.EventHandler(this.AdminProfileForm_Load);
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.shopCard.ResumeLayout(false);
            this.shopCard.PerformLayout();
            this.ownerCard.ResumeLayout(false);
            this.ownerCard.PerformLayout();
            this.passwordCard.ResumeLayout(false);
            this.passwordCard.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblHeaderSubtitle;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Panel shopCard;
        private System.Windows.Forms.Label lblShopHeader;
        private System.Windows.Forms.Label lblShopName;
        private System.Windows.Forms.TextBox txtShopName;
        private System.Windows.Forms.Label lblLocation;
        private System.Windows.Forms.TextBox txtLocation;
        private System.Windows.Forms.Label lblShopAddress;
        private System.Windows.Forms.TextBox txtShopAddress;
        private System.Windows.Forms.Label lblShopPhone;
        private System.Windows.Forms.TextBox txtShopPhone;
        private System.Windows.Forms.Label lblShopError;
        private System.Windows.Forms.Button btnSaveShop;
        private System.Windows.Forms.Panel ownerCard;
        private System.Windows.Forms.Label lblOwnerHeader;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmailReadOnly;
        private System.Windows.Forms.Label lblOwnerFullName;
        private System.Windows.Forms.TextBox txtOwnerFullName;
        private System.Windows.Forms.Label lblOwnerPhone;
        private System.Windows.Forms.TextBox txtOwnerPhone;
        private System.Windows.Forms.Label lblOwnerAddress;
        private System.Windows.Forms.TextBox txtOwnerAddress;
        private System.Windows.Forms.Label lblUserError;
        private System.Windows.Forms.Button btnSaveUser;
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
