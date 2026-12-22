namespace CoffeeShopChain.Forms
{
    partial class SuperAdminReviewsForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblHeaderSubtitle;
        private System.Windows.Forms.Button btnHeaderBack;
        private System.Windows.Forms.Panel filterCard;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtKeyword;
        private System.Windows.Forms.Label lblRating;
        private System.Windows.Forms.ComboBox cmbRatingFilter;
        private System.Windows.Forms.Button btnFilter;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Panel gridCard;
        private System.Windows.Forms.DataGridView dgvReviews;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Button btnDeleteReview;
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
            this.lblRating = new System.Windows.Forms.Label();
            this.cmbRatingFilter = new System.Windows.Forms.ComboBox();
            this.btnFilter = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.gridCard = new System.Windows.Forms.Panel();
            this.dgvReviews = new System.Windows.Forms.DataGridView();
            this.lblError = new System.Windows.Forms.Label();
            this.btnDeleteReview = new System.Windows.Forms.Button();
            this.btnBottomBack = new System.Windows.Forms.Button();

            this.headerPanel.SuspendLayout();
            this.filterCard.SuspendLayout();
            this.gridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReviews)).BeginInit();
            this.SuspendLayout();

            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.headerPanel.Controls.Add(this.btnHeaderBack);
            this.headerPanel.Controls.Add(this.lblHeaderSubtitle);
            this.headerPanel.Controls.Add(this.lblHeaderTitle);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(1040, 86);
            this.headerPanel.TabIndex = 0;

            this.lblHeaderTitle.AutoSize = true;
            this.lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblHeaderTitle.Location = new System.Drawing.Point(24, 14);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.Size = new System.Drawing.Size(330, 32);
            this.lblHeaderTitle.TabIndex = 0;
            this.lblHeaderTitle.Text = "Platform Review Moderation";

            this.lblHeaderSubtitle.AutoSize = true;
            this.lblHeaderSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblHeaderSubtitle.ForeColor = System.Drawing.Color.FromArgb(245, 232, 220);
            this.lblHeaderSubtitle.Location = new System.Drawing.Point(26, 52);
            this.lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            this.lblHeaderSubtitle.Size = new System.Drawing.Size(490, 17);
            this.lblHeaderSubtitle.TabIndex = 1;
            this.lblHeaderSubtitle.Text = "Inspect customer reviews across all branches and remove abusive or fake entries";

            this.btnHeaderBack.BackColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.btnHeaderBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHeaderBack.FlatAppearance.BorderSize = 0;
            this.btnHeaderBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHeaderBack.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnHeaderBack.ForeColor = System.Drawing.Color.White;
            this.btnHeaderBack.Location = new System.Drawing.Point(895, 24);
            this.btnHeaderBack.Name = "btnHeaderBack";
            this.btnHeaderBack.Size = new System.Drawing.Size(115, 38);
            this.btnHeaderBack.TabIndex = 2;
            this.btnHeaderBack.Text = "Back";
            this.btnHeaderBack.UseVisualStyleBackColor = false;
            this.btnHeaderBack.Click += new System.EventHandler(this.BtnBack_Click);

            this.filterCard.BackColor = System.Drawing.Color.White;
            this.filterCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.filterCard.Controls.Add(this.btnReset);
            this.filterCard.Controls.Add(this.btnFilter);
            this.filterCard.Controls.Add(this.cmbRatingFilter);
            this.filterCard.Controls.Add(this.lblRating);
            this.filterCard.Controls.Add(this.txtKeyword);
            this.filterCard.Controls.Add(this.lblSearch);
            this.filterCard.Location = new System.Drawing.Point(22, 100);
            this.filterCard.Name = "filterCard";
            this.filterCard.Size = new System.Drawing.Size(996, 66);
            this.filterCard.TabIndex = 1;

            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSearch.ForeColor = System.Drawing.Color.FromArgb(43, 27, 24);
            this.lblSearch.Location = new System.Drawing.Point(16, 22);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(115, 17);
            this.lblSearch.TabIndex = 0;
            this.lblSearch.Text = "Keyword Search:";

            this.txtKeyword.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.txtKeyword.Location = new System.Drawing.Point(142, 18);
            this.txtKeyword.Name = "txtKeyword";
            this.txtKeyword.PlaceholderText = "Shop, product, customer, or comment text...";
            this.txtKeyword.Size = new System.Drawing.Size(315, 25);
            this.txtKeyword.TabIndex = 1;
            this.txtKeyword.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TxtKeyword_KeyDown);

            this.lblRating.AutoSize = true;
            this.lblRating.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblRating.ForeColor = System.Drawing.Color.FromArgb(43, 27, 24);
            this.lblRating.Location = new System.Drawing.Point(478, 22);
            this.lblRating.Name = "lblRating";
            this.lblRating.Size = new System.Drawing.Size(90, 17);
            this.lblRating.TabIndex = 2;
            this.lblRating.Text = "Rating Filter:";

            this.cmbRatingFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRatingFilter.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.cmbRatingFilter.FormattingEnabled = true;
            this.cmbRatingFilter.Items.AddRange(new object[] { "All", "1 Star", "2 Stars", "3 Stars", "4 Stars", "5 Stars" });
            this.cmbRatingFilter.Location = new System.Drawing.Point(575, 18);
            this.cmbRatingFilter.Name = "cmbRatingFilter";
            this.cmbRatingFilter.Size = new System.Drawing.Size(155, 25);
            this.cmbRatingFilter.TabIndex = 3;
            this.cmbRatingFilter.SelectedIndexChanged += new System.EventHandler(this.CmbRatingFilter_SelectedIndexChanged);

            this.btnFilter.BackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnFilter.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFilter.FlatAppearance.BorderSize = 0;
            this.btnFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFilter.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnFilter.ForeColor = System.Drawing.Color.White;
            this.btnFilter.Location = new System.Drawing.Point(748, 15);
            this.btnFilter.Name = "btnFilter";
            this.btnFilter.Size = new System.Drawing.Size(110, 34);
            this.btnFilter.TabIndex = 4;
            this.btnFilter.Text = "Search";
            this.btnFilter.UseVisualStyleBackColor = false;
            this.btnFilter.Click += new System.EventHandler(this.BtnFilter_Click);

            this.btnReset.BackColor = System.Drawing.Color.White;
            this.btnReset.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReset.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnReset.FlatAppearance.BorderSize = 1;
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnReset.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnReset.Location = new System.Drawing.Point(868, 15);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(110, 34);
            this.btnReset.TabIndex = 5;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.BtnReset_Click);

            this.gridCard.BackColor = System.Drawing.Color.White;
            this.gridCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gridCard.Controls.Add(this.dgvReviews);
            this.gridCard.Location = new System.Drawing.Point(22, 178);
            this.gridCard.Name = "gridCard";
            this.gridCard.Size = new System.Drawing.Size(996, 336);
            this.gridCard.TabIndex = 2;

            this.dgvReviews.AllowUserToAddRows = false;
            this.dgvReviews.AllowUserToDeleteRows = false;
            this.dgvReviews.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReviews.BackgroundColor = System.Drawing.Color.White;
            this.dgvReviews.Location = new System.Drawing.Point(14, 14);
            this.dgvReviews.MultiSelect = false;
            this.dgvReviews.Name = "dgvReviews";
            this.dgvReviews.ReadOnly = true;
            this.dgvReviews.RowHeadersVisible = false;
            this.dgvReviews.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReviews.Size = new System.Drawing.Size(966, 306);
            this.dgvReviews.TabIndex = 0;

            this.lblError.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.lblError.Location = new System.Drawing.Point(22, 526);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(580, 40);
            this.lblError.TabIndex = 3;
            this.lblError.Visible = false;

            this.btnDeleteReview.BackColor = System.Drawing.Color.White;
            this.btnDeleteReview.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteReview.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.btnDeleteReview.FlatAppearance.BorderSize = 1;
            this.btnDeleteReview.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteReview.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDeleteReview.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.btnDeleteReview.Location = new System.Drawing.Point(624, 532);
            this.btnDeleteReview.Name = "btnDeleteReview";
            this.btnDeleteReview.Size = new System.Drawing.Size(245, 46);
            this.btnDeleteReview.TabIndex = 4;
            this.btnDeleteReview.Text = "Delete Selected Review";
            this.btnDeleteReview.UseVisualStyleBackColor = false;
            this.btnDeleteReview.Click += new System.EventHandler(this.BtnDeleteReview_Click);

            this.btnBottomBack.BackColor = System.Drawing.Color.White;
            this.btnBottomBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBottomBack.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnBottomBack.FlatAppearance.BorderSize = 1;
            this.btnBottomBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBottomBack.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnBottomBack.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnBottomBack.Location = new System.Drawing.Point(883, 532);
            this.btnBottomBack.Name = "btnBottomBack";
            this.btnBottomBack.Size = new System.Drawing.Size(135, 46);
            this.btnBottomBack.TabIndex = 5;
            this.btnBottomBack.Text = "Back";
            this.btnBottomBack.UseVisualStyleBackColor = false;
            this.btnBottomBack.Click += new System.EventHandler(this.BtnBack_Click);

            this.BackColor = System.Drawing.Color.FromArgb(248, 243, 238);
            this.ClientSize = new System.Drawing.Size(1040, 610);
            this.Controls.Add(this.btnBottomBack);
            this.Controls.Add(this.btnDeleteReview);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.gridCard);
            this.Controls.Add(this.filterCard);
            this.Controls.Add(this.headerPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "SuperAdminReviewsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Super Admin - Customer Review Moderation";
            this.Load += new System.EventHandler(this.SuperAdminReviewsForm_Load);

            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.filterCard.ResumeLayout(false);
            this.filterCard.PerformLayout();
            this.gridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReviews)).EndInit();
            this.ResumeLayout(false);
        }
    }
}