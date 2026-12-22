namespace CoffeeShopChain.Forms
{
    partial class SuperAdminUsersForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblHeaderSubtitle;
        private System.Windows.Forms.Button btnHeaderBack;
        private System.Windows.Forms.Panel cardTotalUsers;
        private System.Windows.Forms.Label lblTotalUsersCap;
        private System.Windows.Forms.Label lblTotalUsersVal;
        private System.Windows.Forms.Panel cardSuperAdmins;
        private System.Windows.Forms.Label lblSuperAdminsCap;
        private System.Windows.Forms.Label lblSuperAdminsVal;
        private System.Windows.Forms.Panel cardAdmins;
        private System.Windows.Forms.Label lblAdminsCap;
        private System.Windows.Forms.Label lblAdminsVal;
        private System.Windows.Forms.Panel cardCustomers;
        private System.Windows.Forms.Label lblCustomersCap;
        private System.Windows.Forms.Label lblCustomersVal;
        private System.Windows.Forms.Panel filterCard;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtKeyword;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.ComboBox cmbUserType;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Panel gridCard;
        private System.Windows.Forms.DataGridView dgvUsers;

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
            this.cardTotalUsers = new System.Windows.Forms.Panel();
            this.lblTotalUsersCap = new System.Windows.Forms.Label();
            this.lblTotalUsersVal = new System.Windows.Forms.Label();
            this.cardSuperAdmins = new System.Windows.Forms.Panel();
            this.lblSuperAdminsCap = new System.Windows.Forms.Label();
            this.lblSuperAdminsVal = new System.Windows.Forms.Label();
            this.cardAdmins = new System.Windows.Forms.Panel();
            this.lblAdminsCap = new System.Windows.Forms.Label();
            this.lblAdminsVal = new System.Windows.Forms.Label();
            this.cardCustomers = new System.Windows.Forms.Panel();
            this.lblCustomersCap = new System.Windows.Forms.Label();
            this.lblCustomersVal = new System.Windows.Forms.Label();
            this.filterCard = new System.Windows.Forms.Panel();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtKeyword = new System.Windows.Forms.TextBox();
            this.lblRole = new System.Windows.Forms.Label();
            this.cmbUserType = new System.Windows.Forms.ComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.gridCard = new System.Windows.Forms.Panel();
            this.dgvUsers = new System.Windows.Forms.DataGridView();

            this.headerPanel.SuspendLayout();
            this.cardTotalUsers.SuspendLayout();
            this.cardSuperAdmins.SuspendLayout();
            this.cardAdmins.SuspendLayout();
            this.cardCustomers.SuspendLayout();
            this.filterCard.SuspendLayout();
            this.gridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
            this.SuspendLayout();

            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.headerPanel.Controls.Add(this.btnHeaderBack);
            this.headerPanel.Controls.Add(this.lblHeaderSubtitle);
            this.headerPanel.Controls.Add(this.lblHeaderTitle);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(1040, 86);
            this.headerPanel.TabIndex = 0;

            this.lblHeaderTitle.AutoSize = true;
            this.lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblHeaderTitle.Location = new System.Drawing.Point(24, 14);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.Size = new System.Drawing.Size(290, 32);
            this.lblHeaderTitle.TabIndex = 0;
            this.lblHeaderTitle.Text = "Platform User Directory";

            this.lblHeaderSubtitle.AutoSize = true;
            this.lblHeaderSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblHeaderSubtitle.ForeColor = System.Drawing.Color.FromArgb(245, 232, 220);
            this.lblHeaderSubtitle.Location = new System.Drawing.Point(26, 52);
            this.lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            this.lblHeaderSubtitle.Size = new System.Drawing.Size(550, 17);
            this.lblHeaderSubtitle.TabIndex = 1;
            this.lblHeaderSubtitle.Text = "Inspect all Super Admins, Branch Admins (Shop Owners), and Customers across the platform";

            this.btnHeaderBack.BackColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.btnHeaderBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHeaderBack.FlatAppearance.BorderSize = 0;
            this.btnHeaderBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHeaderBack.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnHeaderBack.ForeColor = System.Drawing.Color.White;
            this.btnHeaderBack.Location = new System.Drawing.Point(895, 24);
            this.btnHeaderBack.Name = "btnHeaderBack";
            this.btnHeaderBack.Size = new System.Drawing.Size(115, 38);
            this.btnHeaderBack.TabIndex = 2;
            this.btnHeaderBack.Text = "Back";
            this.btnHeaderBack.UseVisualStyleBackColor = false;
            this.btnHeaderBack.Click += new System.EventHandler(this.BtnBack_Click);

            this.cardTotalUsers.BackColor = System.Drawing.Color.White;
            this.cardTotalUsers.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardTotalUsers.Controls.Add(this.lblTotalUsersVal);
            this.cardTotalUsers.Controls.Add(this.lblTotalUsersCap);
            this.cardTotalUsers.Location = new System.Drawing.Point(22, 100);
            this.cardTotalUsers.Name = "cardTotalUsers";
            this.cardTotalUsers.Size = new System.Drawing.Size(236, 82);
            this.cardTotalUsers.TabIndex = 1;

            this.lblTotalUsersCap.AutoSize = true;
            this.lblTotalUsersCap.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTotalUsersCap.ForeColor = System.Drawing.Color.FromArgb(110, 90, 82);
            this.lblTotalUsersCap.Location = new System.Drawing.Point(14, 12);
            this.lblTotalUsersCap.Name = "lblTotalUsersCap";
            this.lblTotalUsersCap.Size = new System.Drawing.Size(80, 17);
            this.lblTotalUsersCap.TabIndex = 0;
            this.lblTotalUsersCap.Text = "Total Users";

            this.lblTotalUsersVal.AutoSize = true;
            this.lblTotalUsersVal.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTotalUsersVal.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.lblTotalUsersVal.Location = new System.Drawing.Point(14, 36);
            this.lblTotalUsersVal.Name = "lblTotalUsersVal";
            this.lblTotalUsersVal.Size = new System.Drawing.Size(24, 28);
            this.lblTotalUsersVal.TabIndex = 1;
            this.lblTotalUsersVal.Text = "0";

            this.cardSuperAdmins.BackColor = System.Drawing.Color.White;
            this.cardSuperAdmins.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardSuperAdmins.Controls.Add(this.lblSuperAdminsVal);
            this.cardSuperAdmins.Controls.Add(this.lblSuperAdminsCap);
            this.cardSuperAdmins.Location = new System.Drawing.Point(274, 100);
            this.cardSuperAdmins.Name = "cardSuperAdmins";
            this.cardSuperAdmins.Size = new System.Drawing.Size(236, 82);
            this.cardSuperAdmins.TabIndex = 2;

            this.lblSuperAdminsCap.AutoSize = true;
            this.lblSuperAdminsCap.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSuperAdminsCap.ForeColor = System.Drawing.Color.FromArgb(110, 90, 82);
            this.lblSuperAdminsCap.Location = new System.Drawing.Point(14, 12);
            this.lblSuperAdminsCap.Name = "lblSuperAdminsCap";
            this.lblSuperAdminsCap.Size = new System.Drawing.Size(96, 17);
            this.lblSuperAdminsCap.TabIndex = 0;
            this.lblSuperAdminsCap.Text = "Super Admins";

            this.lblSuperAdminsVal.AutoSize = true;
            this.lblSuperAdminsVal.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblSuperAdminsVal.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.lblSuperAdminsVal.Location = new System.Drawing.Point(14, 36);
            this.lblSuperAdminsVal.Name = "lblSuperAdminsVal";
            this.lblSuperAdminsVal.Size = new System.Drawing.Size(24, 28);
            this.lblSuperAdminsVal.TabIndex = 1;
            this.lblSuperAdminsVal.Text = "0";

            this.cardAdmins.BackColor = System.Drawing.Color.White;
            this.cardAdmins.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardAdmins.Controls.Add(this.lblAdminsVal);
            this.cardAdmins.Controls.Add(this.lblAdminsCap);
            this.cardAdmins.Location = new System.Drawing.Point(526, 100);
            this.cardAdmins.Name = "cardAdmins";
            this.cardAdmins.Size = new System.Drawing.Size(236, 82);
            this.cardAdmins.TabIndex = 3;

            this.lblAdminsCap.AutoSize = true;
            this.lblAdminsCap.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblAdminsCap.ForeColor = System.Drawing.Color.FromArgb(110, 90, 82);
            this.lblAdminsCap.Location = new System.Drawing.Point(14, 12);
            this.lblAdminsCap.Name = "lblAdminsCap";
            this.lblAdminsCap.Size = new System.Drawing.Size(102, 17);
            this.lblAdminsCap.TabIndex = 0;
            this.lblAdminsCap.Text = "Branch Admins";

            this.lblAdminsVal.AutoSize = true;
            this.lblAdminsVal.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblAdminsVal.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.lblAdminsVal.Location = new System.Drawing.Point(14, 36);
            this.lblAdminsVal.Name = "lblAdminsVal";
            this.lblAdminsVal.Size = new System.Drawing.Size(24, 28);
            this.lblAdminsVal.TabIndex = 1;
            this.lblAdminsVal.Text = "0";

            this.cardCustomers.BackColor = System.Drawing.Color.White;
            this.cardCustomers.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardCustomers.Controls.Add(this.lblCustomersVal);
            this.cardCustomers.Controls.Add(this.lblCustomersCap);
            this.cardCustomers.Location = new System.Drawing.Point(778, 100);
            this.cardCustomers.Name = "cardCustomers";
            this.cardCustomers.Size = new System.Drawing.Size(240, 82);
            this.cardCustomers.TabIndex = 4;

            this.lblCustomersCap.AutoSize = true;
            this.lblCustomersCap.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCustomersCap.ForeColor = System.Drawing.Color.FromArgb(110, 90, 82);
            this.lblCustomersCap.Location = new System.Drawing.Point(14, 12);
            this.lblCustomersCap.Name = "lblCustomersCap";
            this.lblCustomersCap.Size = new System.Drawing.Size(75, 17);
            this.lblCustomersCap.TabIndex = 0;
            this.lblCustomersCap.Text = "Customers";

            this.lblCustomersVal.AutoSize = true;
            this.lblCustomersVal.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblCustomersVal.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.lblCustomersVal.Location = new System.Drawing.Point(14, 36);
            this.lblCustomersVal.Name = "lblCustomersVal";
            this.lblCustomersVal.Size = new System.Drawing.Size(24, 28);
            this.lblCustomersVal.TabIndex = 1;
            this.lblCustomersVal.Text = "0";

            this.filterCard.BackColor = System.Drawing.Color.White;
            this.filterCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.filterCard.Controls.Add(this.btnReset);
            this.filterCard.Controls.Add(this.btnSearch);
            this.filterCard.Controls.Add(this.cmbStatus);
            this.filterCard.Controls.Add(this.lblStatus);
            this.filterCard.Controls.Add(this.cmbUserType);
            this.filterCard.Controls.Add(this.lblRole);
            this.filterCard.Controls.Add(this.txtKeyword);
            this.filterCard.Controls.Add(this.lblSearch);
            this.filterCard.Location = new System.Drawing.Point(22, 196);
            this.filterCard.Name = "filterCard";
            this.filterCard.Size = new System.Drawing.Size(996, 64);
            this.filterCard.TabIndex = 5;

            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSearch.ForeColor = System.Drawing.Color.FromArgb(43, 27, 24);
            this.lblSearch.Location = new System.Drawing.Point(14, 21);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(145, 17);
            this.lblSearch.TabIndex = 0;
            this.lblSearch.Text = "Search (Name/Email):";

            this.txtKeyword.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.txtKeyword.Location = new System.Drawing.Point(170, 17);
            this.txtKeyword.Name = "txtKeyword";
            this.txtKeyword.PlaceholderText = "Type name or email...";
            this.txtKeyword.Size = new System.Drawing.Size(235, 25);
            this.txtKeyword.TabIndex = 1;
            this.txtKeyword.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TxtKeyword_KeyDown);

            this.lblRole.AutoSize = true;
            this.lblRole.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblRole.ForeColor = System.Drawing.Color.FromArgb(43, 27, 24);
            this.lblRole.Location = new System.Drawing.Point(420, 21);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(40, 17);
            this.lblRole.TabIndex = 2;
            this.lblRole.Text = "Role:";

            this.cmbUserType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUserType.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.cmbUserType.FormattingEnabled = true;
            this.cmbUserType.Items.AddRange(new object[] { "All", "SuperAdmin", "Admin", "Customer" });
            this.cmbUserType.Location = new System.Drawing.Point(464, 17);
            this.cmbUserType.Name = "cmbUserType";
            this.cmbUserType.Size = new System.Drawing.Size(135, 25);
            this.cmbUserType.TabIndex = 3;
            this.cmbUserType.SelectedIndexChanged += new System.EventHandler(this.Filter_SelectedIndexChanged);

            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(43, 27, 24);
            this.lblStatus.Location = new System.Drawing.Point(614, 21);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(50, 17);
            this.lblStatus.TabIndex = 4;
            this.lblStatus.Text = "Status:";

            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Items.AddRange(new object[] { "All", "Pending", "Active", "Suspended" });
            this.cmbStatus.Location = new System.Drawing.Point(670, 17);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(125, 25);
            this.cmbStatus.TabIndex = 5;
            this.cmbStatus.SelectedIndexChanged += new System.EventHandler(this.Filter_SelectedIndexChanged);

            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(808, 14);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(84, 34);
            this.btnSearch.TabIndex = 6;
            this.btnSearch.Text = "Filter";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.BtnSearch_Click);

            this.btnReset.BackColor = System.Drawing.Color.White;
            this.btnReset.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReset.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnReset.FlatAppearance.BorderSize = 1;
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnReset.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnReset.Location = new System.Drawing.Point(898, 14);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(84, 34);
            this.btnReset.TabIndex = 7;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.BtnReset_Click);

            this.gridCard.BackColor = System.Drawing.Color.White;
            this.gridCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gridCard.Controls.Add(this.dgvUsers);
            this.gridCard.Location = new System.Drawing.Point(22, 272);
            this.gridCard.Name = "gridCard";
            this.gridCard.Size = new System.Drawing.Size(996, 336);
            this.gridCard.TabIndex = 6;

            this.dgvUsers.AllowUserToAddRows = false;
            this.dgvUsers.AllowUserToDeleteRows = false;
            this.dgvUsers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUsers.BackgroundColor = System.Drawing.Color.White;
            this.dgvUsers.Location = new System.Drawing.Point(14, 14);
            this.dgvUsers.MultiSelect = false;
            this.dgvUsers.Name = "dgvUsers";
            this.dgvUsers.ReadOnly = true;
            this.dgvUsers.RowHeadersVisible = false;
            this.dgvUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUsers.Size = new System.Drawing.Size(966, 306);
            this.dgvUsers.TabIndex = 0;

            this.BackColor = System.Drawing.Color.FromArgb(248, 243, 238);
            this.ClientSize = new System.Drawing.Size(1040, 630);
            this.Controls.Add(this.gridCard);
            this.Controls.Add(this.filterCard);
            this.Controls.Add(this.cardCustomers);
            this.Controls.Add(this.cardAdmins);
            this.Controls.Add(this.cardSuperAdmins);
            this.Controls.Add(this.cardTotalUsers);
            this.Controls.Add(this.headerPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "SuperAdminUsersForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Super Admin - View All Platform Users";
            this.Load += new System.EventHandler(this.SuperAdminUsersForm_Load);

            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.cardTotalUsers.ResumeLayout(false);
            this.cardTotalUsers.PerformLayout();
            this.cardSuperAdmins.ResumeLayout(false);
            this.cardSuperAdmins.PerformLayout();
            this.cardAdmins.ResumeLayout(false);
            this.cardAdmins.PerformLayout();
            this.cardCustomers.ResumeLayout(false);
            this.cardCustomers.PerformLayout();
            this.filterCard.ResumeLayout(false);
            this.filterCard.PerformLayout();
            this.gridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
            this.ResumeLayout(false);
        }
    }
}