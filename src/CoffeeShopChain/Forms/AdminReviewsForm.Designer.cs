namespace CoffeeShopChain.Forms
{
    partial class AdminReviewsForm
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
            this.cardAvg = new System.Windows.Forms.Panel();
            this.lblAvgCaption = new System.Windows.Forms.Label();
            this.lblAverageRatingValue = new System.Windows.Forms.Label();
            this.cardTotal = new System.Windows.Forms.Panel();
            this.lblTotalCaption = new System.Windows.Forms.Label();
            this.lblTotalReviewsValue = new System.Windows.Forms.Label();
            this.policyCard = new System.Windows.Forms.Panel();
            this.lblPolicy = new System.Windows.Forms.Label();
            this.gridCard = new System.Windows.Forms.Panel();
            this.lblGridHeader = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.dgvReviews = new System.Windows.Forms.DataGridView();
            this.headerPanel.SuspendLayout();
            this.cardAvg.SuspendLayout();
            this.cardTotal.SuspendLayout();
            this.policyCard.SuspendLayout();
            this.gridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReviews)).BeginInit();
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
            this.lblHeaderTitle.Size = new System.Drawing.Size(392, 30);
            this.lblHeaderTitle.TabIndex = 0;
            this.lblHeaderTitle.Text = "Branch Customer Reviews (Read-Only)";

            this.lblHeaderSubtitle.AutoSize = true;
            this.lblHeaderSubtitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.lblHeaderSubtitle.ForeColor = System.Drawing.Color.FromArgb(248, 243, 238);
            this.lblHeaderSubtitle.Location = new System.Drawing.Point(26, 48);
            this.lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            this.lblHeaderSubtitle.Size = new System.Drawing.Size(526, 19);
            this.lblHeaderSubtitle.TabIndex = 1;
            this.lblHeaderSubtitle.Text = "Branch: Assigned Branch - Customer ratings and feedback for your menu items";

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

            this.cardAvg.BackColor = System.Drawing.Color.White;
            this.cardAvg.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardAvg.Controls.Add(this.lblAvgCaption);
            this.cardAvg.Controls.Add(this.lblAverageRatingValue);
            this.cardAvg.Location = new System.Drawing.Point(24, 104);
            this.cardAvg.Name = "cardAvg";
            this.cardAvg.Size = new System.Drawing.Size(300, 86);
            this.cardAvg.TabIndex = 1;

            this.lblAvgCaption.AutoSize = true;
            this.lblAvgCaption.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblAvgCaption.ForeColor = System.Drawing.Color.FromArgb(111, 91, 83);
            this.lblAvgCaption.Location = new System.Drawing.Point(14, 12);
            this.lblAvgCaption.Name = "lblAvgCaption";
            this.lblAvgCaption.Size = new System.Drawing.Size(196, 19);
            this.lblAvgCaption.TabIndex = 0;
            this.lblAvgCaption.Text = "Branch Average Rating (AVG)";

            this.lblAverageRatingValue.AutoSize = true;
            this.lblAverageRatingValue.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblAverageRatingValue.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.lblAverageRatingValue.Location = new System.Drawing.Point(14, 38);
            this.lblAverageRatingValue.Name = "lblAverageRatingValue";
            this.lblAverageRatingValue.Size = new System.Drawing.Size(113, 28);
            this.lblAverageRatingValue.TabIndex = 1;
            this.lblAverageRatingValue.Text = "0.00 / 5.00";

            this.cardTotal.BackColor = System.Drawing.Color.White;
            this.cardTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardTotal.Controls.Add(this.lblTotalCaption);
            this.cardTotal.Controls.Add(this.lblTotalReviewsValue);
            this.cardTotal.Location = new System.Drawing.Point(342, 104);
            this.cardTotal.Name = "cardTotal";
            this.cardTotal.Size = new System.Drawing.Size(300, 86);
            this.cardTotal.TabIndex = 2;

            this.lblTotalCaption.AutoSize = true;
            this.lblTotalCaption.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotalCaption.ForeColor = System.Drawing.Color.FromArgb(111, 91, 83);
            this.lblTotalCaption.Location = new System.Drawing.Point(14, 12);
            this.lblTotalCaption.Name = "lblTotalCaption";
            this.lblTotalCaption.Size = new System.Drawing.Size(206, 19);
            this.lblTotalCaption.TabIndex = 0;
            this.lblTotalCaption.Text = "Total Branch Reviews (COUNT)";

            this.lblTotalReviewsValue.AutoSize = true;
            this.lblTotalReviewsValue.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTotalReviewsValue.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.lblTotalReviewsValue.Location = new System.Drawing.Point(14, 38);
            this.lblTotalReviewsValue.Name = "lblTotalReviewsValue";
            this.lblTotalReviewsValue.Size = new System.Drawing.Size(23, 28);
            this.lblTotalReviewsValue.TabIndex = 1;
            this.lblTotalReviewsValue.Text = "0";

            this.policyCard.BackColor = System.Drawing.Color.White;
            this.policyCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.policyCard.Controls.Add(this.lblPolicy);
            this.policyCard.Location = new System.Drawing.Point(660, 104);
            this.policyCard.Name = "policyCard";
            this.policyCard.Size = new System.Drawing.Size(276, 86);
            this.policyCard.TabIndex = 3;

            this.lblPolicy.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.lblPolicy.ForeColor = System.Drawing.Color.FromArgb(111, 91, 83);
            this.lblPolicy.Location = new System.Drawing.Point(14, 14);
            this.lblPolicy.Name = "lblPolicy";
            this.lblPolicy.Size = new System.Drawing.Size(248, 60);
            this.lblPolicy.TabIndex = 0;
            this.lblPolicy.Text = "Transparency Policy:\r\nCustomer reviews are strictly read-only for Branch Admins.";

            this.gridCard.BackColor = System.Drawing.Color.White;
            this.gridCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gridCard.Controls.Add(this.lblGridHeader);
            this.gridCard.Controls.Add(this.btnRefresh);
            this.gridCard.Controls.Add(this.dgvReviews);
            this.gridCard.Location = new System.Drawing.Point(24, 206);
            this.gridCard.Name = "gridCard";
            this.gridCard.Size = new System.Drawing.Size(912, 370);
            this.gridCard.TabIndex = 4;

            this.lblGridHeader.AutoSize = true;
            this.lblGridHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblGridHeader.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.lblGridHeader.Location = new System.Drawing.Point(18, 14);
            this.lblGridHeader.Name = "lblGridHeader";
            this.lblGridHeader.Size = new System.Drawing.Size(344, 21);
            this.lblGridHeader.TabIndex = 0;
            this.lblGridHeader.Text = "Customer Feedback for Your Branch Products";

            this.btnRefresh.BackColor = System.Drawing.Color.White;
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnRefresh.FlatAppearance.BorderSize = 1;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnRefresh.Location = new System.Drawing.Point(782, 10);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(112, 32);
            this.btnRefresh.TabIndex = 1;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.BtnRefresh_Click);

            this.dgvReviews.AllowUserToAddRows = false;
            this.dgvReviews.AllowUserToDeleteRows = false;
            this.dgvReviews.BackgroundColor = System.Drawing.Color.White;
            this.dgvReviews.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvReviews.Location = new System.Drawing.Point(18, 52);
            this.dgvReviews.Name = "dgvReviews";
            this.dgvReviews.ReadOnly = true;
            this.dgvReviews.RowHeadersVisible = false;
            this.dgvReviews.Size = new System.Drawing.Size(876, 300);
            this.dgvReviews.TabIndex = 2;

            this.BackColor = System.Drawing.Color.FromArgb(248, 243, 238);
            this.ClientSize = new System.Drawing.Size(960, 600);
            this.Controls.Add(this.cardAvg);
            this.Controls.Add(this.cardTotal);
            this.Controls.Add(this.policyCard);
            this.Controls.Add(this.gridCard);
            this.Controls.Add(this.headerPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "AdminReviewsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Branch Customer Reviews";
            this.Load += new System.EventHandler(this.AdminReviewsForm_Load);
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.cardAvg.ResumeLayout(false);
            this.cardAvg.PerformLayout();
            this.cardTotal.ResumeLayout(false);
            this.cardTotal.PerformLayout();
            this.policyCard.ResumeLayout(false);
            this.gridCard.ResumeLayout(false);
            this.gridCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReviews)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblHeaderSubtitle;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Panel cardAvg;
        private System.Windows.Forms.Label lblAvgCaption;
        private System.Windows.Forms.Label lblAverageRatingValue;
        private System.Windows.Forms.Panel cardTotal;
        private System.Windows.Forms.Label lblTotalCaption;
        private System.Windows.Forms.Label lblTotalReviewsValue;
        private System.Windows.Forms.Panel policyCard;
        private System.Windows.Forms.Label lblPolicy;
        private System.Windows.Forms.Panel gridCard;
        private System.Windows.Forms.Label lblGridHeader;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridView dgvReviews;
    }
}
