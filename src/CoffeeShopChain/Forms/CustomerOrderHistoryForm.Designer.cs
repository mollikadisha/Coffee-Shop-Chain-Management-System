namespace CoffeeShopChain.Forms
{
    partial class CustomerOrderHistoryForm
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
            this.ordersCard = new System.Windows.Forms.Panel();
            this.lblOrdersTitle = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.dgvOrders = new System.Windows.Forms.DataGridView();
            this.itemsCard = new System.Windows.Forms.Panel();
            this.lblOrderItemsHeading = new System.Windows.Forms.Label();
            this.dgvOrderItems = new System.Windows.Forms.DataGridView();
            this.lblError = new System.Windows.Forms.Label();
            this.btnPrintInvoice = new System.Windows.Forms.Button();
            this.btnSaveReceipt = new System.Windows.Forms.Button();
            this.btnBottomBack = new System.Windows.Forms.Button();
            this.headerPanel.SuspendLayout();
            this.ordersCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).BeginInit();
            this.itemsCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrderItems)).BeginInit();
            this.SuspendLayout();

            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.headerPanel.Controls.Add(this.lblHeaderTitle);
            this.headerPanel.Controls.Add(this.lblHeaderSubtitle);
            this.headerPanel.Controls.Add(this.btnHeaderBack);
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
            this.lblHeaderTitle.Size = new System.Drawing.Size(193, 30);
            this.lblHeaderTitle.TabIndex = 0;
            this.lblHeaderTitle.Text = "My Order History";

            this.lblHeaderSubtitle.AutoSize = true;
            this.lblHeaderSubtitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.lblHeaderSubtitle.ForeColor = System.Drawing.Color.FromArgb(248, 243, 238);
            this.lblHeaderSubtitle.Location = new System.Drawing.Point(26, 48);
            this.lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            this.lblHeaderSubtitle.Size = new System.Drawing.Size(506, 19);
            this.lblHeaderSubtitle.TabIndex = 1;
            this.lblHeaderSubtitle.Text = "Select any past order to inspect its purchased items or reprint its invoice";

            this.btnHeaderBack.BackColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.btnHeaderBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHeaderBack.FlatAppearance.BorderSize = 0;
            this.btnHeaderBack.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnHeaderBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHeaderBack.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnHeaderBack.ForeColor = System.Drawing.Color.White;
            this.btnHeaderBack.Location = new System.Drawing.Point(835, 24);
            this.btnHeaderBack.Name = "btnHeaderBack";
            this.btnHeaderBack.Size = new System.Drawing.Size(115, 38);
            this.btnHeaderBack.TabIndex = 2;
            this.btnHeaderBack.Text = "Back";
            this.btnHeaderBack.UseVisualStyleBackColor = false;
            this.btnHeaderBack.Click += new System.EventHandler(this.BtnBack_Click);

            this.ordersCard.BackColor = System.Drawing.Color.White;
            this.ordersCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ordersCard.Controls.Add(this.lblOrdersTitle);
            this.ordersCard.Controls.Add(this.btnRefresh);
            this.ordersCard.Controls.Add(this.dgvOrders);
            this.ordersCard.Location = new System.Drawing.Point(24, 102);
            this.ordersCard.Name = "ordersCard";
            this.ordersCard.Size = new System.Drawing.Size(932, 235);
            this.ordersCard.TabIndex = 1;

            this.lblOrdersTitle.AutoSize = true;
            this.lblOrdersTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblOrdersTitle.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.lblOrdersTitle.Location = new System.Drawing.Point(16, 12);
            this.lblOrdersTitle.Name = "lblOrdersTitle";
            this.lblOrdersTitle.Size = new System.Drawing.Size(102, 21);
            this.lblOrdersTitle.TabIndex = 0;
            this.lblOrdersTitle.Text = "Your Orders";

            this.btnRefresh.BackColor = System.Drawing.Color.White;
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnRefresh.FlatAppearance.BorderSize = 1;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnRefresh.Location = new System.Drawing.Point(806, 8);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(108, 30);
            this.btnRefresh.TabIndex = 1;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.BtnRefresh_Click);

            this.dgvOrders.AllowUserToAddRows = false;
            this.dgvOrders.AllowUserToDeleteRows = false;
            this.dgvOrders.BackgroundColor = System.Drawing.Color.White;
            this.dgvOrders.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvOrders.Location = new System.Drawing.Point(16, 44);
            this.dgvOrders.Name = "dgvOrders";
            this.dgvOrders.ReadOnly = true;
            this.dgvOrders.RowHeadersVisible = false;
            this.dgvOrders.Size = new System.Drawing.Size(898, 176);
            this.dgvOrders.TabIndex = 2;
            this.dgvOrders.SelectionChanged += new System.EventHandler(this.DgvOrders_SelectionChanged);

            this.itemsCard.BackColor = System.Drawing.Color.White;
            this.itemsCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.itemsCard.Controls.Add(this.lblOrderItemsHeading);
            this.itemsCard.Controls.Add(this.dgvOrderItems);
            this.itemsCard.Location = new System.Drawing.Point(24, 349);
            this.itemsCard.Name = "itemsCard";
            this.itemsCard.Size = new System.Drawing.Size(932, 212);
            this.itemsCard.TabIndex = 2;

            this.lblOrderItemsHeading.AutoSize = true;
            this.lblOrderItemsHeading.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblOrderItemsHeading.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.lblOrderItemsHeading.Location = new System.Drawing.Point(16, 12);
            this.lblOrderItemsHeading.Name = "lblOrderItemsHeading";
            this.lblOrderItemsHeading.Size = new System.Drawing.Size(296, 21);
            this.lblOrderItemsHeading.TabIndex = 0;
            this.lblOrderItemsHeading.Text = "Order Items (Select an order above)";

            this.dgvOrderItems.AllowUserToAddRows = false;
            this.dgvOrderItems.AllowUserToDeleteRows = false;
            this.dgvOrderItems.BackgroundColor = System.Drawing.Color.White;
            this.dgvOrderItems.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvOrderItems.Location = new System.Drawing.Point(16, 44);
            this.dgvOrderItems.Name = "dgvOrderItems";
            this.dgvOrderItems.ReadOnly = true;
            this.dgvOrderItems.RowHeadersVisible = false;
            this.dgvOrderItems.Size = new System.Drawing.Size(898, 152);
            this.dgvOrderItems.TabIndex = 1;

            this.lblError.BackColor = System.Drawing.Color.Transparent;
            this.lblError.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.lblError.Location = new System.Drawing.Point(24, 568);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(410, 38);
            this.lblError.TabIndex = 3;
            this.lblError.Visible = false;

            this.btnPrintInvoice.BackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnPrintInvoice.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrintInvoice.FlatAppearance.BorderSize = 0;
            this.btnPrintInvoice.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.btnPrintInvoice.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrintInvoice.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnPrintInvoice.ForeColor = System.Drawing.Color.White;
            this.btnPrintInvoice.Location = new System.Drawing.Point(450, 574);
            this.btnPrintInvoice.Name = "btnPrintInvoice";
            this.btnPrintInvoice.Size = new System.Drawing.Size(200, 44);
            this.btnPrintInvoice.TabIndex = 4;
            this.btnPrintInvoice.Text = "View / Print Invoice";
            this.btnPrintInvoice.UseVisualStyleBackColor = false;
            this.btnPrintInvoice.Click += new System.EventHandler(this.BtnPrintInvoice_Click);

            this.btnSaveReceipt.BackColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.btnSaveReceipt.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveReceipt.FlatAppearance.BorderSize = 0;
            this.btnSaveReceipt.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnSaveReceipt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveReceipt.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnSaveReceipt.ForeColor = System.Drawing.Color.White;
            this.btnSaveReceipt.Location = new System.Drawing.Point(662, 574);
            this.btnSaveReceipt.Name = "btnSaveReceipt";
            this.btnSaveReceipt.Size = new System.Drawing.Size(180, 44);
            this.btnSaveReceipt.TabIndex = 5;
            this.btnSaveReceipt.Text = "Save Receipt (.txt)";
            this.btnSaveReceipt.UseVisualStyleBackColor = false;
            this.btnSaveReceipt.Click += new System.EventHandler(this.BtnSaveReceipt_Click);

            this.btnBottomBack.BackColor = System.Drawing.Color.White;
            this.btnBottomBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBottomBack.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnBottomBack.FlatAppearance.BorderSize = 1;
            this.btnBottomBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBottomBack.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnBottomBack.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnBottomBack.Location = new System.Drawing.Point(854, 574);
            this.btnBottomBack.Name = "btnBottomBack";
            this.btnBottomBack.Size = new System.Drawing.Size(102, 44);
            this.btnBottomBack.TabIndex = 6;
            this.btnBottomBack.Text = "Back";
            this.btnBottomBack.UseVisualStyleBackColor = false;
            this.btnBottomBack.Click += new System.EventHandler(this.BtnBack_Click);

            this.BackColor = System.Drawing.Color.FromArgb(248, 243, 238);
            this.ClientSize = new System.Drawing.Size(980, 640);
            this.Controls.Add(this.ordersCard);
            this.Controls.Add(this.itemsCard);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.btnPrintInvoice);
            this.Controls.Add(this.btnSaveReceipt);
            this.Controls.Add(this.btnBottomBack);
            this.Controls.Add(this.headerPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "CustomerOrderHistoryForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "My Order History & Invoice Reprint";
            this.Load += new System.EventHandler(this.CustomerOrderHistoryForm_Load);
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.ordersCard.ResumeLayout(false);
            this.ordersCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).EndInit();
            this.itemsCard.ResumeLayout(false);
            this.itemsCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrderItems)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblHeaderSubtitle;
        private System.Windows.Forms.Button btnHeaderBack;
        private System.Windows.Forms.Panel ordersCard;
        private System.Windows.Forms.Label lblOrdersTitle;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridView dgvOrders;
        private System.Windows.Forms.Panel itemsCard;
        private System.Windows.Forms.Label lblOrderItemsHeading;
        private System.Windows.Forms.DataGridView dgvOrderItems;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Button btnPrintInvoice;
        private System.Windows.Forms.Button btnSaveReceipt;
        private System.Windows.Forms.Button btnBottomBack;
    }
}
