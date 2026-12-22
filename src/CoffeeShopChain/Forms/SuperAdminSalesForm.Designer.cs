namespace CoffeeShopChain.Forms
{
    partial class SuperAdminSalesForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblHeaderSubtitle;
        private System.Windows.Forms.Button btnHeaderBack;
        private System.Windows.Forms.Panel cardTotalOrders;
        private System.Windows.Forms.Label lblTotalOrdersCap;
        private System.Windows.Forms.Label lblTotalOrdersVal;
        private System.Windows.Forms.Panel cardTotalRevenue;
        private System.Windows.Forms.Label lblTotalRevenueCap;
        private System.Windows.Forms.Label lblTotalRevenueVal;
        private System.Windows.Forms.Panel cardCommission;
        private System.Windows.Forms.Label lblCommissionCap;
        private System.Windows.Forms.Label lblCommissionVal;
        private System.Windows.Forms.Panel cardAvgOrder;
        private System.Windows.Forms.Label lblAvgOrderCap;
        private System.Windows.Forms.Label lblAvgOrderVal;
        private System.Windows.Forms.Panel gridCard;
        private System.Windows.Forms.Label lblGridTitle;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridView dgvShopSales;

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
            this.cardTotalOrders = new System.Windows.Forms.Panel();
            this.lblTotalOrdersCap = new System.Windows.Forms.Label();
            this.lblTotalOrdersVal = new System.Windows.Forms.Label();
            this.cardTotalRevenue = new System.Windows.Forms.Panel();
            this.lblTotalRevenueCap = new System.Windows.Forms.Label();
            this.lblTotalRevenueVal = new System.Windows.Forms.Label();
            this.cardCommission = new System.Windows.Forms.Panel();
            this.lblCommissionCap = new System.Windows.Forms.Label();
            this.lblCommissionVal = new System.Windows.Forms.Label();
            this.cardAvgOrder = new System.Windows.Forms.Panel();
            this.lblAvgOrderCap = new System.Windows.Forms.Label();
            this.lblAvgOrderVal = new System.Windows.Forms.Label();
            this.gridCard = new System.Windows.Forms.Panel();
            this.lblGridTitle = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.dgvShopSales = new System.Windows.Forms.DataGridView();

            this.headerPanel.SuspendLayout();
            this.cardTotalOrders.SuspendLayout();
            this.cardTotalRevenue.SuspendLayout();
            this.cardCommission.SuspendLayout();
            this.cardAvgOrder.SuspendLayout();
            this.gridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvShopSales)).BeginInit();
            this.SuspendLayout();

            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.headerPanel.Controls.Add(this.btnHeaderBack);
            this.headerPanel.Controls.Add(this.lblHeaderSubtitle);
            this.headerPanel.Controls.Add(this.lblHeaderTitle);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(1060, 86);
            this.headerPanel.TabIndex = 0;

            this.lblHeaderTitle.AutoSize = true;
            this.lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblHeaderTitle.Location = new System.Drawing.Point(24, 14);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.Size = new System.Drawing.Size(510, 32);
            this.lblHeaderTitle.TabIndex = 0;
            this.lblHeaderTitle.Text = "Platform-Wide Sales & Commission Dashboard";

            this.lblHeaderSubtitle.AutoSize = true;
            this.lblHeaderSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblHeaderSubtitle.ForeColor = System.Drawing.Color.FromArgb(245, 232, 220);
            this.lblHeaderSubtitle.Location = new System.Drawing.Point(26, 52);
            this.lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            this.lblHeaderSubtitle.Size = new System.Drawing.Size(580, 17);
            this.lblHeaderSubtitle.TabIndex = 1;
            this.lblHeaderSubtitle.Text = "Monitor chain-wide revenue, 10% platform commission, and net branch earnings across all shops";

            this.btnHeaderBack.BackColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.btnHeaderBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHeaderBack.FlatAppearance.BorderSize = 0;
            this.btnHeaderBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHeaderBack.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnHeaderBack.ForeColor = System.Drawing.Color.White;
            this.btnHeaderBack.Location = new System.Drawing.Point(915, 24);
            this.btnHeaderBack.Name = "btnHeaderBack";
            this.btnHeaderBack.Size = new System.Drawing.Size(115, 38);
            this.btnHeaderBack.TabIndex = 2;
            this.btnHeaderBack.Text = "Back";
            this.btnHeaderBack.UseVisualStyleBackColor = false;
            this.btnHeaderBack.Click += new System.EventHandler(this.BtnBack_Click);

            this.cardTotalOrders.BackColor = System.Drawing.Color.White;
            this.cardTotalOrders.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardTotalOrders.Controls.Add(this.lblTotalOrdersVal);
            this.cardTotalOrders.Controls.Add(this.lblTotalOrdersCap);
            this.cardTotalOrders.Location = new System.Drawing.Point(22, 104);
            this.cardTotalOrders.Name = "cardTotalOrders";
            this.cardTotalOrders.Size = new System.Drawing.Size(240, 86);
            this.cardTotalOrders.TabIndex = 1;

            this.lblTotalOrdersCap.AutoSize = true;
            this.lblTotalOrdersCap.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTotalOrdersCap.ForeColor = System.Drawing.Color.FromArgb(110, 90, 82);
            this.lblTotalOrdersCap.Location = new System.Drawing.Point(14, 12);
            this.lblTotalOrdersCap.Name = "lblTotalOrdersCap";
            this.lblTotalOrdersCap.Size = new System.Drawing.Size(150, 17);
            this.lblTotalOrdersCap.TabIndex = 0;
            this.lblTotalOrdersCap.Text = "Total Platform Orders";

            this.lblTotalOrdersVal.AutoSize = true;
            this.lblTotalOrdersVal.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTotalOrdersVal.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.lblTotalOrdersVal.Location = new System.Drawing.Point(14, 40);
            this.lblTotalOrdersVal.Name = "lblTotalOrdersVal";
            this.lblTotalOrdersVal.Size = new System.Drawing.Size(25, 25);
            this.lblTotalOrdersVal.TabIndex = 1;
            this.lblTotalOrdersVal.Text = "0";

            this.cardTotalRevenue.BackColor = System.Drawing.Color.White;
            this.cardTotalRevenue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardTotalRevenue.Controls.Add(this.lblTotalRevenueVal);
            this.cardTotalRevenue.Controls.Add(this.lblTotalRevenueCap);
            this.cardTotalRevenue.Location = new System.Drawing.Point(277, 104);
            this.cardTotalRevenue.Name = "cardTotalRevenue";
            this.cardTotalRevenue.Size = new System.Drawing.Size(248, 86);
            this.cardTotalRevenue.TabIndex = 2;

            this.lblTotalRevenueCap.AutoSize = true;
            this.lblTotalRevenueCap.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTotalRevenueCap.ForeColor = System.Drawing.Color.FromArgb(110, 90, 82);
            this.lblTotalRevenueCap.Location = new System.Drawing.Point(14, 12);
            this.lblTotalRevenueCap.Name = "lblTotalRevenueCap";
            this.lblTotalRevenueCap.Size = new System.Drawing.Size(145, 17);
            this.lblTotalRevenueCap.TabIndex = 0;
            this.lblTotalRevenueCap.Text = "Total Revenue (BDT)";

            this.lblTotalRevenueVal.AutoSize = true;
            this.lblTotalRevenueVal.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTotalRevenueVal.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.lblTotalRevenueVal.Location = new System.Drawing.Point(14, 40);
            this.lblTotalRevenueVal.Name = "lblTotalRevenueVal";
            this.lblTotalRevenueVal.Size = new System.Drawing.Size(100, 25);
            this.lblTotalRevenueVal.TabIndex = 1;
            this.lblTotalRevenueVal.Text = "BDT 0.00";

            this.cardCommission.BackColor = System.Drawing.Color.White;
            this.cardCommission.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardCommission.Controls.Add(this.lblCommissionVal);
            this.cardCommission.Controls.Add(this.lblCommissionCap);
            this.cardCommission.Location = new System.Drawing.Point(540, 104);
            this.cardCommission.Name = "cardCommission";
            this.cardCommission.Size = new System.Drawing.Size(252, 86);
            this.cardCommission.TabIndex = 3;

            this.lblCommissionCap.AutoSize = true;
            this.lblCommissionCap.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCommissionCap.ForeColor = System.Drawing.Color.FromArgb(110, 90, 82);
            this.lblCommissionCap.Location = new System.Drawing.Point(14, 12);
            this.lblCommissionCap.Name = "lblCommissionCap";
            this.lblCommissionCap.Size = new System.Drawing.Size(185, 17);
            this.lblCommissionCap.TabIndex = 0;
            this.lblCommissionCap.Text = "Platform Commission (10%)";

            this.lblCommissionVal.AutoSize = true;
            this.lblCommissionVal.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblCommissionVal.ForeColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.lblCommissionVal.Location = new System.Drawing.Point(14, 40);
            this.lblCommissionVal.Name = "lblCommissionVal";
            this.lblCommissionVal.Size = new System.Drawing.Size(100, 25);
            this.lblCommissionVal.TabIndex = 1;
            this.lblCommissionVal.Text = "BDT 0.00";

            this.cardAvgOrder.BackColor = System.Drawing.Color.White;
            this.cardAvgOrder.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardAvgOrder.Controls.Add(this.lblAvgOrderVal);
            this.cardAvgOrder.Controls.Add(this.lblAvgOrderCap);
            this.cardAvgOrder.Location = new System.Drawing.Point(807, 104);
            this.cardAvgOrder.Name = "cardAvgOrder";
            this.cardAvgOrder.Size = new System.Drawing.Size(231, 86);
            this.cardAvgOrder.TabIndex = 4;

            this.lblAvgOrderCap.AutoSize = true;
            this.lblAvgOrderCap.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblAvgOrderCap.ForeColor = System.Drawing.Color.FromArgb(110, 90, 82);
            this.lblAvgOrderCap.Location = new System.Drawing.Point(14, 12);
            this.lblAvgOrderCap.Name = "lblAvgOrderCap";
            this.lblAvgOrderCap.Size = new System.Drawing.Size(145, 17);
            this.lblAvgOrderCap.TabIndex = 0;
            this.lblAvgOrderCap.Text = "Average Order Value";

            this.lblAvgOrderVal.AutoSize = true;
            this.lblAvgOrderVal.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblAvgOrderVal.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.lblAvgOrderVal.Location = new System.Drawing.Point(14, 40);
            this.lblAvgOrderVal.Name = "lblAvgOrderVal";
            this.lblAvgOrderVal.Size = new System.Drawing.Size(100, 25);
            this.lblAvgOrderVal.TabIndex = 1;
            this.lblAvgOrderVal.Text = "BDT 0.00";

            this.gridCard.BackColor = System.Drawing.Color.White;
            this.gridCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gridCard.Controls.Add(this.dgvShopSales);
            this.gridCard.Controls.Add(this.btnRefresh);
            this.gridCard.Controls.Add(this.lblGridTitle);
            this.gridCard.Location = new System.Drawing.Point(22, 206);
            this.gridCard.Name = "gridCard";
            this.gridCard.Size = new System.Drawing.Size(1016, 390);
            this.gridCard.TabIndex = 5;

            this.lblGridTitle.AutoSize = true;
            this.lblGridTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblGridTitle.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.lblGridTitle.Location = new System.Drawing.Point(16, 14);
            this.lblGridTitle.Name = "lblGridTitle";
            this.lblGridTitle.Size = new System.Drawing.Size(500, 20);
            this.lblGridTitle.TabIndex = 0;
            this.lblGridTitle.Text = "Sales, 10% Platform Commission & 90% Net Earnings Grouped by Shop";

            this.btnRefresh.BackColor = System.Drawing.Color.White;
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnRefresh.FlatAppearance.BorderSize = 1;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnRefresh.Location = new System.Drawing.Point(868, 10);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(130, 32);
            this.btnRefresh.TabIndex = 1;
            this.btnRefresh.Text = "Refresh Data";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.BtnRefresh_Click);

            this.dgvShopSales.AllowUserToAddRows = false;
            this.dgvShopSales.AllowUserToDeleteRows = false;
            this.dgvShopSales.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvShopSales.BackgroundColor = System.Drawing.Color.White;
            this.dgvShopSales.Location = new System.Drawing.Point(16, 52);
            this.dgvShopSales.MultiSelect = false;
            this.dgvShopSales.Name = "dgvShopSales";
            this.dgvShopSales.ReadOnly = true;
            this.dgvShopSales.RowHeadersVisible = false;
            this.dgvShopSales.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvShopSales.Size = new System.Drawing.Size(982, 320);
            this.dgvShopSales.TabIndex = 2;

            this.BackColor = System.Drawing.Color.FromArgb(248, 243, 238);
            this.ClientSize = new System.Drawing.Size(1060, 620);
            this.Controls.Add(this.gridCard);
            this.Controls.Add(this.cardAvgOrder);
            this.Controls.Add(this.cardCommission);
            this.Controls.Add(this.cardTotalRevenue);
            this.Controls.Add(this.cardTotalOrders);
            this.Controls.Add(this.headerPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "SuperAdminSalesForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Super Admin - Platform Sales & 10% Commission";
            this.Load += new System.EventHandler(this.SuperAdminSalesForm_Load);

            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.cardTotalOrders.ResumeLayout(false);
            this.cardTotalOrders.PerformLayout();
            this.cardTotalRevenue.ResumeLayout(false);
            this.cardTotalRevenue.PerformLayout();
            this.cardCommission.ResumeLayout(false);
            this.cardCommission.PerformLayout();
            this.cardAvgOrder.ResumeLayout(false);
            this.cardAvgOrder.PerformLayout();
            this.gridCard.ResumeLayout(false);
            this.gridCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvShopSales)).EndInit();
            this.ResumeLayout(false);
        }
    }
}