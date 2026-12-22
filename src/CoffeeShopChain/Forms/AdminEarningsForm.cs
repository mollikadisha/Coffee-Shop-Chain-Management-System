using System;
using System.Data;
using System.Windows.Forms;
using CoffeeShopChain.Data;
using CoffeeShopChain.UI;
using Microsoft.Data.SqlClient;

namespace CoffeeShopChain.Forms
{
    public partial class AdminEarningsForm : Form
    {
        private AdminDashboardForm dashboardForm;
        private bool returningToDashboard = false;

        public AdminEarningsForm()
        {
            InitializeComponent();
        }

        public AdminEarningsForm(AdminDashboardForm parentDashboard) : this()
        {
            dashboardForm = parentDashboard;
        }

        private void AdminEarningsForm_Load(object sender, EventArgs e)
        {
            if (this.DesignMode)
            {
                return;
            }

            ThemeHelper.StyleDataGridView(dgvSales);

            string branchName = "Branch";
            if (!string.IsNullOrEmpty(Session.CurrentShopName))
            {
                branchName = Session.CurrentShopName;
            }

            Text = "Branch Earnings Report - " + branchName;
            lblHeaderSubtitle.Text = "Branch: " + branchName + " (Shop ID: " + Session.CurrentShopId + ") - Completed sales isolated to this branch";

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
