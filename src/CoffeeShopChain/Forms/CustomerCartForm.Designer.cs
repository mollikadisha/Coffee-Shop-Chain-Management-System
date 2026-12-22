namespace CoffeeShopChain.Forms
{
    partial class CustomerCartForm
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
            this.gridCard = new System.Windows.Forms.Panel();
            this.lblCartHeader = new System.Windows.Forms.Label();
            this.dgvCart = new System.Windows.Forms.DataGridView();
            this.bottomCard = new System.Windows.Forms.Panel();
            this.lblSelectedItem = new System.Windows.Forms.Label();
            this.lblQty = new System.Windows.Forms.Label();
            this.nudUpdateQty = new System.Windows.Forms.NumericUpDown();
            this.btnUpdateQty = new System.Windows.Forms.Button();
            this.btnRemoveItem = new System.Windows.Forms.Button();
            this.lblError = new System.Windows.Forms.Label();
            this.lblGrandTotal = new System.Windows.Forms.Label();
            this.btnCheckout = new System.Windows.Forms.Button();
            this.btnBottomBack = new System.Windows.Forms.Button();
            this.headerPanel.SuspendLayout();
            this.gridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).BeginInit();
            this.bottomCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudUpdateQty)).BeginInit();
            this.SuspendLayout();

            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.headerPanel.Controls.Add(this.lblHeaderTitle);
            this.headerPanel.Controls.Add(this.lblHeaderSubtitle);
            this.headerPanel.Controls.Add(this.btnHeaderBack);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Padding = new System.Windows.Forms.Padding(24, 14, 24, 14);
            this.headerPanel.Size = new System.Drawing.Size(1000, 86);
            this.headerPanel.TabIndex = 0;

            this.lblHeaderTitle.AutoSize = true;
            this.lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblHeaderTitle.Location = new System.Drawing.Point(24, 14);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.Size = new System.Drawing.Size(201, 30);
            this.lblHeaderTitle.TabIndex = 0;
            this.lblHeaderTitle.Text = "My Shopping Cart";

            this.lblHeaderSubtitle.AutoSize = true;
            this.lblHeaderSubtitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.lblHeaderSubtitle.ForeColor = System.Drawing.Color.FromArgb(248, 243, 238);
            this.lblHeaderSubtitle.Location = new System.Drawing.Point(26, 48);
            this.lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            this.lblHeaderSubtitle.Size = new System.Drawing.Size(447, 19);
            this.lblHeaderSubtitle.TabIndex = 1;
            this.lblHeaderSubtitle.Text = "Review your selected items, adjust quantities, or proceed to checkout";

            this.btnHeaderBack.BackColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.btnHeaderBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHeaderBack.FlatAppearance.BorderSize = 0;
            this.btnHeaderBack.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnHeaderBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHeaderBack.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnHeaderBack.ForeColor = System.Drawing.Color.White;
            this.btnHeaderBack.Location = new System.Drawing.Point(855, 24);
            this.btnHeaderBack.Name = "btnHeaderBack";
            this.btnHeaderBack.Size = new System.Drawing.Size(115, 38);
            this.btnHeaderBack.TabIndex = 2;
            this.btnHeaderBack.Text = "Back";
            this.btnHeaderBack.UseVisualStyleBackColor = false;
            this.btnHeaderBack.Click += new System.EventHandler(this.BtnBack_Click);

            this.gridCard.BackColor = System.Drawing.Color.White;
            this.gridCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gridCard.Controls.Add(this.lblCartHeader);
            this.gridCard.Controls.Add(this.dgvCart);
            this.gridCard.Location = new System.Drawing.Point(24, 102);
            this.gridCard.Name = "gridCard";
            this.gridCard.Size = new System.Drawing.Size(952, 345);
            this.gridCard.TabIndex = 1;

            this.lblCartHeader.AutoSize = true;
            this.lblCartHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblCartHeader.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.lblCartHeader.Location = new System.Drawing.Point(16, 14);
            this.lblCartHeader.Name = "lblCartHeader";
            this.lblCartHeader.Size = new System.Drawing.Size(556, 21);
            this.lblCartHeader.TabIndex = 0;
            this.lblCartHeader.Text = "Items Currently in Your Cart (Active Discounts Automatically Applied)";

            this.dgvCart.AllowUserToAddRows = false;
            this.dgvCart.AllowUserToDeleteRows = false;
            this.dgvCart.BackgroundColor = System.Drawing.Color.White;
            this.dgvCart.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvCart.Location = new System.Drawing.Point(16, 48);
            this.dgvCart.Name = "dgvCart";
            this.dgvCart.ReadOnly = true;
            this.dgvCart.RowHeadersVisible = false;
            this.dgvCart.Size = new System.Drawing.Size(918, 280);
            this.dgvCart.TabIndex = 1;
            this.dgvCart.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvCart_CellClick);

            this.bottomCard.BackColor = System.Drawing.Color.White;
            this.bottomCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.bottomCard.Controls.Add(this.lblSelectedItem);
            this.bottomCard.Controls.Add(this.lblQty);
            this.bottomCard.Controls.Add(this.nudUpdateQty);
            this.bottomCard.Controls.Add(this.btnUpdateQty);
            this.bottomCard.Controls.Add(this.btnRemoveItem);
            this.bottomCard.Controls.Add(this.lblError);
            this.bottomCard.Controls.Add(this.lblGrandTotal);
            this.bottomCard.Controls.Add(this.btnCheckout);
            this.bottomCard.Controls.Add(this.btnBottomBack);
            this.bottomCard.Location = new System.Drawing.Point(24, 460);
            this.bottomCard.Name = "bottomCard";
            this.bottomCard.Size = new System.Drawing.Size(952, 130);
            this.bottomCard.TabIndex = 2;

            this.lblSelectedItem.AutoSize = true;
            this.lblSelectedItem.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSelectedItem.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.lblSelectedItem.Location = new System.Drawing.Point(18, 14);
            this.lblSelectedItem.Name = "lblSelectedItem";
            this.lblSelectedItem.Size = new System.Drawing.Size(492, 19);
            this.lblSelectedItem.TabIndex = 0;
            this.lblSelectedItem.Text = "Selected Cart Item: (Click a row above to update quantity or remove)";

            this.lblQty.AutoSize = true;
            this.lblQty.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblQty.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.lblQty.Location = new System.Drawing.Point(18, 54);
            this.lblQty.Name = "lblQty";
            this.lblQty.Size = new System.Drawing.Size(67, 19);
            this.lblQty.TabIndex = 1;
            this.lblQty.Text = "New Qty:";

            this.nudUpdateQty.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.nudUpdateQty.Location = new System.Drawing.Point(92, 50);
            this.nudUpdateQty.Maximum = new decimal(new int[] { 999, 0, 0, 0 });
            this.nudUpdateQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudUpdateQty.Name = "nudUpdateQty";
            this.nudUpdateQty.Size = new System.Drawing.Size(80, 26);
            this.nudUpdateQty.TabIndex = 2;
            this.nudUpdateQty.Value = new decimal(new int[] { 1, 0, 0, 0 });

            this.btnUpdateQty.BackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnUpdateQty.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdateQty.FlatAppearance.BorderSize = 0;
            this.btnUpdateQty.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.btnUpdateQty.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateQty.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnUpdateQty.ForeColor = System.Drawing.Color.White;
            this.btnUpdateQty.Location = new System.Drawing.Point(184, 45);
            this.btnUpdateQty.Name = "btnUpdateQty";
            this.btnUpdateQty.Size = new System.Drawing.Size(155, 38);
            this.btnUpdateQty.TabIndex = 3;
            this.btnUpdateQty.Text = "Update Quantity";
            this.btnUpdateQty.UseVisualStyleBackColor = false;
            this.btnUpdateQty.Click += new System.EventHandler(this.BtnUpdateQty_Click);

            this.btnRemoveItem.BackColor = System.Drawing.Color.White;
            this.btnRemoveItem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRemoveItem.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.btnRemoveItem.FlatAppearance.BorderSize = 1;
            this.btnRemoveItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveItem.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnRemoveItem.ForeColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.btnRemoveItem.Location = new System.Drawing.Point(350, 45);
            this.btnRemoveItem.Name = "btnRemoveItem";
            this.btnRemoveItem.Size = new System.Drawing.Size(185, 38);
            this.btnRemoveItem.TabIndex = 4;
            this.btnRemoveItem.Text = "Remove Selected Item";
            this.btnRemoveItem.UseVisualStyleBackColor = false;
            this.btnRemoveItem.Click += new System.EventHandler(this.BtnRemoveItem_Click);

            this.lblError.BackColor = System.Drawing.Color.Transparent;
            this.lblError.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.lblError.Location = new System.Drawing.Point(18, 88);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(520, 38);
            this.lblError.TabIndex = 5;
            this.lblError.Visible = false;

            this.lblGrandTotal.AutoSize = true;
            this.lblGrandTotal.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblGrandTotal.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.lblGrandTotal.Location = new System.Drawing.Point(620, 14);
            this.lblGrandTotal.Name = "lblGrandTotal";
            this.lblGrandTotal.Size = new System.Drawing.Size(222, 28);
            this.lblGrandTotal.TabIndex = 6;
            this.lblGrandTotal.Text = "Grand Total: BDT 0.00";

            this.btnCheckout.BackColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.btnCheckout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCheckout.FlatAppearance.BorderSize = 0;
            this.btnCheckout.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnCheckout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCheckout.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnCheckout.ForeColor = System.Drawing.Color.White;
            this.btnCheckout.Location = new System.Drawing.Point(620, 56);
            this.btnCheckout.Name = "btnCheckout";
            this.btnCheckout.Size = new System.Drawing.Size(212, 46);
            this.btnCheckout.TabIndex = 7;
            this.btnCheckout.Text = "Proceed to Checkout";
            this.btnCheckout.UseVisualStyleBackColor = false;
            this.btnCheckout.Click += new System.EventHandler(this.BtnCheckout_Click);

            this.btnBottomBack.BackColor = System.Drawing.Color.White;
            this.btnBottomBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBottomBack.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnBottomBack.FlatAppearance.BorderSize = 1;
            this.btnBottomBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBottomBack.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnBottomBack.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnBottomBack.Location = new System.Drawing.Point(842, 56);
            this.btnBottomBack.Name = "btnBottomBack";
            this.btnBottomBack.Size = new System.Drawing.Size(92, 46);
            this.btnBottomBack.TabIndex = 8;
            this.btnBottomBack.Text = "Back";
            this.btnBottomBack.UseVisualStyleBackColor = false;
            this.btnBottomBack.Click += new System.EventHandler(this.BtnBack_Click);

            this.BackColor = System.Drawing.Color.FromArgb(248, 243, 238);
            this.ClientSize = new System.Drawing.Size(1000, 610);
            this.Controls.Add(this.gridCard);
            this.Controls.Add(this.bottomCard);
            this.Controls.Add(this.headerPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "CustomerCartForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "My Shopping Cart";
            this.Load += new System.EventHandler(this.CustomerCartForm_Load);
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.gridCard.ResumeLayout(false);
            this.gridCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).EndInit();
            this.bottomCard.ResumeLayout(false);
            this.bottomCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudUpdateQty)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblHeaderSubtitle;
        private System.Windows.Forms.Button btnHeaderBack;
        private System.Windows.Forms.Panel gridCard;
        private System.Windows.Forms.Label lblCartHeader;
        private System.Windows.Forms.DataGridView dgvCart;
        private System.Windows.Forms.Panel bottomCard;
        private System.Windows.Forms.Label lblSelectedItem;
        private System.Windows.Forms.Label lblQty;
        private System.Windows.Forms.NumericUpDown nudUpdateQty;
        private System.Windows.Forms.Button btnUpdateQty;
        private System.Windows.Forms.Button btnRemoveItem;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Label lblGrandTotal;
        private System.Windows.Forms.Button btnCheckout;
        private System.Windows.Forms.Button btnBottomBack;
    }
}
