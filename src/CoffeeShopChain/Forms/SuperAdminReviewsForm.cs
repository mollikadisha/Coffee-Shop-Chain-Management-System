using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using CoffeeShopChain.Data;
using CoffeeShopChain.UI;
using Microsoft.Data.SqlClient;

namespace CoffeeShopChain.Forms
{
    public class SuperAdminReviewsForm : Form
    {
        private readonly SuperAdminDashboardForm dashboardForm;
        private bool returningToDashboard = false;

        private TextBox txtKeyword;
        private ComboBox cmbRatingFilter;
        private DataGridView dgvReviews;
        private Label lblError;

        public SuperAdminReviewsForm(SuperAdminDashboardForm parentDashboard)
        {
            dashboardForm = parentDashboard;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            ThemeHelper.ApplyFormTheme(this, "Super Admin - Customer Review Moderation", 1040, 610);

            Panel headerPanel = ThemeHelper.CreateHeaderPanel(
                "Platform Review Moderation",
                "Inspect customer reviews across all branches and remove abusive or fake entries",
                86);

            Button btnHeaderBack = new Button();
            btnHeaderBack.Text = "Back";
            btnHeaderBack.Size = new Size(115, 38);
            btnHeaderBack.Location = new Point(895, 24);
            ThemeHelper.StyleAccentButton(btnHeaderBack);
            btnHeaderBack.Click += BtnBack_Click;
            headerPanel.Controls.Add(btnHeaderBack);
            Controls.Add(headerPanel);

            Panel filterCard = new Panel();
            filterCard.Location = new Point(22, 100);
            filterCard.Size = new Size(996, 66);
            filterCard.BackColor = ThemeHelper.CardBackground;
            filterCard.BorderStyle = BorderStyle.FixedSingle;

            Label lblSearch = new Label();
            lblSearch.Text = "Keyword Search:";
            lblSearch.Font = ThemeHelper.LabelFont;
            lblSearch.ForeColor = ThemeHelper.TextDark;
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(16, 22);
            filterCard.Controls.Add(lblSearch);

            txtKeyword = new TextBox();
            txtKeyword.Location = new Point(142, 18);
            txtKeyword.Size = new Size(315, 28);
            txtKeyword.Font = ThemeHelper.InputFont;
            txtKeyword.PlaceholderText = "Shop, product, customer, or comment text...";
            txtKeyword.KeyDown += TxtKeyword_KeyDown;
            filterCard.Controls.Add(txtKeyword);

            Label lblRating = new Label();
            lblRating.Text = "Rating Filter:";
            lblRating.Font = ThemeHelper.LabelFont;
            lblRating.ForeColor = ThemeHelper.TextDark;
            lblRating.AutoSize = true;
            lblRating.Location = new Point(478, 22);
            filterCard.Controls.Add(lblRating);

            cmbRatingFilter = new ComboBox();
            cmbRatingFilter.Location = new Point(575, 18);
            cmbRatingFilter.Size = new Size(155, 28);
            cmbRatingFilter.Font = ThemeHelper.InputFont;
            cmbRatingFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRatingFilter.Items.Add("All");
            cmbRatingFilter.Items.Add("1 Star");
            cmbRatingFilter.Items.Add("2 Stars");
            cmbRatingFilter.Items.Add("3 Stars");
            cmbRatingFilter.Items.Add("4 Stars");
            cmbRatingFilter.Items.Add("5 Stars");
            cmbRatingFilter.SelectedIndex = 0;
            cmbRatingFilter.SelectedIndexChanged += CmbRatingFilter_SelectedIndexChanged;
            filterCard.Controls.Add(cmbRatingFilter);

            Button btnFilter = new Button();
            btnFilter.Text = "Search";
            btnFilter.Location = new Point(748, 15);
            btnFilter.Size = new Size(110, 34);
            ThemeHelper.StylePrimaryButton(btnFilter);
            btnFilter.Click += BtnFilter_Click;
            filterCard.Controls.Add(btnFilter);

            Button btnReset = new Button();
            btnReset.Text = "Reset";
            btnReset.Location = new Point(868, 15);
            btnReset.Size = new Size(110, 34);
            ThemeHelper.StyleSecondaryButton(btnReset);
            btnReset.Click += BtnReset_Click;
            filterCard.Controls.Add(btnReset);

            Controls.Add(filterCard);

            Panel gridCard = new Panel();
            gridCard.Location = new Point(22, 178);
            gridCard.Size = new Size(996, 336);
            gridCard.BackColor = ThemeHelper.CardBackground;
            gridCard.BorderStyle = BorderStyle.FixedSingle;

            dgvReviews = new DataGridView();
            dgvReviews.Location = new Point(14, 14);
            dgvReviews.Size = new Size(966, 306);
            ThemeHelper.StyleDataGridView(dgvReviews);
            gridCard.Controls.Add(dgvReviews);

            Controls.Add(gridCard);

            lblError = ThemeHelper.CreateErrorLabel(22, 526, 580);
            Controls.Add(lblError);

            Button btnDeleteReview = new Button();
            btnDeleteReview.Text = "Delete Selected Review";
            btnDeleteReview.Location = new Point(624, 532);
            btnDeleteReview.Size = new Size(245, 46);
            ThemeHelper.StyleSecondaryButton(btnDeleteReview);
            btnDeleteReview.ForeColor = ThemeHelper.ErrorRed;
            btnDeleteReview.FlatAppearance.BorderColor = ThemeHelper.ErrorRed;
            btnDeleteReview.Click += BtnDeleteReview_Click;
            Controls.Add(btnDeleteReview);

            Button btnBottomBack = new Button();
            btnBottomBack.Text = "Back";
            btnBottomBack.Location = new Point(883, 532);
            btnBottomBack.Size = new Size(135, 46);
            ThemeHelper.StyleSecondaryButton(btnBottomBack);
            btnBottomBack.Click += BtnBack_Click;
            Controls.Add(btnBottomBack);

            Load += SuperAdminReviewsForm_Load;
        }

        private void SuperAdminReviewsForm_Load(object sender, EventArgs e)
        {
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
            LoadReviews();
        }

        private void BtnFilter_Click(object sender, EventArgs e)
        {
            LoadReviews();
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            txtKeyword.Clear();
            cmbRatingFilter.SelectedIndex = 0;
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
