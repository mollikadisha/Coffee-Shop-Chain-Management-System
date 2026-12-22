using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using CoffeeShopChain.Data;
using CoffeeShopChain.UI;
using Microsoft.Data.SqlClient;

namespace CoffeeShopChain.Forms
{
    public partial class SuperAdminReviewsForm : Form
    {
        private readonly SuperAdminDashboardForm dashboardForm;
        private bool returningToDashboard = false;
        private bool isInitializing = false;

        public SuperAdminReviewsForm() : this(null)
        {
        }

        public SuperAdminReviewsForm(SuperAdminDashboardForm parentDashboard)
        {
            dashboardForm = parentDashboard;
            InitializeComponent();
        }

        private void SuperAdminReviewsForm_Load(object sender, EventArgs e)
        {
            if (DesignMode)
            {
                return;
            }

            ThemeHelper.StyleDataGridView(dgvReviews);

            isInitializing = true;
            if (cmbRatingFilter.Items.Count > 0)
            {
                cmbRatingFilter.SelectedIndex = 0;
            }
            isInitializing = false;

            if (Session.CurrentUser == null || Session.CurrentUser.UserType != "SuperAdmin")
            {
                MessageBox.Show("Unauthorized access. Super Admin login required.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                NavigateBack();
                return;
            }

            LoadReviews();
        }

        private void TxtKeyword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                LoadReviews();
            }
        }

        private void CmbRatingFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (DesignMode || isInitializing)
            {
                return;
            }

            LoadReviews();
        }

        private void BtnFilter_Click(object sender, EventArgs e)
        {
            LoadReviews();
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            isInitializing = true;
            txtKeyword.Clear();
            cmbRatingFilter.SelectedIndex = 0;
            isInitializing = false;
            LoadReviews();
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            NavigateBack();
        }

        private void ShowError(string message)
        {
            lblError.Text = message;
            lblError.Visible = true;
        }

        private void ClearError()
        {
            lblError.Text = "";
            lblError.Visible = false;
        }

        private void LoadReviews()
        {
            try
            {
                ClearError();

                string query = "SELECT r.ReviewId, s.ShopName, p.Name AS ProductName, u.FullName AS CustomerName, " +
                               "r.Rating, r.Comment, r.ReviewDate " +
                               "FROM Reviews r " +
                               "INNER JOIN Users u ON r.CustomerId = u.UserId " +
                               "INNER JOIN Products p ON r.ProductId = p.ProductId " +
                               "INNER JOIN Shops s ON p.ShopId = s.ShopId " +
                               "WHERE 1 = 1";

                List<SqlParameter> parameters = new List<SqlParameter>();

                string keyword = txtKeyword.Text.Trim();
                if (!string.IsNullOrEmpty(keyword))
                {
                    query += " AND (s.ShopName LIKE @Keyword OR p.Name LIKE @Keyword OR u.FullName LIKE @Keyword OR ISNULL(r.Comment, '') LIKE @Keyword)";
                    parameters.Add(new SqlParameter("@Keyword", "%" + keyword + "%"));
                }

                if (cmbRatingFilter.SelectedIndex > 0)
                {
                    int starValue = cmbRatingFilter.SelectedIndex;
                    query += " AND r.Rating = @Rating";
                    parameters.Add(new SqlParameter("@Rating", starValue));
                }

                query += " ORDER BY r.ReviewDate DESC, r.ReviewId DESC;";

                DataTable dt = DbHelper.ExecuteQuery(query, parameters.ToArray());
                if (dt == null)
                {
                    return;
                }

                dgvReviews.DataSource = dt;

                if (dgvReviews.Columns.Contains("ReviewId"))
                {
                    dgvReviews.Columns["ReviewId"].HeaderText = "ID";
                    dgvReviews.Columns["ReviewId"].FillWeight = 42;
                }
                if (dgvReviews.Columns.Contains("ShopName"))
                {
                    dgvReviews.Columns["ShopName"].HeaderText = "Branch / Shop";
                    dgvReviews.Columns["ShopName"].FillWeight = 135;
                }
                if (dgvReviews.Columns.Contains("ProductName"))
                {
                    dgvReviews.Columns["ProductName"].HeaderText = "Product";
                    dgvReviews.Columns["ProductName"].FillWeight = 115;
                }
                if (dgvReviews.Columns.Contains("CustomerName"))
                {
                    dgvReviews.Columns["CustomerName"].HeaderText = "Customer";
                    dgvReviews.Columns["CustomerName"].FillWeight = 100;
                }
                if (dgvReviews.Columns.Contains("Rating"))
                {
                    dgvReviews.Columns["Rating"].HeaderText = "Rating";
                    dgvReviews.Columns["Rating"].FillWeight = 55;
                }
                if (dgvReviews.Columns.Contains("Comment"))
                {
                    dgvReviews.Columns["Comment"].HeaderText = "Review Comment";
                    dgvReviews.Columns["Comment"].FillWeight = 200;
                }
                if (dgvReviews.Columns.Contains("ReviewDate"))
                {
                    dgvReviews.Columns["ReviewDate"].HeaderText = "Date";
                    dgvReviews.Columns["ReviewDate"].DefaultCellStyle.Format = "yyyy-MM-dd HH:mm";
                    dgvReviews.Columns["ReviewDate"].FillWeight = 95;
                }
            }
            catch (Exception ex)
            {
                ShowError("Failed to load reviews: " + ex.Message);
            }
        }

        private void BtnDeleteReview_Click(object sender, EventArgs e)
        {
            try
            {
                ClearError();
                if (dgvReviews.CurrentRow == null || dgvReviews.CurrentRow.Index < 0)
                {
                    ShowError("Please select a review row from the table to delete.");
                    return;
                }

                DataGridViewRow row = dgvReviews.CurrentRow;
                int reviewId = Convert.ToInt32(row.Cells["ReviewId"].Value);
                string customerName = row.Cells["CustomerName"].Value.ToString();
                string productName = row.Cells["ProductName"].Value.ToString();

                DialogResult confirm = MessageBox.Show(
                    "Are you sure you want to delete Review #" + reviewId + " by '" + customerName + "' on '" + productName + "'?",
                    "Confirm Delete Review",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirm != DialogResult.Yes)
                {
                    return;
                }

                int affected = DbHelper.ExecuteNonQuery(
                    "DELETE FROM Reviews WHERE ReviewId = @ReviewId;",
                    new SqlParameter[] { new SqlParameter("@ReviewId", reviewId) });

                if (affected > 0)
                {
                    MessageBox.Show("Review #" + reviewId + " was removed successfully.", "Review Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadReviews();
                }
            }
            catch (Exception ex)
            {
                ShowError("Delete review failed: " + ex.Message);
            }
        }

        private void NavigateBack()
        {
            returningToDashboard = true;
            if (dashboardForm != null)
            {
                dashboardForm.Show();
            }
            Close();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            if (!returningToDashboard && dashboardForm != null)
            {
                dashboardForm.Show();
            }
        }
    }
}