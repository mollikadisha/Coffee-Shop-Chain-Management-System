using System;
using System.Data;
using System.Windows.Forms;
using CoffeeShopChain.Data;
using CoffeeShopChain.UI;
using Microsoft.Data.SqlClient;

namespace CoffeeShopChain.Forms
{
    public partial class CustomerOrderHistoryForm : Form
    {
        private CustomerDashboardForm dashboardForm;
        private bool returningToDashboard = false;
        private DataTable currentItemsTable;

        public CustomerOrderHistoryForm()
        {
            InitializeComponent();
        }

        public CustomerOrderHistoryForm(CustomerDashboardForm parentDashboard) : this()
        {
            dashboardForm = parentDashboard;
        }

        private void CustomerOrderHistoryForm_Load(object sender, EventArgs e)
        {
            if (this.DesignMode)
            {
                return;
            }

            ThemeHelper.StyleDataGridView(dgvOrders);
            ThemeHelper.StyleDataGridView(dgvOrderItems);

            if (Session.CurrentUser == null)
            {
                NavigateBack();
                return;
            }
            LoadOrders();
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadOrders();
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            NavigateBack();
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

        private void LoadOrders()
        {
            try
            {
                ClearError();
                if (Session.CurrentUser == null)
                {
                    return;
                }

                int customerId = Session.CurrentUser.UserId;

                string query = "SELECT OrderId, OrderDate, TotalAmount, PaymentMethod, Status " +
                               "FROM Orders WHERE CustomerId = @CustomerId ORDER BY OrderDate DESC, OrderId DESC;";

                DataTable dt = DbHelper.ExecuteQuery(query, new SqlParameter[] { new SqlParameter("@CustomerId", customerId) });
                if (dt == null)
                {
                    return;
                }

                dgvOrders.DataSource = dt;

                if (dgvOrders.Columns.Contains("OrderId"))
                {
                    dgvOrders.Columns["OrderId"].HeaderText = "Order ID";
                    dgvOrders.Columns["OrderId"].FillWeight = 70;
                }
                if (dgvOrders.Columns.Contains("OrderDate"))
                {
                    dgvOrders.Columns["OrderDate"].HeaderText = "Order Date";
                    dgvOrders.Columns["OrderDate"].DefaultCellStyle.Format = "yyyy-MM-dd HH:mm";
                    dgvOrders.Columns["OrderDate"].FillWeight = 135;
                }
                if (dgvOrders.Columns.Contains("TotalAmount"))
                {
                    dgvOrders.Columns["TotalAmount"].HeaderText = "Total Amount (BDT)";
                    dgvOrders.Columns["TotalAmount"].DefaultCellStyle.Format = "N2";
                    dgvOrders.Columns["TotalAmount"].FillWeight = 115;
                }
                if (dgvOrders.Columns.Contains("PaymentMethod"))
                {
                    dgvOrders.Columns["PaymentMethod"].HeaderText = "Payment Method";
                    dgvOrders.Columns["PaymentMethod"].FillWeight = 110;
                }
                if (dgvOrders.Columns.Contains("Status"))
                {
                    dgvOrders.Columns["Status"].FillWeight = 90;
                }

                if (dt.Rows.Count > 0)
                {
                    dgvOrders.Rows[0].Selected = true;
                    int firstOrderId = Convert.ToInt32(dt.Rows[0]["OrderId"]);
                    LoadOrderItems(firstOrderId);
                }
                else
                {
                    dgvOrderItems.DataSource = null;
                    currentItemsTable = null;
                    lblOrderItemsHeading.Text = "Order Items (You have not placed any orders yet)";
                }
            }
            catch (Exception ex)
            {
                ShowError("Failed to load order history: " + ex.Message);
            }
        }

        private void DgvOrders_SelectionChanged(object sender, EventArgs e)
        {
            if (this.DesignMode)
            {
                return;
            }

            try
            {
                if (dgvOrders.CurrentRow == null || dgvOrders.CurrentRow.Index < 0)
                {
                    return;
                }

                object idVal = dgvOrders.CurrentRow.Cells["OrderId"].Value;
                if (idVal == null || idVal == DBNull.Value)
                {
                    return;
                }

                int orderId = Convert.ToInt32(idVal);
                LoadOrderItems(orderId);
            }
            catch
            {
            }
        }

        private void LoadOrderItems(int orderId)
        {
            try
            {
                if (Session.CurrentUser == null)
                {
                    return;
                }

                string query = "SELECT p.Name AS ProductName, s.ShopName, oi.Quantity, oi.UnitPrice, oi.Subtotal " +
                               "FROM OrderItems oi " +
                               "INNER JOIN Orders o ON oi.OrderId = o.OrderId " +
                               "INNER JOIN Products p ON oi.ProductId = p.ProductId " +
                               "INNER JOIN Shops s ON p.ShopId = s.ShopId " +
                               "WHERE oi.OrderId = @OrderId AND o.CustomerId = @CustomerId " +
                               "ORDER BY oi.OrderItemId ASC;";

                DataTable dt = DbHelper.ExecuteQuery(query, new SqlParameter[]
                {
                    new SqlParameter("@OrderId", orderId),
                    new SqlParameter("@CustomerId", Session.CurrentUser.UserId)
                });

                if (dt == null)
                {
                    return;
                }

                currentItemsTable = dt;
                dgvOrderItems.DataSource = dt;
                lblOrderItemsHeading.Text = "Items in Order #" + orderId;

                if (dgvOrderItems.Columns.Contains("ProductName"))
                {
                    dgvOrderItems.Columns["ProductName"].HeaderText = "Product Name";
                    dgvOrderItems.Columns["ProductName"].FillWeight = 150;
                }
                if (dgvOrderItems.Columns.Contains("ShopName"))
                {
                    dgvOrderItems.Columns["ShopName"].HeaderText = "Branch / Shop Name";
                    dgvOrderItems.Columns["ShopName"].FillWeight = 150;
                }
                if (dgvOrderItems.Columns.Contains("Quantity"))
                {
                    dgvOrderItems.Columns["Quantity"].FillWeight = 65;
                }
                if (dgvOrderItems.Columns.Contains("UnitPrice"))
                {
                    dgvOrderItems.Columns["UnitPrice"].HeaderText = "Unit Price (BDT)";
                    dgvOrderItems.Columns["UnitPrice"].DefaultCellStyle.Format = "N2";
                    dgvOrderItems.Columns["UnitPrice"].FillWeight = 95;
                }
                if (dgvOrderItems.Columns.Contains("Subtotal"))
                {
                    dgvOrderItems.Columns["Subtotal"].HeaderText = "Subtotal (BDT)";
                    dgvOrderItems.Columns["Subtotal"].DefaultCellStyle.Format = "N2";
                    dgvOrderItems.Columns["Subtotal"].FillWeight = 95;
                }
            }
            catch (Exception ex)
            {
                ShowError("Could not load order items: " + ex.Message);
            }
        }

        private bool TryBuildSelectedOrderInvoice(out int orderId, out string invoiceText)
        {
            orderId = 0;
            invoiceText = "";
            ClearError();

            if (dgvOrders.CurrentRow == null || dgvOrders.CurrentRow.Index < 0)
            {
                ShowError("Please select an order from the top table first.");
                return false;
            }

            DataGridViewRow orderRow = dgvOrders.CurrentRow;
            orderId = Convert.ToInt32(orderRow.Cells["OrderId"].Value);
            DateTime orderDate = Convert.ToDateTime(orderRow.Cells["OrderDate"].Value);
            decimal totalAmount = Convert.ToDecimal(orderRow.Cells["TotalAmount"].Value);
            string paymentMethod = orderRow.Cells["PaymentMethod"].Value.ToString();
            string status = orderRow.Cells["Status"].Value.ToString();

            string customerName = "Customer";
            if (Session.CurrentUser != null)
            {
                customerName = Session.CurrentUser.FullName;
            }

            LoadOrderItems(orderId);
            invoiceText = InvoiceHelper.BuildInvoiceText(orderId, orderDate, customerName, paymentMethod, status, currentItemsTable, totalAmount);
            return true;
        }

        private void BtnPrintInvoice_Click(object sender, EventArgs e)
        {
            int orderId;
            string invoiceText;
            if (TryBuildSelectedOrderInvoice(out orderId, out invoiceText))
            {
                InvoiceHelper.ShowPrintPreview(this, orderId, invoiceText);
            }
        }

        private void BtnSaveReceipt_Click(object sender, EventArgs e)
        {
            int orderId;
            string invoiceText;
            if (TryBuildSelectedOrderInvoice(out orderId, out invoiceText))
            {
                InvoiceHelper.SaveInvoiceAsText(this, orderId, invoiceText);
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
