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
    public partial class SuperAdminShopsForm : Form
    {
        private static readonly Color PendingRowBack = Color.FromArgb(255, 244, 214);
        private static readonly Color PendingRowFore = Color.FromArgb(140, 86, 0);
        private static readonly Color SuspendedRowBack = Color.FromArgb(255, 226, 226);
        private static readonly Color SuspendedRowFore = Color.FromArgb(155, 28, 28);

        private readonly SuperAdminDashboardForm dashboardForm;
        private bool returningToDashboard = false;

        public SuperAdminShopsForm() : this(null)
        {
        }

        public SuperAdminShopsForm(SuperAdminDashboardForm parentDashboard)
        {
            dashboardForm = parentDashboard;
            InitializeComponent();
        }

        private void SuperAdminShopsForm_Load(object sender, EventArgs e)
        {
            if (DesignMode)
            {
                return;
            }

            ThemeHelper.StyleDataGridView(dgvShops);
            dgvShops.AlternatingRowsDefaultCellStyle.BackColor = Color.White;
            cmbStatusFilter.SelectedIndex = 0;

            if (!EnsureSuperAdminSession())
            {
                return;
            }
            LoadShops();
        }

        private void TxtKeyword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                LoadShops();
            }
        }

        private void CmbStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (DesignMode || !IsHandleCreated)
            {
                return;
            }
            LoadShops();
        }

        private void BtnApplyFilter_Click(object sender, EventArgs e)
        {
            LoadShops();
        }

        private void BtnResetFilter_Click(object sender, EventArgs e)
        {
            txtKeyword.Clear();
            cmbStatusFilter.SelectedIndex = 0;
            LoadShops();
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            NavigateBack();
        }

        private bool EnsureSuperAdminSession()
        {
            if (Session.CurrentUser == null || Session.CurrentUser.UserType != "SuperAdmin")
            {
                MessageBox.Show("Unauthorized access. Super Admin login required.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                NavigateBack();
                return false;
            }
            return true;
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

        private void LoadShops()
        {
            try
            {
                ClearError();

                string query = "SELECT s.ShopId, s.OwnerId, s.ShopName, s.Location, u.FullName AS OwnerName, " +
                               "u.Email AS OwnerEmail, s.Phone, s.Status AS ShopStatus, u.Status AS OwnerStatus " +
                               "FROM Shops s INNER JOIN Users u ON s.OwnerId = u.UserId WHERE 1 = 1";

                List<SqlParameter> parameters = new List<SqlParameter>();

                string keyword = txtKeyword.Text.Trim();
                if (!string.IsNullOrEmpty(keyword))
                {
                    query += " AND (s.ShopName LIKE @Keyword OR s.Location LIKE @Keyword OR u.FullName LIKE @Keyword OR u.Email LIKE @Keyword)";
                    parameters.Add(new SqlParameter("@Keyword", "%" + keyword + "%"));
                }

                string statusFilter = "All";
                if (cmbStatusFilter.SelectedItem != null)
                {
                    statusFilter = cmbStatusFilter.SelectedItem.ToString();
                }

                if (statusFilter != "All")
                {
                    query += " AND s.Status = @Status";
                    parameters.Add(new SqlParameter("@Status", statusFilter));
                }

                query += " ORDER BY CASE s.Status WHEN 'Pending' THEN 1 WHEN 'Active' THEN 2 WHEN 'Suspended' THEN 3 ELSE 4 END, s.ShopId ASC;";

                DataTable dt = DbHelper.ExecuteQuery(query, parameters.ToArray());
                if (dt == null)
                {
                    return;
                }

                dgvShops.DataSource = dt;

                if (dgvShops.Columns.Contains("OwnerId"))
                {
                    dgvShops.Columns["OwnerId"].Visible = false;
                }
                if (dgvShops.Columns.Contains("ShopId"))
                {
                    dgvShops.Columns["ShopId"].HeaderText = "ID";
                    dgvShops.Columns["ShopId"].FillWeight = 42;
                }
                if (dgvShops.Columns.Contains("ShopName"))
                {
                    dgvShops.Columns["ShopName"].HeaderText = "Shop Name";
                    dgvShops.Columns["ShopName"].FillWeight = 155;
                }
                if (dgvShops.Columns.Contains("Location"))
                {
                    dgvShops.Columns["Location"].FillWeight = 80;
                }
                if (dgvShops.Columns.Contains("OwnerName"))
                {
                    dgvShops.Columns["OwnerName"].HeaderText = "Owner Name";
                    dgvShops.Columns["OwnerName"].FillWeight = 110;
                }
                if (dgvShops.Columns.Contains("OwnerEmail"))
                {
                    dgvShops.Columns["OwnerEmail"].HeaderText = "Owner Email";
                    dgvShops.Columns["OwnerEmail"].FillWeight = 135;
                }
                if (dgvShops.Columns.Contains("Phone"))
                {
                    dgvShops.Columns["Phone"].FillWeight = 90;
                }
                if (dgvShops.Columns.Contains("ShopStatus"))
                {
                    dgvShops.Columns["ShopStatus"].HeaderText = "Shop Status";
                    dgvShops.Columns["ShopStatus"].FillWeight = 78;
                }
                if (dgvShops.Columns.Contains("OwnerStatus"))
                {
                    dgvShops.Columns["OwnerStatus"].HeaderText = "Owner Status";
                    dgvShops.Columns["OwnerStatus"].FillWeight = 78;
                }

                HighlightStatusRows();
                UpdateSelectedBranchLabel();
            }
            catch (Exception ex)
            {
                ShowError("Failed to load shops: " + ex.Message);
            }
        }

        private void DgvShops_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            HighlightStatusRows();
        }

        private void HighlightStatusRows()
        {
            foreach (DataGridViewRow row in dgvShops.Rows)
            {
                string status = "";
                if (row.Cells["ShopStatus"].Value != null)
                {
                    status = row.Cells["ShopStatus"].Value.ToString();
                }

                if (status == "Pending")
                {
                    row.DefaultCellStyle.BackColor = PendingRowBack;
                    row.DefaultCellStyle.ForeColor = PendingRowFore;
                }
                else if (status == "Suspended")
                {
                    row.DefaultCellStyle.BackColor = SuspendedRowBack;
                    row.DefaultCellStyle.ForeColor = SuspendedRowFore;
                }
                else
                {
                    row.DefaultCellStyle.BackColor = Color.White;
                    row.DefaultCellStyle.ForeColor = ThemeHelper.TextDark;
                }
            }
        }

        private void DgvShops_SelectionChanged(object sender, EventArgs e)
        {
            UpdateSelectedBranchLabel();
        }

        private void UpdateSelectedBranchLabel()
        {
            if (dgvShops.CurrentRow == null || dgvShops.CurrentRow.Index < 0)
            {
                lblSelectedInfo.Text = "Selected Branch: (None)";
                return;
            }

            string shopName = dgvShops.CurrentRow.Cells["ShopName"].Value.ToString();
            string ownerEmail = dgvShops.CurrentRow.Cells["OwnerEmail"].Value.ToString();
            string shopStatus = dgvShops.CurrentRow.Cells["ShopStatus"].Value.ToString();
            lblSelectedInfo.Text = "Selected Branch: " + shopName + " | Owner: " + ownerEmail + " | Current Status: " + shopStatus;
        }

        private bool TryGetSelectedShop(out int shopId, out int ownerId, out string shopName)
        {
            shopId = 0;
            ownerId = 0;
            shopName = "";

            if (dgvShops.CurrentRow == null || dgvShops.CurrentRow.Index < 0)
            {
                ShowError("Please select a branch row first.");
                return false;
            }

            DataGridViewRow row = dgvShops.CurrentRow;
            shopId = Convert.ToInt32(row.Cells["ShopId"].Value);
            ownerId = Convert.ToInt32(row.Cells["OwnerId"].Value);
            shopName = row.Cells["ShopName"].Value.ToString();
            return true;
        }

        private void BtnApprove_Click(object sender, EventArgs e)
        {
            try
            {
                ClearError();
                if (!EnsureSuperAdminSession())
                {
                    return;
                }

                int shopId;
                int ownerId;
                string shopName;
                if (!TryGetSelectedShop(out shopId, out ownerId, out shopName))
                {
                    return;
                }

                DbHelper.ExecuteNonQuery(
                    "UPDATE Shops SET Status = 'Active' WHERE ShopId = @ShopId;",
                    new SqlParameter[] { new SqlParameter("@ShopId", shopId) });

                DbHelper.ExecuteNonQuery(
                    "UPDATE Users SET Status = 'Active' WHERE UserId = @OwnerId AND UserType = 'Admin';",
                    new SqlParameter[] { new SqlParameter("@OwnerId", ownerId) });

                MessageBox.Show("Branch '" + shopName + "' and its Shop Owner account are now Active!", "Branch Approved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadShops();
            }
            catch (Exception ex)
            {
                ShowError("Approve error: " + ex.Message);
            }
        }

        private void BtnSuspend_Click(object sender, EventArgs e)
        {
            try
            {
                ClearError();
                if (!EnsureSuperAdminSession())
                {
                    return;
                }

                int shopId;
                int ownerId;
                string shopName;
                if (!TryGetSelectedShop(out shopId, out ownerId, out shopName))
                {
                    return;
                }

                DialogResult confirm = MessageBox.Show(
                    "Are you sure you want to suspend '" + shopName + "' and block its owner login?",
                    "Confirm Suspend Branch",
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

                MessageBox.Show("Branch '" + shopName + "' and its owner have been Suspended.", "Branch Suspended", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadShops();
            }
            catch (Exception ex)
            {
                ShowError("Suspend error: " + ex.Message);
            }
        }

        private void BtnRejectDelete_Click(object sender, EventArgs e)
        {
            try
            {
                ClearError();
                if (!EnsureSuperAdminSession())
                {
                    return;
                }

                int shopId;
                int ownerId;
                string shopName;
                if (!TryGetSelectedShop(out shopId, out ownerId, out shopName))
                {
                    return;
                }

                // Check existing branch orders
                object orderCountObj = DbHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM OrderItems oi INNER JOIN Products p ON oi.ProductId = p.ProductId WHERE p.ShopId = @ShopId;",
                    new SqlParameter[] { new SqlParameter("@ShopId", shopId) });

                if (orderCountObj == null)
                {
                    return;
                }

                int orderItemCount = Convert.ToInt32(orderCountObj);
                if (orderItemCount > 0)
                {
                    MessageBox.Show(
                        "Cannot delete '" + shopName + "' because customer orders already exist for its products. Use 'Suspend Branch' instead.",
                        "Deletion Blocked",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                DialogResult confirm = MessageBox.Show(
                    "Are you sure you want to permanently reject/delete '" + shopName + "' and its Shop Owner account?",
                    "Confirm Reject / Delete Branch",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirm != DialogResult.Yes)
                {
                    return;
                }

                using (SqlConnection conn = DbHelper.GetConnection())
                {
                    conn.Open();
                    using (SqlTransaction tx = conn.BeginTransaction())
                    {
                        try
                        {
                            // Delete dependent branch records
                            string[] childCleanupQueries = new string[]
                            {
                                "DELETE o FROM Offers o INNER JOIN Products p ON o.ProductId = p.ProductId WHERE p.ShopId = @ShopId;",
                                "DELETE r FROM Reviews r INNER JOIN Products p ON r.ProductId = p.ProductId WHERE p.ShopId = @ShopId;",
                                "DELETE c FROM Cart c INNER JOIN Products p ON c.ProductId = p.ProductId WHERE p.ShopId = @ShopId;",
                                "DELETE FROM Products WHERE ShopId = @ShopId;",
                                "DELETE FROM Shops WHERE ShopId = @ShopId;"
                            };

                            foreach (string cleanupSql in childCleanupQueries)
                            {
                                using (SqlCommand cmd = new SqlCommand(cleanupSql, conn, tx))
                                {
                                    cmd.Parameters.AddWithValue("@ShopId", shopId);
                                    cmd.ExecuteNonQuery();
                                }
                            }

                            int otherShopsCount;
                            using (SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM Shops WHERE OwnerId = @OwnerId;", conn, tx))
                            {
                                checkCmd.Parameters.AddWithValue("@OwnerId", ownerId);
                                otherShopsCount = Convert.ToInt32(checkCmd.ExecuteScalar());
                            }

                            if (otherShopsCount == 0)
                            {
                                using (SqlCommand delUserCmd = new SqlCommand("DELETE FROM Users WHERE UserId = @OwnerId AND UserType = 'Admin';", conn, tx))
                                {
                                    delUserCmd.Parameters.AddWithValue("@OwnerId", ownerId);
                                    delUserCmd.ExecuteNonQuery();
                                }
                            }

                            tx.Commit();
                        }
                        catch
                        {
                            tx.Rollback();
                            throw;
                        }
                    }
                }

                MessageBox.Show("Branch '" + shopName + "' and its owner account were permanently removed.", "Branch Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadShops();
            }
            catch (Exception ex)
            {
                ShowError("Delete error: " + ex.Message);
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