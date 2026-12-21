using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using CoffeeShopChain.Data;
using CoffeeShopChain.UI;
using Microsoft.Data.SqlClient;

namespace CoffeeShopChain.Forms
{
    public class SuperAdminLowRatedForm : Form
    {
        private static readonly Color LowRatedRowBack = Color.FromArgb(255, 226, 226);
        private static readonly Color LowRatedRowFore = Color.FromArgb(155, 28, 28);

        private readonly SuperAdminDashboardForm dashboardForm;
        private bool returningToDashboard = false;

        private NumericUpDown nudThreshold;
        private Label lblSummaryCount;
        private DataGridView dgvLowRated;
        private Label lblError;

        public SuperAdminLowRatedForm(SuperAdminDashboardForm parentDashboard)
        {
            dashboardForm = parentDashboard;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            ThemeHelper.ApplyFormTheme(this, "Super Admin - Low-Rated Branches Report", 1020, 610);

            Panel headerPanel = ThemeHelper.CreateHeaderPanel(
                "Low-Rated Coffee Shop Branches",
                "Identify underperforming branches using GROUP BY + HAVING AVG(Rating) < Threshold",
                86);

            Button btnHeaderBack = new Button();
            btnHeaderBack.Text = "Back";
            btnHeaderBack.Size = new Size(115, 38);
            btnHeaderBack.Location = new Point(875, 24);
            ThemeHelper.StyleAccentButton(btnHeaderBack);
            btnHeaderBack.Click += BtnBack_Click;
            headerPanel.Controls.Add(btnHeaderBack);
            Controls.Add(headerPanel);

            Panel filterCard = new Panel();
            filterCard.Location = new Point(22, 100);
            filterCard.Size = new Size(976, 66);
            filterCard.BackColor = ThemeHelper.CardBackground;
            filterCard.BorderStyle = BorderStyle.FixedSingle;

            Label lblThreshold = new Label();
            lblThreshold.Text = "Average Rating Below (<):";
            lblThreshold.Font = ThemeHelper.LabelFont;
            lblThreshold.ForeColor = ThemeHelper.TextDark;
            lblThreshold.AutoSize = true;
            lblThreshold.Location = new Point(16, 22);
            filterCard.Controls.Add(lblThreshold);

            nudThreshold = new NumericUpDown();
            nudThreshold.Location = new Point(205, 18);
            nudThreshold.Size = new Size(90, 28);
            nudThreshold.Font = ThemeHelper.InputFont;
            nudThreshold.DecimalPlaces = 1;
            nudThreshold.Increment = 0.5M;
            nudThreshold.Minimum = 1.0M;
            nudThreshold.Maximum = 5.0M;
            nudThreshold.Value = 2.5M;
            filterCard.Controls.Add(nudThreshold);

            Button btnFilter = new Button();
            btnFilter.Text = "Filter";
            btnFilter.Location = new Point(310, 15);
            btnFilter.Size = new Size(115, 34);
            ThemeHelper.StylePrimaryButton(btnFilter);
            btnFilter.Click += BtnFilter_Click;
            filterCard.Controls.Add(btnFilter);

            Button btnReset = new Button();
            btnReset.Text = "Reset (2.5)";
            btnReset.Location = new Point(435, 15);
            btnReset.Size = new Size(115, 34);
            ThemeHelper.StyleSecondaryButton(btnReset);
            btnReset.Click += BtnReset_Click;
            filterCard.Controls.Add(btnReset);

            lblSummaryCount = new Label();
            lblSummaryCount.Text = "Found 0 low-rated branch(es).";
            lblSummaryCount.Font = ThemeHelper.LabelFont;
            lblSummaryCount.ForeColor = LowRatedRowFore;
            lblSummaryCount.AutoSize = true;
            lblSummaryCount.Location = new Point(575, 22);
            filterCard.Controls.Add(lblSummaryCount);

            Controls.Add(filterCard);

            Panel gridCard = new Panel();
            gridCard.Location = new Point(22, 178);
            gridCard.Size = new Size(976, 336);
            gridCard.BackColor = ThemeHelper.CardBackground;
            gridCard.BorderStyle = BorderStyle.FixedSingle;

            dgvLowRated = new DataGridView();
            dgvLowRated.Location = new Point(14, 14);
            dgvLowRated.Size = new Size(946, 306);
            ThemeHelper.StyleDataGridView(dgvLowRated);
            dgvLowRated.AlternatingRowsDefaultCellStyle.BackColor = Color.White;
            dgvLowRated.DataBindingComplete += DgvLowRated_DataBindingComplete;
            gridCard.Controls.Add(dgvLowRated);

            Controls.Add(gridCard);

            lblError = ThemeHelper.CreateErrorLabel(22, 526, 560);
            Controls.Add(lblError);

            Button btnSuspendSelected = new Button();
            btnSuspendSelected.Text = "Suspend Selected Shop";
            btnSuspendSelected.Location = new Point(604, 532);
            btnSuspendSelected.Size = new Size(245, 46);
            ThemeHelper.StyleAccentButton(btnSuspendSelected);
            btnSuspendSelected.Click += BtnSuspendSelected_Click;
            Controls.Add(btnSuspendSelected);

            Button btnBottomBack = new Button();
            btnBottomBack.Text = "Back";
            btnBottomBack.Location = new Point(863, 532);
            btnBottomBack.Size = new Size(135, 46);
            ThemeHelper.StyleSecondaryButton(btnBottomBack);
            btnBottomBack.Click += BtnBack_Click;
            Controls.Add(btnBottomBack);

            Load += SuperAdminLowRatedForm_Load;
        }

        private void SuperAdminLowRatedForm_Load(object sender, EventArgs e)
        {
            if (Session.CurrentUser == null || Session.CurrentUser.UserType != "SuperAdmin")
            {
                MessageBox.Show("Unauthorized access. Super Admin login required.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                NavigateBack();
                return;
            }

            LoadLowRatedShops();
        }

        private void BtnFilter_Click(object sender, EventArgs e)
        {
            LoadLowRatedShops();
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            nudThreshold.Value = 2.5M;
            LoadLowRatedShops();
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

        private void LoadLowRatedShops()
        {
            try
            {
                ClearError();
                decimal threshold = nudThreshold.Value;

                string query = "SELECT s.ShopId, s.OwnerId, s.ShopName, u.FullName AS OwnerName, u.Email AS OwnerEmail, " +
                               "COUNT(r.ReviewId) AS ReviewCount, CAST(ROUND(AVG(CAST(r.Rating AS DECIMAL(10, 2))), 2) AS DECIMAL(10, 2)) AS AvgRating, s.Status AS ShopStatus " +
                               "FROM Shops s " +
                               "INNER JOIN Users u ON s.OwnerId = u.UserId " +
                               "INNER JOIN Products p ON s.ShopId = p.ShopId " +
                               "INNER JOIN Reviews r ON p.ProductId = r.ProductId " +
                               "GROUP BY s.ShopId, s.OwnerId, s.ShopName, u.FullName, u.Email, s.Status " +
                               "HAVING AVG(CAST(r.Rating AS DECIMAL(10, 2))) < @Threshold " +
                               "ORDER BY AvgRating ASC;";

                DataTable dt = DbHelper.ExecuteQuery(query, new SqlParameter[] { new SqlParameter("@Threshold", threshold) });
                if (dt == null)
                {
                    return;
                }

                dgvLowRated.DataSource = dt;

                if (dgvLowRated.Columns.Contains("OwnerId"))
                {
                    dgvLowRated.Columns["OwnerId"].Visible = false;
                }
                if (dgvLowRated.Columns.Contains("ShopId"))
                {
                    dgvLowRated.Columns["ShopId"].HeaderText = "ID";
                    dgvLowRated.Columns["ShopId"].FillWeight = 42;
                }
                if (dgvLowRated.Columns.Contains("ShopName"))
                {
                    dgvLowRated.Columns["ShopName"].HeaderText = "Shop Name";
                    dgvLowRated.Columns["ShopName"].FillWeight = 160;
                }
                if (dgvLowRated.Columns.Contains("OwnerName"))
                {
                    dgvLowRated.Columns["OwnerName"].HeaderText = "Owner Name";
                    dgvLowRated.Columns["OwnerName"].FillWeight = 115;
                }
                if (dgvLowRated.Columns.Contains("OwnerEmail"))
                {
                    dgvLowRated.Columns["OwnerEmail"].HeaderText = "Owner Email";
                    dgvLowRated.Columns["OwnerEmail"].FillWeight = 135;
                }
                if (dgvLowRated.Columns.Contains("ReviewCount"))
                {
                    dgvLowRated.Columns["ReviewCount"].HeaderText = "Reviews";
                    dgvLowRated.Columns["ReviewCount"].FillWeight = 68;
                }
                if (dgvLowRated.Columns.Contains("AvgRating"))
                {
                    dgvLowRated.Columns["AvgRating"].HeaderText = "Avg Rating";
                    dgvLowRated.Columns["AvgRating"].DefaultCellStyle.Format = "0.00";
                    dgvLowRated.Columns["AvgRating"].FillWeight = 78;
                }
                if (dgvLowRated.Columns.Contains("ShopStatus"))
                {
                    dgvLowRated.Columns["ShopStatus"].HeaderText = "Shop Status";
                    dgvLowRated.Columns["ShopStatus"].FillWeight = 80;
                }

                if (dt.Rows.Count > 0)
                {
                    lblSummaryCount.Text = "Alert: " + dt.Rows.Count + " branch(es) have an average rating below " + threshold.ToString("0.0");
                }
                else
                {
                    lblSummaryCount.Text = "No branches have an average rating below " + threshold.ToString("0.0");
                }

                HighlightLowRatedRows();
            }
            catch (Exception ex)
            {
                ShowError("Failed to load low-rated shops: " + ex.Message);
            }
        }

        private void DgvLowRated_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            HighlightLowRatedRows();
        }

        private void HighlightLowRatedRows()
        {
            foreach (DataGridViewRow row in dgvLowRated.Rows)
            {
                row.DefaultCellStyle.BackColor = LowRatedRowBack;
                row.DefaultCellStyle.ForeColor = LowRatedRowFore;
                row.DefaultCellStyle.SelectionBackColor = Color.FromArgb(192, 57, 43);
                row.DefaultCellStyle.SelectionForeColor = Color.White;
            }
        }

        private void BtnSuspendSelected_Click(object sender, EventArgs e)
        {
            try
            {
                ClearError();
                if (dgvLowRated.CurrentRow == null || dgvLowRated.CurrentRow.Index < 0)
                {
                    ShowError("Please select a low-rated shop row from the table first.");
                    return;
                }

                DataGridViewRow row = dgvLowRated.CurrentRow;
                int shopId = Convert.ToInt32(row.Cells["ShopId"].Value);
                int ownerId = Convert.ToInt32(row.Cells["OwnerId"].Value);
                string shopName = row.Cells["ShopName"].Value.ToString();
                string avgRating = row.Cells["AvgRating"].Value.ToString();

                DialogResult confirm = MessageBox.Show(
                    "Suspend '" + shopName + "' (Avg Rating: " + avgRating + ") and its Shop Owner account?",
                    "Confirm Suspend Low-Rated Shop",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirm != DialogResult.Yes)
                {
                    return;
                }

                DbHelper.ExecuteNonQuery(
                    "UPDATE Shops SET Status = 'Suspended' WHERE ShopId = @ShopId;",
                    new SqlParameter[] { new SqlParameter("@ShopId", shopId) });

                DbHelper.ExecuteNonQuery(
                    "UPDATE Users SET Status = 'Suspended' WHERE UserId = @OwnerId AND UserType = 'Admin';",
                    new SqlParameter[] { new SqlParameter("@OwnerId", ownerId) });

                MessageBox.Show("'" + shopName + "' and its Shop Owner account have been Suspended.", "Shop Suspended", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadLowRatedShops();
            }
            catch (Exception ex)
            {
                ShowError("Suspend failed: " + ex.Message);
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
