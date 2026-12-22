namespace CoffeeShopChain.Forms
{
    partial class AdminInventoryForm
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
            this.pnlAlertBanner = new System.Windows.Forms.Panel();
            this.lblAlertBanner = new System.Windows.Forms.Label();
            this.gridCard = new System.Windows.Forms.Panel();
            this.dgvInventory = new System.Windows.Forms.DataGridView();
            this.actionCard = new System.Windows.Forms.Panel();
            this.lblSelectedProduct = new System.Windows.Forms.Label();
            this.btnRestockTen = new System.Windows.Forms.Button();
            this.lblSetStock = new System.Windows.Forms.Label();
            this.txtNewStock = new System.Windows.Forms.TextBox();
            this.btnUpdateStock = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblError = new System.Windows.Forms.Label();
            this.headerPanel.SuspendLayout();
            this.pnlAlertBanner.SuspendLayout();
            this.gridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventory)).BeginInit();
            this.actionCard.SuspendLayout();
            this.SuspendLayout();

            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.headerPanel.Controls.Add(this.lblHeaderTitle);
            this.headerPanel.Controls.Add(this.lblHeaderSubtitle);
            this.headerPanel.Controls.Add(this.btnBack);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Padding = new System.Windows.Forms.Padding(24, 14, 24, 14);
            this.headerPanel.Size = new System.Drawing.Size(960, 86);
            this.headerPanel.TabIndex = 0;

            this.lblHeaderTitle.AutoSize = true;
            this.lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblHeaderTitle.Location = new System.Drawing.Point(24, 14);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.Size = new System.Drawing.Size(377, 30);
            this.lblHeaderTitle.TabIndex = 0;
            this.lblHeaderTitle.Text = "Stock & Low-Stock Alert Dashboard";

            this.lblHeaderSubtitle.AutoSize = true;
            this.lblHeaderSubtitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.lblHeaderSubtitle.ForeColor = System.Drawing.Color.FromArgb(248, 243, 238);
            this.lblHeaderSubtitle.Location = new System.Drawing.Point(26, 48);
            this.lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            this.lblHeaderSubtitle.Size = new System.Drawing.Size(427, 19);
            this.lblHeaderSubtitle.TabIndex = 1;
            this.lblHeaderSubtitle.Text = "Branch: Assigned Branch - Monitor stock levels and restock items";

            this.btnBack.BackColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.btnBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.Location = new System.Drawing.Point(815, 24);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(115, 38);
            this.btnBack.TabIndex = 2;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.BtnBack_Click);

            this.pnlAlertBanner.BackColor = System.Drawing.Color.FromArgb(255, 226, 226);
            this.pnlAlertBanner.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlAlertBanner.Controls.Add(this.lblAlertBanner);
            this.pnlAlertBanner.Location = new System.Drawing.Point(26, 102);
            this.pnlAlertBanner.Name = "pnlAlertBanner";
            this.pnlAlertBanner.Size = new System.Drawing.Size(908, 46);
            this.pnlAlertBanner.TabIndex = 1;

            this.lblAlertBanner.AutoSize = true;
            this.lblAlertBanner.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblAlertBanner.ForeColor = System.Drawing.Color.FromArgb(155, 28, 28);
            this.lblAlertBanner.Location = new System.Drawing.Point(16, 11);
            this.lblAlertBanner.Name = "lblAlertBanner";
            this.lblAlertBanner.Size = new System.Drawing.Size(222, 21);
            this.lblAlertBanner.TabIndex = 0;
            this.lblAlertBanner.Text = "Checking branch inventory...";

            this.gridCard.BackColor = System.Drawing.Color.White;
            this.gridCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gridCard.Controls.Add(this.dgvInventory);
            this.gridCard.Location = new System.Drawing.Point(26, 160);
            this.gridCard.Name = "gridCard";
            this.gridCard.Size = new System.Drawing.Size(908, 320);
            this.gridCard.TabIndex = 2;

            this.dgvInventory.AllowUserToAddRows = false;
            this.dgvInventory.AllowUserToDeleteRows = false;
            this.dgvInventory.BackgroundColor = System.Drawing.Color.White;
            this.dgvInventory.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvInventory.Location = new System.Drawing.Point(14, 14);
            this.dgvInventory.Name = "dgvInventory";
            this.dgvInventory.ReadOnly = true;
            this.dgvInventory.RowHeadersVisible = false;
            this.dgvInventory.Size = new System.Drawing.Size(878, 290);
            this.dgvInventory.TabIndex = 0;
            this.dgvInventory.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.DgvInventory_DataBindingComplete);
            this.dgvInventory.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvInventory_CellClick);

            this.actionCard.BackColor = System.Drawing.Color.White;
            this.actionCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.actionCard.Controls.Add(this.lblSelectedProduct);
            this.actionCard.Controls.Add(this.btnRestockTen);
            this.actionCard.Controls.Add(this.lblSetStock);
            this.actionCard.Controls.Add(this.txtNewStock);
            this.actionCard.Controls.Add(this.btnUpdateStock);
            this.actionCard.Controls.Add(this.btnRefresh);
            this.actionCard.Controls.Add(this.lblError);
            this.actionCard.Location = new System.Drawing.Point(26, 492);
            this.actionCard.Name = "actionCard";
            this.actionCard.Size = new System.Drawing.Size(908, 106);
            this.actionCard.TabIndex = 3;

            this.lblSelectedProduct.AutoSize = true;
            this.lblSelectedProduct.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSelectedProduct.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.lblSelectedProduct.Location = new System.Drawing.Point(18, 14);
            this.lblSelectedProduct.Name = "lblSelectedProduct";
            this.lblSelectedProduct.Size = new System.Drawing.Size(447, 19);
            this.lblSelectedProduct.TabIndex = 0;
            this.lblSelectedProduct.Text = "Selected Item: (Click a row above to restock or update stock)";

            this.btnRestockTen.BackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnRestockTen.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRestockTen.FlatAppearance.BorderSize = 0;
            this.btnRestockTen.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.btnRestockTen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRestockTen.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnRestockTen.ForeColor = System.Drawing.Color.White;
            this.btnRestockTen.Location = new System.Drawing.Point(18, 46);
            this.btnRestockTen.Name = "btnRestockTen";
            this.btnRestockTen.Size = new System.Drawing.Size(190, 40);
            this.btnRestockTen.TabIndex = 1;
            this.btnRestockTen.Text = "Quick Restock (+10)";
            this.btnRestockTen.UseVisualStyleBackColor = false;
            this.btnRestockTen.Click += new System.EventHandler(this.BtnRestockTen_Click);

            this.lblSetStock.AutoSize = true;
            this.lblSetStock.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSetStock.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.lblSetStock.Location = new System.Drawing.Point(232, 56);
            this.lblSetStock.Name = "lblSetStock";
            this.lblSetStock.Size = new System.Drawing.Size(111, 19);
            this.lblSetStock.TabIndex = 2;
            this.lblSetStock.Text = "Set Exact Stock:";

            this.txtNewStock.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.txtNewStock.Location = new System.Drawing.Point(352, 52);
            this.txtNewStock.Name = "txtNewStock";
            this.txtNewStock.Size = new System.Drawing.Size(95, 26);
            this.txtNewStock.TabIndex = 3;

            this.btnUpdateStock.BackColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.btnUpdateStock.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdateStock.FlatAppearance.BorderSize = 0;
            this.btnUpdateStock.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnUpdateStock.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateStock.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnUpdateStock.ForeColor = System.Drawing.Color.White;
            this.btnUpdateStock.Location = new System.Drawing.Point(458, 46);
            this.btnUpdateStock.Name = "btnUpdateStock";
            this.btnUpdateStock.Size = new System.Drawing.Size(150, 40);
            this.btnUpdateStock.TabIndex = 4;
            this.btnUpdateStock.Text = "Update Stock";
            this.btnUpdateStock.UseVisualStyleBackColor = false;
            this.btnUpdateStock.Click += new System.EventHandler(this.BtnUpdateStock_Click);

            this.btnRefresh.BackColor = System.Drawing.Color.White;
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnRefresh.FlatAppearance.BorderSize = 1;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnRefresh.Location = new System.Drawing.Point(786, 46);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(104, 40);
            this.btnRefresh.TabIndex = 5;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.BtnRefresh_Click);

            this.lblError.BackColor = System.Drawing.Color.Transparent;
            this.lblError.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.lblError.Location = new System.Drawing.Point(622, 46);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(155, 38);
            this.lblError.TabIndex = 6;
            this.lblError.Visible = false;

            this.BackColor = System.Drawing.Color.FromArgb(248, 243, 238);
            this.ClientSize = new System.Drawing.Size(960, 620);
            this.Controls.Add(this.pnlAlertBanner);
            this.Controls.Add(this.gridCard);
            this.Controls.Add(this.actionCard);
            this.Controls.Add(this.headerPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "AdminInventoryForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Stock & Low-Stock Alerts";
            this.Load += new System.EventHandler(this.AdminInventoryForm_Load);
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.pnlAlertBanner.ResumeLayout(false);
            this.pnlAlertBanner.PerformLayout();
            this.gridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventory)).EndInit();
            this.actionCard.ResumeLayout(false);
            this.actionCard.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblHeaderSubtitle;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Panel pnlAlertBanner;
        private System.Windows.Forms.Label lblAlertBanner;
        private System.Windows.Forms.Panel gridCard;
        private System.Windows.Forms.DataGridView dgvInventory;
        private System.Windows.Forms.Panel actionCard;
        private System.Windows.Forms.Label lblSelectedProduct;
        private System.Windows.Forms.Button btnRestockTen;
        private System.Windows.Forms.Label lblSetStock;
        private System.Windows.Forms.TextBox txtNewStock;
        private System.Windows.Forms.Button btnUpdateStock;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lblError;
    }
}
