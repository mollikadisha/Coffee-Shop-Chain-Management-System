using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using CoffeeShopChain.Data;
using CoffeeShopChain.UI;
using Microsoft.Data.SqlClient;

namespace CoffeeShopChain.Forms
{
    public partial class SuperAdminLowRatedForm : Form
    {
        private static readonly Color LowRatedRowBack = Color.FromArgb(255, 226, 226);
        private static readonly Color LowRatedRowFore = Color.FromArgb(155, 28, 28);

        private readonly SuperAdminDashboardForm dashboardForm;
        private bool returningToDashboard = false;

        public SuperAdminLowRatedForm() : this(null)
        {
        }

        public SuperAdminLowRatedForm(SuperAdminDashboardForm parentDashboard)
        {
            dashboardForm = parentDashboard;
            InitializeComponent();
        }

        private void SuperAdminLowRatedForm_Load(object sender, EventArgs e)
        {
            if (DesignMode)
            {
                return;
            }

            ThemeHelper.StyleDataGridView(dgvLowRated);
            dgvLowRated.AlternatingRowsDefaultCellStyle.BackColor = Color.White;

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