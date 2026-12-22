using System;
using System.Data;
using System.Windows.Forms;
using CoffeeShopChain.Data;
using CoffeeShopChain.UI;
using Microsoft.Data.SqlClient;

namespace CoffeeShopChain.Forms
{
    public partial class AdminProductForm : Form
    {
        private AdminDashboardForm dashboardForm;
        private bool returningToDashboard = false;
        private int selectedProductId = 0;

        public AdminProductForm()
        {
            InitializeComponent();
        }

        public AdminProductForm(AdminDashboardForm parentDashboard) : this()
        {
            dashboardForm = parentDashboard;
        }

        private void AdminProductForm_Load(object sender, EventArgs e)
        {
            if (this.DesignMode)
            {
                return;
            }

            ThemeHelper.StyleDataGridView(dgvProducts);

            if (cmbCategory.Items.Count > 0 && cmbCategory.SelectedIndex < 0)
            {
                cmbCategory.SelectedIndex = 0;
            }

            string branchName = "Branch";
            if (!string.IsNullOrEmpty(Session.CurrentShopName))
            {
                branchName = Session.CurrentShopName;
            }

            Text = "Manage Menu Items - " + branchName;
            lblHeaderSubtitle.Text = "Branch: " + branchName + " (Shop ID: " + Session.CurrentShopId + ") - Add, update, or remove branch products";

            if (!EnsureValidShopSession())
            {
                return;
            }

            LoadProducts();
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            if (this.DesignMode)
            {
                return;
            }
            LoadProducts();
        }

        private void BtnResetSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadProducts();
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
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

        // Load branch products
        private void LoadProducts()
        {
            try
            {
                if (!Session.CurrentShopId.HasValue)
                {
                    return;
                }

                int shopId = Session.CurrentShopId.Value;
                string keyword = "%" + txtSearch.Text.Trim() + "%";

                string query = "SELECT ProductId, Name, Category, Price, Stock, MinStock, Description " +
                               "FROM Products " +
                               "WHERE ShopId = @ShopId AND (Name LIKE @Keyword OR Category LIKE @Keyword) " +
                               "ORDER BY ProductId DESC;";

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@ShopId", shopId),
                    new SqlParameter("@Keyword", keyword)
                };

                DataTable dt = DbHelper.ExecuteQuery(query, parameters);
                if (dt != null)
                {
                    dgvProducts.DataSource = dt;

                    if (dgvProducts.Columns.Contains("ProductId"))
                    {
                        dgvProducts.Columns["ProductId"].HeaderText = "ID";
                        dgvProducts.Columns["ProductId"].FillWeight = 45;
                    }
                    if (dgvProducts.Columns.Contains("Name"))
                    {
                        dgvProducts.Columns["Name"].HeaderText = "Product Name";
                        dgvProducts.Columns["Name"].FillWeight = 135;
                    }
                    if (dgvProducts.Columns.Contains("Category"))
                    {
                        dgvProducts.Columns["Category"].FillWeight = 95;
                    }
                    if (dgvProducts.Columns.Contains("Price"))
                    {
                        dgvProducts.Columns["Price"].HeaderText = "Price (BDT)";
                        dgvProducts.Columns["Price"].DefaultCellStyle.Format = "N2";
                        dgvProducts.Columns["Price"].FillWeight = 80;
                    }
                    if (dgvProducts.Columns.Contains("Stock"))
                    {
                        dgvProducts.Columns["Stock"].FillWeight = 60;
                    }
                    if (dgvProducts.Columns.Contains("MinStock"))
                    {
                        dgvProducts.Columns["MinStock"].HeaderText = "Min";
                        dgvProducts.Columns["MinStock"].FillWeight = 55;
                    }
                    if (dgvProducts.Columns.Contains("Description"))
                    {
                        dgvProducts.Columns["Description"].FillWeight = 130;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load menu items: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0 || e.RowIndex >= dgvProducts.Rows.Count)
                {
                    return;
                }

                ClearError();
                DataGridViewRow row = dgvProducts.Rows[e.RowIndex];

                selectedProductId = Convert.ToInt32(row.Cells["ProductId"].Value);

                if (row.Cells["Name"].Value != null)
                {
                    txtName.Text = row.Cells["Name"].Value.ToString();
                }
                else
                {
                    txtName.Text = "";
                }

                string category = "Hot Coffee";
                if (row.Cells["Category"].Value != null)
                {
                    category = row.Cells["Category"].Value.ToString();
                }

                if (!cmbCategory.Items.Contains(category))
                {
                    cmbCategory.Items.Add(category);
                }
                cmbCategory.SelectedItem = category;

                txtPrice.Text = Convert.ToDecimal(row.Cells["Price"].Value).ToString("0.00");
                txtStock.Text = row.Cells["Stock"].Value.ToString();
                txtMinStock.Text = row.Cells["MinStock"].Value.ToString();

                if (row.Cells["Description"].Value != null && row.Cells["Description"].Value != DBNull.Value)
                {
                    txtDescription.Text = row.Cells["Description"].Value.ToString();
                }
                else
                {
                    txtDescription.Text = "";
                }
            }
            catch (Exception ex)
            {
                ShowError("Could not read selected row: " + ex.Message);
            }
        }

        private bool TryValidateInputs(out string name, out string category, out decimal price, out int stock, out int minStock, out string description)
        {
            name = txtName.Text.Trim();
            category = "Hot Coffee";
            if (cmbCategory.SelectedItem != null)
            {
                category = cmbCategory.SelectedItem.ToString();
            }
            description = txtDescription.Text.Trim();
            price = 0m;
            stock = 0;
            minStock = 0;

            if (string.IsNullOrEmpty(name))
            {
                ShowError("Product Name cannot be empty.");
                return false;
            }

            if (!decimal.TryParse(txtPrice.Text.Trim(), out price))
            {
                ShowError("Please enter a valid numeric Price.");
                return false;
            }

            if (price <= 0)
            {
                ShowError("Price must be greater than 0.");
                return false;
            }

            if (!int.TryParse(txtStock.Text.Trim(), out stock) || stock < 0)
            {
                ShowError("Stock must be a whole number (0 or greater).");
                return false;
            }

            if (!int.TryParse(txtMinStock.Text.Trim(), out minStock) || minStock < 0)
            {
                ShowError("MinStock must be a whole number (0 or greater).");
                return false;
            }

            return true;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                ClearError();
                if (!EnsureValidShopSession())
                {
                    return;
                }

                string name;
                string category;
                decimal price;
                int stock;
                int minStock;
                string description;
                if (!TryValidateInputs(out name, out category, out price, out stock, out minStock, out description))
                {
                    return;
                }

                int shopId = Session.CurrentShopId.Value;
                object descValue = DBNull.Value;
                if (!string.IsNullOrEmpty(description))
                {
                    descValue = description;
                }

                string query = "INSERT INTO Products (ShopId, Name, Category, Price, Stock, MinStock, Description) " +
                               "VALUES (@ShopId, @Name, @Category, @Price, @Stock, @MinStock, @Description);";

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@ShopId", shopId),
                    new SqlParameter("@Name", name),
                    new SqlParameter("@Category", category),
                    new SqlParameter("@Price", price),
                    new SqlParameter("@Stock", stock),
                    new SqlParameter("@MinStock", minStock),
                    new SqlParameter("@Description", descValue)
                };

                int affected = DbHelper.ExecuteNonQuery(query, parameters);
                if (affected > 0)
                {
                    MessageBox.Show("Menu item '" + name + "' added successfully!", "Product Added", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInputs();
                    LoadProducts();
                }
            }
            catch (Exception ex)
            {
                ShowError("Failed to add product: " + ex.Message);
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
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
                    ShowError("Please select a product row from the table to update.");
                    return;
                }

                string name;
                string category;
                decimal price;
                int stock;
                int minStock;
                string description;
                if (!TryValidateInputs(out name, out category, out price, out stock, out minStock, out description))
                {
                    return;
                }

                int shopId = Session.CurrentShopId.Value;
                object descValue = DBNull.Value;
                if (!string.IsNullOrEmpty(description))
                {
                    descValue = description;
                }

                // Update branch product
                string query = "UPDATE Products SET Name = @Name, Category = @Category, Price = @Price, " +
                               "Stock = @Stock, MinStock = @MinStock, Description = @Description " +
                               "WHERE ProductId = @ProductId AND ShopId = @ShopId;";

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@Name", name),
                    new SqlParameter("@Category", category),
                    new SqlParameter("@Price", price),
                    new SqlParameter("@Stock", stock),
                    new SqlParameter("@MinStock", minStock),
                    new SqlParameter("@Description", descValue),
                    new SqlParameter("@ProductId", selectedProductId),
                    new SqlParameter("@ShopId", shopId)
                };

                int affected = DbHelper.ExecuteNonQuery(query, parameters);
                if (affected > 0)
                {
                    MessageBox.Show("Menu item '" + name + "' updated successfully!", "Product Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInputs();
                    LoadProducts();
                }
            }
            catch (Exception ex)
            {
                ShowError("Failed to update product: " + ex.Message);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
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
                    ShowError("Please select a product row from the table to delete.");
                    return;
                }

                int shopId = Session.CurrentShopId.Value;
                int productId = selectedProductId;

                // Check existing product orders
                string checkOrdersSql = "SELECT COUNT(*) FROM OrderItems oi " +
                                        "INNER JOIN Products p ON oi.ProductId = p.ProductId " +
                                        "WHERE oi.ProductId = @ProductId AND p.ShopId = @ShopId;";

                object orderRefsObj = DbHelper.ExecuteScalar(checkOrdersSql, new SqlParameter[]
                {
                    new SqlParameter("@ProductId", productId),
                    new SqlParameter("@ShopId", shopId)
                });

                if (orderRefsObj == null)
                {
                    return;
                }

                if (Convert.ToInt32(orderRefsObj) > 0)
                {
                    ShowError("Cannot delete: this item has customer order history. Set Stock = 0 instead.");
                    return;
                }

                DialogResult confirm = MessageBox.Show(
                    "Are you sure you want to delete the selected menu item?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm != DialogResult.Yes)
                {
                    return;
                }

                // Delete dependent product records
                DbHelper.ExecuteNonQuery(
                    "DELETE o FROM Offers o INNER JOIN Products p ON o.ProductId = p.ProductId WHERE o.ProductId = @ProductId AND p.ShopId = @ShopId;",
                    new SqlParameter[] { new SqlParameter("@ProductId", productId), new SqlParameter("@ShopId", shopId) });

                DbHelper.ExecuteNonQuery(
                    "DELETE c FROM Cart c INNER JOIN Products p ON c.ProductId = p.ProductId WHERE c.ProductId = @ProductId AND p.ShopId = @ShopId;",
                    new SqlParameter[] { new SqlParameter("@ProductId", productId), new SqlParameter("@ShopId", shopId) });

                DbHelper.ExecuteNonQuery(
                    "DELETE r FROM Reviews r INNER JOIN Products p ON r.ProductId = p.ProductId WHERE r.ProductId = @ProductId AND p.ShopId = @ShopId;",
                    new SqlParameter[] { new SqlParameter("@ProductId", productId), new SqlParameter("@ShopId", shopId) });

                int affected = DbHelper.ExecuteNonQuery(
                    "DELETE FROM Products WHERE ProductId = @ProductId AND ShopId = @ShopId;",
                    new SqlParameter[] { new SqlParameter("@ProductId", productId), new SqlParameter("@ShopId", shopId) });

                if (affected > 0)
                {
                    MessageBox.Show("Menu item deleted successfully.", "Product Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInputs();
                    LoadProducts();
                }
            }
            catch (Exception ex)
            {
                ShowError("Failed to delete product: " + ex.Message);
            }
        }

        private void ClearInputs()
        {
            selectedProductId = 0;
            txtName.Clear();
            if (cmbCategory.Items.Count > 0)
            {
                cmbCategory.SelectedIndex = 0;
            }
            txtPrice.Clear();
            txtStock.Text = "0";
            txtMinStock.Text = "5";
            txtDescription.Clear();
            dgvProducts.ClearSelection();
            ClearError();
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
