using System;
using System.Data;
using System.Windows.Forms;
using CoffeeShopChain.Data;
using CoffeeShopChain.UI;
using Microsoft.Data.SqlClient;

namespace CoffeeShopChain.Forms
{
    public partial class CustomerProductDetailForm : Form
    {
        private CustomerBrowseForm browseForm;
        private int productId;
        private bool returningToParent = false;
        private int currentStock = 0;
        private string currentProductName = "";

        public CustomerProductDetailForm()
        {
            InitializeComponent();
        }

        public CustomerProductDetailForm(CustomerBrowseForm parentBrowseForm, int selectedProductId) : this()
        {
            browseForm = parentBrowseForm;
            productId = selectedProductId;
        }

        private void CustomerProductDetailForm_Load(object sender, EventArgs e)
        {
            if (this.DesignMode)
            {
                return;
            }

            ThemeHelper.StyleDataGridView(dgvReviews);

            if (cmbRating.Items.Count > 0 && cmbRating.SelectedIndex < 0)
            {
                cmbRating.SelectedIndex = 0;
            }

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
                    if (cmbRating.Items.Count > 0)
                    {
                        cmbRating.SelectedIndex = 0;
                    }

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
