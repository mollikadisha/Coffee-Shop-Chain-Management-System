namespace CoffeeShopChain.Forms
{
    partial class AdminDashboardForm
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
            this.btnManageProducts = new System.Windows.Forms.Button();
            this.btnInventory = new System.Windows.Forms.Button();
            this.btnEarnings = new System.Windows.Forms.Button();
            this.btnOffers = new System.Windows.Forms.Button();
            this.btnReviews = new System.Windows.Forms.Button();
            this.btnProfile = new System.Windows.Forms.Button();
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
            this.lblHeaderTitle.Size = new System.Drawing.Size(348, 30);
            this.lblHeaderTitle.TabIndex = 0;
            this.lblHeaderTitle.Text = "Branch Dashboard - Assigned Branch";

            this.lblHeaderSubtitle.AutoSize = true;
            this.lblHeaderSubtitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.lblHeaderSubtitle.ForeColor = System.Drawing.Color.FromArgb(248, 243, 238);
            this.lblHeaderSubtitle.Location = new System.Drawing.Point(26, 48);
            this.lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            this.lblHeaderSubtitle.Size = new System.Drawing.Size(250, 19);
            this.lblHeaderSubtitle.TabIndex = 1;
            this.lblHeaderSubtitle.Text = "Shop ID: N/A | Manager: Branch Admin";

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
            this.cardPanel.Controls.Add(this.btnManageProducts);
            this.cardPanel.Controls.Add(this.btnInventory);
            this.cardPanel.Controls.Add(this.btnEarnings);
            this.cardPanel.Controls.Add(this.btnOffers);
            this.cardPanel.Controls.Add(this.btnReviews);
            this.cardPanel.Controls.Add(this.btnProfile);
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
            this.lblMenuHeading.Size = new System.Drawing.Size(316, 21);
            this.lblMenuHeading.TabIndex = 0;
            this.lblMenuHeading.Text = "Assigned Branch - Management Modules";

            this.lblMenuSub.AutoSize = true;
            this.lblMenuSub.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.lblMenuSub.ForeColor = System.Drawing.Color.FromArgb(111, 91, 83);
            this.lblMenuSub.Location = new System.Drawing.Point(28, 52);
            this.lblMenuSub.Name = "lblMenuSub";
            this.lblMenuSub.Size = new System.Drawing.Size(611, 19);
            this.lblMenuSub.TabIndex = 1;
            this.lblMenuSub.Text = "Manage your branch menu, stock alerts, earnings, discount offers, and customer reviews:";

            this.btnManageProducts.BackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnManageProducts.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnManageProducts.FlatAppearance.BorderSize = 0;
            this.btnManageProducts.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.btnManageProducts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnManageProducts.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnManageProducts.ForeColor = System.Drawing.Color.White;
            this.btnManageProducts.Location = new System.Drawing.Point(28, 100);
            this.btnManageProducts.Name = "btnManageProducts";
            this.btnManageProducts.Size = new System.Drawing.Size(232, 62);
            this.btnManageProducts.TabIndex = 2;
            this.btnManageProducts.Text = "Manage Menu Items (CRUD)";
            this.btnManageProducts.UseVisualStyleBackColor = false;
            this.btnManageProducts.Click += new System.EventHandler(this.BtnManageProducts_Click);

            this.btnInventory.BackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnInventory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnInventory.FlatAppearance.BorderSize = 0;
            this.btnInventory.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.btnInventory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInventory.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnInventory.ForeColor = System.Drawing.Color.White;
            this.btnInventory.Location = new System.Drawing.Point(279, 100);
            this.btnInventory.Name = "btnInventory";
            this.btnInventory.Size = new System.Drawing.Size(232, 62);
            this.btnInventory.TabIndex = 3;
            this.btnInventory.Text = "Stock & Low-Stock Alert";
            this.btnInventory.UseVisualStyleBackColor = false;
            this.btnInventory.Click += new System.EventHandler(this.BtnInventory_Click);

            this.btnEarnings.BackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnEarnings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEarnings.FlatAppearance.BorderSize = 0;
            this.btnEarnings.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.btnEarnings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEarnings.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnEarnings.ForeColor = System.Drawing.Color.White;
            this.btnEarnings.Location = new System.Drawing.Point(530, 100);
            this.btnEarnings.Name = "btnEarnings";
            this.btnEarnings.Size = new System.Drawing.Size(232, 62);
            this.btnEarnings.TabIndex = 4;
            this.btnEarnings.Text = "Branch Earnings Report";
            this.btnEarnings.UseVisualStyleBackColor = false;
            this.btnEarnings.Click += new System.EventHandler(this.BtnEarnings_Click);

            this.btnOffers.BackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnOffers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOffers.FlatAppearance.BorderSize = 0;
            this.btnOffers.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.btnOffers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOffers.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnOffers.ForeColor = System.Drawing.Color.White;
            this.btnOffers.Location = new System.Drawing.Point(28, 185);
            this.btnOffers.Name = "btnOffers";
            this.btnOffers.Size = new System.Drawing.Size(232, 62);
            this.btnOffers.TabIndex = 5;
            this.btnOffers.Text = "Discount Offers";
            this.btnOffers.UseVisualStyleBackColor = false;
            this.btnOffers.Click += new System.EventHandler(this.BtnOffers_Click);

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
            this.btnReviews.Text = "Branch Reviews";
            this.btnReviews.UseVisualStyleBackColor = false;
            this.btnReviews.Click += new System.EventHandler(this.BtnReviews_Click);

            this.btnProfile.BackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnProfile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnProfile.FlatAppearance.BorderSize = 0;
            this.btnProfile.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.btnProfile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProfile.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnProfile.ForeColor = System.Drawing.Color.White;
            this.btnProfile.Location = new System.Drawing.Point(530, 185);
            this.btnProfile.Name = "btnProfile";
            this.btnProfile.Size = new System.Drawing.Size(232, 62);
            this.btnProfile.TabIndex = 7;
            this.btnProfile.Text = "Profile / Password";
            this.btnProfile.UseVisualStyleBackColor = false;
            this.btnProfile.Click += new System.EventHandler(this.BtnProfile_Click);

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
            this.Name = "AdminDashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Coffee Shop Chain - Branch Admin Dashboard";
            this.Load += new System.EventHandler(this.AdminDashboardForm_Load);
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
        private System.Windows.Forms.Button btnManageProducts;
        private System.Windows.Forms.Button btnInventory;
        private System.Windows.Forms.Button btnEarnings;
        private System.Windows.Forms.Button btnOffers;
        private System.Windows.Forms.Button btnReviews;
        private System.Windows.Forms.Button btnProfile;
        private System.Windows.Forms.Button btnCardLogout;
    }
}
