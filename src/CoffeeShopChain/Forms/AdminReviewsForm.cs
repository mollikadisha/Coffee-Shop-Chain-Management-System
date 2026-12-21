using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using CoffeeShopChain.Data;
using CoffeeShopChain.UI;
using Microsoft.Data.SqlClient;

namespace CoffeeShopChain.Forms
{
    public class AdminReviewsForm : Form
    {
        private readonly AdminDashboardForm dashboardForm;
        private bool returningToDashboard = false;

        private Label lblAverageRatingValue;
        private Label lblTotalReviewsValue;
        private DataGridView dgvReviews;

        public AdminReviewsForm(AdminDashboardForm parentDashboard)
        {
            dashboardForm = parentDashboard;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            string branchName = "Branch";
            if (!string.IsNullOrEmpty(Session.CurrentShopName))
            {
                branchName = Session.CurrentShopName;
            }

            ThemeHelper.ApplyFormTheme(this, "Branch Customer Reviews - " + branchName, 960, 600);

            Panel headerPanel = ThemeHelper.CreateHeaderPanel(
                "Branch Customer Reviews (Read-Only)",
                "Branch: " + branchName + " (Shop ID: " + Session.CurrentShopId + ") - Customer ratings and feedback for your menu items",
                86);

            Button btnBack = new Button();
            btnBack.Text = "Back";
            btnBack.Size = new Size(115, 38);
            btnBack.Location = new Point(815, 24);
            ThemeHelper.StyleAccentButton(btnBack);
            btnBack.Click += BtnBack_Click;
            headerPanel.Controls.Add(btnBack);
            Controls.Add(headerPanel);

            lblAverageRatingValue = CreateMetricCard("Branch Average Rating (AVG)", "0.00 / 5.00", 24, 104, 300);
            lblTotalReviewsValue = CreateMetricCard("Total Branch Reviews (COUNT)", "0", 342, 104, 300);

            Panel policyCard = new Panel();
            policyCard.Location = new Point(660, 104);
            policyCard.Size = new Size(276, 86);
            policyCard.BackColor = ThemeHelper.CardBackground;
            policyCard.BorderStyle = BorderStyle.FixedSingle;

            Label lblPolicy = new Label();
            lblPolicy.Text = "Transparency Policy:\nCustomer reviews are strictly read-only for Branch Admins.";
            lblPolicy.Font = ThemeHelper.SubtitleFont;
            lblPolicy.ForeColor = ThemeHelper.TextMuted;
            lblPolicy.Location = new Point(14, 14);
            lblPolicy.Size = new Size(248, 60);
            policyCard.Controls.Add(lblPolicy);
            Controls.Add(policyCard);

            Panel gridCard = new Panel();
            gridCard.Location = new Point(24, 206);
            gridCard.Size = new Size(912, 370);
            gridCard.BackColor = ThemeHelper.CardBackground;
            gridCard.BorderStyle = BorderStyle.FixedSingle;

            Label lblGridHeader = new Label();
            lblGridHeader.Text = "Customer Feedback for Your Branch Products";
            lblGridHeader.Font = ThemeHelper.SectionFont;
            lblGridHeader.ForeColor = ThemeHelper.DarkEspresso;
            lblGridHeader.AutoSize = true;
            lblGridHeader.Location = new Point(18, 14);
            gridCard.Controls.Add(lblGridHeader);

            Button btnRefresh = new Button();
            btnRefresh.Text = "Refresh";
            btnRefresh.Location = new Point(782, 10);
            btnRefresh.Size = new Size(112, 32);
            ThemeHelper.StyleSecondaryButton(btnRefresh);
            btnRefresh.Click += BtnRefresh_Click;
            gridCard.Controls.Add(btnRefresh);

            dgvReviews = new DataGridView();
            dgvReviews.Location = new Point(18, 52);
            dgvReviews.Size = new Size(876, 300);
            ThemeHelper.StyleDataGridView(dgvReviews);
            dgvReviews.ReadOnly = true;
            dgvReviews.AllowUserToAddRows = false;
            dgvReviews.AllowUserToDeleteRows = false;
            gridCard.Controls.Add(dgvReviews);

            Controls.Add(gridCard);

            Load += AdminReviewsForm_Load;
        }

        private Label CreateMetricCard(string caption, string initialValue, int x, int y, int width)
        {
            Panel card = new Panel();
            card.Location = new Point(x, y);
            card.Size = new Size(width, 86);
            card.BackColor = ThemeHelper.CardBackground;
            card.BorderStyle = BorderStyle.FixedSingle;

            Label lblCaption = new Label();
            lblCaption.Text = caption;
            lblCaption.Font = ThemeHelper.LabelFont;
            lblCaption.ForeColor = ThemeHelper.TextMuted;
            lblCaption.AutoSize = true;
            lblCaption.Location = new Point(14, 12);
            card.Controls.Add(lblCaption);

            Label lblValue = new Label();
            lblValue.Text = initialValue;
            lblValue.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblValue.ForeColor = ThemeHelper.DarkEspresso;
            lblValue.AutoSize = true;
            lblValue.Location = new Point(14, 38);
            card.Controls.Add(lblValue);

            Controls.Add(card);
            return lblValue;
        }

        private void AdminReviewsForm_Load(object sender, EventArgs e)
        {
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
