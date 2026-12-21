using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using CoffeeShopChain.Data;
using CoffeeShopChain.UI;
using Microsoft.Data.SqlClient;

namespace CoffeeShopChain.Forms
{
    public class CustomerOrderHistoryForm : Form
    {
        private readonly CustomerDashboardForm dashboardForm;
        private bool returningToDashboard = false;

        private DataGridView dgvOrders;
        private DataGridView dgvOrderItems;
        private Label lblOrderItemsHeading;
        private Label lblError;

        private DataTable currentItemsTable;

        public CustomerOrderHistoryForm(CustomerDashboardForm parentDashboard)
        {
            dashboardForm = parentDashboard;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            ThemeHelper.ApplyFormTheme(this, "My Order History & Invoice Reprint", 980, 640);

            Panel headerPanel = ThemeHelper.CreateHeaderPanel(
                "My Order History",
                "Select any past order to inspect its purchased items or reprint its invoice",
                86);

            Button btnHeaderBack = new Button();
            btnHeaderBack.Text = "Back";
            btnHeaderBack.Size = new Size(115, 38);
            btnHeaderBack.Location = new Point(835, 24);
            ThemeHelper.StyleAccentButton(btnHeaderBack);
            btnHeaderBack.Click += BtnBack_Click;
            headerPanel.Controls.Add(btnHeaderBack);
            Controls.Add(headerPanel);

            Panel ordersCard = new Panel();
            ordersCard.Location = new Point(24, 102);
            ordersCard.Size = new Size(932, 235);
            ordersCard.BackColor = ThemeHelper.CardBackground;
            ordersCard.BorderStyle = BorderStyle.FixedSingle;

            Label lblOrdersTitle = new Label();
            lblOrdersTitle.Text = "Your Orders";
            lblOrdersTitle.Font = ThemeHelper.SectionFont;
            lblOrdersTitle.ForeColor = ThemeHelper.DarkEspresso;
            lblOrdersTitle.AutoSize = true;
            lblOrdersTitle.Location = new Point(16, 12);
            ordersCard.Controls.Add(lblOrdersTitle);

            Button btnRefresh = new Button();
            btnRefresh.Text = "Refresh";
            btnRefresh.Location = new Point(806, 8);
            btnRefresh.Size = new Size(108, 30);
            ThemeHelper.StyleSecondaryButton(btnRefresh);
            btnRefresh.Click += BtnRefresh_Click;
            ordersCard.Controls.Add(btnRefresh);

            dgvOrders = new DataGridView();
            dgvOrders.Location = new Point(16, 44);
            dgvOrders.Size = new Size(898, 176);
            ThemeHelper.StyleDataGridView(dgvOrders);
            dgvOrders.SelectionChanged += DgvOrders_SelectionChanged;
            ordersCard.Controls.Add(dgvOrders);

            Controls.Add(ordersCard);

            Panel itemsCard = new Panel();
            itemsCard.Location = new Point(24, 349);
            itemsCard.Size = new Size(932, 212);
            itemsCard.BackColor = ThemeHelper.CardBackground;
            itemsCard.BorderStyle = BorderStyle.FixedSingle;

            lblOrderItemsHeading = new Label();
            lblOrderItemsHeading.Text = "Order Items (Select an order above)";
            lblOrderItemsHeading.Font = ThemeHelper.SectionFont;
            lblOrderItemsHeading.ForeColor = ThemeHelper.DarkEspresso;
            lblOrderItemsHeading.AutoSize = true;
            lblOrderItemsHeading.Location = new Point(16, 12);
            itemsCard.Controls.Add(lblOrderItemsHeading);

            dgvOrderItems = new DataGridView();
            dgvOrderItems.Location = new Point(16, 44);
            dgvOrderItems.Size = new Size(898, 152);
            ThemeHelper.StyleDataGridView(dgvOrderItems);
            itemsCard.Controls.Add(dgvOrderItems);

            Controls.Add(itemsCard);

            lblError = ThemeHelper.CreateErrorLabel(24, 568, 410);
            Controls.Add(lblError);

            Button btnPrintInvoice = new Button();
            btnPrintInvoice.Text = "View / Print Invoice";
            btnPrintInvoice.Location = new Point(450, 574);
            btnPrintInvoice.Size = new Size(200, 44);
            ThemeHelper.StylePrimaryButton(btnPrintInvoice);
            btnPrintInvoice.Click += BtnPrintInvoice_Click;
            Controls.Add(btnPrintInvoice);

            Button btnSaveReceipt = new Button();
            btnSaveReceipt.Text = "Save Receipt (.txt)";
            btnSaveReceipt.Location = new Point(662, 574);
            btnSaveReceipt.Size = new Size(180, 44);
            ThemeHelper.StyleAccentButton(btnSaveReceipt);
            btnSaveReceipt.Click += BtnSaveReceipt_Click;
            Controls.Add(btnSaveReceipt);

            Button btnBottomBack = new Button();
            btnBottomBack.Text = "Back";
            btnBottomBack.Location = new Point(854, 574);
            btnBottomBack.Size = new Size(102, 44);
            ThemeHelper.StyleSecondaryButton(btnBottomBack);
            btnBottomBack.Click += BtnBack_Click;
            Controls.Add(btnBottomBack);

            Load += CustomerOrderHistoryForm_Load;
        }

        private void CustomerOrderHistoryForm_Load(object sender, EventArgs e)
        {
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
