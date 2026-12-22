namespace CoffeeShopChain.Forms
{
    partial class AdminOffersForm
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
            this.lblListHeader = new System.Windows.Forms.Label();
            this.dgvOffers = new System.Windows.Forms.DataGridView();
            this.formCard = new System.Windows.Forms.Panel();
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.lblProducts = new System.Windows.Forms.Label();
            this.cmbProducts = new System.Windows.Forms.ComboBox();
            this.lblDiscount = new System.Windows.Forms.Label();
            this.txtDiscountPercent = new System.Windows.Forms.TextBox();
            this.lblStartDate = new System.Windows.Forms.Label();
            this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
            this.lblEndDate = new System.Windows.Forms.Label();
            this.dtpEndDate = new System.Windows.Forms.DateTimePicker();
            this.lblError = new System.Windows.Forms.Label();
            this.btnAddOffer = new System.Windows.Forms.Button();
            this.btnDeleteOffer = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.headerPanel.SuspendLayout();
            this.gridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOffers)).BeginInit();
            this.formCard.SuspendLayout();
            this.SuspendLayout();

            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.headerPanel.Controls.Add(this.lblHeaderTitle);
            this.headerPanel.Controls.Add(this.lblHeaderSubtitle);
            this.headerPanel.Controls.Add(this.btnHeaderBack);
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
            this.lblHeaderTitle.Size = new System.Drawing.Size(400, 30);
            this.lblHeaderTitle.TabIndex = 0;
            this.lblHeaderTitle.Text = "Branch Discount Offers & Promotions";

            this.lblHeaderSubtitle.AutoSize = true;
            this.lblHeaderSubtitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.lblHeaderSubtitle.ForeColor = System.Drawing.Color.FromArgb(248, 243, 238);
            this.lblHeaderSubtitle.Location = new System.Drawing.Point(26, 48);
            this.lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            this.lblHeaderSubtitle.Size = new System.Drawing.Size(446, 19);
            this.lblHeaderSubtitle.TabIndex = 1;
            this.lblHeaderSubtitle.Text = "Branch: Assigned Branch - Create and manage discounts (1%-90%)";

            this.btnHeaderBack.BackColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.btnHeaderBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHeaderBack.FlatAppearance.BorderSize = 0;
            this.btnHeaderBack.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnHeaderBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHeaderBack.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnHeaderBack.ForeColor = System.Drawing.Color.White;
            this.btnHeaderBack.Location = new System.Drawing.Point(875, 24);
            this.btnHeaderBack.Name = "btnHeaderBack";
            this.btnHeaderBack.Size = new System.Drawing.Size(115, 38);
            this.btnHeaderBack.TabIndex = 2;
            this.btnHeaderBack.Text = "Back";
            this.btnHeaderBack.UseVisualStyleBackColor = false;
            this.btnHeaderBack.Click += new System.EventHandler(this.BtnBack_Click);

            this.gridCard.BackColor = System.Drawing.Color.White;
            this.gridCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gridCard.Controls.Add(this.lblListHeader);
            this.gridCard.Controls.Add(this.dgvOffers);
            this.gridCard.Location = new System.Drawing.Point(24, 104);
            this.gridCard.Name = "gridCard";
            this.gridCard.Size = new System.Drawing.Size(630, 472);
            this.gridCard.TabIndex = 1;

            this.lblListHeader.AutoSize = true;
            this.lblListHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblListHeader.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.lblListHeader.Location = new System.Drawing.Point(16, 14);
            this.lblListHeader.Name = "lblListHeader";
            this.lblListHeader.Size = new System.Drawing.Size(188, 21);
            this.lblListHeader.TabIndex = 0;
            this.lblListHeader.Text = "Branch Discount Offers";

            this.dgvOffers.AllowUserToAddRows = false;
            this.dgvOffers.AllowUserToDeleteRows = false;
            this.dgvOffers.BackgroundColor = System.Drawing.Color.White;
            this.dgvOffers.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvOffers.Location = new System.Drawing.Point(16, 48);
            this.dgvOffers.Name = "dgvOffers";
            this.dgvOffers.ReadOnly = true;
            this.dgvOffers.RowHeadersVisible = false;
            this.dgvOffers.Size = new System.Drawing.Size(596, 406);
            this.dgvOffers.TabIndex = 1;
            this.dgvOffers.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvOffers_CellClick);

            this.formCard.BackColor = System.Drawing.Color.White;
            this.formCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.formCard.Controls.Add(this.lblFormTitle);
            this.formCard.Controls.Add(this.lblProducts);
            this.formCard.Controls.Add(this.cmbProducts);
            this.formCard.Controls.Add(this.lblDiscount);
            this.formCard.Controls.Add(this.txtDiscountPercent);
            this.formCard.Controls.Add(this.lblStartDate);
            this.formCard.Controls.Add(this.dtpStartDate);
            this.formCard.Controls.Add(this.lblEndDate);
            this.formCard.Controls.Add(this.dtpEndDate);
            this.formCard.Controls.Add(this.lblError);
            this.formCard.Controls.Add(this.btnAddOffer);
            this.formCard.Controls.Add(this.btnDeleteOffer);
            this.formCard.Controls.Add(this.btnBack);
            this.formCard.Location = new System.Drawing.Point(670, 104);
            this.formCard.Name = "formCard";
            this.formCard.Size = new System.Drawing.Size(326, 472);
            this.formCard.TabIndex = 2;

            this.lblFormTitle.AutoSize = true;
            this.lblFormTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblFormTitle.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.lblFormTitle.Location = new System.Drawing.Point(20, 14);
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.Size = new System.Drawing.Size(179, 21);
            this.lblFormTitle.TabIndex = 0;
            this.lblFormTitle.Text = "Create / Manage Offer";

            this.lblProducts.AutoSize = true;
            this.lblProducts.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblProducts.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.lblProducts.Location = new System.Drawing.Point(20, 52);
            this.lblProducts.Name = "lblProducts";
            this.lblProducts.Size = new System.Drawing.Size(154, 19);
            this.lblProducts.TabIndex = 1;
            this.lblProducts.Text = "Select Branch Product";

            this.cmbProducts.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProducts.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.cmbProducts.Location = new System.Drawing.Point(20, 74);
            this.cmbProducts.Name = "cmbProducts";
            this.cmbProducts.Size = new System.Drawing.Size(284, 27);
            this.cmbProducts.TabIndex = 2;

            this.lblDiscount.AutoSize = true;
            this.lblDiscount.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDiscount.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.lblDiscount.Location = new System.Drawing.Point(20, 114);
            this.lblDiscount.Name = "lblDiscount";
            this.lblDiscount.Size = new System.Drawing.Size(195, 19);
            this.lblDiscount.TabIndex = 3;
            this.lblDiscount.Text = "Discount Percent (1 to 90%)";

            this.txtDiscountPercent.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.txtDiscountPercent.Location = new System.Drawing.Point(20, 136);
            this.txtDiscountPercent.Name = "txtDiscountPercent";
            this.txtDiscountPercent.PlaceholderText = "e.g. 15";
            this.txtDiscountPercent.Size = new System.Drawing.Size(284, 26);
            this.txtDiscountPercent.TabIndex = 4;

            this.lblStartDate.AutoSize = true;
            this.lblStartDate.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblStartDate.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.lblStartDate.Location = new System.Drawing.Point(20, 176);
            this.lblStartDate.Name = "lblStartDate";
            this.lblStartDate.Size = new System.Drawing.Size(74, 19);
            this.lblStartDate.TabIndex = 5;
            this.lblStartDate.Text = "Start Date";

            this.dtpStartDate.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.dtpStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpStartDate.Location = new System.Drawing.Point(20, 198);
            this.dtpStartDate.Name = "dtpStartDate";
            this.dtpStartDate.Size = new System.Drawing.Size(284, 26);
            this.dtpStartDate.TabIndex = 6;

            this.lblEndDate.AutoSize = true;
            this.lblEndDate.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblEndDate.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.lblEndDate.Location = new System.Drawing.Point(20, 238);
            this.lblEndDate.Name = "lblEndDate";
            this.lblEndDate.Size = new System.Drawing.Size(67, 19);
            this.lblEndDate.TabIndex = 7;
            this.lblEndDate.Text = "End Date";

            this.dtpEndDate.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.dtpEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpEndDate.Location = new System.Drawing.Point(20, 260);
            this.dtpEndDate.Name = "dtpEndDate";
            this.dtpEndDate.Size = new System.Drawing.Size(284, 26);
            this.dtpEndDate.TabIndex = 8;

            this.lblError.BackColor = System.Drawing.Color.Transparent;
            this.lblError.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.lblError.Location = new System.Drawing.Point(20, 298);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(284, 38);
            this.lblError.TabIndex = 9;
            this.lblError.Visible = false;

            this.btnAddOffer.BackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnAddOffer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddOffer.FlatAppearance.BorderSize = 0;
            this.btnAddOffer.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.btnAddOffer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddOffer.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnAddOffer.ForeColor = System.Drawing.Color.White;
            this.btnAddOffer.Location = new System.Drawing.Point(20, 344);
            this.btnAddOffer.Name = "btnAddOffer";
            this.btnAddOffer.Size = new System.Drawing.Size(284, 38);
            this.btnAddOffer.TabIndex = 10;
            this.btnAddOffer.Text = "Add Offer";
            this.btnAddOffer.UseVisualStyleBackColor = false;
            this.btnAddOffer.Click += new System.EventHandler(this.BtnAddOffer_Click);

            this.btnDeleteOffer.BackColor = System.Drawing.Color.White;
            this.btnDeleteOffer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteOffer.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.btnDeleteOffer.FlatAppearance.BorderSize = 1;
            this.btnDeleteOffer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteOffer.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnDeleteOffer.ForeColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.btnDeleteOffer.Location = new System.Drawing.Point(20, 388);
            this.btnDeleteOffer.Name = "btnDeleteOffer";
            this.btnDeleteOffer.Size = new System.Drawing.Size(284, 36);
            this.btnDeleteOffer.TabIndex = 11;
            this.btnDeleteOffer.Text = "Delete Selected Offer";
            this.btnDeleteOffer.UseVisualStyleBackColor = false;
            this.btnDeleteOffer.Click += new System.EventHandler(this.BtnDeleteOffer_Click);

            this.btnBack.BackColor = System.Drawing.Color.White;
            this.btnBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBack.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnBack.FlatAppearance.BorderSize = 1;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnBack.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnBack.Location = new System.Drawing.Point(20, 429);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(284, 34);
            this.btnBack.TabIndex = 12;
            this.btnBack.Text = "Back to Branch Dashboard";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.BtnBack_Click);

            this.BackColor = System.Drawing.Color.FromArgb(248, 243, 238);
            this.ClientSize = new System.Drawing.Size(1020, 600);
            this.Controls.Add(this.gridCard);
            this.Controls.Add(this.formCard);
            this.Controls.Add(this.headerPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "AdminOffersForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Discount Offers";
            this.Load += new System.EventHandler(this.AdminOffersForm_Load);
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.gridCard.ResumeLayout(false);
            this.gridCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOffers)).EndInit();
            this.formCard.ResumeLayout(false);
            this.formCard.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblHeaderSubtitle;
        private System.Windows.Forms.Button btnHeaderBack;
        private System.Windows.Forms.Panel gridCard;
        private System.Windows.Forms.Label lblListHeader;
        private System.Windows.Forms.DataGridView dgvOffers;
        private System.Windows.Forms.Panel formCard;
        private System.Windows.Forms.Label lblFormTitle;
        private System.Windows.Forms.Label lblProducts;
        private System.Windows.Forms.ComboBox cmbProducts;
        private System.Windows.Forms.Label lblDiscount;
        private System.Windows.Forms.TextBox txtDiscountPercent;
        private System.Windows.Forms.Label lblStartDate;
        private System.Windows.Forms.DateTimePicker dtpStartDate;
        private System.Windows.Forms.Label lblEndDate;
        private System.Windows.Forms.DateTimePicker dtpEndDate;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Button btnAddOffer;
        private System.Windows.Forms.Button btnDeleteOffer;
        private System.Windows.Forms.Button btnBack;
    }
}
