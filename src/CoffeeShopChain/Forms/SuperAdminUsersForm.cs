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
    public class SuperAdminUsersForm : Form
    {
        private readonly SuperAdminDashboardForm dashboardForm;
        private bool returningToDashboard = false;

        private Label lblTotalUsersVal;
        private Label lblSuperAdminsVal;
        private Label lblAdminsVal;
        private Label lblCustomersVal;

        private TextBox txtKeyword;
        private ComboBox cmbUserType;
        private ComboBox cmbStatus;
        private DataGridView dgvUsers;

        public SuperAdminUsersForm(SuperAdminDashboardForm parentDashboard)
        {
            dashboardForm = parentDashboard;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            ThemeHelper.ApplyFormTheme(this, "Super Admin - View All Platform Users", 1040, 630);

            Panel headerPanel = ThemeHelper.CreateHeaderPanel(
                "Platform User Directory",
                "Inspect all Super Admins, Branch Admins (Shop Owners), and Customers across the platform",
                86);

            Button btnHeaderBack = new Button();
            btnHeaderBack.Text = "Back";
            btnHeaderBack.Size = new Size(115, 38);
            btnHeaderBack.Location = new Point(895, 24);
            ThemeHelper.StyleAccentButton(btnHeaderBack);
            btnHeaderBack.Click += BtnBack_Click;
            headerPanel.Controls.Add(btnHeaderBack);
            Controls.Add(headerPanel);

            lblTotalUsersVal = CreateCountCard("Total Users", "0", 22, 100, 236);
            lblSuperAdminsVal = CreateCountCard("Super Admins", "0", 274, 100, 236);
            lblAdminsVal = CreateCountCard("Branch Admins", "0", 526, 100, 236);
            lblCustomersVal = CreateCountCard("Customers", "0", 778, 100, 240);

            Panel filterCard = new Panel();
            filterCard.Location = new Point(22, 196);
            filterCard.Size = new Size(996, 64);
            filterCard.BackColor = ThemeHelper.CardBackground;
            filterCard.BorderStyle = BorderStyle.FixedSingle;

            Label lblSearch = new Label();
            lblSearch.Text = "Search (Name/Email):";
            lblSearch.Font = ThemeHelper.LabelFont;
            lblSearch.ForeColor = ThemeHelper.TextDark;
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(14, 21);
            filterCard.Controls.Add(lblSearch);

            txtKeyword = new TextBox();
            txtKeyword.Location = new Point(170, 17);
            txtKeyword.Size = new Size(235, 28);
            txtKeyword.Font = ThemeHelper.InputFont;
            txtKeyword.PlaceholderText = "Type name or email...";
            txtKeyword.KeyDown += TxtKeyword_KeyDown;
            filterCard.Controls.Add(txtKeyword);

            Label lblRole = new Label();
            lblRole.Text = "Role:";
            lblRole.Font = ThemeHelper.LabelFont;
            lblRole.ForeColor = ThemeHelper.TextDark;
            lblRole.AutoSize = true;
            lblRole.Location = new Point(420, 21);
            filterCard.Controls.Add(lblRole);

            cmbUserType = new ComboBox();
            cmbUserType.Location = new Point(464, 17);
            cmbUserType.Size = new Size(135, 28);
            cmbUserType.Font = ThemeHelper.InputFont;
            cmbUserType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUserType.Items.Add("All");
            cmbUserType.Items.Add("SuperAdmin");
            cmbUserType.Items.Add("Admin");
            cmbUserType.Items.Add("Customer");
            cmbUserType.SelectedIndex = 0;
            cmbUserType.SelectedIndexChanged += Filter_SelectedIndexChanged;
            filterCard.Controls.Add(cmbUserType);

            Label lblStatus = new Label();
            lblStatus.Text = "Status:";
            lblStatus.Font = ThemeHelper.LabelFont;
            lblStatus.ForeColor = ThemeHelper.TextDark;
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(614, 21);
            filterCard.Controls.Add(lblStatus);

            cmbStatus = new ComboBox();
            cmbStatus.Location = new Point(670, 17);
            cmbStatus.Size = new Size(125, 28);
            cmbStatus.Font = ThemeHelper.InputFont;
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Items.Add("All");
            cmbStatus.Items.Add("Pending");
            cmbStatus.Items.Add("Active");
            cmbStatus.Items.Add("Suspended");
            cmbStatus.SelectedIndex = 0;
            cmbStatus.SelectedIndexChanged += Filter_SelectedIndexChanged;
            filterCard.Controls.Add(cmbStatus);

            Button btnSearch = new Button();
            btnSearch.Text = "Filter";
            btnSearch.Location = new Point(808, 14);
            btnSearch.Size = new Size(84, 34);
            ThemeHelper.StylePrimaryButton(btnSearch);
            btnSearch.Click += BtnSearch_Click;
            filterCard.Controls.Add(btnSearch);

            Button btnReset = new Button();
            btnReset.Text = "Reset";
            btnReset.Location = new Point(898, 14);
            btnReset.Size = new Size(84, 34);
            ThemeHelper.StyleSecondaryButton(btnReset);
            btnReset.Click += BtnReset_Click;
            filterCard.Controls.Add(btnReset);

            Controls.Add(filterCard);

            Panel gridCard = new Panel();
            gridCard.Location = new Point(22, 272);
            gridCard.Size = new Size(996, 336);
            gridCard.BackColor = ThemeHelper.CardBackground;
            gridCard.BorderStyle = BorderStyle.FixedSingle;

            dgvUsers = new DataGridView();
            dgvUsers.Location = new Point(14, 14);
            dgvUsers.Size = new Size(966, 306);
            ThemeHelper.StyleDataGridView(dgvUsers);
            gridCard.Controls.Add(dgvUsers);

            Controls.Add(gridCard);

            Load += SuperAdminUsersForm_Load;
        }

        private Label CreateCountCard(string caption, string initialValue, int x, int y, int width)
        {
            Panel card = new Panel();
            card.Location = new Point(x, y);
            card.Size = new Size(width, 82);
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
            lblValue.Location = new Point(14, 36);
            card.Controls.Add(lblValue);

            Controls.Add(card);
            return lblValue;
        }

        private void SuperAdminUsersForm_Load(object sender, EventArgs e)
        {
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
