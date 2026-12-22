using System;
using System.Data;
using System.Windows.Forms;
using CoffeeShopChain.Data;
using CoffeeShopChain.UI;
using Microsoft.Data.SqlClient;

namespace CoffeeShopChain.Forms
{
    public partial class CustomerCartForm : Form
    {
        private Form parentForm;
        private CustomerDashboardForm dashboardForm;
        private bool suppressReturnOnClose = false;
        private int selectedCartId = 0;

        public CustomerCartForm()
        {
            InitializeComponent();
        }

        public CustomerCartForm(CustomerDashboardForm rootDashboard)
            : this(rootDashboard, rootDashboard)
        {
        }

        public CustomerCartForm(Form callerForm, CustomerDashboardForm rootDashboard) : this()
        {
            parentForm = callerForm;
            dashboardForm = rootDashboard;
        }

        private void CustomerCartForm_Load(object sender, EventArgs e)
        {
            if (this.DesignMode)
            {
                return;
            }

            ThemeHelper.StyleDataGridView(dgvCart);

            if (Session.CurrentUser == null)
            {
                NavigateBack();
                return;
            }
            LoadCart();
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            NavigateBack();
        }

        public void RefreshCart()
        {
            LoadCart();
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

        private void LoadCart()
        {
            try
            {
                ClearError();
                if (Session.CurrentUser == null)
                {
                    return;
                }

                int customerId = Session.CurrentUser.UserId;

                string query = "SELECT c.CartId, c.ProductId, p.Name AS ProductName, s.ShopName AS Branch, " +
                               "ROUND(p.Price - (p.Price * ISNULL(ao.DiscountPercent, 0) / 100.0), 2) AS UnitPrice, " +
                               "c.Quantity, " +
                               "ROUND(ROUND(p.Price - (p.Price * ISNULL(ao.DiscountPercent, 0) / 100.0), 2) * c.Quantity, 2) AS LineSubtotal, " +
                               "p.Stock " +
                               "FROM Cart c " +
                               "INNER JOIN Products p ON c.ProductId = p.ProductId " +
                               "INNER JOIN Shops s ON p.ShopId = s.ShopId " +
                               "LEFT JOIN (SELECT ProductId, MAX(DiscountPercent) AS DiscountPercent FROM Offers " +
                               "WHERE CAST(GETDATE() AS DATE) BETWEEN StartDate AND EndDate GROUP BY ProductId) ao ON p.ProductId = ao.ProductId " +
                               "WHERE c.CustomerId = @CustomerId ORDER BY c.AddedDate DESC;";

                DataTable dt = DbHelper.ExecuteQuery(query, new SqlParameter[] { new SqlParameter("@CustomerId", customerId) });
                if (dt == null)
                {
                    return;
                }

                dgvCart.DataSource = dt;

                if (dgvCart.Columns.Contains("CartId"))
                {
                    dgvCart.Columns["CartId"].HeaderText = "Cart ID";
                    dgvCart.Columns["CartId"].FillWeight = 55;
                }
                if (dgvCart.Columns.Contains("ProductId"))
                {
                    dgvCart.Columns["ProductId"].HeaderText = "Prod ID";
                    dgvCart.Columns["ProductId"].FillWeight = 55;
                }
                if (dgvCart.Columns.Contains("ProductName"))
                {
                    dgvCart.Columns["ProductName"].HeaderText = "Product Name";
                    dgvCart.Columns["ProductName"].FillWeight = 145;
                }
                if (dgvCart.Columns.Contains("Branch"))
                {
                    dgvCart.Columns["Branch"].HeaderText = "Branch";
                    dgvCart.Columns["Branch"].FillWeight = 140;
                }
                if (dgvCart.Columns.Contains("UnitPrice"))
                {
                    dgvCart.Columns["UnitPrice"].HeaderText = "Unit Price (BDT)";
                    dgvCart.Columns["UnitPrice"].DefaultCellStyle.Format = "N2";
                    dgvCart.Columns["UnitPrice"].FillWeight = 95;
                }
                if (dgvCart.Columns.Contains("Quantity"))
                {
                    dgvCart.Columns["Quantity"].FillWeight = 65;
                }
                if (dgvCart.Columns.Contains("LineSubtotal"))
                {
                    dgvCart.Columns["LineSubtotal"].HeaderText = "Line Subtotal (BDT)";
                    dgvCart.Columns["LineSubtotal"].DefaultCellStyle.Format = "N2";
                    dgvCart.Columns["LineSubtotal"].FillWeight = 105;
                }
                if (dgvCart.Columns.Contains("Stock"))
                {
                    dgvCart.Columns["Stock"].HeaderText = "In Stock";
                    dgvCart.Columns["Stock"].FillWeight = 65;
                }

                decimal grandTotal = 0m;
                foreach (DataRow row in dt.Rows)
                {
                    grandTotal += Convert.ToDecimal(row["LineSubtotal"]);
                }

                lblGrandTotal.Text = "Grand Total: BDT " + grandTotal.ToString("N2");
                selectedCartId = 0;

                if (dt.Rows.Count > 0)
                {
                    lblSelectedItem.Text = "Selected Cart Item: (Click a row above to update quantity or remove)";
                    btnCheckout.Enabled = true;
                }
                else
                {
                    lblSelectedItem.Text = "Your shopping cart is currently empty.";
                    btnCheckout.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load shopping cart: " + ex.Message, "Cart Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvCart_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0 || e.RowIndex >= dgvCart.Rows.Count)
                {
                    return;
                }

                ClearError();
                DataGridViewRow row = dgvCart.Rows[e.RowIndex];
                selectedCartId = Convert.ToInt32(row.Cells["CartId"].Value);
                string productName = row.Cells["ProductName"].Value.ToString();
                int qty = Convert.ToInt32(row.Cells["Quantity"].Value);
                int availableStock = Convert.ToInt32(row.Cells["Stock"].Value);

                if (qty >= 1 && qty <= 999)
                {
                    nudUpdateQty.Value = qty;
                }
                else
                {
                    nudUpdateQty.Value = 1;
                }

                lblSelectedItem.Text = "Selected: " + productName + " (Current Qty: " + qty + " | Available Stock: " + availableStock + ")";
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void BtnUpdateQty_Click(object sender, EventArgs e)
        {
            try
            {
                ClearError();
                if (Session.CurrentUser == null)
                {
                    return;
                }

                if (selectedCartId <= 0)
                {
                    ShowError("Please select a cart item row first.");
                    return;
                }

                int newQty = (int)nudUpdateQty.Value;
                if (newQty < 1)
                {
                    ShowError("Quantity must be at least 1.");
                    return;
                }

                object liveStockObj = DbHelper.ExecuteScalar(
                    "SELECT p.Stock FROM Cart c INNER JOIN Products p ON c.ProductId = p.ProductId WHERE c.CartId = @CartId AND c.CustomerId = @CustomerId;",
                    new SqlParameter[]
                    {
                        new SqlParameter("@CartId", selectedCartId),
                        new SqlParameter("@CustomerId", Session.CurrentUser.UserId)
                    });

                if (liveStockObj == null)
                {
                    ShowError("Cart item not found.");
                    LoadCart();
                    return;
                }

                int liveStock = Convert.ToInt32(liveStockObj);
                if (newQty > liveStock)
                {
                    ShowError("Cannot set quantity to " + newQty + ". Only " + liveStock + " unit(s) available in stock.");
                    return;
                }

                int affected = DbHelper.ExecuteNonQuery(
                    "UPDATE Cart SET Quantity = @Quantity WHERE CartId = @CartId AND CustomerId = @CustomerId;",
                    new SqlParameter[]
                    {
                        new SqlParameter("@Quantity", newQty),
                        new SqlParameter("@CartId", selectedCartId),
                        new SqlParameter("@CustomerId", Session.CurrentUser.UserId)
                    });

                if (affected > 0)
                {
                    LoadCart();
                }
            }
            catch (Exception ex)
            {
                ShowError("Could not update quantity: " + ex.Message);
            }
        }

        private void BtnRemoveItem_Click(object sender, EventArgs e)
        {
            try
            {
                ClearError();
                if (Session.CurrentUser == null)
                {
                    return;
                }

                if (selectedCartId <= 0)
                {
                    ShowError("Please select a cart item row to remove.");
                    return;
                }

                int affected = DbHelper.ExecuteNonQuery(
                    "DELETE FROM Cart WHERE CartId = @CartId AND CustomerId = @CustomerId;",
                    new SqlParameter[]
                    {
                        new SqlParameter("@CartId", selectedCartId),
                        new SqlParameter("@CustomerId", Session.CurrentUser.UserId)
                    });

                if (affected > 0)
                {
                    LoadCart();
                }
            }
            catch (Exception ex)
            {
                ShowError("Could not remove item: " + ex.Message);
            }
        }

        private void BtnCheckout_Click(object sender, EventArgs e)
        {
            ClearError();
            if (dgvCart.Rows.Count == 0)
            {
                MessageBox.Show("Your cart is empty. Please add items before checking out.", "Empty Cart", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            CustomerCheckoutForm checkoutForm = new CustomerCheckoutForm(this, parentForm);
            Hide();
            checkoutForm.Show();
        }

        public void SuppressParentRestoreAndClose()
        {
            suppressReturnOnClose = true;
            Close();
        }

        private void NavigateBack()
        {
            suppressReturnOnClose = true;
            RestoreParentForm();
            Close();
        }

        private void RestoreParentForm()
        {
            if (parentForm is CustomerBrowseForm)
            {
                CustomerBrowseForm browse = (CustomerBrowseForm)parentForm;
                browse.RefreshMenuAndCartBadge();
                browse.Show();
            }
            else if (parentForm is CustomerDashboardForm)
            {
                CustomerDashboardForm dash = (CustomerDashboardForm)parentForm;
                dash.RefreshHeader();
                dash.Show();
            }
            else if (dashboardForm != null)
            {
                dashboardForm.RefreshHeader();
                dashboardForm.Show();
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            if (!suppressReturnOnClose)
            {
                RestoreParentForm();
            }
        }
    }
}
