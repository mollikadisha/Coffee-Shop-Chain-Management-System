namespace CoffeeShopChain.Forms
{
    partial class CustomerProductDetailForm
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
            this.detailCard = new System.Windows.Forms.Panel();
            this.lblProductName = new System.Windows.Forms.Label();
            this.lblBranchCategory = new System.Windows.Forms.Label();
            this.lblPricing = new System.Windows.Forms.Label();
            this.lblStockInfo = new System.Windows.Forms.Label();
            this.lblAvgRating = new System.Windows.Forms.Label();
            this.lblDescCaption = new System.Windows.Forms.Label();
            this.txtDescriptionReadOnly = new System.Windows.Forms.TextBox();
            this.lblQty = new System.Windows.Forms.Label();
            this.nudQuantity = new System.Windows.Forms.NumericUpDown();
            this.btnAddToCart = new System.Windows.Forms.Button();
            this.lblCartError = new System.Windows.Forms.Label();
            this.btnBottomBack = new System.Windows.Forms.Button();
            this.reviewsListCard = new System.Windows.Forms.Panel();
            this.lblReviewsHeader = new System.Windows.Forms.Label();
            this.dgvReviews = new System.Windows.Forms.DataGridView();
            this.writeReviewCard = new System.Windows.Forms.Panel();
            this.lblWriteHeader = new System.Windows.Forms.Label();
            this.lblRating = new System.Windows.Forms.Label();
            this.cmbRating = new System.Windows.Forms.ComboBox();
            this.lblComment = new System.Windows.Forms.Label();
            this.txtReviewComment = new System.Windows.Forms.TextBox();
            this.lblReviewError = new System.Windows.Forms.Label();
            this.btnSubmitReview = new System.Windows.Forms.Button();
            this.headerPanel.SuspendLayout();
            this.detailCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantity)).BeginInit();
            this.reviewsListCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReviews)).BeginInit();
            this.writeReviewCard.SuspendLayout();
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
            this.lblHeaderTitle.Size = new System.Drawing.Size(356, 30);
            this.lblHeaderTitle.TabIndex = 0;
            this.lblHeaderTitle.Text = "Item Details & Customer Reviews";

            this.lblHeaderSubtitle.AutoSize = true;
            this.lblHeaderSubtitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.lblHeaderSubtitle.ForeColor = System.Drawing.Color.FromArgb(248, 243, 238);
            this.lblHeaderSubtitle.Location = new System.Drawing.Point(26, 48);
            this.lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            this.lblHeaderSubtitle.Size = new System.Drawing.Size(514, 19);
            this.lblHeaderSubtitle.TabIndex = 1;
            this.lblHeaderSubtitle.Text = "Inspect item information, add quantities to your cart, and read or write reviews";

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

            this.detailCard.BackColor = System.Drawing.Color.White;
            this.detailCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.detailCard.Controls.Add(this.lblProductName);
            this.detailCard.Controls.Add(this.lblBranchCategory);
            this.detailCard.Controls.Add(this.lblPricing);
            this.detailCard.Controls.Add(this.lblStockInfo);
            this.detailCard.Controls.Add(this.lblAvgRating);
            this.detailCard.Controls.Add(this.lblDescCaption);
            this.detailCard.Controls.Add(this.txtDescriptionReadOnly);
            this.detailCard.Controls.Add(this.lblQty);
            this.detailCard.Controls.Add(this.nudQuantity);
            this.detailCard.Controls.Add(this.btnAddToCart);
            this.detailCard.Controls.Add(this.lblCartError);
            this.detailCard.Controls.Add(this.btnBottomBack);
            this.detailCard.Location = new System.Drawing.Point(24, 102);
            this.detailCard.Name = "detailCard";
            this.detailCard.Size = new System.Drawing.Size(420, 514);
            this.detailCard.TabIndex = 1;

            this.lblProductName.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblProductName.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.lblProductName.Location = new System.Drawing.Point(20, 18);
            this.lblProductName.Name = "lblProductName";
            this.lblProductName.Size = new System.Drawing.Size(380, 34);
            this.lblProductName.TabIndex = 0;
            this.lblProductName.Text = "Loading Product...";

            this.lblBranchCategory.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblBranchCategory.ForeColor = System.Drawing.Color.FromArgb(111, 91, 83);
            this.lblBranchCategory.Location = new System.Drawing.Point(20, 56);
            this.lblBranchCategory.Name = "lblBranchCategory";
            this.lblBranchCategory.Size = new System.Drawing.Size(380, 24);
            this.lblBranchCategory.TabIndex = 1;
            this.lblBranchCategory.Text = "Branch: - | Category: -";

            this.lblPricing.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            this.lblPricing.ForeColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.lblPricing.Location = new System.Drawing.Point(20, 90);
            this.lblPricing.Name = "lblPricing";
            this.lblPricing.Size = new System.Drawing.Size(380, 46);
            this.lblPricing.TabIndex = 2;
            this.lblPricing.Text = "Price: BDT 0.00";

            this.lblStockInfo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblStockInfo.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.lblStockInfo.Location = new System.Drawing.Point(20, 144);
            this.lblStockInfo.Name = "lblStockInfo";
            this.lblStockInfo.Size = new System.Drawing.Size(380, 24);
            this.lblStockInfo.TabIndex = 3;
            this.lblStockInfo.Text = "Available Stock: 0";

            this.lblAvgRating.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblAvgRating.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.lblAvgRating.Location = new System.Drawing.Point(20, 174);
            this.lblAvgRating.Name = "lblAvgRating";
            this.lblAvgRating.Size = new System.Drawing.Size(380, 24);
            this.lblAvgRating.TabIndex = 4;
            this.lblAvgRating.Text = "Average Rating: No reviews yet";

            this.lblDescCaption.AutoSize = true;
            this.lblDescCaption.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDescCaption.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.lblDescCaption.Location = new System.Drawing.Point(20, 210);
            this.lblDescCaption.Name = "lblDescCaption";
            this.lblDescCaption.Size = new System.Drawing.Size(87, 19);
            this.lblDescCaption.TabIndex = 5;
            this.lblDescCaption.Text = "Description:";

            this.txtDescriptionReadOnly.BackColor = System.Drawing.Color.FromArgb(248, 243, 238);
            this.txtDescriptionReadOnly.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.txtDescriptionReadOnly.Location = new System.Drawing.Point(20, 234);
            this.txtDescriptionReadOnly.Multiline = true;
            this.txtDescriptionReadOnly.Name = "txtDescriptionReadOnly";
            this.txtDescriptionReadOnly.ReadOnly = true;
            this.txtDescriptionReadOnly.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDescriptionReadOnly.Size = new System.Drawing.Size(378, 92);
            this.txtDescriptionReadOnly.TabIndex = 6;

            this.lblQty.AutoSize = true;
            this.lblQty.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblQty.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.lblQty.Location = new System.Drawing.Point(20, 352);
            this.lblQty.Name = "lblQty";
            this.lblQty.Size = new System.Drawing.Size(69, 19);
            this.lblQty.TabIndex = 7;
            this.lblQty.Text = "Quantity:";

            this.nudQuantity.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.nudQuantity.Location = new System.Drawing.Point(106, 348);
            this.nudQuantity.Maximum = new decimal(new int[] { 999, 0, 0, 0 });
            this.nudQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudQuantity.Name = "nudQuantity";
            this.nudQuantity.Size = new System.Drawing.Size(88, 26);
            this.nudQuantity.TabIndex = 8;
            this.nudQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });

            this.btnAddToCart.BackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnAddToCart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddToCart.FlatAppearance.BorderSize = 0;
            this.btnAddToCart.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.btnAddToCart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddToCart.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnAddToCart.ForeColor = System.Drawing.Color.White;
            this.btnAddToCart.Location = new System.Drawing.Point(208, 342);
            this.btnAddToCart.Name = "btnAddToCart";
            this.btnAddToCart.Size = new System.Drawing.Size(190, 40);
            this.btnAddToCart.TabIndex = 9;
            this.btnAddToCart.Text = "Add to Cart";
            this.btnAddToCart.UseVisualStyleBackColor = false;
            this.btnAddToCart.Click += new System.EventHandler(this.BtnAddToCart_Click);

            this.lblCartError.BackColor = System.Drawing.Color.Transparent;
            this.lblCartError.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCartError.ForeColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.lblCartError.Location = new System.Drawing.Point(20, 392);
            this.lblCartError.Name = "lblCartError";
            this.lblCartError.Size = new System.Drawing.Size(378, 38);
            this.lblCartError.TabIndex = 10;
            this.lblCartError.Visible = false;

            this.btnBottomBack.BackColor = System.Drawing.Color.White;
            this.btnBottomBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBottomBack.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnBottomBack.FlatAppearance.BorderSize = 1;
            this.btnBottomBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBottomBack.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnBottomBack.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnBottomBack.Location = new System.Drawing.Point(20, 456);
            this.btnBottomBack.Name = "btnBottomBack";
            this.btnBottomBack.Size = new System.Drawing.Size(378, 38);
            this.btnBottomBack.TabIndex = 11;
            this.btnBottomBack.Text = "Back to Browse Menu";
            this.btnBottomBack.UseVisualStyleBackColor = false;
            this.btnBottomBack.Click += new System.EventHandler(this.BtnBack_Click);

            this.reviewsListCard.BackColor = System.Drawing.Color.White;
            this.reviewsListCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.reviewsListCard.Controls.Add(this.lblReviewsHeader);
            this.reviewsListCard.Controls.Add(this.dgvReviews);
            this.reviewsListCard.Location = new System.Drawing.Point(460, 102);
            this.reviewsListCard.Name = "reviewsListCard";
            this.reviewsListCard.Size = new System.Drawing.Size(496, 286);
            this.reviewsListCard.TabIndex = 2;

            this.lblReviewsHeader.AutoSize = true;
            this.lblReviewsHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblReviewsHeader.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.lblReviewsHeader.Location = new System.Drawing.Point(16, 12);
            this.lblReviewsHeader.Name = "lblReviewsHeader";
            this.lblReviewsHeader.Size = new System.Drawing.Size(262, 21);
            this.lblReviewsHeader.TabIndex = 0;
            this.lblReviewsHeader.Text = "Customer Reviews for This Item";

            this.dgvReviews.AllowUserToAddRows = false;
            this.dgvReviews.AllowUserToDeleteRows = false;
            this.dgvReviews.BackgroundColor = System.Drawing.Color.White;
            this.dgvReviews.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvReviews.Location = new System.Drawing.Point(16, 44);
            this.dgvReviews.Name = "dgvReviews";
            this.dgvReviews.ReadOnly = true;
            this.dgvReviews.RowHeadersVisible = false;
            this.dgvReviews.Size = new System.Drawing.Size(462, 226);
            this.dgvReviews.TabIndex = 1;

            this.writeReviewCard.BackColor = System.Drawing.Color.White;
            this.writeReviewCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.writeReviewCard.Controls.Add(this.lblWriteHeader);
            this.writeReviewCard.Controls.Add(this.lblRating);
            this.writeReviewCard.Controls.Add(this.cmbRating);
            this.writeReviewCard.Controls.Add(this.lblComment);
            this.writeReviewCard.Controls.Add(this.txtReviewComment);
            this.writeReviewCard.Controls.Add(this.lblReviewError);
            this.writeReviewCard.Controls.Add(this.btnSubmitReview);
            this.writeReviewCard.Location = new System.Drawing.Point(460, 400);
            this.writeReviewCard.Name = "writeReviewCard";
            this.writeReviewCard.Size = new System.Drawing.Size(496, 216);
            this.writeReviewCard.TabIndex = 3;

            this.lblWriteHeader.AutoSize = true;
            this.lblWriteHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblWriteHeader.ForeColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.lblWriteHeader.Location = new System.Drawing.Point(16, 12);
            this.lblWriteHeader.Name = "lblWriteHeader";
            this.lblWriteHeader.Size = new System.Drawing.Size(128, 21);
            this.lblWriteHeader.TabIndex = 0;
            this.lblWriteHeader.Text = "Write a Review";

            this.lblRating.AutoSize = true;
            this.lblRating.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblRating.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.lblRating.Location = new System.Drawing.Point(16, 48);
            this.lblRating.Name = "lblRating";
            this.lblRating.Size = new System.Drawing.Size(89, 19);
            this.lblRating.TabIndex = 1;
            this.lblRating.Text = "Rating (1-5):";

            this.cmbRating.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRating.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.cmbRating.Items.AddRange(new object[] { "5", "4", "3", "2", "1" });
            this.cmbRating.Location = new System.Drawing.Point(122, 44);
            this.cmbRating.Name = "cmbRating";
            this.cmbRating.Size = new System.Drawing.Size(120, 27);
            this.cmbRating.TabIndex = 2;

            this.lblComment.AutoSize = true;
            this.lblComment.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblComment.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.lblComment.Location = new System.Drawing.Point(16, 84);
            this.lblComment.Name = "lblComment";
            this.lblComment.Size = new System.Drawing.Size(76, 19);
            this.lblComment.TabIndex = 3;
            this.lblComment.Text = "Comment:";

            this.txtReviewComment.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.txtReviewComment.Location = new System.Drawing.Point(122, 82);
            this.txtReviewComment.Multiline = true;
            this.txtReviewComment.Name = "txtReviewComment";
            this.txtReviewComment.PlaceholderText = "Share your experience with this coffee or pastry...";
            this.txtReviewComment.Size = new System.Drawing.Size(356, 62);
            this.txtReviewComment.TabIndex = 4;

            this.lblReviewError.BackColor = System.Drawing.Color.Transparent;
            this.lblReviewError.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblReviewError.ForeColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.lblReviewError.Location = new System.Drawing.Point(16, 152);
            this.lblReviewError.Name = "lblReviewError";
            this.lblReviewError.Size = new System.Drawing.Size(285, 38);
            this.lblReviewError.TabIndex = 5;
            this.lblReviewError.Visible = false;

            this.btnSubmitReview.BackColor = System.Drawing.Color.FromArgb(198, 139, 89);
            this.btnSubmitReview.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSubmitReview.FlatAppearance.BorderSize = 0;
            this.btnSubmitReview.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(75, 46, 43);
            this.btnSubmitReview.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSubmitReview.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnSubmitReview.ForeColor = System.Drawing.Color.White;
            this.btnSubmitReview.Location = new System.Drawing.Point(312, 158);
            this.btnSubmitReview.Name = "btnSubmitReview";
            this.btnSubmitReview.Size = new System.Drawing.Size(166, 40);
            this.btnSubmitReview.TabIndex = 6;
            this.btnSubmitReview.Text = "Submit Review";
            this.btnSubmitReview.UseVisualStyleBackColor = false;
            this.btnSubmitReview.Click += new System.EventHandler(this.BtnSubmitReview_Click);

            this.BackColor = System.Drawing.Color.FromArgb(248, 243, 238);
            this.ClientSize = new System.Drawing.Size(980, 640);
            this.Controls.Add(this.detailCard);
            this.Controls.Add(this.reviewsListCard);
            this.Controls.Add(this.writeReviewCard);
            this.Controls.Add(this.headerPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.ForeColor = System.Drawing.Color.FromArgb(43, 27, 23);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "CustomerProductDetailForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Menu Item Details & Customer Reviews";
            this.Load += new System.EventHandler(this.CustomerProductDetailForm_Load);
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.detailCard.ResumeLayout(false);
            this.detailCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantity)).EndInit();
            this.reviewsListCard.ResumeLayout(false);
            this.reviewsListCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReviews)).EndInit();
            this.writeReviewCard.ResumeLayout(false);
            this.writeReviewCard.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblHeaderSubtitle;
        private System.Windows.Forms.Button btnHeaderBack;
        private System.Windows.Forms.Panel detailCard;
        private System.Windows.Forms.Label lblProductName;
        private System.Windows.Forms.Label lblBranchCategory;
        private System.Windows.Forms.Label lblPricing;
        private System.Windows.Forms.Label lblStockInfo;
        private System.Windows.Forms.Label lblAvgRating;
        private System.Windows.Forms.Label lblDescCaption;
        private System.Windows.Forms.TextBox txtDescriptionReadOnly;
        private System.Windows.Forms.Label lblQty;
        private System.Windows.Forms.NumericUpDown nudQuantity;
        private System.Windows.Forms.Button btnAddToCart;
        private System.Windows.Forms.Label lblCartError;
        private System.Windows.Forms.Button btnBottomBack;
        private System.Windows.Forms.Panel reviewsListCard;
        private System.Windows.Forms.Label lblReviewsHeader;
        private System.Windows.Forms.DataGridView dgvReviews;
        private System.Windows.Forms.Panel writeReviewCard;
        private System.Windows.Forms.Label lblWriteHeader;
        private System.Windows.Forms.Label lblRating;
        private System.Windows.Forms.ComboBox cmbRating;
        private System.Windows.Forms.Label lblComment;
        private System.Windows.Forms.TextBox txtReviewComment;
        private System.Windows.Forms.Label lblReviewError;
        private System.Windows.Forms.Button btnSubmitReview;
    }
}
