using System;
using System.Data;
using System.Windows.Forms;
using CoffeeShopChain.Data;
using CoffeeShopChain.UI;

namespace CoffeeShopChain.Forms
{
    public partial class SuperAdminSalesForm : Form
    {
        private readonly SuperAdminDashboardForm dashboardForm;
        private bool returningToDashboard = false;

        public SuperAdminSalesForm() : this(null)
        {
        }

        public SuperAdminSalesForm(SuperAdminDashboardForm parentDashboard)
        {
            dashboardForm = parentDashboard;
            InitializeComponent();
        }

        private void SuperAdminSalesForm_Load(object sender, EventArgs e)
        {
            if (DesignMode)
            {
                return;
            }

            ThemeHelper.StyleDataGridView(dgvShopSales);

            if (Session.CurrentUser == null || Session.CurrentUser.UserType != "SuperAdmin")
            {
                MessageBox.Show("Unauthorized access. Super Admin login required.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                NavigateBack();
                return;
            }

            LoadSalesDashboard();
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadSalesDashboard();
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            NavigateBack();
        }

        private void LoadSalesDashboard()
        {
            try
            {
                string kpiQuery = "SELECT COUNT(OrderId) AS TotalOrders, ISNULL(SUM(TotalAmount), 0.00) AS TotalRevenue, " +
                                  "ISNULL(ROUND(SUM(TotalAmount) * 0.10, 2), 0.00) AS PlatformCommission, " +
                                  "ISNULL(ROUND(AVG(TotalAmount), 2), 0.00) AS AvgOrderValue " +
                                  "FROM Orders WHERE Status = 'Completed';";

                DataTable kpiDt = DbHelper.ExecuteQuery(kpiQuery);
                if (kpiDt != null && kpiDt.Rows.Count > 0)
                {
                    DataRow row = kpiDt.Rows[0];
                    int totalOrders = Convert.ToInt32(row["TotalOrders"]);
                    decimal totalRevenue = Convert.ToDecimal(row["TotalRevenue"]);
                    decimal commission = Convert.ToDecimal(row["PlatformCommission"]);
                    decimal avgOrder = Convert.ToDecimal(row["AvgOrderValue"]);

                    lblTotalOrdersVal.Text = totalOrders.ToString();
                    lblTotalRevenueVal.Text = "BDT " + totalRevenue.ToString("N2");
                    lblCommissionVal.Text = "BDT " + commission.ToString("N2");
                    lblAvgOrderVal.Text = "BDT " + avgOrder.ToString("N2");
                }

                string groupedQuery = "SELECT s.ShopId, s.ShopName, s.Location, COUNT(DISTINCT o.OrderId) AS TotalOrders, " +
                                      "ISNULL(SUM(CASE WHEN o.OrderId IS NOT NULL THEN oi.Quantity ELSE 0 END), 0) AS UnitsSold, " +
                                      "ISNULL(SUM(CASE WHEN o.OrderId IS NOT NULL THEN oi.Subtotal ELSE 0 END), 0.00) AS TotalRevenue, " +
                                      "ROUND(ISNULL(SUM(CASE WHEN o.OrderId IS NOT NULL THEN oi.Subtotal ELSE 0 END), 0.00) * 0.10, 2) AS CommissionEarned, " +
                                      "ROUND(ISNULL(SUM(CASE WHEN o.OrderId IS NOT NULL THEN oi.Subtotal ELSE 0 END), 0.00) * 0.90, 2) AS NetShopEarnings " +
                                      "FROM Shops s " +
                                      "LEFT JOIN Products p ON s.ShopId = p.ShopId " +
                                      "LEFT JOIN OrderItems oi ON p.ProductId = oi.ProductId " +
                                      "LEFT JOIN Orders o ON oi.OrderId = o.OrderId AND o.Status = 'Completed' " +
                                      "GROUP BY s.ShopId, s.ShopName, s.Location " +
                                      "ORDER BY TotalRevenue DESC, s.ShopId ASC;";

                DataTable groupedDt = DbHelper.ExecuteQuery(groupedQuery);
                if (groupedDt != null)
                {
                    dgvShopSales.DataSource = groupedDt;

                    if (dgvShopSales.Columns.Contains("ShopId"))
                    {
                        dgvShopSales.Columns["ShopId"].HeaderText = "ID";
                        dgvShopSales.Columns["ShopId"].FillWeight = 42;
                    }
                    if (dgvShopSales.Columns.Contains("ShopName"))
                    {
                        dgvShopSales.Columns["ShopName"].HeaderText = "Shop Name";
                        dgvShopSales.Columns["ShopName"].FillWeight = 165;
                    }
                    if (dgvShopSales.Columns.Contains("Location"))
                    {
                        dgvShopSales.Columns["Location"].FillWeight = 82;
                    }
                    if (dgvShopSales.Columns.Contains("TotalOrders"))
                    {
                        dgvShopSales.Columns["TotalOrders"].HeaderText = "Orders";
                        dgvShopSales.Columns["TotalOrders"].FillWeight = 62;
                    }
                    if (dgvShopSales.Columns.Contains("UnitsSold"))
                    {
                        dgvShopSales.Columns["UnitsSold"].HeaderText = "Units Sold";
                        dgvShopSales.Columns["UnitsSold"].FillWeight = 72;
                    }
                    if (dgvShopSales.Columns.Contains("TotalRevenue"))
                    {
                        dgvShopSales.Columns["TotalRevenue"].HeaderText = "Total Revenue (BDT)";
                        dgvShopSales.Columns["TotalRevenue"].DefaultCellStyle.Format = "N2";
                        dgvShopSales.Columns["TotalRevenue"].FillWeight = 105;
                    }
                    if (dgvShopSales.Columns.Contains("CommissionEarned"))
                    {
                        dgvShopSales.Columns["CommissionEarned"].HeaderText = "Commission 10% (BDT)";
                        dgvShopSales.Columns["CommissionEarned"].DefaultCellStyle.Format = "N2";
                        dgvShopSales.Columns["CommissionEarned"].FillWeight = 110;
                    }
                    if (dgvShopSales.Columns.Contains("NetShopEarnings"))
                    {
                        dgvShopSales.Columns["NetShopEarnings"].HeaderText = "Net Shop 90% (BDT)";
                        dgvShopSales.Columns["NetShopEarnings"].DefaultCellStyle.Format = "N2";
                        dgvShopSales.Columns["NetShopEarnings"].FillWeight = 110;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load platform sales dashboard: " + ex.Message, "Sales Report Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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