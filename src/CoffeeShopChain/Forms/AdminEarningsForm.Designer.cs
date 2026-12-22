namespace CoffeeShopChain.Forms
{
    partial class AdminEarningsForm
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
            this.cardOrders = new System.Windows.Forms.Panel();
            this.lblOrdersCaption = new System.Windows.Forms.Label();
            this.lblTotalOrdersValue = new System.Windows.Forms.Label();
            this.cardUnits = new System.Windows.Forms.Panel();
            this.lblUnitsCaption = new System.Windows.Forms.Label();
            this.lblTotalUnitsValue = new System.Windows.Forms.Label();
            this.cardEarnings = new System.Windows.Forms.Panel();
            this.lblEarningsCaption = new System.Windows.Forms.Label();
            this.lblTotalEarningsValue = new System.Windows.Forms.Label();
            this.cardAvg = new System.Windows.Forms.Panel();
            this.lblAvgCaption = new System.Windows.Forms.Label();
            this.lblAvgOrderValue = new System.Windows.Forms.Label();
            this.gridCard = new System.Windows.Forms.Panel();
            this.lblGridTitle = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.dgvSales = new System.Windows.Forms.DataGridView();
            this.headerPanel.SuspendLayout();
            this.cardOrders.SuspendLayout();
            this.cardUnits.SuspendLayout();
            this.cardEarnings.SuspendLayout();
            this.cardAvg.SuspendLayout();
            this.gridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSales)).BeginInit();
            this.SuspendLayout();

            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.headerPanel.Controls.Add(this.lblHeaderTitle);
            this.headerPanel.Controls.Add(this.lblHeaderSubtitle);
            this.headerPanel.Controls.Add(this.btnBack);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Padding = new System.Windows.Forms.Padding(24, 14, 24, 14);
            this.headerPanel.Size = new System.Drawing.Size(980, 86);
            this.headerPanel.TabIndex = 0;

            this.lblHeaderTitle.AutoSize = true;
            this.lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblHeaderTitle.Location = new System.Drawing.Point(24, 14);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.Size = new System.Drawing.Size(329, 30);
            this.lblHeaderTitle.TabIndex = 0;
            this.lblHeaderTitle.Text = "Branch Sales & Earnings Report";

            this.lblHeaderSubtitle.AutoSize = true;
            this.lblHeaderSubtitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.lblHeaderSubtitle.ForeColor = System.Drawing.Color.FromArgb(248, 243, 238);
            this.lblHeaderSubtitle.Location = new System.Drawing.Point(26, 48);
            this.lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            this.lblHeaderSubtitle.Size = new System.Drawing.Size(435, 19);
            this.lblHeaderSubtitle.TabIndex = 1;
            this.lblHeaderSubtitle.Text = "Branch: Assigned Branch - Completed sales isolated to this branch";

            this.btnBack.BackColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.btnBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.Location = new System.Drawing.Point(835, 24);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(115, 38);
            this.btnBack.TabIndex = 2;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.BtnBack_Click);

            this.cardOrders.BackColor = System.Drawing.Color.White;
            this.cardOrders.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardOrders.Controls.Add(this.lblOrdersCaption);
            this.cardOrders.Controls.Add(this.lblTotalOrdersValue);
            this.cardOrders.Location = new System.Drawing.Point(24, 104);
            this.cardOrders.Name = "cardOrders";
            this.cardOrders.Size = new System.Drawing.Size(220, 86);
            this.cardOrders.TabIndex = 1;

            this.lblOrdersCaption.AutoSize = true;
            this.lblOrdersCaption.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblOrdersCaption.ForeColor = System.Drawing.Color.FromArgb(111, 91, 83);
            this.lblOrdersCaption.Location = new System.Drawing.Point(14, 12);
            this.lblOrdersCaption.Name = "lblOrdersCaption";
            this.lblOrdersCaption.Size = new System.Drawing.Size(152, 19);
            this.lblOrdersCaption.TabIndex = 0;
            this.lblOrdersCaption.Text = "Total Orders (COUNT)";

            this.lblTotalOrdersValue.AutoSize = true;
            this.lblTotalOrdersValue.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTotalOrdersValue.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.lblTotalOrdersValue.Location = new System.Drawing.Point(14, 40);
            this.lblTotalOrdersValue.Name = "lblTotalOrdersValue";
            this.lblTotalOrdersValue.Size = new System.Drawing.Size(21, 25);
            this.lblTotalOrdersValue.TabIndex = 1;
            this.lblTotalOrdersValue.Text = "0";

            this.cardUnits.BackColor = System.Drawing.Color.White;
            this.cardUnits.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardUnits.Controls.Add(this.lblUnitsCaption);
            this.cardUnits.Controls.Add(this.lblTotalUnitsValue);
            this.cardUnits.Location = new System.Drawing.Point(261, 104);
            this.cardUnits.Name = "cardUnits";
            this.cardUnits.Size = new System.Drawing.Size(220, 86);
            this.cardUnits.TabIndex = 2;

            this.lblUnitsCaption.AutoSize = true;
            this.lblUnitsCaption.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblUnitsCaption.ForeColor = System.Drawing.Color.FromArgb(111, 91, 83);
            this.lblUnitsCaption.Location = new System.Drawing.Point(14, 12);
            this.lblUnitsCaption.Name = "lblUnitsCaption";
            this.lblUnitsCaption.Size = new System.Drawing.Size(160, 19);
            this.lblUnitsCaption.TabIndex = 0;
            this.lblUnitsCaption.Text = "Total Units Sold (SUM)";

            this.lblTotalUnitsValue.AutoSize = true;
            this.lblTotalUnitsValue.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTotalUnitsValue.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.lblTotalUnitsValue.Location = new System.Drawing.Point(14, 40);
            this.lblTotalUnitsValue.Name = "lblTotalUnitsValue";
            this.lblTotalUnitsValue.Size = new System.Drawing.Size(21, 25);
            this.lblTotalUnitsValue.TabIndex = 1;
            this.lblTotalUnitsValue.Text = "0";

            this.cardEarnings.BackColor = System.Drawing.Color.White;
            this.cardEarnings.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardEarnings.Controls.Add(this.lblEarningsCaption);
            this.cardEarnings.Controls.Add(this.lblTotalEarningsValue);
            this.cardEarnings.Location = new System.Drawing.Point(498, 104);
            this.cardEarnings.Name = "cardEarnings";
            this.cardEarnings.Size = new System.Drawing.Size(228, 86);
            this.cardEarnings.TabIndex = 3;

            this.lblEarningsCaption.AutoSize = true;
            this.lblEarningsCaption.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblEarningsCaption.ForeColor = System.Drawing.Color.FromArgb(111, 91, 83);
            this.lblEarningsCaption.Location = new System.Drawing.Point(14, 12);
            this.lblEarningsCaption.Name = "lblEarningsCaption";
            this.lblEarningsCaption.Size = new System.Drawing.Size(145, 19);
            this.lblEarningsCaption.TabIndex = 0;
            this.lblEarningsCaption.Text = "Total Earnings (BDT)";

            this.lblTotalEarningsValue.AutoSize = true;
            this.lblTotalEarningsValue.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTotalEarningsValue.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.lblTotalEarningsValue.Location = new System.Drawing.Point(14, 40);
            this.lblTotalEarningsValue.Name = "lblTotalEarningsValue";
            this.lblTotalEarningsValue.Size = new System.Drawing.Size(91, 25);
            this.lblTotalEarningsValue.TabIndex = 1;
            this.lblTotalEarningsValue.Text = "BDT 0.00";

            this.cardAvg.BackColor = System.Drawing.Color.White;
            this.cardAvg.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardAvg.Controls.Add(this.lblAvgCaption);
            this.cardAvg.Controls.Add(this.lblAvgOrderValue);
            this.cardAvg.Location = new System.Drawing.Point(743, 104);
            this.cardAvg.Name = "cardAvg";
            this.cardAvg.Size = new System.Drawing.Size(213, 86);
            this.cardAvg.TabIndex = 4;

            this.lblAvgCaption.AutoSize = true;
            this.lblAvgCaption.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblAvgCaption.ForeColor = System.Drawing.Color.FromArgb(111, 91, 83);
            this.lblAvgCaption.Location = new System.Drawing.Point(14, 12);
            this.lblAvgCaption.Name = "lblAvgCaption";
            this.lblAvgCaption.Size = new System.Drawing.Size(159, 19);
            this.lblAvgCaption.TabIndex = 0;
            this.lblAvgCaption.Text = "Avg Order Value (BDT)";

            this.lblAvgOrderValue.AutoSize = true;
            this.lblAvgOrderValue.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblAvgOrderValue.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.lblAvgOrderValue.Location = new System.Drawing.Point(14, 40);
            this.lblAvgOrderValue.Name = "lblAvgOrderValue";
            this.lblAvgOrderValue.Size = new System.Drawing.Size(91, 25);
            this.lblAvgOrderValue.TabIndex = 1;
            this.lblAvgOrderValue.Text = "BDT 0.00";

            this.gridCard.BackColor = System.Drawing.Color.White;
            this.gridCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gridCard.Controls.Add(this.lblGridTitle);
            this.gridCard.Controls.Add(this.btnRefresh);
            this.gridCard.Controls.Add(this.dgvSales);
            this.gridCard.Location = new System.Drawing.Point(24, 206);
            this.gridCard.Name = "gridCard";
            this.gridCard.Size = new System.Drawing.Size(932, 390);
            this.gridCard.TabIndex = 5;

            this.lblGridTitle.AutoSize = true;
            this.lblGridTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblGridTitle.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.lblGridTitle.Location = new System.Drawing.Point(18, 14);
            this.lblGridTitle.Name = "lblGridTitle";
            this.lblGridTitle.Size = new System.Drawing.Size(266, 21);
            this.lblGridTitle.TabIndex = 0;
            this.lblGridTitle.Text = "Detailed Completed Branch Sales";

            this.btnRefresh.BackColor = System.Drawing.Color.White;
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnRefresh.FlatAppearance.BorderSize = 1;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnRefresh.Location = new System.Drawing.Point(782, 10);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(132, 32);
            this.btnRefresh.TabIndex = 1;
            this.btnRefresh.Text = "Refresh Report";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.BtnRefresh_Click);

            this.dgvSales.AllowUserToAddRows = false;
            this.dgvSales.AllowUserToDeleteRows = false;
            this.dgvSales.BackgroundColor = System.Drawing.Color.White;
            this.dgvSales.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvSales.Location = new System.Drawing.Point(18, 52);
            this.dgvSales.Name = "dgvSales";
            this.dgvSales.ReadOnly = true;
            this.dgvSales.RowHeadersVisible = false;
            this.dgvSales.Size = new System.Drawing.Size(896, 320);
            this.dgvSales.TabIndex = 2;

            this.BackColor = System.Drawing.Color.FromArgb(248, 243, 238);
            this.ClientSize = new System.Drawing.Size(980, 620);
            this.Controls.Add(this.cardOrders);
            this.Controls.Add(this.cardUnits);
            this.Controls.Add(this.cardEarnings);
            this.Controls.Add(this.cardAvg);
            this.Controls.Add(this.gridCard);
            this.Controls.Add(this.headerPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "AdminEarningsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Branch Earnings Report";
            this.Load += new System.EventHandler(this.AdminEarningsForm_Load);
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.cardOrders.ResumeLayout(false);
            this.cardOrders.PerformLayout();
            this.cardUnits.ResumeLayout(false);
            this.cardUnits.PerformLayout();
            this.cardEarnings.ResumeLayout(false);
            this.cardEarnings.PerformLayout();
            this.cardAvg.ResumeLayout(false);
            this.cardAvg.PerformLayout();
            this.gridCard.ResumeLayout(false);
            this.gridCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSales)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblHeaderSubtitle;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Panel cardOrders;
        private System.Windows.Forms.Label lblOrdersCaption;
        private System.Windows.Forms.Label lblTotalOrdersValue;
        private System.Windows.Forms.Panel cardUnits;
        private System.Windows.Forms.Label lblUnitsCaption;
        private System.Windows.Forms.Label lblTotalUnitsValue;
        private System.Windows.Forms.Panel cardEarnings;
        private System.Windows.Forms.Label lblEarningsCaption;
        private System.Windows.Forms.Label lblTotalEarningsValue;
        private System.Windows.Forms.Panel cardAvg;
        private System.Windows.Forms.Label lblAvgCaption;
        private System.Windows.Forms.Label lblAvgOrderValue;
        private System.Windows.Forms.Panel gridCard;
        private System.Windows.Forms.Label lblGridTitle;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridView dgvSales;
    }
}
