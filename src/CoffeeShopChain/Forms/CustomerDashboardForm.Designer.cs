namespace CoffeeShopChain.Forms
{
    partial class CustomerDashboardForm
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
            this.btnBrowse = new System.Windows.Forms.Button();
            this.btnCart = new System.Windows.Forms.Button();
            this.btnOrderHistory = new System.Windows.Forms.Button();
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
            this.headerPanel.Size = new System.Drawing.Size(820, 88);
            this.headerPanel.TabIndex = 0;

            this.lblHeaderTitle.AutoSize = true;
            this.lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblHeaderTitle.Location = new System.Drawing.Point(24, 14);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.Size = new System.Drawing.Size(377, 30);
            this.lblHeaderTitle.TabIndex = 0;
            this.lblHeaderTitle.Text = "Customer Dashboard - Welcome, Customer";

            this.lblHeaderSubtitle.AutoSize = true;
            this.lblHeaderSubtitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.lblHeaderSubtitle.ForeColor = System.Drawing.Color.FromArgb(248, 243, 238);
            this.lblHeaderSubtitle.Location = new System.Drawing.Point(26, 48);
            this.lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            this.lblHeaderSubtitle.Size = new System.Drawing.Size(492, 19);
            this.lblHeaderSubtitle.TabIndex = 1;
            this.lblHeaderSubtitle.Text = "Customer: Customer | Explore fresh coffee & active offers across our branches";

            this.btnHeaderLogout.BackColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.btnHeaderLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHeaderLogout.FlatAppearance.BorderSize = 0;
            this.btnHeaderLogout.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnHeaderLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHeaderLogout.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnHeaderLogout.ForeColor = System.Drawing.Color.White;
            this.btnHeaderLogout.Location = new System.Drawing.Point(675, 25);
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
            this.cardPanel.Controls.Add(this.btnBrowse);
            this.cardPanel.Controls.Add(this.btnCart);
            this.cardPanel.Controls.Add(this.btnOrderHistory);
            this.cardPanel.Controls.Add(this.btnProfile);
            this.cardPanel.Controls.Add(this.btnCardLogout);
            this.cardPanel.Location = new System.Drawing.Point(35, 118);
            this.cardPanel.Name = "cardPanel";
            this.cardPanel.Size = new System.Drawing.Size(750, 335);
            this.cardPanel.TabIndex = 1;

            this.lblMenuHeading.AutoSize = true;
            this.lblMenuHeading.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblMenuHeading.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.lblMenuHeading.Location = new System.Drawing.Point(28, 22);
            this.lblMenuHeading.Name = "lblMenuHeading";
            this.lblMenuHeading.Size = new System.Drawing.Size(242, 21);
            this.lblMenuHeading.TabIndex = 0;
            this.lblMenuHeading.Text = "Customer Menu & Order Portal";

            this.lblMenuSub.AutoSize = true;
            this.lblMenuSub.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.lblMenuSub.ForeColor = System.Drawing.Color.FromArgb(111, 91, 83);
            this.lblMenuSub.Location = new System.Drawing.Point(28, 52);
            this.lblMenuSub.Name = "lblMenuSub";
            this.lblMenuSub.Size = new System.Drawing.Size(656, 19);
            this.lblMenuSub.TabIndex = 1;
            this.lblMenuSub.Text = "Choose an option below to browse menus, check active offers, view your cart, or track orders:";

            this.btnBrowse.BackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnBrowse.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBrowse.FlatAppearance.BorderSize = 0;
            this.btnBrowse.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.btnBrowse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBrowse.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnBrowse.ForeColor = System.Drawing.Color.White;
            this.btnBrowse.Location = new System.Drawing.Point(28, 105);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new System.Drawing.Size(216, 62);
            this.btnBrowse.TabIndex = 2;
            this.btnBrowse.Text = "Browse Menu & Offers";
            this.btnBrowse.UseVisualStyleBackColor = false;
            this.btnBrowse.Click += new System.EventHandler(this.BtnBrowse_Click);

            this.btnCart.BackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnCart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCart.FlatAppearance.BorderSize = 0;
            this.btnCart.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.btnCart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCart.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnCart.ForeColor = System.Drawing.Color.White;
            this.btnCart.Location = new System.Drawing.Point(259, 105);
            this.btnCart.Name = "btnCart";
            this.btnCart.Size = new System.Drawing.Size(216, 62);
            this.btnCart.TabIndex = 3;
            this.btnCart.Text = "My Cart";
            this.btnCart.UseVisualStyleBackColor = false;
            this.btnCart.Click += new System.EventHandler(this.BtnCart_Click);

            this.btnOrderHistory.BackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnOrderHistory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOrderHistory.FlatAppearance.BorderSize = 0;
            this.btnOrderHistory.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.btnOrderHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOrderHistory.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnOrderHistory.ForeColor = System.Drawing.Color.White;
            this.btnOrderHistory.Location = new System.Drawing.Point(490, 105);
            this.btnOrderHistory.Name = "btnOrderHistory";
            this.btnOrderHistory.Size = new System.Drawing.Size(216, 62);
            this.btnOrderHistory.TabIndex = 4;
            this.btnOrderHistory.Text = "Order History";
            this.btnOrderHistory.UseVisualStyleBackColor = false;
            this.btnOrderHistory.Click += new System.EventHandler(this.BtnOrderHistory_Click);

            this.btnProfile.BackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnProfile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnProfile.FlatAppearance.BorderSize = 0;
            this.btnProfile.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.btnProfile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProfile.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnProfile.ForeColor = System.Drawing.Color.White;
            this.btnProfile.Location = new System.Drawing.Point(28, 190);
            this.btnProfile.Name = "btnProfile";
            this.btnProfile.Size = new System.Drawing.Size(216, 62);
            this.btnProfile.TabIndex = 5;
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
            this.btnCardLogout.Location = new System.Drawing.Point(259, 190);
            this.btnCardLogout.Name = "btnCardLogout";
            this.btnCardLogout.Size = new System.Drawing.Size(216, 62);
            this.btnCardLogout.TabIndex = 6;
            this.btnCardLogout.Text = "Logout";
            this.btnCardLogout.UseVisualStyleBackColor = false;
            this.btnCardLogout.Click += new System.EventHandler(this.BtnLogout_Click);

            this.BackColor = System.Drawing.Color.FromArgb(248, 243, 238);
            this.ClientSize = new System.Drawing.Size(820, 490);
            this.Controls.Add(this.cardPanel);
            this.Controls.Add(this.headerPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "CustomerDashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Coffee Shop Chain - Customer Dashboard";
            this.Load += new System.EventHandler(this.CustomerDashboardForm_Load);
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
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.Button btnCart;
        private System.Windows.Forms.Button btnOrderHistory;
        private System.Windows.Forms.Button btnProfile;
        private System.Windows.Forms.Button btnCardLogout;
    }
}
