using System;
using System.Data;
using System.Windows.Forms;
using CoffeeShopChain.Data;
using CoffeeShopChain.UI;
using Microsoft.Data.SqlClient;

namespace CoffeeShopChain.Forms
{
    public partial class AdminReviewsForm : Form
    {
        private AdminDashboardForm dashboardForm;
        private bool returningToDashboard = false;

        public AdminReviewsForm()
        {
            InitializeComponent();
        }

        public AdminReviewsForm(AdminDashboardForm parentDashboard) : this()
        {
            dashboardForm = parentDashboard;
        }

        private void AdminReviewsForm_Load(object sender, EventArgs e)
        {
            if (this.DesignMode)
            {
                return;
            }

            ThemeHelper.StyleDataGridView(dgvReviews);

            string branchName = "Branch";
            if (!string.IsNullOrEmpty(Session.CurrentShopName))
            {
                branchName = Session.CurrentShopName;
            }

            Text = "Branch Customer Reviews - " + branchName;
            lblHeaderSubtitle.Text = "Branch: " + branchName + " (Shop ID: " + Session.CurrentShopId + ") - Customer ratings and feedback for your menu items";

            if (Session.CurrentUser == null || !Session.CurrentShopId.HasValue)
            {
                MessageBox.Show("Branch session expired or missing. Please log in again.", "Session Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                NavigateBack();
                return;
            }

            LoadReviews();
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadReviews();
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            NavigateBack();
        }

        // Load branch reviews
        private void LoadReviews()
        {
            try
            {
                if (!Session.CurrentShopId.HasValue)
                {
                    return;
                }

                int shopId = Session.CurrentShopId.Value;

                string summaryQuery = "SELECT COUNT(r.ReviewId) AS TotalReviews, " +
                                      "ISNULL(CAST(ROUND(AVG(CAST(r.Rating AS DECIMAL(10, 2))), 2) AS DECIMAL(10, 2)), 0.00) AS AverageRating " +
                                      "FROM Reviews r INNER JOIN Products p ON r.ProductId = p.ProductId WHERE p.ShopId = @ShopId;";

                DataTable summaryDt = DbHelper.ExecuteQuery(summaryQuery, new SqlParameter[] { new SqlParameter("@ShopId", shopId) });

                if (summaryDt != null && summaryDt.Rows.Count > 0)
                {
                    int totalReviews = Convert.ToInt32(summaryDt.Rows[0]["TotalReviews"]);
                    decimal avgRating = Convert.ToDecimal(summaryDt.Rows[0]["AverageRating"]);

                    lblTotalReviewsValue.Text = totalReviews.ToString();
                    if (totalReviews > 0)
                    {
                        lblAverageRatingValue.Text = avgRating.ToString("0.00") + " / 5.00";
                    }
                    else
                    {
                        lblAverageRatingValue.Text = "No ratings yet";
                    }
                }

                string reviewsQuery = "SELECT u.FullName AS CustomerName, p.Name AS ProductName, r.Rating, r.Comment, r.ReviewDate " +
                                      "FROM Reviews r " +
                                      "INNER JOIN Products p ON r.ProductId = p.ProductId " +
                                      "INNER JOIN Users u ON r.CustomerId = u.UserId " +
                                      "WHERE p.ShopId = @ShopId ORDER BY r.ReviewDate DESC;";

                DataTable reviewsDt = DbHelper.ExecuteQuery(reviewsQuery, new SqlParameter[] { new SqlParameter("@ShopId", shopId) });

                if (reviewsDt != null)
                {
                    dgvReviews.DataSource = reviewsDt;

                    if (dgvReviews.Columns.Contains("CustomerName"))
                    {
                        dgvReviews.Columns["CustomerName"].HeaderText = "Customer Name";
                        dgvReviews.Columns["CustomerName"].FillWeight = 115;
                    }
                    if (dgvReviews.Columns.Contains("ProductName"))
                    {
                        dgvReviews.Columns["ProductName"].HeaderText = "Product Name";
                        dgvReviews.Columns["ProductName"].FillWeight = 125;
                    }
                    if (dgvReviews.Columns.Contains("Rating"))
                    {
                        dgvReviews.Columns["Rating"].HeaderText = "Rating (1-5)";
                        dgvReviews.Columns["Rating"].FillWeight = 70;
                    }
                    if (dgvReviews.Columns.Contains("Comment"))
                    {
                        dgvReviews.Columns["Comment"].HeaderText = "Comment";
                        dgvReviews.Columns["Comment"].FillWeight = 220;
                    }
                    if (dgvReviews.Columns.Contains("ReviewDate"))
                    {
                        dgvReviews.Columns["ReviewDate"].HeaderText = "Review Date";
                        dgvReviews.Columns["ReviewDate"].DefaultCellStyle.Format = "yyyy-MM-dd HH:mm";
                        dgvReviews.Columns["ReviewDate"].FillWeight = 105;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load branch reviews: " + ex.Message, "Reviews Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void NavigateBack()
        {
            returningToDashboard = true;
            if (dashboardForm != null)
            {
                dashboardForm.RefreshHeader();
                dashboardForm.Show();
            }
            Close();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            if (!returningToDashboard && dashboardForm != null)
            {
                dashboardForm.RefreshHeader();
                dashboardForm.Show();
            }
        }
    }
}
