namespace CoffeeShopChain.Forms
{
    partial class CustomerBrowseForm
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
            this.filterCard = new System.Windows.Forms.Panel();
            this.lblKeyword = new System.Windows.Forms.Label();
            this.txtKeyword = new System.Windows.Forms.TextBox();
            this.btnApply = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.lblCat = new System.Windows.Forms.Label();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.lblLoc = new System.Windows.Forms.Label();
            this.cmbLocation = new System.Windows.Forms.ComboBox();
            this.lblPrice = new System.Windows.Forms.Label();
            this.cmbPriceRange = new System.Windows.Forms.ComboBox();
            this.lblAvail = new System.Windows.Forms.Label();
            this.cmbAvailability = new System.Windows.Forms.ComboBox();
            this.gridCard = new System.Windows.Forms.Panel();
            this.dgvProducts = new System.Windows.Forms.DataGridView();
            this.lblError = new System.Windows.Forms.Label();
            this.btnViewDetails = new System.Windows.Forms.Button();
            this.btnQuickAdd = new System.Windows.Forms.Button();
            this.btnGoToCart = new System.Windows.Forms.Button();
            this.btnBottomBack = new System.Windows.Forms.Button();
            this.headerPanel.SuspendLayout();
            this.filterCard.SuspendLayout();
            this.gridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
            this.SuspendLayout();

            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.headerPanel.Controls.Add(this.lblHeaderTitle);
            this.headerPanel.Controls.Add(this.lblHeaderSubtitle);
            this.headerPanel.Controls.Add(this.btnHeaderBack);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Padding = new System.Windows.Forms.Padding(24, 14, 24, 14);
            this.headerPanel.Size = new System.Drawing.Size(1080, 86);
            this.headerPanel.TabIndex = 0;

            this.lblHeaderTitle.AutoSize = true;
            this.lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblHeaderTitle.Location = new System.Drawing.Point(24, 14);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.Size = new System.Drawing.Size(316, 30);
            this.lblHeaderTitle.TabIndex = 0;
            this.lblHeaderTitle.Text = "Browse Menu & Active Offers";

            this.lblHeaderSubtitle.AutoSize = true;
            this.lblHeaderSubtitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.lblHeaderSubtitle.ForeColor = System.Drawing.Color.FromArgb(248, 243, 238);
            this.lblHeaderSubtitle.Location = new System.Drawing.Point(26, 48);
            this.lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            this.lblHeaderSubtitle.Size = new System.Drawing.Size(511, 19);
            this.lblHeaderSubtitle.TabIndex = 1;
            this.lblHeaderSubtitle.Text = "Explore coffee, pastries, and live discounts across all active Bean & Brew branches";

            this.btnHeaderBack.BackColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.btnHeaderBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHeaderBack.FlatAppearance.BorderSize = 0;
            this.btnHeaderBack.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnHeaderBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHeaderBack.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnHeaderBack.ForeColor = System.Drawing.Color.White;
            this.btnHeaderBack.Location = new System.Drawing.Point(935, 24);
            this.btnHeaderBack.Name = "btnHeaderBack";
            this.btnHeaderBack.Size = new System.Drawing.Size(115, 38);
            this.btnHeaderBack.TabIndex = 2;
            this.btnHeaderBack.Text = "Back";
            this.btnHeaderBack.UseVisualStyleBackColor = false;
            this.btnHeaderBack.Click += new System.EventHandler(this.BtnBack_Click);

            this.filterCard.BackColor = System.Drawing.Color.White;
            this.filterCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.filterCard.Controls.Add(this.lblKeyword);
            this.filterCard.Controls.Add(this.txtKeyword);
            this.filterCard.Controls.Add(this.btnApply);
            this.filterCard.Controls.Add(this.btnReset);
            this.filterCard.Controls.Add(this.lblCat);
            this.filterCard.Controls.Add(this.cmbCategory);
            this.filterCard.Controls.Add(this.lblLoc);
            this.filterCard.Controls.Add(this.cmbLocation);
            this.filterCard.Controls.Add(this.lblPrice);
            this.filterCard.Controls.Add(this.cmbPriceRange);
            this.filterCard.Controls.Add(this.lblAvail);
            this.filterCard.Controls.Add(this.cmbAvailability);
            this.filterCard.Location = new System.Drawing.Point(22, 100);
            this.filterCard.Name = "filterCard";
            this.filterCard.Size = new System.Drawing.Size(1036, 126);
            this.filterCard.TabIndex = 1;

            this.lblKeyword.AutoSize = true;
            this.lblKeyword.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblKeyword.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.lblKeyword.Location = new System.Drawing.Point(16, 16);
            this.lblKeyword.Name = "lblKeyword";
            this.lblKeyword.Size = new System.Drawing.Size(256, 19);
            this.lblKeyword.TabIndex = 0;
            this.lblKeyword.Text = "Keyword Search (Name / Description):";

            this.txtKeyword.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.txtKeyword.Location = new System.Drawing.Point(282, 13);
            this.txtKeyword.Name = "txtKeyword";
            this.txtKeyword.PlaceholderText = "Search espresso, latte, mocha, muffin...";
            this.txtKeyword.Size = new System.Drawing.Size(420, 26);
            this.txtKeyword.TabIndex = 1;
            this.txtKeyword.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TxtKeyword_KeyDown);

            this.btnApply.BackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnApply.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnApply.FlatAppearance.BorderSize = 0;
            this.btnApply.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.btnApply.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApply.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnApply.ForeColor = System.Drawing.Color.White;
            this.btnApply.Location = new System.Drawing.Point(718, 10);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(146, 34);
            this.btnApply.TabIndex = 2;
            this.btnApply.Text = "Apply Filters";
            this.btnApply.UseVisualStyleBackColor = false;
            this.btnApply.Click += new System.EventHandler(this.BtnApply_Click);

            this.btnReset.BackColor = System.Drawing.Color.White;
            this.btnReset.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReset.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnReset.FlatAppearance.BorderSize = 1;
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnReset.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnReset.Location = new System.Drawing.Point(874, 10);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(144, 34);
            this.btnReset.TabIndex = 3;
            this.btnReset.Text = "Reset Filters";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.BtnReset_Click);

            this.lblCat.AutoSize = true;
            this.lblCat.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCat.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.lblCat.Location = new System.Drawing.Point(16, 56);
            this.lblCat.Name = "lblCat";
            this.lblCat.Size = new System.Drawing.Size(83, 19);
            this.lblCat.TabIndex = 4;
            this.lblCat.Text = "1) Category";

            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.cmbCategory.Location = new System.Drawing.Point(16, 78);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(232, 27);
            this.cmbCategory.TabIndex = 5;
            this.cmbCategory.SelectedIndexChanged += new System.EventHandler(this.FilterCombo_SelectedIndexChanged);

            this.lblLoc.AutoSize = true;
            this.lblLoc.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblLoc.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.lblLoc.Location = new System.Drawing.Point(268, 56);
            this.lblLoc.Name = "lblLoc";
            this.lblLoc.Size = new System.Drawing.Size(138, 19);
            this.lblLoc.TabIndex = 6;
            this.lblLoc.Text = "2) Branch / Location";

            this.cmbLocation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLocation.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.cmbLocation.Location = new System.Drawing.Point(268, 78);
            this.cmbLocation.Name = "cmbLocation";
            this.cmbLocation.Size = new System.Drawing.Size(232, 27);
            this.cmbLocation.TabIndex = 7;
            this.cmbLocation.SelectedIndexChanged += new System.EventHandler(this.FilterCombo_SelectedIndexChanged);

            this.lblPrice.AutoSize = true;
            this.lblPrice.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPrice.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.lblPrice.Location = new System.Drawing.Point(520, 56);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(102, 19);
            this.lblPrice.TabIndex = 8;
            this.lblPrice.Text = "3) Price Range";

            this.cmbPriceRange.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPriceRange.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.cmbPriceRange.Items.AddRange(new object[] { "All", "Under 200 BDT", "200 - 300 BDT", "Above 300 BDT" });
            this.cmbPriceRange.Location = new System.Drawing.Point(520, 78);
            this.cmbPriceRange.Name = "cmbPriceRange";
            this.cmbPriceRange.Size = new System.Drawing.Size(240, 27);
            this.cmbPriceRange.TabIndex = 9;
            this.cmbPriceRange.SelectedIndexChanged += new System.EventHandler(this.FilterCombo_SelectedIndexChanged);

            this.lblAvail.AutoSize = true;
            this.lblAvail.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblAvail.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.lblAvail.Location = new System.Drawing.Point(780, 56);
            this.lblAvail.Name = "lblAvail";
            this.lblAvail.Size = new System.Drawing.Size(159, 19);
            this.lblAvail.TabIndex = 10;
            this.lblAvail.Text = "4) Availability & Offers";

            this.cmbAvailability.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAvailability.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.cmbAvailability.Items.AddRange(new object[] { "All", "In Stock Only", "Active Offers Only" });
            this.cmbAvailability.Location = new System.Drawing.Point(780, 78);
            this.cmbAvailability.Name = "cmbAvailability";
            this.cmbAvailability.Size = new System.Drawing.Size(238, 27);
            this.cmbAvailability.TabIndex = 11;
            this.cmbAvailability.SelectedIndexChanged += new System.EventHandler(this.FilterCombo_SelectedIndexChanged);

            this.gridCard.BackColor = System.Drawing.Color.White;
            this.gridCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gridCard.Controls.Add(this.dgvProducts);
            this.gridCard.Location = new System.Drawing.Point(22, 238);
            this.gridCard.Name = "gridCard";
            this.gridCard.Size = new System.Drawing.Size(1036, 326);
            this.gridCard.TabIndex = 2;

            this.dgvProducts.AllowUserToAddRows = false;
            this.dgvProducts.AllowUserToDeleteRows = false;
            this.dgvProducts.BackgroundColor = System.Drawing.Color.White;
            this.dgvProducts.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvProducts.Location = new System.Drawing.Point(14, 14);
            this.dgvProducts.Name = "dgvProducts";
            this.dgvProducts.ReadOnly = true;
            this.dgvProducts.RowHeadersVisible = false;
            this.dgvProducts.Size = new System.Drawing.Size(1006, 296);
            this.dgvProducts.TabIndex = 0;
            this.dgvProducts.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvProducts_CellDoubleClick);

            this.lblError.BackColor = System.Drawing.Color.Transparent;
            this.lblError.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.lblError.Location = new System.Drawing.Point(22, 570);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(390, 38);
            this.lblError.TabIndex = 3;
            this.lblError.Visible = false;

            this.btnViewDetails.BackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnViewDetails.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViewDetails.FlatAppearance.BorderSize = 0;
            this.btnViewDetails.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.btnViewDetails.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewDetails.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnViewDetails.ForeColor = System.Drawing.Color.White;
            this.btnViewDetails.Location = new System.Drawing.Point(422, 578);
            this.btnViewDetails.Name = "btnViewDetails";
            this.btnViewDetails.Size = new System.Drawing.Size(210, 44);
            this.btnViewDetails.TabIndex = 4;
            this.btnViewDetails.Text = "View Details & Reviews";
            this.btnViewDetails.UseVisualStyleBackColor = false;
            this.btnViewDetails.Click += new System.EventHandler(this.BtnViewDetails_Click);

            this.btnQuickAdd.BackColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.btnQuickAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQuickAdd.FlatAppearance.BorderSize = 0;
            this.btnQuickAdd.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnQuickAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuickAdd.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnQuickAdd.ForeColor = System.Drawing.Color.White;
            this.btnQuickAdd.Location = new System.Drawing.Point(644, 578);
            this.btnQuickAdd.Name = "btnQuickAdd";
            this.btnQuickAdd.Size = new System.Drawing.Size(190, 44);
            this.btnQuickAdd.TabIndex = 5;
            this.btnQuickAdd.Text = "Add to Cart (Qty 1)";
            this.btnQuickAdd.UseVisualStyleBackColor = false;
            this.btnQuickAdd.Click += new System.EventHandler(this.BtnQuickAdd_Click);

            this.btnGoToCart.BackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnGoToCart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGoToCart.FlatAppearance.BorderSize = 0;
            this.btnGoToCart.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.btnGoToCart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGoToCart.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnGoToCart.ForeColor = System.Drawing.Color.White;
            this.btnGoToCart.Location = new System.Drawing.Point(846, 578);
            this.btnGoToCart.Name = "btnGoToCart";
            this.btnGoToCart.Size = new System.Drawing.Size(115, 44);
            this.btnGoToCart.TabIndex = 6;
            this.btnGoToCart.Text = "Go to Cart";
            this.btnGoToCart.UseVisualStyleBackColor = false;
            this.btnGoToCart.Click += new System.EventHandler(this.BtnGoToCart_Click);

            this.btnBottomBack.BackColor = System.Drawing.Color.White;
            this.btnBottomBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBottomBack.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnBottomBack.FlatAppearance.BorderSize = 1;
            this.btnBottomBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBottomBack.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnBottomBack.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnBottomBack.Location = new System.Drawing.Point(971, 578);
            this.btnBottomBack.Name = "btnBottomBack";
            this.btnBottomBack.Size = new System.Drawing.Size(87, 44);
            this.btnBottomBack.TabIndex = 7;
            this.btnBottomBack.Text = "Back";
            this.btnBottomBack.UseVisualStyleBackColor = false;
            this.btnBottomBack.Click += new System.EventHandler(this.BtnBack_Click);

            this.BackColor = System.Drawing.Color.FromArgb(248, 243, 238);
            this.ClientSize = new System.Drawing.Size(1080, 650);
            this.Controls.Add(this.filterCard);
            this.Controls.Add(this.gridCard);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.btnViewDetails);
            this.Controls.Add(this.btnQuickAdd);
            this.Controls.Add(this.btnGoToCart);
            this.Controls.Add(this.btnBottomBack);
            this.Controls.Add(this.headerPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "CustomerBrowseForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Browse Coffee Menu & Active Offers";
            this.Load += new System.EventHandler(this.CustomerBrowseForm_Load);
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.filterCard.ResumeLayout(false);
            this.filterCard.PerformLayout();
            this.gridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblHeaderSubtitle;
        private System.Windows.Forms.Button btnHeaderBack;
        private System.Windows.Forms.Panel filterCard;
        private System.Windows.Forms.Label lblKeyword;
        private System.Windows.Forms.TextBox txtKeyword;
        private System.Windows.Forms.Button btnApply;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Label lblCat;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Label lblLoc;
        private System.Windows.Forms.ComboBox cmbLocation;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.ComboBox cmbPriceRange;
        private System.Windows.Forms.Label lblAvail;
        private System.Windows.Forms.ComboBox cmbAvailability;
        private System.Windows.Forms.Panel gridCard;
        private System.Windows.Forms.DataGridView dgvProducts;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Button btnViewDetails;
        private System.Windows.Forms.Button btnQuickAdd;
        private System.Windows.Forms.Button btnGoToCart;
        private System.Windows.Forms.Button btnBottomBack;
    }
}
