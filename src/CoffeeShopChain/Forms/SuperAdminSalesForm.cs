using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using CoffeeShopChain.Data;
using CoffeeShopChain.UI;

namespace CoffeeShopChain.Forms
{
    public class SuperAdminSalesForm : Form
    {
        private readonly SuperAdminDashboardForm dashboardForm;
        private bool returningToDashboard = false;

        private Label lblTotalOrdersVal;
        private Label lblTotalRevenueVal;
        private Label lblCommissionVal;
        private Label lblAvgOrderVal;
        private DataGridView dgvShopSales;

        public SuperAdminSalesForm(SuperAdminDashboardForm parentDashboard)
        {
            dashboardForm = parentDashboard;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            ThemeHelper.ApplyFormTheme(this, "Super Admin - Platform Sales & 10% Commission", 1060, 620);

            Panel headerPanel = ThemeHelper.CreateHeaderPanel(
                "Platform-Wide Sales & Commission Dashboard",
                "Monitor chain-wide revenue, 10% platform commission, and net branch earnings across all shops",
                86);

            Button btnHeaderBack = new Button();
            btnHeaderBack.Text = "Back";
            btnHeaderBack.Size = new Size(115, 38);
            btnHeaderBack.Location = new Point(915, 24);
            ThemeHelper.StyleAccentButton(btnHeaderBack);
            btnHeaderBack.Click += BtnBack_Click;
            headerPanel.Controls.Add(btnHeaderBack);
            Controls.Add(headerPanel);

            lblTotalOrdersVal = CreateKpiCard("Total Platform Orders", "0", 22, 104, 240, ThemeHelper.DarkEspresso);
            lblTotalRevenueVal = CreateKpiCard("Total Revenue (BDT)", "BDT 0.00", 277, 104, 248, ThemeHelper.DarkEspresso);
            lblCommissionVal = CreateKpiCard("Platform Commission (10%)", "BDT 0.00", 540, 104, 252, ThemeHelper.Caramel);
            lblAvgOrderVal = CreateKpiCard("Average Order Value", "BDT 0.00", 807, 104, 231, ThemeHelper.DarkEspresso);

            Panel gridCard = new Panel();
            gridCard.Location = new Point(22, 206);
            gridCard.Size = new Size(1016, 390);
            gridCard.BackColor = ThemeHelper.CardBackground;
            gridCard.BorderStyle = BorderStyle.FixedSingle;

            Label lblGridTitle = new Label();
            lblGridTitle.Text = "Sales, 10% Platform Commission & 90% Net Earnings Grouped by Shop";
            lblGridTitle.Font = ThemeHelper.SectionFont;
            lblGridTitle.ForeColor = ThemeHelper.DarkEspresso;
            lblGridTitle.AutoSize = true;
            lblGridTitle.Location = new Point(16, 14);
            gridCard.Controls.Add(lblGridTitle);

            Button btnRefresh = new Button();
            btnRefresh.Text = "Refresh Data";
            btnRefresh.Location = new Point(868, 10);
            btnRefresh.Size = new Size(130, 32);
            ThemeHelper.StyleSecondaryButton(btnRefresh);
            btnRefresh.Click += BtnRefresh_Click;
            gridCard.Controls.Add(btnRefresh);

            dgvShopSales = new DataGridView();
            dgvShopSales.Location = new Point(16, 52);
            dgvShopSales.Size = new Size(982, 320);
            ThemeHelper.StyleDataGridView(dgvShopSales);
            gridCard.Controls.Add(dgvShopSales);

            Controls.Add(gridCard);

            Load += SuperAdminSalesForm_Load;
        }

        private Label CreateKpiCard(string caption, string initialValue, int x, int y, int width, Color accentColor)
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
            lblValue.ForeColor = accentColor;
            lblValue.AutoSize = true;
            lblValue.Location = new Point(14, 40);
            card.Controls.Add(lblValue);

            Controls.Add(card);
            return lblValue;
        }

        private void SuperAdminSalesForm_Load(object sender, EventArgs e)
        {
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

                // Load sales grouped by shop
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
