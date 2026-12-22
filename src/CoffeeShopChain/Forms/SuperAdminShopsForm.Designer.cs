namespace CoffeeShopChain.Forms
{
    partial class SuperAdminShopsForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblHeaderSubtitle;
        private System.Windows.Forms.Button btnHeaderBack;
        private System.Windows.Forms.Panel filterCard;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtKeyword;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cmbStatusFilter;
        private System.Windows.Forms.Button btnApplyFilter;
        private System.Windows.Forms.Button btnResetFilter;
        private System.Windows.Forms.Panel gridCard;
        private System.Windows.Forms.DataGridView dgvShops;
        private System.Windows.Forms.Panel actionCard;
        private System.Windows.Forms.Label lblSelectedInfo;
        private System.Windows.Forms.Button btnApprove;
        private System.Windows.Forms.Button btnSuspend;
        private System.Windows.Forms.Button btnRejectDelete;
        private System.Windows.Forms.Label lblError;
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
            this.filterCard = new System.Windows.Forms.Panel();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtKeyword = new System.Windows.Forms.TextBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbStatusFilter = new System.Windows.Forms.ComboBox();
            this.btnApplyFilter = new System.Windows.Forms.Button();
            this.btnResetFilter = new System.Windows.Forms.Button();
            this.gridCard = new System.Windows.Forms.Panel();
            this.dgvShops = new System.Windows.Forms.DataGridView();
            this.actionCard = new System.Windows.Forms.Panel();
            this.lblSelectedInfo = new System.Windows.Forms.Label();
            this.btnApprove = new System.Windows.Forms.Button();
            this.btnSuspend = new System.Windows.Forms.Button();
            this.btnRejectDelete = new System.Windows.Forms.Button();
            this.lblError = new System.Windows.Forms.Label();
            this.btnBottomBack = new System.Windows.Forms.Button();

            this.headerPanel.SuspendLayout();
            this.filterCard.SuspendLayout();
            this.gridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvShops)).BeginInit();
            this.actionCard.SuspendLayout();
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
            this.lblHeaderTitle.Size = new System.Drawing.Size(360, 32);
            this.lblHeaderTitle.TabIndex = 0;
            this.lblHeaderTitle.Text = "Manage Coffee Shop Branches";

            this.lblHeaderSubtitle.AutoSize = true;
            this.lblHeaderSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblHeaderSubtitle.ForeColor = System.Drawing.Color.FromArgb(245, 232, 220);
            this.lblHeaderSubtitle.Location = new System.Drawing.Point(26, 52);
            this.lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            this.lblHeaderSubtitle.Size = new System.Drawing.Size(580, 17);
            this.lblHeaderSubtitle.TabIndex = 1;
            this.lblHeaderSubtitle.Text = "Approve pending branch applications, suspend branches, or reject/delete branches without orders";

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

            this.filterCard.BackColor = System.Drawing.Color.White;
            this.filterCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.filterCard.Controls.Add(this.btnResetFilter);
            this.filterCard.Controls.Add(this.btnApplyFilter);
            this.filterCard.Controls.Add(this.cmbStatusFilter);
            this.filterCard.Controls.Add(this.lblStatus);
            this.filterCard.Controls.Add(this.txtKeyword);
            this.filterCard.Controls.Add(this.lblSearch);
            this.filterCard.Location = new System.Drawing.Point(22, 100);
            this.filterCard.Name = "filterCard";
            this.filterCard.Size = new System.Drawing.Size(1016, 66);
            this.filterCard.TabIndex = 1;

            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSearch.ForeColor = System.Drawing.Color.FromArgb(43, 27, 24);
            this.lblSearch.Location = new System.Drawing.Point(16, 22);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(112, 17);
            this.lblSearch.TabIndex = 0;
            this.lblSearch.Text = "Keyword Search:";

            this.txtKeyword.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.txtKeyword.Location = new System.Drawing.Point(142, 18);
            this.txtKeyword.Name = "txtKeyword";
            this.txtKeyword.PlaceholderText = "Shop name, location, owner name or email...";
            this.txtKeyword.Size = new System.Drawing.Size(300, 25);
            this.txtKeyword.TabIndex = 1;
            this.txtKeyword.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TxtKeyword_KeyDown);

            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(43, 27, 24);
            this.lblStatus.Location = new System.Drawing.Point(464, 22);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(86, 17);
            this.lblStatus.TabIndex = 2;
            this.lblStatus.Text = "Shop Status:";

            this.cmbStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatusFilter.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.cmbStatusFilter.FormattingEnabled = true;
            this.cmbStatusFilter.Items.AddRange(new object[] { "All", "Pending", "Active", "Suspended" });
            this.cmbStatusFilter.Location = new System.Drawing.Point(560, 18);
            this.cmbStatusFilter.Name = "cmbStatusFilter";
            this.cmbStatusFilter.Size = new System.Drawing.Size(165, 25);
            this.cmbStatusFilter.TabIndex = 3;
            this.cmbStatusFilter.SelectedIndexChanged += new System.EventHandler(this.CmbStatusFilter_SelectedIndexChanged);

            this.btnApplyFilter.BackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnApplyFilter.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnApplyFilter.FlatAppearance.BorderSize = 0;
            this.btnApplyFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApplyFilter.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnApplyFilter.ForeColor = System.Drawing.Color.White;
            this.btnApplyFilter.Location = new System.Drawing.Point(745, 15);
            this.btnApplyFilter.Name = "btnApplyFilter";
            this.btnApplyFilter.Size = new System.Drawing.Size(120, 34);
            this.btnApplyFilter.TabIndex = 4;
            this.btnApplyFilter.Text = "Search";
            this.btnApplyFilter.UseVisualStyleBackColor = false;
            this.btnApplyFilter.Click += new System.EventHandler(this.BtnApplyFilter_Click);

            this.btnResetFilter.BackColor = System.Drawing.Color.White;
            this.btnResetFilter.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnResetFilter.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnResetFilter.FlatAppearance.BorderSize = 1;
            this.btnResetFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResetFilter.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnResetFilter.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnResetFilter.Location = new System.Drawing.Point(877, 15);
            this.btnResetFilter.Name = "btnResetFilter";
            this.btnResetFilter.Size = new System.Drawing.Size(120, 34);
            this.btnResetFilter.TabIndex = 5;
            this.btnResetFilter.Text = "Reset";
            this.btnResetFilter.UseVisualStyleBackColor = false;
            this.btnResetFilter.Click += new System.EventHandler(this.BtnResetFilter_Click);

            this.gridCard.BackColor = System.Drawing.Color.White;
            this.gridCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gridCard.Controls.Add(this.dgvShops);
            this.gridCard.Location = new System.Drawing.Point(22, 178);
            this.gridCard.Name = "gridCard";
            this.gridCard.Size = new System.Drawing.Size(1016, 336);
            this.gridCard.TabIndex = 2;

            this.dgvShops.AllowUserToAddRows = false;
            this.dgvShops.AllowUserToDeleteRows = false;
            this.dgvShops.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvShops.BackgroundColor = System.Drawing.Color.White;
            this.dgvShops.Location = new System.Drawing.Point(14, 14);
            this.dgvShops.MultiSelect = false;
            this.dgvShops.Name = "dgvShops";
            this.dgvShops.ReadOnly = true;
            this.dgvShops.RowHeadersVisible = false;
            this.dgvShops.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvShops.Size = new System.Drawing.Size(986, 306);
            this.dgvShops.TabIndex = 0;
            this.dgvShops.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.DgvShops_DataBindingComplete);
            this.dgvShops.SelectionChanged += new System.EventHandler(this.DgvShops_SelectionChanged);

            this.actionCard.BackColor = System.Drawing.Color.White;
            this.actionCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.actionCard.Controls.Add(this.btnBottomBack);
            this.actionCard.Controls.Add(this.lblError);
            this.actionCard.Controls.Add(this.btnRejectDelete);
            this.actionCard.Controls.Add(this.btnSuspend);
            this.actionCard.Controls.Add(this.btnApprove);
            this.actionCard.Controls.Add(this.lblSelectedInfo);
            this.actionCard.Location = new System.Drawing.Point(22, 524);
            this.actionCard.Name = "actionCard";
            this.actionCard.Size = new System.Drawing.Size(1016, 98);
            this.actionCard.TabIndex = 3;

            this.lblSelectedInfo.AutoSize = true;
            this.lblSelectedInfo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSelectedInfo.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.lblSelectedInfo.Location = new System.Drawing.Point(16, 12);
            this.lblSelectedInfo.Name = "lblSelectedInfo";
            this.lblSelectedInfo.Size = new System.Drawing.Size(290, 17);
            this.lblSelectedInfo.TabIndex = 0;
            this.lblSelectedInfo.Text = "Selected Branch: (Select a branch row above)";

            this.btnApprove.BackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnApprove.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnApprove.FlatAppearance.BorderSize = 0;
            this.btnApprove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApprove.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnApprove.ForeColor = System.Drawing.Color.White;
            this.btnApprove.Location = new System.Drawing.Point(16, 42);
            this.btnApprove.Name = "btnApprove";
            this.btnApprove.Size = new System.Drawing.Size(185, 42);
            this.btnApprove.TabIndex = 1;
            this.btnApprove.Text = "Approve Branch";
            this.btnApprove.UseVisualStyleBackColor = false;
            this.btnApprove.Click += new System.EventHandler(this.BtnApprove_Click);

            this.btnSuspend.BackColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.btnSuspend.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSuspend.FlatAppearance.BorderSize = 0;
            this.btnSuspend.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSuspend.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSuspend.ForeColor = System.Drawing.Color.White;
            this.btnSuspend.Location = new System.Drawing.Point(213, 42);
            this.btnSuspend.Name = "btnSuspend";
            this.btnSuspend.Size = new System.Drawing.Size(185, 42);
            this.btnSuspend.TabIndex = 2;
            this.btnSuspend.Text = "Suspend Branch";
            this.btnSuspend.UseVisualStyleBackColor = false;
            this.btnSuspend.Click += new System.EventHandler(this.BtnSuspend_Click);

            this.btnRejectDelete.BackColor = System.Drawing.Color.White;
            this.btnRejectDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRejectDelete.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.btnRejectDelete.FlatAppearance.BorderSize = 1;
            this.btnRejectDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRejectDelete.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRejectDelete.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.btnRejectDelete.Location = new System.Drawing.Point(410, 42);
            this.btnRejectDelete.Name = "btnRejectDelete";
            this.btnRejectDelete.Size = new System.Drawing.Size(205, 42);
            this.btnRejectDelete.TabIndex = 3;
            this.btnRejectDelete.Text = "Reject / Delete Branch";
            this.btnRejectDelete.UseVisualStyleBackColor = false;
            this.btnRejectDelete.Click += new System.EventHandler(this.BtnRejectDelete_Click);

            this.lblError.AutoSize = false;
            this.lblError.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.lblError.Location = new System.Drawing.Point(628, 38);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(268, 44);
            this.lblError.TabIndex = 4;
            this.lblError.Text = "";
            this.lblError.Visible = false;

            this.btnBottomBack.BackColor = System.Drawing.Color.White;
            this.btnBottomBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBottomBack.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnBottomBack.FlatAppearance.BorderSize = 1;
            this.btnBottomBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBottomBack.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnBottomBack.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnBottomBack.Location = new System.Drawing.Point(904, 42);
            this.btnBottomBack.Name = "btnBottomBack";
            this.btnBottomBack.Size = new System.Drawing.Size(94, 42);
            this.btnBottomBack.TabIndex = 5;
            this.btnBottomBack.Text = "Back";
            this.btnBottomBack.UseVisualStyleBackColor = false;
            this.btnBottomBack.Click += new System.EventHandler(this.BtnBack_Click);

            this.BackColor = System.Drawing.Color.FromArgb(248, 243, 238);
            this.ClientSize = new System.Drawing.Size(1060, 640);
            this.Controls.Add(this.actionCard);
            this.Controls.Add(this.gridCard);
            this.Controls.Add(this.filterCard);
            this.Controls.Add(this.headerPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "SuperAdminShopsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Super Admin - Manage Coffee Shop Branches";
            this.Load += new System.EventHandler(this.SuperAdminShopsForm_Load);

            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.filterCard.ResumeLayout(false);
            this.filterCard.PerformLayout();
            this.gridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvShops)).EndInit();
            this.actionCard.ResumeLayout(false);
            this.actionCard.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}