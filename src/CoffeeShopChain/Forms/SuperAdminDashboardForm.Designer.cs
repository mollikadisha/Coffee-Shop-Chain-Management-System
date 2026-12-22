namespace CoffeeShopChain.Forms
{
    partial class SuperAdminDashboardForm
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
            this.btnHeaderLogout = new System.Windows.Forms.Button();
            this.cardPanel = new System.Windows.Forms.Panel();
            this.lblMenuHeading = new System.Windows.Forms.Label();
            this.lblMenuSub = new System.Windows.Forms.Label();
            this.btnManageShops = new System.Windows.Forms.Button();
            this.btnViewUsers = new System.Windows.Forms.Button();
            this.btnSales = new System.Windows.Forms.Button();
            this.btnLowRated = new System.Windows.Forms.Button();
            this.btnReviews = new System.Windows.Forms.Button();
            this.btnCategories = new System.Windows.Forms.Button();
            this.btnCardLogout = new System.Windows.Forms.Button();
            this.headerPanel.SuspendLayout();
            this.cardPanel.SuspendLayout();
            this.SuspendLayout();

            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.headerPanel.Controls.Add(this.lblHeaderTitle);
            this.headerPanel.Controls.Add(this.lblHeaderSubtitle);
            this.headerPanel.Controls.Add(this.btnHeaderLogout);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Padding = new System.Windows.Forms.Padding(24, 14, 24, 14);
            this.headerPanel.Size = new System.Drawing.Size(860, 88);
            this.headerPanel.TabIndex = 0;

            this.lblHeaderTitle.AutoSize = true;
            this.lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblHeaderTitle.Location = new System.Drawing.Point(24, 14);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.Size = new System.Drawing.Size(256, 30);
            this.lblHeaderTitle.TabIndex = 0;
            this.lblHeaderTitle.Text = "Super Admin Dashboard";

            this.lblHeaderSubtitle.AutoSize = true;
            this.lblHeaderSubtitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.lblHeaderSubtitle.ForeColor = System.Drawing.Color.FromArgb(248, 243, 238);
            this.lblHeaderSubtitle.Location = new System.Drawing.Point(26, 48);
            this.lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            this.lblHeaderSubtitle.Size = new System.Drawing.Size(344, 19);
            this.lblHeaderSubtitle.TabIndex = 1;
            this.lblHeaderSubtitle.Text = "Logged in as: Super Admin | Role: Platform Super Admin";

            this.btnHeaderLogout.BackColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.btnHeaderLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHeaderLogout.FlatAppearance.BorderSize = 0;
            this.btnHeaderLogout.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnHeaderLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHeaderLogout.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnHeaderLogout.ForeColor = System.Drawing.Color.White;
            this.btnHeaderLogout.Location = new System.Drawing.Point(715, 25);
            this.btnHeaderLogout.Name = "btnHeaderLogout";
            this.btnHeaderLogout.Size = new System.Drawing.Size(115, 38);
            this.btnHeaderLogout.TabIndex = 2;
            this.btnHeaderLogout.Text = "Logout";
            this.btnHeaderLogout.UseVisualStyleBackColor = false;
            this.btnHeaderLogout.Click += new System.EventHandler(this.BtnLogout_Click);

            this.cardPanel.BackColor = System.Drawing.Color.White;
            this.cardPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardPanel.Controls.Add(this.lblMenuHeading);
            this.cardPanel.Controls.Add(this.lblMenuSub);
            this.cardPanel.Controls.Add(this.btnManageShops);
            this.cardPanel.Controls.Add(this.btnViewUsers);
            this.cardPanel.Controls.Add(this.btnSales);
            this.cardPanel.Controls.Add(this.btnLowRated);
            this.cardPanel.Controls.Add(this.btnReviews);
            this.cardPanel.Controls.Add(this.btnCategories);
            this.cardPanel.Controls.Add(this.btnCardLogout);
            this.cardPanel.Location = new System.Drawing.Point(35, 118);
            this.cardPanel.Name = "cardPanel";
            this.cardPanel.Size = new System.Drawing.Size(790, 385);
            this.cardPanel.TabIndex = 1;

            this.lblMenuHeading.AutoSize = true;
            this.lblMenuHeading.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblMenuHeading.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.lblMenuHeading.Location = new System.Drawing.Point(28, 22);
            this.lblMenuHeading.Name = "lblMenuHeading";
            this.lblMenuHeading.Size = new System.Drawing.Size(371, 21);
            this.lblMenuHeading.TabIndex = 0;
            this.lblMenuHeading.Text = "Super Admin Governance & Analytics Modules";

            this.lblMenuSub.AutoSize = true;
            this.lblMenuSub.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.lblMenuSub.ForeColor = System.Drawing.Color.FromArgb(111, 91, 83);
            this.lblMenuSub.Location = new System.Drawing.Point(28, 52);
            this.lblMenuSub.Name = "lblMenuSub";
            this.lblMenuSub.Size = new System.Drawing.Size(674, 19);
            this.lblMenuSub.TabIndex = 1;
            this.lblMenuSub.Text = "Select a module below to manage branches, users, sales & commission, ratings, reviews, and categories:";

            this.btnManageShops.BackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnManageShops.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnManageShops.FlatAppearance.BorderSize = 0;
            this.btnManageShops.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.btnManageShops.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnManageShops.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnManageShops.ForeColor = System.Drawing.Color.White;
            this.btnManageShops.Location = new System.Drawing.Point(28, 100);
            this.btnManageShops.Name = "btnManageShops";
            this.btnManageShops.Size = new System.Drawing.Size(232, 62);
            this.btnManageShops.TabIndex = 2;
            this.btnManageShops.Text = "Manage Shops";
            this.btnManageShops.UseVisualStyleBackColor = false;
            this.btnManageShops.Click += new System.EventHandler(this.BtnManageShops_Click);

            this.btnViewUsers.BackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnViewUsers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViewUsers.FlatAppearance.BorderSize = 0;
            this.btnViewUsers.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.btnViewUsers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewUsers.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnViewUsers.ForeColor = System.Drawing.Color.White;
            this.btnViewUsers.Location = new System.Drawing.Point(279, 100);
            this.btnViewUsers.Name = "btnViewUsers";
            this.btnViewUsers.Size = new System.Drawing.Size(232, 62);
            this.btnViewUsers.TabIndex = 3;
            this.btnViewUsers.Text = "View Users";
            this.btnViewUsers.UseVisualStyleBackColor = false;
            this.btnViewUsers.Click += new System.EventHandler(this.BtnViewUsers_Click);

            this.btnSales.BackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnSales.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSales.FlatAppearance.BorderSize = 0;
            this.btnSales.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.btnSales.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSales.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnSales.ForeColor = System.Drawing.Color.White;
            this.btnSales.Location = new System.Drawing.Point(530, 100);
            this.btnSales.Name = "btnSales";
            this.btnSales.Size = new System.Drawing.Size(232, 62);
            this.btnSales.TabIndex = 4;
            this.btnSales.Text = "Platform Sales & Commission";
            this.btnSales.UseVisualStyleBackColor = false;
            this.btnSales.Click += new System.EventHandler(this.BtnSales_Click);

            this.btnLowRated.BackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnLowRated.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLowRated.FlatAppearance.BorderSize = 0;
            this.btnLowRated.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.btnLowRated.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLowRated.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnLowRated.ForeColor = System.Drawing.Color.White;
            this.btnLowRated.Location = new System.Drawing.Point(28, 185);
            this.btnLowRated.Name = "btnLowRated";
            this.btnLowRated.Size = new System.Drawing.Size(232, 62);
            this.btnLowRated.TabIndex = 5;
            this.btnLowRated.Text = "Low-Rated Shops";
            this.btnLowRated.UseVisualStyleBackColor = false;
            this.btnLowRated.Click += new System.EventHandler(this.BtnLowRated_Click);

            this.btnReviews.BackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnReviews.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReviews.FlatAppearance.BorderSize = 0;
            this.btnReviews.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.btnReviews.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReviews.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnReviews.ForeColor = System.Drawing.Color.White;
            this.btnReviews.Location = new System.Drawing.Point(279, 185);
            this.btnReviews.Name = "btnReviews";
            this.btnReviews.Size = new System.Drawing.Size(232, 62);
            this.btnReviews.TabIndex = 6;
            this.btnReviews.Text = "Moderate Reviews";
            this.btnReviews.UseVisualStyleBackColor = false;
            this.btnReviews.Click += new System.EventHandler(this.BtnReviews_Click);

            this.btnCategories.BackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnCategories.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCategories.FlatAppearance.BorderSize = 0;
            this.btnCategories.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.btnCategories.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCategories.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnCategories.ForeColor = System.Drawing.Color.White;
            this.btnCategories.Location = new System.Drawing.Point(530, 185);
            this.btnCategories.Name = "btnCategories";
            this.btnCategories.Size = new System.Drawing.Size(232, 62);
            this.btnCategories.TabIndex = 7;
            this.btnCategories.Text = "Manage Categories";
            this.btnCategories.UseVisualStyleBackColor = false;
            this.btnCategories.Click += new System.EventHandler(this.BtnCategories_Click);

            this.btnCardLogout.BackColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.btnCardLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCardLogout.FlatAppearance.BorderSize = 0;
            this.btnCardLogout.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnCardLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCardLogout.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnCardLogout.ForeColor = System.Drawing.Color.White;
            this.btnCardLogout.Location = new System.Drawing.Point(28, 275);
            this.btnCardLogout.Name = "btnCardLogout";
            this.btnCardLogout.Size = new System.Drawing.Size(232, 54);
            this.btnCardLogout.TabIndex = 8;
            this.btnCardLogout.Text = "Logout";
            this.btnCardLogout.UseVisualStyleBackColor = false;
            this.btnCardLogout.Click += new System.EventHandler(this.BtnLogout_Click);

            this.BackColor = System.Drawing.Color.FromArgb(248, 243, 238);
            this.ClientSize = new System.Drawing.Size(860, 540);
            this.Controls.Add(this.cardPanel);
            this.Controls.Add(this.headerPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "SuperAdminDashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Coffee Shop Chain - Super Admin Dashboard";
            this.Load += new System.EventHandler(this.SuperAdminDashboardForm_Load);
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.cardPanel.ResumeLayout(false);
            this.cardPanel.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblHeaderSubtitle;
        private System.Windows.Forms.Button btnHeaderLogout;
        private System.Windows.Forms.Panel cardPanel;
        private System.Windows.Forms.Label lblMenuHeading;
        private System.Windows.Forms.Label lblMenuSub;
        private System.Windows.Forms.Button btnManageShops;
        private System.Windows.Forms.Button btnViewUsers;
        private System.Windows.Forms.Button btnSales;
        private System.Windows.Forms.Button btnLowRated;
        private System.Windows.Forms.Button btnReviews;
        private System.Windows.Forms.Button btnCategories;
        private System.Windows.Forms.Button btnCardLogout;
    }
}
