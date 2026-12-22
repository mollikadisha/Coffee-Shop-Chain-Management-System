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
    public partial class SuperAdminUsersForm : Form
    {
        private readonly SuperAdminDashboardForm dashboardForm;
        private bool returningToDashboard = false;

        public SuperAdminUsersForm() : this(null)
        {
        }

        public SuperAdminUsersForm(SuperAdminDashboardForm parentDashboard)
        {
            dashboardForm = parentDashboard;
            InitializeComponent();
        }

        private void SuperAdminUsersForm_Load(object sender, EventArgs e)
        {
            if (DesignMode)
            {
                return;
            }

            ThemeHelper.StyleDataGridView(dgvUsers);
            cmbUserType.SelectedIndex = 0;
            cmbStatus.SelectedIndex = 0;

            if (Session.CurrentUser == null || Session.CurrentUser.UserType != "SuperAdmin")
            {
                MessageBox.Show("Unauthorized access. Super Admin login required.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                NavigateBack();
                return;
            }

            LoadRoleCounts();
            LoadUsers();
        }

        private void TxtKeyword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                LoadUsers();
            }
        }

        private void Filter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (DesignMode || !IsHandleCreated)
            {
                return;
            }
            LoadUsers();
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            LoadUsers();
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            txtKeyword.Clear();
            cmbUserType.SelectedIndex = 0;
            cmbStatus.SelectedIndex = 0;
            LoadUsers();
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            NavigateBack();
        }

        private void LoadRoleCounts()
        {
            try
            {
                string countQuery = "SELECT COUNT(*) AS TotalUsers, " +
                                    "ISNULL(SUM(CASE WHEN UserType = 'SuperAdmin' THEN 1 ELSE 0 END), 0) AS SuperAdmins, " +
                                    "ISNULL(SUM(CASE WHEN UserType = 'Admin' THEN 1 ELSE 0 END), 0) AS Admins, " +
                                    "ISNULL(SUM(CASE WHEN UserType = 'Customer' THEN 1 ELSE 0 END), 0) AS Customers " +
                                    "FROM Users;";

                DataTable dt = DbHelper.ExecuteQuery(countQuery);
                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    lblTotalUsersVal.Text = row["TotalUsers"].ToString();
                    lblSuperAdminsVal.Text = row["SuperAdmins"].ToString();
                    lblAdminsVal.Text = row["Admins"].ToString();
                    lblCustomersVal.Text = row["Customers"].ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load user counts: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadUsers()
        {
            try
            {
                string query = "SELECT UserId, FullName, Email, Phone, Address, UserType, Status, CreatedAt FROM Users WHERE 1 = 1";

                List<SqlParameter> parameters = new List<SqlParameter>();

                string keyword = txtKeyword.Text.Trim();
                if (!string.IsNullOrEmpty(keyword))
                {
                    query += " AND (FullName LIKE @Keyword OR Email LIKE @Keyword)";
                    parameters.Add(new SqlParameter("@Keyword", "%" + keyword + "%"));
                }

                string roleFilter = "All";
                if (cmbUserType.SelectedItem != null)
                {
                    roleFilter = cmbUserType.SelectedItem.ToString();
                }
                if (roleFilter != "All")
                {
                    query += " AND UserType = @UserType";
                    parameters.Add(new SqlParameter("@UserType", roleFilter));
                }

                string statusFilter = "All";
                if (cmbStatus.SelectedItem != null)
                {
                    statusFilter = cmbStatus.SelectedItem.ToString();
                }
                if (statusFilter != "All")
                {
                    query += " AND Status = @Status";
                    parameters.Add(new SqlParameter("@Status", statusFilter));
                }

                query += " ORDER BY UserId ASC;";

                DataTable dt = DbHelper.ExecuteQuery(query, parameters.ToArray());
                if (dt == null)
                {
                    return;
                }

                dgvUsers.DataSource = dt;

                if (dgvUsers.Columns.Contains("UserId"))
                {
                    dgvUsers.Columns["UserId"].HeaderText = "ID";
                    dgvUsers.Columns["UserId"].FillWeight = 42;
                }
                if (dgvUsers.Columns.Contains("FullName"))
                {
                    dgvUsers.Columns["FullName"].HeaderText = "Full Name";
                    dgvUsers.Columns["FullName"].FillWeight = 120;
                }
                if (dgvUsers.Columns.Contains("Email"))
                {
                    dgvUsers.Columns["Email"].FillWeight = 140;
                }
                if (dgvUsers.Columns.Contains("Phone"))
                {
                    dgvUsers.Columns["Phone"].FillWeight = 90;
                }
                if (dgvUsers.Columns.Contains("Address"))
                {
                    dgvUsers.Columns["Address"].FillWeight = 135;
                }
                if (dgvUsers.Columns.Contains("UserType"))
                {
                    dgvUsers.Columns["UserType"].HeaderText = "Role";
                    dgvUsers.Columns["UserType"].FillWeight = 78;
                }
                if (dgvUsers.Columns.Contains("Status"))
                {
                    dgvUsers.Columns["Status"].FillWeight = 72;
                }
                if (dgvUsers.Columns.Contains("CreatedAt"))
                {
                    dgvUsers.Columns["CreatedAt"].HeaderText = "Created At";
                    dgvUsers.Columns["CreatedAt"].DefaultCellStyle.Format = "yyyy-MM-dd HH:mm";
                    dgvUsers.Columns["CreatedAt"].FillWeight = 105;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load users: " + ex.Message, "Users Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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