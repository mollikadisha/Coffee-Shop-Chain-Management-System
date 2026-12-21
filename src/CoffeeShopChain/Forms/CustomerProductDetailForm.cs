using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using CoffeeShopChain.Data;
using CoffeeShopChain.UI;
using Microsoft.Data.SqlClient;

namespace CoffeeShopChain.Forms
{
    public class CustomerProductDetailForm : Form
    {
        private readonly CustomerBrowseForm browseForm;
        private readonly int productId;
        private bool returningToParent = false;
        private int currentStock = 0;
        private string currentProductName = "";

        private Label lblProductName;
        private Label lblBranchCategory;
        private Label lblPricing;
        private Label lblStockInfo;
        private Label lblAvgRating;
        private TextBox txtDescriptionReadOnly;

        private NumericUpDown nudQuantity;
        private Label lblCartError;

        private DataGridView dgvReviews;
        private ComboBox cmbRating;
        private TextBox txtReviewComment;
        private Label lblReviewError;

        public CustomerProductDetailForm(CustomerBrowseForm parentBrowseForm, int selectedProductId)
        {
            browseForm = parentBrowseForm;
            productId = selectedProductId;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            ThemeHelper.ApplyFormTheme(this, "Menu Item Details & Customer Reviews", 980, 640);

            Panel headerPanel = ThemeHelper.CreateHeaderPanel(
                "Item Details & Customer Reviews",
                "Inspect item information, add quantities to your cart, and read or write reviews",
                86);

            Button btnHeaderBack = new Button();
            btnHeaderBack.Text = "Back";
            btnHeaderBack.Size = new Size(115, 38);
            btnHeaderBack.Location = new Point(835, 24);
            ThemeHelper.StyleAccentButton(btnHeaderBack);
            btnHeaderBack.Click += BtnBack_Click;
            headerPanel.Controls.Add(btnHeaderBack);
            Controls.Add(headerPanel);

            Panel detailCard = new Panel();
            detailCard.Location = new Point(24, 102);
            detailCard.Size = new Size(420, 514);
            detailCard.BackColor = ThemeHelper.CardBackground;
            detailCard.BorderStyle = BorderStyle.FixedSingle;

            lblProductName = new Label();
            lblProductName.Text = "Loading Product...";
            lblProductName.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblProductName.ForeColor = ThemeHelper.DarkEspresso;
            lblProductName.Location = new Point(20, 18);
            lblProductName.Size = new Size(380, 34);
            detailCard.Controls.Add(lblProductName);

            lblBranchCategory = new Label();
            lblBranchCategory.Text = "Branch: - | Category: -";
            lblBranchCategory.Font = ThemeHelper.LabelFont;
            lblBranchCategory.ForeColor = ThemeHelper.TextMuted;
            lblBranchCategory.Location = new Point(20, 56);
            lblBranchCategory.Size = new Size(380, 24);
            detailCard.Controls.Add(lblBranchCategory);

            lblPricing = new Label();
            lblPricing.Text = "Price: BDT 0.00";
            lblPricing.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            lblPricing.ForeColor = ThemeHelper.Caramel;
            lblPricing.Location = new Point(20, 90);
            lblPricing.Size = new Size(380, 46);
            detailCard.Controls.Add(lblPricing);

            lblStockInfo = new Label();
            lblStockInfo.Text = "Available Stock: 0";
            lblStockInfo.Font = ThemeHelper.LabelFont;
            lblStockInfo.ForeColor = ThemeHelper.TextDark;
            lblStockInfo.Location = new Point(20, 144);
            lblStockInfo.Size = new Size(380, 24);
            detailCard.Controls.Add(lblStockInfo);

            lblAvgRating = new Label();
            lblAvgRating.Text = "Average Rating: No reviews yet";
            lblAvgRating.Font = ThemeHelper.LabelFont;
            lblAvgRating.ForeColor = ThemeHelper.DarkEspresso;
            lblAvgRating.Location = new Point(20, 174);
            lblAvgRating.Size = new Size(380, 24);
            detailCard.Controls.Add(lblAvgRating);

            Label lblDescCaption = new Label();
            lblDescCaption.Text = "Description:";
            lblDescCaption.Font = ThemeHelper.LabelFont;
            lblDescCaption.ForeColor = ThemeHelper.TextDark;
            lblDescCaption.AutoSize = true;
            lblDescCaption.Location = new Point(20, 210);
            detailCard.Controls.Add(lblDescCaption);

            txtDescriptionReadOnly = new TextBox();
            txtDescriptionReadOnly.Location = new Point(20, 234);
            txtDescriptionReadOnly.Size = new Size(378, 92);
            txtDescriptionReadOnly.Font = ThemeHelper.InputFont;
            txtDescriptionReadOnly.Multiline = true;
            txtDescriptionReadOnly.ReadOnly = true;
            txtDescriptionReadOnly.BackColor = ThemeHelper.WarmCream;
            txtDescriptionReadOnly.ScrollBars = ScrollBars.Vertical;
            detailCard.Controls.Add(txtDescriptionReadOnly);

            Label lblQty = new Label();
            lblQty.Text = "Quantity:";
            lblQty.Font = ThemeHelper.LabelFont;
            lblQty.ForeColor = ThemeHelper.TextDark;
            lblQty.AutoSize = true;
            lblQty.Location = new Point(20, 352);
            detailCard.Controls.Add(lblQty);

            nudQuantity = new NumericUpDown();
            nudQuantity.Location = new Point(106, 348);
            nudQuantity.Size = new Size(88, 28);
            nudQuantity.Font = ThemeHelper.InputFont;
            nudQuantity.Minimum = 1;
            nudQuantity.Maximum = 999;
            nudQuantity.Value = 1;
            detailCard.Controls.Add(nudQuantity);

            Button btnAddToCart = new Button();
            btnAddToCart.Text = "Add to Cart";
            btnAddToCart.Location = new Point(208, 342);
            btnAddToCart.Size = new Size(190, 40);
            ThemeHelper.StylePrimaryButton(btnAddToCart);
            btnAddToCart.Click += BtnAddToCart_Click;
            detailCard.Controls.Add(btnAddToCart);

            lblCartError = ThemeHelper.CreateErrorLabel(20, 392, 378);
            detailCard.Controls.Add(lblCartError);

            Button btnBottomBack = new Button();
            btnBottomBack.Text = "Back to Browse Menu";
            btnBottomBack.Location = new Point(20, 456);
            btnBottomBack.Size = new Size(378, 38);
            ThemeHelper.StyleSecondaryButton(btnBottomBack);
            btnBottomBack.Click += BtnBack_Click;
            detailCard.Controls.Add(btnBottomBack);

            Controls.Add(detailCard);

            Panel reviewsListCard = new Panel();
            reviewsListCard.Location = new Point(460, 102);
            reviewsListCard.Size = new Size(496, 286);
            reviewsListCard.BackColor = ThemeHelper.CardBackground;
            reviewsListCard.BorderStyle = BorderStyle.FixedSingle;

            Label lblReviewsHeader = new Label();
            lblReviewsHeader.Text = "Customer Reviews for This Item";
            lblReviewsHeader.Font = ThemeHelper.SectionFont;
            lblReviewsHeader.ForeColor = ThemeHelper.DarkEspresso;
            lblReviewsHeader.AutoSize = true;
            lblReviewsHeader.Location = new Point(16, 12);
            reviewsListCard.Controls.Add(lblReviewsHeader);

            dgvReviews = new DataGridView();
            dgvReviews.Location = new Point(16, 44);
            dgvReviews.Size = new Size(462, 226);
            ThemeHelper.StyleDataGridView(dgvReviews);
            reviewsListCard.Controls.Add(dgvReviews);

            Controls.Add(reviewsListCard);

            Panel writeReviewCard = new Panel();
            writeReviewCard.Location = new Point(460, 400);
            writeReviewCard.Size = new Size(496, 216);
            writeReviewCard.BackColor = ThemeHelper.CardBackground;
            writeReviewCard.BorderStyle = BorderStyle.FixedSingle;

            Label lblWriteHeader = new Label();
            lblWriteHeader.Text = "Write a Review";
            lblWriteHeader.Font = ThemeHelper.SectionFont;
            lblWriteHeader.ForeColor = ThemeHelper.DarkEspresso;
            lblWriteHeader.AutoSize = true;
            lblWriteHeader.Location = new Point(16, 12);
            writeReviewCard.Controls.Add(lblWriteHeader);

            Label lblRating = new Label();
            lblRating.Text = "Rating (1-5):";
            lblRating.Font = ThemeHelper.LabelFont;
            lblRating.ForeColor = ThemeHelper.TextDark;
            lblRating.AutoSize = true;
            lblRating.Location = new Point(16, 48);
            writeReviewCard.Controls.Add(lblRating);

            cmbRating = new ComboBox();
            cmbRating.Location = new Point(122, 44);
            cmbRating.Size = new Size(120, 28);
            cmbRating.Font = ThemeHelper.InputFont;
            cmbRating.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRating.Items.Add("5");
            cmbRating.Items.Add("4");
            cmbRating.Items.Add("3");
            cmbRating.Items.Add("2");
            cmbRating.Items.Add("1");
            cmbRating.SelectedIndex = 0;
            writeReviewCard.Controls.Add(cmbRating);

            Label lblComment = new Label();
            lblComment.Text = "Comment:";
            lblComment.Font = ThemeHelper.LabelFont;
            lblComment.ForeColor = ThemeHelper.TextDark;
            lblComment.AutoSize = true;
            lblComment.Location = new Point(16, 84);
            writeReviewCard.Controls.Add(lblComment);

            txtReviewComment = new TextBox();
            txtReviewComment.Location = new Point(122, 82);
            txtReviewComment.Size = new Size(356, 62);
            txtReviewComment.Font = ThemeHelper.InputFont;
            txtReviewComment.Multiline = true;
            txtReviewComment.PlaceholderText = "Share your experience with this coffee or pastry...";
            writeReviewCard.Controls.Add(txtReviewComment);

            lblReviewError = ThemeHelper.CreateErrorLabel(16, 152, 285);
            writeReviewCard.Controls.Add(lblReviewError);

            Button btnSubmitReview = new Button();
            btnSubmitReview.Text = "Submit Review";
            btnSubmitReview.Location = new Point(312, 158);
            btnSubmitReview.Size = new Size(166, 40);
            ThemeHelper.StyleAccentButton(btnSubmitReview);
            btnSubmitReview.Click += BtnSubmitReview_Click;
            writeReviewCard.Controls.Add(btnSubmitReview);

            Controls.Add(writeReviewCard);

            Load += CustomerProductDetailForm_Load;
        }

        private void CustomerProductDetailForm_Load(object sender, EventArgs e)
        {
            if (Session.CurrentUser == null)
            {
                NavigateBack();
                return;
            }

            LoadProductDetails();
            LoadProductReviews();
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            NavigateBack();
        }

        private void ShowLabelError(Label label, string message)
        {
            label.Text = message;
            label.Visible = true;
        }

        private void ClearLabelError(Label label)
        {
            label.Text = "";
            label.Visible = false;
        }

        private void LoadProductDetails()
        {
            try
            {
                string query = "SELECT p.ProductId, p.Name, p.Category, p.Price, p.Stock, p.Description, s.ShopName, s.Location, " +
                               "ISNULL(ao.DiscountPercent, 0) AS DiscountPercent, " +
                               "CAST(ROUND(p.Price - (p.Price * ISNULL(ao.DiscountPercent, 0) / 100.0), 2) AS DECIMAL(10, 2)) AS FinalPrice, " +
                               "(SELECT COUNT(*) FROM Reviews r WHERE r.ProductId = p.ProductId) AS ReviewCount, " +
                               "(SELECT ISNULL(CAST(ROUND(AVG(CAST(r.Rating AS DECIMAL(10, 2))), 2) AS DECIMAL(10, 2)), 0.00) FROM Reviews r WHERE r.ProductId = p.ProductId) AS AvgRating " +
                               "FROM Products p " +
                               "INNER JOIN Shops s ON p.ShopId = s.ShopId " +
                               "LEFT JOIN (SELECT ProductId, MAX(DiscountPercent) AS DiscountPercent FROM Offers " +
                               "WHERE CAST(GETDATE() AS DATE) BETWEEN StartDate AND EndDate GROUP BY ProductId) ao ON p.ProductId = ao.ProductId " +
                               "WHERE p.ProductId = @ProductId;";

                DataTable dt = DbHelper.ExecuteQuery(query, new SqlParameter[] { new SqlParameter("@ProductId", productId) });

                if (dt == null || dt.Rows.Count == 0)
                {
                    MessageBox.Show("Product not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    NavigateBack();
                    return;
                }

                DataRow row = dt.Rows[0];
                currentProductName = row["Name"].ToString();
                string shopName = row["ShopName"].ToString();
                string location = row["Location"].ToString();
                string category = row["Category"].ToString();
                decimal originalPrice = Convert.ToDecimal(row["Price"]);
                int discountPercent = Convert.ToInt32(row["DiscountPercent"]);
                decimal finalPrice = Convert.ToDecimal(row["FinalPrice"]);
                currentStock = Convert.ToInt32(row["Stock"]);

                string description = "No description provided.";
                if (row["Description"] != DBNull.Value && !string.IsNullOrWhiteSpace(row["Description"].ToString()))
                {
                    description = row["Description"].ToString();
                }

                int reviewCount = Convert.ToInt32(row["ReviewCount"]);
                decimal avgRating = Convert.ToDecimal(row["AvgRating"]);

                lblProductName.Text = currentProductName;
                lblBranchCategory.Text = "Branch: " + shopName + " (" + location + ") | " + category;

                if (discountPercent > 0)
                {
                    lblPricing.Text = "Offer Price: BDT " + finalPrice.ToString("N2") + " (" + discountPercent + "% OFF - Original: BDT " + originalPrice.ToString("N2") + ")";
                }
                else
                {
                    lblPricing.Text = "Price: BDT " + originalPrice.ToString("N2");
                }

                if (currentStock > 0)
                {
                    lblStockInfo.Text = "Available Stock: " + currentStock + " unit(s)";
                    lblStockInfo.ForeColor = ThemeHelper.TextDark;
                }
                else
                {
                    lblStockInfo.Text = "Available Stock: Out of Stock (0)";
                    lblStockInfo.ForeColor = ThemeHelper.ErrorRed;
                }

                if (reviewCount > 0)
                {
                    lblAvgRating.Text = "Average Rating: " + avgRating.ToString("0.00") + " / 5.00 (" + reviewCount + " review(s))";
                }
                else
                {
                    lblAvgRating.Text = "Average Rating: No reviews yet";
                }

                txtDescriptionReadOnly.Text = description;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load product details: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadProductReviews()
        {
            try
            {
                string query = "SELECT u.FullName AS CustomerName, r.Rating, r.Comment, r.ReviewDate " +
                               "FROM Reviews r INNER JOIN Users u ON r.CustomerId = u.UserId " +
                               "WHERE r.ProductId = @ProductId ORDER BY r.ReviewDate DESC;";

                DataTable dt = DbHelper.ExecuteQuery(query, new SqlParameter[] { new SqlParameter("@ProductId", productId) });

                if (dt != null)
                {
                    dgvReviews.DataSource = dt;

                    if (dgvReviews.Columns.Contains("CustomerName"))
                    {
                        dgvReviews.Columns["CustomerName"].HeaderText = "Customer";
                        dgvReviews.Columns["CustomerName"].FillWeight = 95;
                    }
                    if (dgvReviews.Columns.Contains("Rating"))
                    {
                        dgvReviews.Columns["Rating"].HeaderText = "Rating";
                        dgvReviews.Columns["Rating"].FillWeight = 55;
                    }
                    if (dgvReviews.Columns.Contains("Comment"))
                    {
                        dgvReviews.Columns["Comment"].HeaderText = "Comment";
                        dgvReviews.Columns["Comment"].FillWeight = 180;
                    }
                    if (dgvReviews.Columns.Contains("ReviewDate"))
                    {
                        dgvReviews.Columns["ReviewDate"].HeaderText = "Date";
                        dgvReviews.Columns["ReviewDate"].DefaultCellStyle.Format = "yyyy-MM-dd";
                        dgvReviews.Columns["ReviewDate"].FillWeight = 80;
                    }
                }
            }
            catch (Exception ex)
            {
                ShowLabelError(lblReviewError, ex.Message);
            }
        }

        private void BtnAddToCart_Click(object sender, EventArgs e)
        {
            try
            {
                ClearLabelError(lblCartError);
                if (Session.CurrentUser == null)
                {
                    return;
                }

                int addQuantity = (int)nudQuantity.Value;
                if (addQuantity <= 0)
                {
                    ShowLabelError(lblCartError, "Quantity must be at least 1.");
                    return;
                }

                object stockObj = DbHelper.ExecuteScalar(
                    "SELECT Stock FROM Products WHERE ProductId = @ProductId;",
                    new SqlParameter[] { new SqlParameter("@ProductId", productId) });

                if (stockObj == null)
                {
                    return;
                }

                currentStock = Convert.ToInt32(stockObj);
                if (currentStock <= 0)
                {
                    ShowLabelError(lblCartError, "Sorry, this item is currently out of stock.");
                    LoadProductDetails();
                    return;
                }

                if (addQuantity > currentStock)
                {
                    ShowLabelError(lblCartError, "Requested quantity (" + addQuantity + ") exceeds available stock (" + currentStock + ").");
                    return;
                }

                int customerId = Session.CurrentUser.UserId;

                // Check existing cart item
                DataTable existingDt = DbHelper.ExecuteQuery(
                    "SELECT CartId, Quantity FROM Cart WHERE CustomerId = @CustomerId AND ProductId = @ProductId;",
                    new SqlParameter[]
                    {
                        new SqlParameter("@CustomerId", customerId),
                        new SqlParameter("@ProductId", productId)
                    });

                if (existingDt == null)
                {
                    return;
                }

                if (existingDt.Rows.Count > 0)
                {
                    int cartId = Convert.ToInt32(existingDt.Rows[0]["CartId"]);
                    int existingQty = Convert.ToInt32(existingDt.Rows[0]["Quantity"]);

                    if (existingQty + addQuantity > currentStock)
                    {
                        ShowLabelError(lblCartError, "Cannot add " + addQuantity + " more. Only " + currentStock + " in stock (" + existingQty + " already in cart).");
                        return;
                    }

                    int affected = DbHelper.ExecuteNonQuery(
                        "UPDATE Cart SET Quantity = Quantity + @AddQuantity, AddedDate = GETDATE() WHERE CartId = @CartId AND CustomerId = @CustomerId;",
                        new SqlParameter[]
                        {
                            new SqlParameter("@AddQuantity", addQuantity),
                            new SqlParameter("@CartId", cartId),
                            new SqlParameter("@CustomerId", customerId)
                        });

                    if (affected > 0)
                    {
                        MessageBox.Show("Updated '" + currentProductName + "' quantity in cart to " + (existingQty + addQuantity) + "!", "Cart Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    int affected = DbHelper.ExecuteNonQuery(
                        "INSERT INTO Cart (CustomerId, ProductId, Quantity) VALUES (@CustomerId, @ProductId, @Quantity);",
                        new SqlParameter[]
                        {
                            new SqlParameter("@CustomerId", customerId),
                            new SqlParameter("@ProductId", productId),
                            new SqlParameter("@Quantity", addQuantity)
                        });

                    if (affected > 0)
                    {
                        MessageBox.Show("Added " + addQuantity + " x '" + currentProductName + "' to your cart!", "Added to Cart", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowLabelError(lblCartError, ex.Message);
            }
        }

        private void BtnSubmitReview_Click(object sender, EventArgs e)
        {
            try
            {
                ClearLabelError(lblReviewError);
                if (Session.CurrentUser == null)
                {
                    return;
                }

                int rating = 0;
                if (cmbRating.SelectedItem == null || !int.TryParse(cmbRating.SelectedItem.ToString(), out rating) || rating < 1 || rating > 5)
                {
                    ShowLabelError(lblReviewError, "Please select a rating between 1 and 5.");
                    return;
                }

                string comment = txtReviewComment.Text.Trim();
                if (string.IsNullOrEmpty(comment))
                {
                    ShowLabelError(lblReviewError, "Please write a short review comment.");
                    return;
                }

                int customerId = Session.CurrentUser.UserId;

                int affected = DbHelper.ExecuteNonQuery(
                    "INSERT INTO Reviews (CustomerId, ProductId, Rating, Comment) VALUES (@CustomerId, @ProductId, @Rating, @Comment);",
                    new SqlParameter[]
                    {
                        new SqlParameter("@CustomerId", customerId),
                        new SqlParameter("@ProductId", productId),
                        new SqlParameter("@Rating", rating),
                        new SqlParameter("@Comment", comment)
                    });

                if (affected > 0)
                {
                    txtReviewComment.Clear();
                    cmbRating.SelectedIndex = 0;

                    LoadProductDetails();
                    LoadProductReviews();

                    MessageBox.Show("Thank you! Your review has been submitted.", "Review Submitted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                ShowLabelError(lblReviewError, ex.Message);
            }
        }

        private void NavigateBack()
        {
            returningToParent = true;
            if (browseForm != null)
            {
                browseForm.RefreshMenuAndCartBadge();
                browseForm.Show();
            }
            Close();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            if (!returningToParent && browseForm != null)
            {
                browseForm.RefreshMenuAndCartBadge();
                browseForm.Show();
            }
        }
    }
}
