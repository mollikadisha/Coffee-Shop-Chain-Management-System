using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using CoffeeShopChain.Data;
using CoffeeShopChain.UI;
using Microsoft.Data.SqlClient;

namespace CoffeeShopChain.Forms
{
    public class AdminEarningsForm : Form
    {
        private readonly AdminDashboardForm dashboardForm;
        private bool returningToDashboard = false;

        private Label lblTotalOrdersValue;
        private Label lblTotalUnitsValue;
        private Label lblTotalEarningsValue;
        private Label lblAvgOrderValue;
        private DataGridView dgvSales;

        public AdminEarningsForm(AdminDashboardForm parentDashboard)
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

            ThemeHelper.ApplyFormTheme(this, "Branch Earnings Report - " + branchName, 980, 620);

            Panel headerPanel = ThemeHelper.CreateHeaderPanel(
                "Branch Sales & Earnings Report",
                "Branch: " + branchName + " (Shop ID: " + Session.CurrentShopId + ") - Completed sales isolated to this branch",
                86);

            Button btnBack = new Button();
            btnBack.Text = "Back";
            btnBack.Size = new Size(115, 38);
            btnBack.Location = new Point(835, 24);
            ThemeHelper.StyleAccentButton(btnBack);
            btnBack.Click += BtnBack_Click;
            headerPanel.Controls.Add(btnBack);
            Controls.Add(headerPanel);

            lblTotalOrdersValue = CreateSummaryCard("Total Orders (COUNT)", "0", 24, 104, 220);
            lblTotalUnitsValue = CreateSummaryCard("Total Units Sold (SUM)", "0", 261, 104, 220);
            lblTotalEarningsValue = CreateSummaryCard("Total Earnings (BDT)", "BDT 0.00", 498, 104, 228);
            lblAvgOrderValue = CreateSummaryCard("Avg Order Value (BDT)", "BDT 0.00", 743, 104, 213);

            Panel gridCard = new Panel();
            gridCard.Location = new Point(24, 206);
            gridCard.Size = new Size(932, 390);
            gridCard.BackColor = ThemeHelper.CardBackground;
            gridCard.BorderStyle = BorderStyle.FixedSingle;

            Label lblGridTitle = new Label();
            lblGridTitle.Text = "Detailed Completed Branch Sales";
            lblGridTitle.Font = ThemeHelper.SectionFont;
            lblGridTitle.ForeColor = ThemeHelper.DarkEspresso;
            lblGridTitle.AutoSize = true;
            lblGridTitle.Location = new Point(18, 14);
            gridCard.Controls.Add(lblGridTitle);

            Button btnRefresh = new Button();
            btnRefresh.Text = "Refresh Report";
            btnRefresh.Location = new Point(782, 10);
            btnRefresh.Size = new Size(132, 32);
            ThemeHelper.StyleSecondaryButton(btnRefresh);
            btnRefresh.Click += BtnRefresh_Click;
            gridCard.Controls.Add(btnRefresh);

            dgvSales = new DataGridView();
            dgvSales.Location = new Point(18, 52);
            dgvSales.Size = new Size(896, 320);
            ThemeHelper.StyleDataGridView(dgvSales);
            gridCard.Controls.Add(dgvSales);

            Controls.Add(gridCard);

            Load += AdminEarningsForm_Load;
        }

        private Label CreateSummaryCard(string caption, string initialValue, int x, int y, int width)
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
            lblValue.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblValue.ForeColor = ThemeHelper.DarkEspresso;
            lblValue.AutoSize = true;
            lblValue.Location = new Point(14, 40);
            card.Controls.Add(lblValue);

            Controls.Add(card);
            return lblValue;
        }

        private void AdminEarningsForm_Load(object sender, EventArgs e)
        {
            if (Session.CurrentUser == null || !Session.CurrentShopId.HasValue)
            {
                MessageBox.Show("Branch session expired or missing. Please log in again.", "Session Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                NavigateBack();
                return;
            }

            LoadEarningsReport();
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadEarningsReport();
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            NavigateBack();
        }

        private void LoadEarningsReport()
        {
            try
            {
                if (!Session.CurrentShopId.HasValue)
                {
                    return;
                }

                int shopId = Session.CurrentShopId.Value;

                // Load branch sales summary
                string summaryQuery = "SELECT COUNT(*) AS TotalOrders, " +
                                      "ISNULL(SUM(OrderUnits), 0) AS TotalUnitsSold, " +
                                      "ISNULL(SUM(BranchOrderTotal), 0.00) AS TotalEarnings, " +
                                      "ISNULL(CAST(ROUND(AVG(BranchOrderTotal), 2) AS DECIMAL(10, 2)), 0.00) AS AvgOrderValue " +
                                      "FROM (SELECT o.OrderId, SUM(oi.Quantity) AS OrderUnits, SUM(oi.Subtotal) AS BranchOrderTotal " +
                                      "FROM Orders o " +
                                      "INNER JOIN OrderItems oi ON o.OrderId = oi.OrderId " +
                                      "INNER JOIN Products p ON oi.ProductId = p.ProductId " +
                                      "WHERE p.ShopId = @ShopId AND o.Status = 'Completed' " +
                                      "GROUP BY o.OrderId) AS BranchOrderTotals;";

                DataTable summaryDt = DbHelper.ExecuteQuery(summaryQuery, new SqlParameter[] { new SqlParameter("@ShopId", shopId) });

                if (summaryDt != null && summaryDt.Rows.Count > 0)
                {
                    DataRow row = summaryDt.Rows[0];
                    int totalOrders = Convert.ToInt32(row["TotalOrders"]);
                    int totalUnits = Convert.ToInt32(row["TotalUnitsSold"]);
                    decimal totalEarnings = Convert.ToDecimal(row["TotalEarnings"]);
                    decimal avgOrderValue = Convert.ToDecimal(row["AvgOrderValue"]);

                    lblTotalOrdersValue.Text = totalOrders.ToString();
                    lblTotalUnitsValue.Text = totalUnits.ToString();
                    lblTotalEarningsValue.Text = "BDT " + totalEarnings.ToString("N2");
                    lblAvgOrderValue.Text = "BDT " + avgOrderValue.ToString("N2");
                }

                string detailsQuery = "SELECT o.OrderId, o.OrderDate, u.FullName AS CustomerName, p.Name AS ProductName, " +
                                      "oi.Quantity, oi.UnitPrice, oi.Subtotal " +
                                      "FROM Orders o " +
                                      "INNER JOIN OrderItems oi ON o.OrderId = oi.OrderId " +
                                      "INNER JOIN Products p ON oi.ProductId = p.ProductId " +
                                      "INNER JOIN Users u ON o.CustomerId = u.UserId " +
                                      "WHERE p.ShopId = @ShopId AND o.Status = 'Completed' " +
                                      "ORDER BY o.OrderDate DESC, o.OrderId DESC;";

                DataTable detailsDt = DbHelper.ExecuteQuery(detailsQuery, new SqlParameter[] { new SqlParameter("@ShopId", shopId) });

                if (detailsDt != null)
                {
                    dgvSales.DataSource = detailsDt;

                    if (dgvSales.Columns.Contains("OrderId"))
                    {
                        dgvSales.Columns["OrderId"].HeaderText = "Order ID";
                        dgvSales.Columns["OrderId"].FillWeight = 60;
                    }
                    if (dgvSales.Columns.Contains("OrderDate"))
                    {
                        dgvSales.Columns["OrderDate"].HeaderText = "Order Date";
                        dgvSales.Columns["OrderDate"].DefaultCellStyle.Format = "yyyy-MM-dd HH:mm";
                        dgvSales.Columns["OrderDate"].FillWeight = 115;
                    }
                    if (dgvSales.Columns.Contains("CustomerName"))
                    {
                        dgvSales.Columns["CustomerName"].HeaderText = "Customer Name";
                        dgvSales.Columns["CustomerName"].FillWeight = 125;
                    }
                    if (dgvSales.Columns.Contains("ProductName"))
                    {
                        dgvSales.Columns["ProductName"].HeaderText = "Product Name";
                        dgvSales.Columns["ProductName"].FillWeight = 135;
                    }
                    if (dgvSales.Columns.Contains("Quantity"))
                    {
                        dgvSales.Columns["Quantity"].FillWeight = 65;
                    }
                    if (dgvSales.Columns.Contains("UnitPrice"))
                    {
                        dgvSales.Columns["UnitPrice"].HeaderText = "Unit Price (BDT)";
                        dgvSales.Columns["UnitPrice"].DefaultCellStyle.Format = "N2";
                        dgvSales.Columns["UnitPrice"].FillWeight = 85;
                    }
                    if (dgvSales.Columns.Contains("Subtotal"))
                    {
                        dgvSales.Columns["Subtotal"].HeaderText = "Subtotal (BDT)";
                        dgvSales.Columns["Subtotal"].DefaultCellStyle.Format = "N2";
                        dgvSales.Columns["Subtotal"].FillWeight = 85;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load branch earnings report: " + ex.Message, "Earnings Report Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
