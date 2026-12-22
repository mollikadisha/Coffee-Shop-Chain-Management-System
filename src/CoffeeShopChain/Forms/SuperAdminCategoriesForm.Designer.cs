namespace CoffeeShopChain.Forms
{
    partial class SuperAdminCategoriesForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblHeaderSubtitle;
        private System.Windows.Forms.Button btnHeaderBack;
        private System.Windows.Forms.Panel gridCard;
        private System.Windows.Forms.Label lblListHeader;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridView dgvCategories;
        private System.Windows.Forms.Panel renameCard;
        private System.Windows.Forms.Label lblRenameTitle;
        private System.Windows.Forms.Label lblCurrent;
        private System.Windows.Forms.TextBox txtCurrentCategory;
        private System.Windows.Forms.Label lblNew;
        private System.Windows.Forms.TextBox txtNewCategory;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Button btnRenameCategory;
        private System.Windows.Forms.Button btnBottomBack;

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
            this.btnRefresh = new System.Windows.Forms.Button();
            this.dgvCategories = new System.Windows.Forms.DataGridView();
            this.renameCard = new System.Windows.Forms.Panel();
            this.lblRenameTitle = new System.Windows.Forms.Label();
            this.lblCurrent = new System.Windows.Forms.Label();
            this.txtCurrentCategory = new System.Windows.Forms.TextBox();
            this.lblNew = new System.Windows.Forms.Label();
            this.txtNewCategory = new System.Windows.Forms.TextBox();
            this.lblHint = new System.Windows.Forms.Label();
            this.lblError = new System.Windows.Forms.Label();
            this.btnRenameCategory = new System.Windows.Forms.Button();
            this.btnBottomBack = new System.Windows.Forms.Button();

            this.headerPanel.SuspendLayout();
            this.gridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCategories)).BeginInit();
            this.renameCard.SuspendLayout();
            this.SuspendLayout();

            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.headerPanel.Controls.Add(this.btnHeaderBack);
            this.headerPanel.Controls.Add(this.lblHeaderSubtitle);
            this.headerPanel.Controls.Add(this.lblHeaderTitle);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(860, 86);
            this.headerPanel.TabIndex = 0;

            this.lblHeaderTitle.AutoSize = true;
            this.lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblHeaderTitle.Location = new System.Drawing.Point(24, 14);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.Size = new System.Drawing.Size(295, 32);
            this.lblHeaderTitle.TabIndex = 0;
            this.lblHeaderTitle.Text = "Manage Menu Categories";

            this.lblHeaderSubtitle.AutoSize = true;
            this.lblHeaderSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblHeaderSubtitle.ForeColor = System.Drawing.Color.FromArgb(245, 232, 220);
            this.lblHeaderSubtitle.Location = new System.Drawing.Point(26, 52);
            this.lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            this.lblHeaderSubtitle.Size = new System.Drawing.Size(510, 17);
            this.lblHeaderSubtitle.TabIndex = 1;
            this.lblHeaderSubtitle.Text = "View product counts per category and rename or standardize category names chain-wide";

            this.btnHeaderBack.BackColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.btnHeaderBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHeaderBack.FlatAppearance.BorderSize = 0;
            this.btnHeaderBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHeaderBack.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnHeaderBack.ForeColor = System.Drawing.Color.White;
            this.btnHeaderBack.Location = new System.Drawing.Point(715, 24);
            this.btnHeaderBack.Name = "btnHeaderBack";
            this.btnHeaderBack.Size = new System.Drawing.Size(115, 38);
            this.btnHeaderBack.TabIndex = 2;
            this.btnHeaderBack.Text = "Back";
            this.btnHeaderBack.UseVisualStyleBackColor = false;
            this.btnHeaderBack.Click += new System.EventHandler(this.BtnBack_Click);

            this.gridCard.BackColor = System.Drawing.Color.White;
            this.gridCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gridCard.Controls.Add(this.dgvCategories);
            this.gridCard.Controls.Add(this.btnRefresh);
            this.gridCard.Controls.Add(this.lblListHeader);
            this.gridCard.Location = new System.Drawing.Point(24, 106);
            this.gridCard.Name = "gridCard";
            this.gridCard.Size = new System.Drawing.Size(455, 386);
            this.gridCard.TabIndex = 1;

            this.lblListHeader.AutoSize = true;
            this.lblListHeader.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblListHeader.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.lblListHeader.Location = new System.Drawing.Point(16, 14);
            this.lblListHeader.Name = "lblListHeader";
            this.lblListHeader.Size = new System.Drawing.Size(180, 20);
            this.lblListHeader.TabIndex = 0;
            this.lblListHeader.Text = "Active Menu Categories";

            this.btnRefresh.BackColor = System.Drawing.Color.White;
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnRefresh.FlatAppearance.BorderSize = 1;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnRefresh.Location = new System.Drawing.Point(342, 10);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(96, 30);
            this.btnRefresh.TabIndex = 1;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.BtnRefresh_Click);

            this.dgvCategories.AllowUserToAddRows = false;
            this.dgvCategories.AllowUserToDeleteRows = false;
            this.dgvCategories.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCategories.BackgroundColor = System.Drawing.Color.White;
            this.dgvCategories.Location = new System.Drawing.Point(16, 48);
            this.dgvCategories.MultiSelect = false;
            this.dgvCategories.Name = "dgvCategories";
            this.dgvCategories.ReadOnly = true;
            this.dgvCategories.RowHeadersVisible = false;
            this.dgvCategories.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCategories.Size = new System.Drawing.Size(422, 320);
            this.dgvCategories.TabIndex = 2;
            this.dgvCategories.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvCategories_CellClick);
            this.dgvCategories.SelectionChanged += new System.EventHandler(this.DgvCategories_SelectionChanged);

            this.renameCard.BackColor = System.Drawing.Color.White;
            this.renameCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.renameCard.Controls.Add(this.btnBottomBack);
            this.renameCard.Controls.Add(this.btnRenameCategory);
            this.renameCard.Controls.Add(this.lblError);
            this.renameCard.Controls.Add(this.lblHint);
            this.renameCard.Controls.Add(this.txtNewCategory);
            this.renameCard.Controls.Add(this.lblNew);
            this.renameCard.Controls.Add(this.txtCurrentCategory);
            this.renameCard.Controls.Add(this.lblCurrent);
            this.renameCard.Controls.Add(this.lblRenameTitle);
            this.renameCard.Location = new System.Drawing.Point(497, 106);
            this.renameCard.Name = "renameCard";
            this.renameCard.Size = new System.Drawing.Size(339, 386);
            this.renameCard.TabIndex = 2;

            this.lblRenameTitle.AutoSize = true;
            this.lblRenameTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblRenameTitle.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.lblRenameTitle.Location = new System.Drawing.Point(20, 16);
            this.lblRenameTitle.Name = "lblRenameTitle";
            this.lblRenameTitle.Size = new System.Drawing.Size(230, 20);
            this.lblRenameTitle.TabIndex = 0;
            this.lblRenameTitle.Text = "Standardize / Rename Category";

            this.lblCurrent.AutoSize = true;
            this.lblCurrent.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCurrent.ForeColor = System.Drawing.Color.FromArgb(43, 27, 24);
            this.lblCurrent.Location = new System.Drawing.Point(20, 62);
            this.lblCurrent.Name = "lblCurrent";
            this.lblCurrent.Size = new System.Drawing.Size(220, 17);
            this.lblCurrent.TabIndex = 1;
            this.lblCurrent.Text = "Selected Category (Current Name)";

            this.txtCurrentCategory.BackColor = System.Drawing.Color.FromArgb(248, 243, 238);
            this.txtCurrentCategory.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.txtCurrentCategory.Location = new System.Drawing.Point(20, 84);
            this.txtCurrentCategory.Name = "txtCurrentCategory";
            this.txtCurrentCategory.ReadOnly = true;
            this.txtCurrentCategory.Size = new System.Drawing.Size(298, 25);
            this.txtCurrentCategory.TabIndex = 2;

            this.lblNew.AutoSize = true;
            this.lblNew.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblNew.ForeColor = System.Drawing.Color.FromArgb(43, 27, 24);
            this.lblNew.Location = new System.Drawing.Point(20, 130);
            this.lblNew.Name = "lblNew";
            this.lblNew.Size = new System.Drawing.Size(140, 17);
            this.lblNew.TabIndex = 3;
            this.lblNew.Text = "New Category Name";

            this.txtNewCategory.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.txtNewCategory.Location = new System.Drawing.Point(20, 152);
            this.txtNewCategory.Name = "txtNewCategory";
            this.txtNewCategory.PlaceholderText = "e.g. Artisanal Pastry";
            this.txtNewCategory.Size = new System.Drawing.Size(298, 25);
            this.txtNewCategory.TabIndex = 4;

            this.lblHint.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblHint.ForeColor = System.Drawing.Color.FromArgb(110, 90, 82);
            this.lblHint.Location = new System.Drawing.Point(20, 192);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(298, 56);
            this.lblHint.TabIndex = 5;
            this.lblHint.Text = "Tip: Renaming updates all menu products currently assigned to the selected category across every branch.";

            this.lblError.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.lblError.Location = new System.Drawing.Point(20, 250);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(298, 40);
            this.lblError.TabIndex = 6;
            this.lblError.Visible = false;

            this.btnRenameCategory.BackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnRenameCategory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRenameCategory.FlatAppearance.BorderSize = 0;
            this.btnRenameCategory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRenameCategory.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRenameCategory.ForeColor = System.Drawing.Color.White;
            this.btnRenameCategory.Location = new System.Drawing.Point(20, 294);
            this.btnRenameCategory.Name = "btnRenameCategory";
            this.btnRenameCategory.Size = new System.Drawing.Size(298, 40);
            this.btnRenameCategory.TabIndex = 7;
            this.btnRenameCategory.Text = "Rename Category";
            this.btnRenameCategory.UseVisualStyleBackColor = false;
            this.btnRenameCategory.Click += new System.EventHandler(this.BtnRenameCategory_Click);

            this.btnBottomBack.BackColor = System.Drawing.Color.White;
            this.btnBottomBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBottomBack.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnBottomBack.FlatAppearance.BorderSize = 1;
            this.btnBottomBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBottomBack.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnBottomBack.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnBottomBack.Location = new System.Drawing.Point(20, 340);
            this.btnBottomBack.Name = "btnBottomBack";
            this.btnBottomBack.Size = new System.Drawing.Size(298, 34);
            this.btnBottomBack.TabIndex = 8;
            this.btnBottomBack.Text = "Back to Super Admin Dashboard";
            this.btnBottomBack.UseVisualStyleBackColor = false;
            this.btnBottomBack.Click += new System.EventHandler(this.BtnBack_Click);

            this.BackColor = System.Drawing.Color.FromArgb(248, 243, 238);
            this.ClientSize = new System.Drawing.Size(860, 520);
            this.Controls.Add(this.renameCard);
            this.Controls.Add(this.gridCard);
            this.Controls.Add(this.headerPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "SuperAdminCategoriesForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Super Admin - Manage Menu Categories";
            this.Load += new System.EventHandler(this.SuperAdminCategoriesForm_Load);

            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.gridCard.ResumeLayout(false);
            this.gridCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCategories)).EndInit();
            this.renameCard.ResumeLayout(false);
            this.renameCard.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}