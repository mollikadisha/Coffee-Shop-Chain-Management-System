using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using CoffeeShopChain.Data;
using CoffeeShopChain.UI;
using Microsoft.Data.SqlClient;

namespace CoffeeShopChain.Forms
{
    public class AdminInventoryForm : Form
    {
        private static readonly Color LowStockRowBack = Color.FromArgb(255, 226, 226);
        private static readonly Color LowStockRowFore = Color.FromArgb(155, 28, 28);
        private static readonly Color HealthyBannerBack = Color.FromArgb(231, 245, 233);
        private static readonly Color HealthyBannerFore = Color.FromArgb(30, 107, 52);

        private readonly AdminDashboardForm dashboardForm;
        private bool returningToDashboard = false;
        private int selectedProductId = 0;

        private Panel pnlAlertBanner;
        private Label lblAlertBanner;
        private DataGridView dgvInventory;

        private Label lblSelectedProduct;
        private TextBox txtNewStock;
        private Label lblError;

        public AdminInventoryForm(AdminDashboardForm parentDashboard)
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

            ThemeHelper.ApplyFormTheme(this, "Stock & Low-Stock Alerts - " + branchName, 960, 620);

            Panel headerPanel = ThemeHelper.CreateHeaderPanel(
                "Stock & Low-Stock Alert Dashboard",
                "Branch: " + branchName + " (Shop ID: " + Session.CurrentShopId + ") - Monitor stock levels and restock items",
                86);

            Button btnBack = new Button();
            btnBack.Text = "Back";
            btnBack.Size = new Size(115, 38);
            btnBack.Location = new Point(815, 24);
            ThemeHelper.StyleAccentButton(btnBack);
            btnBack.Click += BtnBack_Click;
            headerPanel.Controls.Add(btnBack);
            Controls.Add(headerPanel);

            pnlAlertBanner = new Panel();
            pnlAlertBanner.Location = new Point(26, 102);
            pnlAlertBanner.Size = new Size(908, 46);
            pnlAlertBanner.BackColor = LowStockRowBack;
            pnlAlertBanner.BorderStyle = BorderStyle.FixedSingle;

            lblAlertBanner = new Label();
            lblAlertBanner.Text = "Checking branch inventory...";
            lblAlertBanner.Font = ThemeHelper.SectionFont;
            lblAlertBanner.ForeColor = LowStockRowFore;
            lblAlertBanner.AutoSize = true;
            lblAlertBanner.Location = new Point(16, 11);
            pnlAlertBanner.Controls.Add(lblAlertBanner);
            Controls.Add(pnlAlertBanner);

            Panel gridCard = new Panel();
            gridCard.Location = new Point(26, 160);
            gridCard.Size = new Size(908, 320);
            gridCard.BackColor = ThemeHelper.CardBackground;
            gridCard.BorderStyle = BorderStyle.FixedSingle;

            dgvInventory = new DataGridView();
            dgvInventory.Location = new Point(14, 14);
            dgvInventory.Size = new Size(878, 290);
            ThemeHelper.StyleDataGridView(dgvInventory);
            dgvInventory.AlternatingRowsDefaultCellStyle.BackColor = Color.White;
            dgvInventory.DataBindingComplete += DgvInventory_DataBindingComplete;
            dgvInventory.CellClick += DgvInventory_CellClick;
            gridCard.Controls.Add(dgvInventory);
            Controls.Add(gridCard);

            Panel actionCard = new Panel();
            actionCard.Location = new Point(26, 492);
            actionCard.Size = new Size(908, 106);
            actionCard.BackColor = ThemeHelper.CardBackground;
            actionCard.BorderStyle = BorderStyle.FixedSingle;

            lblSelectedProduct = new Label();
            lblSelectedProduct.Text = "Selected Item: (Click a row above to restock or update stock)";
            lblSelectedProduct.Font = ThemeHelper.LabelFont;
            lblSelectedProduct.ForeColor = ThemeHelper.DarkEspresso;
            lblSelectedProduct.AutoSize = true;
            lblSelectedProduct.Location = new Point(18, 14);
            actionCard.Controls.Add(lblSelectedProduct);

            Button btnRestockTen = new Button();
            btnRestockTen.Text = "Quick Restock (+10)";
            btnRestockTen.Location = new Point(18, 46);
            btnRestockTen.Size = new Size(190, 40);
            ThemeHelper.StylePrimaryButton(btnRestockTen);
            btnRestockTen.Click += BtnRestockTen_Click;
            actionCard.Controls.Add(btnRestockTen);

            Label lblSetStock = new Label();
            lblSetStock.Text = "Set Exact Stock:";
            lblSetStock.Font = ThemeHelper.LabelFont;
            lblSetStock.ForeColor = ThemeHelper.TextDark;
            lblSetStock.AutoSize = true;
            lblSetStock.Location = new Point(232, 56);
            actionCard.Controls.Add(lblSetStock);

            txtNewStock = new TextBox();
            txtNewStock.Location = new Point(352, 52);
            txtNewStock.Size = new Size(95, 28);
            txtNewStock.Font = ThemeHelper.InputFont;
            actionCard.Controls.Add(txtNewStock);

            Button btnUpdateStock = new Button();
            btnUpdateStock.Text = "Update Stock";
            btnUpdateStock.Location = new Point(458, 46);
            btnUpdateStock.Size = new Size(150, 40);
            ThemeHelper.StyleAccentButton(btnUpdateStock);
            btnUpdateStock.Click += BtnUpdateStock_Click;
            actionCard.Controls.Add(btnUpdateStock);

            Button btnRefresh = new Button();
            btnRefresh.Text = "Refresh";
            btnRefresh.Location = new Point(786, 46);
            btnRefresh.Size = new Size(104, 40);
            ThemeHelper.StyleSecondaryButton(btnRefresh);
            btnRefresh.Click += BtnRefresh_Click;
            actionCard.Controls.Add(btnRefresh);

            lblError = ThemeHelper.CreateErrorLabel(622, 46, 155);
            actionCard.Controls.Add(lblError);

            Controls.Add(actionCard);

            Load += AdminInventoryForm_Load;
        }

        private void AdminInventoryForm_Load(object sender, EventArgs e)
        {
            if (!EnsureValidShopSession())
            {
                return;
            }
            LoadInventory();
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadInventory();
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            NavigateBack();
        }

        private bool EnsureValidShopSession()
        {
            if (Session.CurrentUser == null || !Session.CurrentShopId.HasValue)
            {
                MessageBox.Show("Branch session expired or missing. Please log in again.", "Session Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

        // Load branch inventory
        private void LoadInventory()
        {
            try
            {
                ClearError();
                if (!Session.CurrentShopId.HasValue)
                {
                    return;
                }

                int shopId = Session.CurrentShopId.Value;

                string query = "SELECT p.ProductId, p.Name AS ProductName, p.Category, " +
                               "ISNULL(SUM(CASE WHEN o.Status = 'Completed' THEN oi.Quantity ELSE 0 END), 0) AS UnitsSold, " +
                               "p.Stock AS StockLeft, p.MinStock, " +
                               "CASE WHEN p.Stock < p.MinStock THEN 'LOW STOCK' ELSE 'OK' END AS Status " +
                               "FROM Products p " +
                               "LEFT JOIN OrderItems oi ON p.ProductId = oi.ProductId " +
                               "LEFT JOIN Orders o ON oi.OrderId = o.OrderId " +
                               "WHERE p.ShopId = @ShopId " +
                               "GROUP BY p.ProductId, p.Name, p.Category, p.Stock, p.MinStock " +
                               "ORDER BY CASE WHEN p.Stock < p.MinStock THEN 1 ELSE 0 END DESC, p.Stock ASC;";

                DataTable dt = DbHelper.ExecuteQuery(query, new SqlParameter[] { new SqlParameter("@ShopId", shopId) });
                if (dt == null)
                {
                    return;
                }

                dgvInventory.DataSource = dt;

                if (dgvInventory.Columns.Contains("ProductId"))
                {
                    dgvInventory.Columns["ProductId"].HeaderText = "ID";
                    dgvInventory.Columns["ProductId"].FillWeight = 45;
                }
                if (dgvInventory.Columns.Contains("ProductName"))
                {
                    dgvInventory.Columns["ProductName"].HeaderText = "Name";
                    dgvInventory.Columns["ProductName"].FillWeight = 160;
                }
                if (dgvInventory.Columns.Contains("Category"))
                {
                    dgvInventory.Columns["Category"].FillWeight = 110;
                }
                if (dgvInventory.Columns.Contains("UnitsSold"))
                {
                    dgvInventory.Columns["UnitsSold"].HeaderText = "Units Sold";
                    dgvInventory.Columns["UnitsSold"].FillWeight = 85;
                }
                if (dgvInventory.Columns.Contains("StockLeft"))
                {
                    dgvInventory.Columns["StockLeft"].HeaderText = "Stock Left";
                    dgvInventory.Columns["StockLeft"].FillWeight = 85;
                }
                if (dgvInventory.Columns.Contains("MinStock"))
                {
                    dgvInventory.Columns["MinStock"].HeaderText = "MinStock";
                    dgvInventory.Columns["MinStock"].FillWeight = 80;
                }
                if (dgvInventory.Columns.Contains("Status"))
                {
                    dgvInventory.Columns["Status"].FillWeight = 95;
                }

                int lowStockCount = 0;
                foreach (DataRow row in dt.Rows)
                {
                    if (row["Status"] != DBNull.Value && row["Status"].ToString() == "LOW STOCK")
                    {
                        lowStockCount++;
                    }
                }

                if (lowStockCount > 0)
                {
                    pnlAlertBanner.BackColor = LowStockRowBack;
                    lblAlertBanner.ForeColor = LowStockRowFore;
                    lblAlertBanner.Text = "Low-Stock Alert: " + lowStockCount + " item(s) in your branch are below minimum stock level!";
                }
                else
                {
                    pnlAlertBanner.BackColor = HealthyBannerBack;
                    lblAlertBanner.ForeColor = HealthyBannerFore;
                    lblAlertBanner.Text = "All menu items in your branch currently meet minimum stock levels.";
                }

                HighlightLowStockRows();
                selectedProductId = 0;
                lblSelectedProduct.Text = "Selected Item: (Click a row above to restock or update stock)";
                txtNewStock.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load inventory data: " + ex.Message, "Inventory Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvInventory_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            HighlightLowStockRows();
        }

        private void HighlightLowStockRows()
        {
            foreach (DataGridViewRow row in dgvInventory.Rows)
            {
                string status = "";
                if (row.Cells["Status"].Value != null)
                {
                    status = row.Cells["Status"].Value.ToString();
                }

                if (status == "LOW STOCK")
                {
                    row.DefaultCellStyle.BackColor = LowStockRowBack;
                    row.DefaultCellStyle.ForeColor = LowStockRowFore;
                    row.DefaultCellStyle.SelectionBackColor = Color.FromArgb(192, 57, 43);
                    row.DefaultCellStyle.SelectionForeColor = Color.White;
                }
                else
                {
                    row.DefaultCellStyle.BackColor = Color.White;
                    row.DefaultCellStyle.ForeColor = ThemeHelper.TextDark;
                    row.DefaultCellStyle.SelectionBackColor = ThemeHelper.Caramel;
                    row.DefaultCellStyle.SelectionForeColor = Color.White;
                }
            }
        }

        private void DgvInventory_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0 || e.RowIndex >= dgvInventory.Rows.Count)
                {
                    return;
                }

                ClearError();
                DataGridViewRow row = dgvInventory.Rows[e.RowIndex];
                selectedProductId = Convert.ToInt32(row.Cells["ProductId"].Value);
                string productName = row.Cells["ProductName"].Value.ToString();
                string currentStock = row.Cells["StockLeft"].Value.ToString();

                lblSelectedProduct.Text = "Selected Item: " + productName + " (ID: " + selectedProductId + ") - Current Stock: " + currentStock;
                txtNewStock.Text = currentStock;
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void BtnRestockTen_Click(object sender, EventArgs e)
        {
            try
            {
                ClearError();
                if (!EnsureValidShopSession())
                {
                    return;
                }

                if (selectedProductId <= 0)
                {
                    ShowError("Select an item first.");
                    return;
                }

                int shopId = Session.CurrentShopId.Value;

                string query = "UPDATE Products SET Stock = Stock + 10 WHERE ProductId = @ProductId AND ShopId = @ShopId;";
                int affected = DbHelper.ExecuteNonQuery(query, new SqlParameter[]
                {
                    new SqlParameter("@ProductId", selectedProductId),
                    new SqlParameter("@ShopId", shopId)
                });

                if (affected > 0)
                {
                    MessageBox.Show("Added +10 units to stock!", "Restock Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadInventory();
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void BtnUpdateStock_Click(object sender, EventArgs e)
        {
            try
            {
                ClearError();
                if (!EnsureValidShopSession())
                {
                    return;
                }

                if (selectedProductId <= 0)
                {
                    ShowError("Select an item first.");
                    return;
                }

                int newStock;
                if (!int.TryParse(txtNewStock.Text.Trim(), out newStock) || newStock < 0)
                {
                    ShowError("Enter stock >= 0.");
                    return;
                }

                int shopId = Session.CurrentShopId.Value;

                string query = "UPDATE Products SET Stock = @NewStock WHERE ProductId = @ProductId AND ShopId = @ShopId;";
                int affected = DbHelper.ExecuteNonQuery(query, new SqlParameter[]
                {
                    new SqlParameter("@NewStock", newStock),
                    new SqlParameter("@ProductId", selectedProductId),
                    new SqlParameter("@ShopId", shopId)
                });

                if (affected > 0)
                {
                    MessageBox.Show("Stock updated to " + newStock + " units!", "Stock Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadInventory();
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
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
