namespace CoffeeShopChain.Forms
{
    partial class AdminProductForm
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
            this.listCard = new System.Windows.Forms.Panel();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnResetSearch = new System.Windows.Forms.Button();
            this.dgvProducts = new System.Windows.Forms.DataGridView();
            this.formCard = new System.Windows.Forms.Panel();
            this.lblFormHeader = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.lblPrice = new System.Windows.Forms.Label();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.lblStock = new System.Windows.Forms.Label();
            this.txtStock = new System.Windows.Forms.TextBox();
            this.lblMinStock = new System.Windows.Forms.Label();
            this.txtMinStock = new System.Windows.Forms.TextBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.lblError = new System.Windows.Forms.Label();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.headerPanel.SuspendLayout();
            this.listCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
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
            this.headerPanel.Size = new System.Drawing.Size(1040, 86);
            this.headerPanel.TabIndex = 0;

            this.lblHeaderTitle.AutoSize = true;
            this.lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblHeaderTitle.Location = new System.Drawing.Point(24, 14);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.Size = new System.Drawing.Size(305, 30);
            this.lblHeaderTitle.TabIndex = 0;
            this.lblHeaderTitle.Text = "Manage Menu Items (CRUD)";

            this.lblHeaderSubtitle.AutoSize = true;
            this.lblHeaderSubtitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.lblHeaderSubtitle.ForeColor = System.Drawing.Color.FromArgb(248, 243, 238);
            this.lblHeaderSubtitle.Location = new System.Drawing.Point(26, 48);
            this.lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            this.lblHeaderSubtitle.Size = new System.Drawing.Size(442, 19);
            this.lblHeaderSubtitle.TabIndex = 1;
            this.lblHeaderSubtitle.Text = "Branch: Assigned Branch - Add, update, or remove branch products";

            this.btnHeaderBack.BackColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.btnHeaderBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHeaderBack.FlatAppearance.BorderSize = 0;
            this.btnHeaderBack.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnHeaderBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHeaderBack.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnHeaderBack.ForeColor = System.Drawing.Color.White;
            this.btnHeaderBack.Location = new System.Drawing.Point(895, 24);
            this.btnHeaderBack.Name = "btnHeaderBack";
            this.btnHeaderBack.Size = new System.Drawing.Size(115, 38);
            this.btnHeaderBack.TabIndex = 2;
            this.btnHeaderBack.Text = "Back";
            this.btnHeaderBack.UseVisualStyleBackColor = false;
            this.btnHeaderBack.Click += new System.EventHandler(this.BtnBack_Click);

            this.listCard.BackColor = System.Drawing.Color.White;
            this.listCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listCard.Controls.Add(this.lblSearch);
            this.listCard.Controls.Add(this.txtSearch);
            this.listCard.Controls.Add(this.btnResetSearch);
            this.listCard.Controls.Add(this.dgvProducts);
            this.listCard.Location = new System.Drawing.Point(24, 104);
            this.listCard.Name = "listCard";
            this.listCard.Size = new System.Drawing.Size(605, 512);
            this.listCard.TabIndex = 1;

            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSearch.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.lblSearch.Location = new System.Drawing.Point(16, 18);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(198, 19);
            this.lblSearch.TabIndex = 0;
            this.lblSearch.Text = "Search by Name or Category:";

            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.txtSearch.Location = new System.Drawing.Point(225, 14);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PlaceholderText = "Type keyword (e.g. Latte, Pastry)...";
            this.txtSearch.Size = new System.Drawing.Size(265, 26);
            this.txtSearch.TabIndex = 1;
            this.txtSearch.TextChanged += new System.EventHandler(this.TxtSearch_TextChanged);

            this.btnResetSearch.BackColor = System.Drawing.Color.White;
            this.btnResetSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnResetSearch.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnResetSearch.FlatAppearance.BorderSize = 1;
            this.btnResetSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResetSearch.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnResetSearch.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnResetSearch.Location = new System.Drawing.Point(498, 13);
            this.btnResetSearch.Name = "btnResetSearch";
            this.btnResetSearch.Size = new System.Drawing.Size(88, 30);
            this.btnResetSearch.TabIndex = 2;
            this.btnResetSearch.Text = "Reset";
            this.btnResetSearch.UseVisualStyleBackColor = false;
            this.btnResetSearch.Click += new System.EventHandler(this.BtnResetSearch_Click);

            this.dgvProducts.AllowUserToAddRows = false;
            this.dgvProducts.AllowUserToDeleteRows = false;
            this.dgvProducts.BackgroundColor = System.Drawing.Color.White;
            this.dgvProducts.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvProducts.Location = new System.Drawing.Point(16, 54);
            this.dgvProducts.Name = "dgvProducts";
            this.dgvProducts.ReadOnly = true;
            this.dgvProducts.RowHeadersVisible = false;
            this.dgvProducts.Size = new System.Drawing.Size(571, 440);
            this.dgvProducts.TabIndex = 3;
            this.dgvProducts.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvProducts_CellClick);

            this.formCard.BackColor = System.Drawing.Color.White;
            this.formCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.formCard.Controls.Add(this.lblFormHeader);
            this.formCard.Controls.Add(this.lblName);
            this.formCard.Controls.Add(this.txtName);
            this.formCard.Controls.Add(this.lblCategory);
            this.formCard.Controls.Add(this.cmbCategory);
            this.formCard.Controls.Add(this.lblPrice);
            this.formCard.Controls.Add(this.txtPrice);
            this.formCard.Controls.Add(this.lblStock);
            this.formCard.Controls.Add(this.txtStock);
            this.formCard.Controls.Add(this.lblMinStock);
            this.formCard.Controls.Add(this.txtMinStock);
            this.formCard.Controls.Add(this.lblDescription);
            this.formCard.Controls.Add(this.txtDescription);
            this.formCard.Controls.Add(this.lblError);
            this.formCard.Controls.Add(this.btnAdd);
            this.formCard.Controls.Add(this.btnUpdate);
            this.formCard.Controls.Add(this.btnDelete);
            this.formCard.Controls.Add(this.btnClear);
            this.formCard.Controls.Add(this.btnBack);
            this.formCard.Location = new System.Drawing.Point(645, 104);
            this.formCard.Name = "formCard";
            this.formCard.Size = new System.Drawing.Size(370, 512);
            this.formCard.TabIndex = 2;

            this.lblFormHeader.AutoSize = true;
            this.lblFormHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblFormHeader.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.lblFormHeader.Location = new System.Drawing.Point(20, 14);
            this.lblFormHeader.Name = "lblFormHeader";
            this.lblFormHeader.Size = new System.Drawing.Size(152, 21);
            this.lblFormHeader.TabIndex = 0;
            this.lblFormHeader.Text = "Menu Item Details";

            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblName.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.lblName.Location = new System.Drawing.Point(20, 48);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(102, 19);
            this.lblName.TabIndex = 1;
            this.lblName.Text = "Product Name";

            this.txtName.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.txtName.Location = new System.Drawing.Point(20, 70);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(328, 26);
            this.txtName.TabIndex = 2;

            this.lblCategory.AutoSize = true;
            this.lblCategory.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCategory.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.lblCategory.Location = new System.Drawing.Point(20, 106);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(67, 19);
            this.lblCategory.TabIndex = 3;
            this.lblCategory.Text = "Category";

            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.cmbCategory.Items.AddRange(new object[] { "Hot Coffee", "Iced Coffee", "Pastry", "Coffee Beans", "Cold Drinks" });
            this.cmbCategory.Location = new System.Drawing.Point(20, 128);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(328, 27);
            this.cmbCategory.TabIndex = 4;

            this.lblPrice.AutoSize = true;
            this.lblPrice.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPrice.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.lblPrice.Location = new System.Drawing.Point(20, 164);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(81, 19);
            this.lblPrice.TabIndex = 5;
            this.lblPrice.Text = "Price (BDT)";

            this.txtPrice.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.txtPrice.Location = new System.Drawing.Point(20, 186);
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.Size = new System.Drawing.Size(102, 26);
            this.txtPrice.TabIndex = 6;

            this.lblStock.AutoSize = true;
            this.lblStock.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblStock.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.lblStock.Location = new System.Drawing.Point(133, 164);
            this.lblStock.Name = "lblStock";
            this.lblStock.Size = new System.Drawing.Size(44, 19);
            this.lblStock.TabIndex = 7;
            this.lblStock.Text = "Stock";

            this.txtStock.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.txtStock.Location = new System.Drawing.Point(133, 186);
            this.txtStock.Name = "txtStock";
            this.txtStock.Size = new System.Drawing.Size(102, 26);
            this.txtStock.TabIndex = 8;
            this.txtStock.Text = "0";

            this.lblMinStock.AutoSize = true;
            this.lblMinStock.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblMinStock.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.lblMinStock.Location = new System.Drawing.Point(246, 164);
            this.lblMinStock.Name = "lblMinStock";
            this.lblMinStock.Size = new System.Drawing.Size(69, 19);
            this.lblMinStock.TabIndex = 9;
            this.lblMinStock.Text = "MinStock";

            this.txtMinStock.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.txtMinStock.Location = new System.Drawing.Point(246, 186);
            this.txtMinStock.Name = "txtMinStock";
            this.txtMinStock.Size = new System.Drawing.Size(102, 26);
            this.txtMinStock.TabIndex = 10;
            this.txtMinStock.Text = "5";

            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDescription.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.lblDescription.Location = new System.Drawing.Point(20, 222);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(83, 19);
            this.lblDescription.TabIndex = 11;
            this.lblDescription.Text = "Description";

            this.txtDescription.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.txtDescription.Location = new System.Drawing.Point(20, 244);
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDescription.Size = new System.Drawing.Size(328, 68);
            this.txtDescription.TabIndex = 12;

            this.lblError.BackColor = System.Drawing.Color.Transparent;
            this.lblError.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.lblError.Location = new System.Drawing.Point(20, 318);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(328, 38);
            this.lblError.TabIndex = 13;
            this.lblError.Visible = false;

            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(20, 364);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(158, 38);
            this.btnAdd.TabIndex = 14;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.BtnAdd_Click);

            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.btnUpdate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdate.FlatAppearance.BorderSize = 0;
            this.btnUpdate.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.Location = new System.Drawing.Point(190, 364);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(158, 38);
            this.btnUpdate.TabIndex = 15;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.BtnUpdate_Click);

            this.btnDelete.BackColor = System.Drawing.Color.White;
            this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDelete.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.btnDelete.FlatAppearance.BorderSize = 1;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnDelete.ForeColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.btnDelete.Location = new System.Drawing.Point(20, 410);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(158, 38);
            this.btnDelete.TabIndex = 16;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.BtnDelete_Click);

            this.btnClear.BackColor = System.Drawing.Color.White;
            this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClear.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnClear.FlatAppearance.BorderSize = 1;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnClear.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnClear.Location = new System.Drawing.Point(190, 410);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(158, 38);
            this.btnClear.TabIndex = 17;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.BtnClear_Click);

            this.btnBack.BackColor = System.Drawing.Color.White;
            this.btnBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBack.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnBack.FlatAppearance.BorderSize = 1;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnBack.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnBack.Location = new System.Drawing.Point(20, 458);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(328, 36);
            this.btnBack.TabIndex = 18;
            this.btnBack.Text = "Back to Branch Dashboard";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.BtnBack_Click);

            this.BackColor = System.Drawing.Color.FromArgb(248, 243, 238);
            this.ClientSize = new System.Drawing.Size(1040, 640);
            this.Controls.Add(this.listCard);
            this.Controls.Add(this.formCard);
            this.Controls.Add(this.headerPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "AdminProductForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Manage Menu Items";
            this.Load += new System.EventHandler(this.AdminProductForm_Load);
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.listCard.ResumeLayout(false);
            this.listCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
            this.formCard.ResumeLayout(false);
            this.formCard.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblHeaderSubtitle;
        private System.Windows.Forms.Button btnHeaderBack;
        private System.Windows.Forms.Panel listCard;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnResetSearch;
        private System.Windows.Forms.DataGridView dgvProducts;
        private System.Windows.Forms.Panel formCard;
        private System.Windows.Forms.Label lblFormHeader;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.TextBox txtStock;
        private System.Windows.Forms.Label lblMinStock;
        private System.Windows.Forms.TextBox txtMinStock;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnBack;
    }
}
