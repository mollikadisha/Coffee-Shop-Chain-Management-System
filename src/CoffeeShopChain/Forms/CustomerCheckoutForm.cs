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
    public class CustomerCheckoutForm : Form
    {
        private class CheckoutLineItem
        {
            public int ProductId { get; set; }
            public string ProductName { get; set; }
            public string ShopName { get; set; }
            public string ShopStatus { get; set; }
            public int Quantity { get; set; }
            public int LiveStock { get; set; }
            public decimal UnitPrice { get; set; }
            public decimal Subtotal { get; set; }
        }

        private readonly CustomerCartForm cartForm;
        private readonly Form postCheckoutTargetForm;
        private bool isClosingHandled = false;
        private bool checkoutCompleted = false;

        private int completedOrderId = 0;
        private string currentInvoiceText = "";

        private DataGridView dgvSummary;
        private Label lblGrandTotal;
        private ComboBox cmbPaymentMethod;
        private Button btnConfirmPay;
        private Label lblError;

        private TextBox txtInvoice;
        private Button btnPrintInvoice;
        private Button btnSaveReceiptTxt;
        private Button btnBack;

        public CustomerCheckoutForm(CustomerCartForm parentCartForm, Form afterCheckoutForm)
        {
            cartForm = parentCartForm;
            postCheckoutTargetForm = afterCheckoutForm;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            ThemeHelper.ApplyFormTheme(this, "Checkout, Payment & Printable Invoice", 1060, 640);

            Panel headerPanel = ThemeHelper.CreateHeaderPanel(
                "Checkout & Order Invoice",
                "Confirm your payment method to place your order and generate a printable receipt",
                86);

            btnBack = new Button();
            btnBack.Text = "Back";
            btnBack.Size = new Size(115, 38);
            btnBack.Location = new Point(915, 24);
            ThemeHelper.StyleAccentButton(btnBack);
            btnBack.Click += BtnBack_Click;
            headerPanel.Controls.Add(btnBack);
            Controls.Add(headerPanel);

            Panel summaryCard = new Panel();
            summaryCard.Location = new Point(22, 102);
            summaryCard.Size = new Size(495, 514);
            summaryCard.BackColor = ThemeHelper.CardBackground;
            summaryCard.BorderStyle = BorderStyle.FixedSingle;

            Label lblSummaryTitle = new Label();
            lblSummaryTitle.Text = "Order Summary";
            lblSummaryTitle.Font = ThemeHelper.SectionFont;
            lblSummaryTitle.ForeColor = ThemeHelper.DarkEspresso;
            lblSummaryTitle.AutoSize = true;
            lblSummaryTitle.Location = new Point(18, 14);
            summaryCard.Controls.Add(lblSummaryTitle);

            dgvSummary = new DataGridView();
            dgvSummary.Location = new Point(18, 46);
            dgvSummary.Size = new Size(458, 255);
            ThemeHelper.StyleDataGridView(dgvSummary);
            summaryCard.Controls.Add(dgvSummary);

            lblGrandTotal = new Label();
            lblGrandTotal.Text = "Grand Total: BDT 0.00";
            lblGrandTotal.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
            lblGrandTotal.ForeColor = ThemeHelper.DarkEspresso;
            lblGrandTotal.AutoSize = true;
            lblGrandTotal.Location = new Point(18, 314);
            summaryCard.Controls.Add(lblGrandTotal);

            Label lblPayment = new Label();
            lblPayment.Text = "Select Payment Method:";
            lblPayment.Font = ThemeHelper.LabelFont;
            lblPayment.ForeColor = ThemeHelper.TextDark;
            lblPayment.AutoSize = true;
            lblPayment.Location = new Point(18, 358);
            summaryCard.Controls.Add(lblPayment);

            cmbPaymentMethod = new ComboBox();
            cmbPaymentMethod.Location = new Point(208, 354);
            cmbPaymentMethod.Size = new Size(268, 28);
            cmbPaymentMethod.Font = ThemeHelper.InputFont;
            cmbPaymentMethod.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPaymentMethod.Items.Add("Cash");
            cmbPaymentMethod.Items.Add("bKash");
            cmbPaymentMethod.Items.Add("Nagad");
            cmbPaymentMethod.Items.Add("Card");
            cmbPaymentMethod.SelectedIndex = 0;
            summaryCard.Controls.Add(cmbPaymentMethod);

            lblError = ThemeHelper.CreateErrorLabel(18, 392, 458);
            summaryCard.Controls.Add(lblError);

            btnConfirmPay = new Button();
            btnConfirmPay.Text = "Confirm & Pay";
            btnConfirmPay.Location = new Point(18, 444);
            btnConfirmPay.Size = new Size(458, 46);
            ThemeHelper.StylePrimaryButton(btnConfirmPay);
            btnConfirmPay.Click += BtnConfirmPay_Click;
            summaryCard.Controls.Add(btnConfirmPay);

            Controls.Add(summaryCard);

            Panel invoiceCard = new Panel();
            invoiceCard.Location = new Point(533, 102);
            invoiceCard.Size = new Size(505, 514);
            invoiceCard.BackColor = ThemeHelper.CardBackground;
            invoiceCard.BorderStyle = BorderStyle.FixedSingle;

            Label lblInvoiceTitle = new Label();
            lblInvoiceTitle.Text = "Formatted Sales Invoice";
            lblInvoiceTitle.Font = ThemeHelper.SectionFont;
            lblInvoiceTitle.ForeColor = ThemeHelper.DarkEspresso;
            lblInvoiceTitle.AutoSize = true;
            lblInvoiceTitle.Location = new Point(18, 14);
            invoiceCard.Controls.Add(lblInvoiceTitle);

            txtInvoice = new TextBox();
            txtInvoice.Location = new Point(18, 46);
            txtInvoice.Size = new Size(468, 382);
            txtInvoice.Font = new Font("Consolas", 9.2F, FontStyle.Regular);
            txtInvoice.Multiline = true;
            txtInvoice.ReadOnly = true;
            txtInvoice.BackColor = ThemeHelper.WarmCream;
            txtInvoice.ScrollBars = ScrollBars.Both;
            txtInvoice.WordWrap = false;
            txtInvoice.Text = "Complete 'Confirm & Pay' on the left to generate your official order invoice.";
            invoiceCard.Controls.Add(txtInvoice);

            btnPrintInvoice = new Button();
            btnPrintInvoice.Text = "Print Invoice";
            btnPrintInvoice.Location = new Point(18, 444);
            btnPrintInvoice.Size = new Size(226, 46);
            btnPrintInvoice.Enabled = false;
            ThemeHelper.StyleAccentButton(btnPrintInvoice);
            btnPrintInvoice.Click += BtnPrintInvoice_Click;
            invoiceCard.Controls.Add(btnPrintInvoice);

            btnSaveReceiptTxt = new Button();
            btnSaveReceiptTxt.Text = "Save Receipt (.txt)";
            btnSaveReceiptTxt.Location = new Point(260, 444);
            btnSaveReceiptTxt.Size = new Size(226, 46);
            btnSaveReceiptTxt.Enabled = false;
            ThemeHelper.StyleSecondaryButton(btnSaveReceiptTxt);
            btnSaveReceiptTxt.Click += BtnSaveReceiptTxt_Click;
            invoiceCard.Controls.Add(btnSaveReceiptTxt);

            Controls.Add(invoiceCard);

            Load += CustomerCheckoutForm_Load;
        }

        private void CustomerCheckoutForm_Load(object sender, EventArgs e)
        {
            if (Session.CurrentUser == null)
            {
                NavigateBack();
                return;
            }

            LoadCheckoutSummary();
        }

        private void BtnPrintInvoice_Click(object sender, EventArgs e)
        {
            InvoiceHelper.ShowPrintPreview(this, completedOrderId, currentInvoiceText);
        }

        private void BtnSaveReceiptTxt_Click(object sender, EventArgs e)
        {
            InvoiceHelper.SaveInvoiceAsText(this, completedOrderId, currentInvoiceText);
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

        private void LoadCheckoutSummary()
        {
            try
            {
                ClearError();
                int customerId = Session.CurrentUser.UserId;

                string query = "SELECT p.Name AS ProductName, s.ShopName AS Branch, c.Quantity, " +
                               "CAST(ROUND(p.Price - (p.Price * ISNULL(ao.DiscountPercent, 0) / 100.0), 2) AS DECIMAL(10, 2)) AS UnitPrice, " +
                               "CAST(ROUND(ROUND(p.Price - (p.Price * ISNULL(ao.DiscountPercent, 0) / 100.0), 2) * c.Quantity, 2) AS DECIMAL(10, 2)) AS Subtotal " +
                               "FROM Cart c " +
                               "INNER JOIN Products p ON c.ProductId = p.ProductId " +
                               "INNER JOIN Shops s ON p.ShopId = s.ShopId " +
                               "LEFT JOIN (SELECT ProductId, MAX(DiscountPercent) AS DiscountPercent FROM Offers " +
                               "WHERE CAST(GETDATE() AS DATE) BETWEEN StartDate AND EndDate GROUP BY ProductId) ao ON p.ProductId = ao.ProductId " +
                               "WHERE c.CustomerId = @CustomerId ORDER BY c.AddedDate ASC;";

                DataTable dt = DbHelper.ExecuteQuery(query, new SqlParameter[] { new SqlParameter("@CustomerId", customerId) });

                if (dt == null || dt.Rows.Count == 0)
                {
                    ShowError("Your cart is empty.");
                    btnConfirmPay.Enabled = false;
                    return;
                }

                dgvSummary.DataSource = dt;

                if (dgvSummary.Columns.Contains("ProductName"))
                {
                    dgvSummary.Columns["ProductName"].HeaderText = "Item";
                    dgvSummary.Columns["ProductName"].FillWeight = 130;
                }
                if (dgvSummary.Columns.Contains("Branch"))
                {
                    dgvSummary.Columns["Branch"].HeaderText = "Branch";
                    dgvSummary.Columns["Branch"].FillWeight = 120;
                }
                if (dgvSummary.Columns.Contains("Quantity"))
                {
                    dgvSummary.Columns["Quantity"].HeaderText = "Qty";
                    dgvSummary.Columns["Quantity"].FillWeight = 50;
                }
                if (dgvSummary.Columns.Contains("UnitPrice"))
                {
                    dgvSummary.Columns["UnitPrice"].HeaderText = "Unit";
                    dgvSummary.Columns["UnitPrice"].DefaultCellStyle.Format = "N2";
                    dgvSummary.Columns["UnitPrice"].FillWeight = 75;
                }
                if (dgvSummary.Columns.Contains("Subtotal"))
                {
                    dgvSummary.Columns["Subtotal"].HeaderText = "Total";
                    dgvSummary.Columns["Subtotal"].DefaultCellStyle.Format = "N2";
                    dgvSummary.Columns["Subtotal"].FillWeight = 80;
                }

                decimal grandTotal = 0m;
                foreach (DataRow row in dt.Rows)
                {
                    grandTotal += Convert.ToDecimal(row["Subtotal"]);
                }

                lblGrandTotal.Text = "Grand Total: BDT " + grandTotal.ToString("N2");
            }
            catch (Exception ex)
            {
                ShowError("Could not load checkout summary: " + ex.Message);
            }
        }

        private void BtnConfirmPay_Click(object sender, EventArgs e)
        {
            ClearError();

            if (Session.CurrentUser == null)
            {
                ShowError("Session expired. Please log in again.");
                return;
            }

            string paymentMethod = "Cash";
            if (cmbPaymentMethod.SelectedItem != null)
            {
                paymentMethod = cmbPaymentMethod.SelectedItem.ToString();
            }

            int customerId = Session.CurrentUser.UserId;
            string customerName = Session.CurrentUser.FullName;
            DateTime orderDate = DateTime.Now;

            try
            {
                using (SqlConnection conn = DbHelper.GetConnection())
                {
                    conn.Open();
                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            // Read cart items
                            List<CheckoutLineItem> items = new List<CheckoutLineItem>();
                            string cartLockQuery = "SELECT c.ProductId, p.Name AS ProductName, s.ShopName, s.Status AS ShopStatus, " +
                                                   "c.Quantity, p.Stock AS LiveStock, " +
                                                   "CAST(ROUND(p.Price - (p.Price * ISNULL(ao.DiscountPercent, 0) / 100.0), 2) AS DECIMAL(10, 2)) AS UnitPrice " +
                                                   "FROM Cart c " +
                                                   "INNER JOIN Products p ON c.ProductId = p.ProductId " +
                                                   "INNER JOIN Shops s ON p.ShopId = s.ShopId " +
                                                   "LEFT JOIN (SELECT ProductId, MAX(DiscountPercent) AS DiscountPercent FROM Offers " +
                                                   "WHERE CAST(GETDATE() AS DATE) BETWEEN StartDate AND EndDate GROUP BY ProductId) ao ON p.ProductId = ao.ProductId " +
                                                   "WHERE c.CustomerId = @CustomerId;";

                            using (SqlCommand lockCmd = new SqlCommand(cartLockQuery, conn, transaction))
                            {
                                lockCmd.Parameters.AddWithValue("@CustomerId", customerId);
                                using (SqlDataReader reader = lockCmd.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        int qty = Convert.ToInt32(reader["Quantity"]);
                                        decimal unitPrice = Convert.ToDecimal(reader["UnitPrice"]);

                                        CheckoutLineItem lineItem = new CheckoutLineItem();
                                        lineItem.ProductId = Convert.ToInt32(reader["ProductId"]);
                                        lineItem.ProductName = reader["ProductName"].ToString();
                                        lineItem.ShopName = reader["ShopName"].ToString();
                                        lineItem.ShopStatus = reader["ShopStatus"].ToString();
                                        lineItem.Quantity = qty;
                                        lineItem.LiveStock = Convert.ToInt32(reader["LiveStock"]);
                                        lineItem.UnitPrice = unitPrice;
                                        lineItem.Subtotal = Math.Round(unitPrice * qty, 2);
                                        items.Add(lineItem);
                                    }
                                }
                            }

                            if (items.Count == 0)
                            {
                                transaction.Rollback();
                                ShowError("Your cart is empty.");
                                return;
                            }

                            // Validate stock and total
                            decimal grandTotal = 0m;
                            foreach (CheckoutLineItem item in items)
                            {
                                if (item.ShopStatus != "Active")
                                {
                                    transaction.Rollback();
                                    ShowError("Branch '" + item.ShopName + "' is currently not active.");
                                    return;
                                }

                                if (item.LiveStock < item.Quantity)
                                {
                                    transaction.Rollback();
                                    ShowError("Insufficient stock for '" + item.ProductName + "'. Available: " + item.LiveStock + ", In Cart: " + item.Quantity + ".");
                                    return;
                                }

                                grandTotal += item.Subtotal;
                            }

                            // Insert order header
                            string insertOrderSql = "INSERT INTO Orders (CustomerId, OrderDate, TotalAmount, PaymentMethod, Status) " +
                                                    "VALUES (@CustomerId, @OrderDate, @TotalAmount, @PaymentMethod, 'Completed'); " +
                                                    "SELECT CAST(SCOPE_IDENTITY() AS INT);";

                            int newOrderId;
                            using (SqlCommand orderCmd = new SqlCommand(insertOrderSql, conn, transaction))
                            {
                                orderCmd.Parameters.AddWithValue("@CustomerId", customerId);
                                orderCmd.Parameters.AddWithValue("@OrderDate", orderDate);
                                orderCmd.Parameters.AddWithValue("@TotalAmount", grandTotal);
                                orderCmd.Parameters.AddWithValue("@PaymentMethod", paymentMethod);
                                newOrderId = Convert.ToInt32(orderCmd.ExecuteScalar());
                            }

                            // Insert items and update stock
                            string insertItemSql = "INSERT INTO OrderItems (OrderId, ProductId, Quantity, UnitPrice, Subtotal) " +
                                                   "VALUES (@OrderId, @ProductId, @Quantity, @UnitPrice, @Subtotal);";
                            string decrementStockSql = "UPDATE Products SET Stock = Stock - @Quantity WHERE ProductId = @ProductId AND Stock >= @Quantity;";

                            foreach (CheckoutLineItem item in items)
                            {
                                using (SqlCommand itemCmd = new SqlCommand(insertItemSql, conn, transaction))
                                {
                                    itemCmd.Parameters.AddWithValue("@OrderId", newOrderId);
                                    itemCmd.Parameters.AddWithValue("@ProductId", item.ProductId);
                                    itemCmd.Parameters.AddWithValue("@Quantity", item.Quantity);
                                    itemCmd.Parameters.AddWithValue("@UnitPrice", item.UnitPrice);
                                    itemCmd.Parameters.AddWithValue("@Subtotal", item.Subtotal);
                                    itemCmd.ExecuteNonQuery();
                                }

                                using (SqlCommand stockCmd = new SqlCommand(decrementStockSql, conn, transaction))
                                {
                                    stockCmd.Parameters.AddWithValue("@Quantity", item.Quantity);
                                    stockCmd.Parameters.AddWithValue("@ProductId", item.ProductId);
                                    int updated = stockCmd.ExecuteNonQuery();
                                    if (updated != 1)
                                    {
                                        throw new InvalidOperationException("Stock update failed for '" + item.ProductName + "'.");
                                    }
                                }
                            }

                            // Clear customer cart
                            using (SqlCommand clearCartCmd = new SqlCommand("DELETE FROM Cart WHERE CustomerId = @CustomerId;", conn, transaction))
                            {
                                clearCartCmd.Parameters.AddWithValue("@CustomerId", customerId);
                                clearCartCmd.ExecuteNonQuery();
                            }

                            transaction.Commit();

                            DataTable invoiceItemsDt = new DataTable();
                            invoiceItemsDt.Columns.Add("ProductName", typeof(string));
                            invoiceItemsDt.Columns.Add("ShopName", typeof(string));
                            invoiceItemsDt.Columns.Add("Quantity", typeof(int));
                            invoiceItemsDt.Columns.Add("UnitPrice", typeof(decimal));
                            invoiceItemsDt.Columns.Add("Subtotal", typeof(decimal));

                            foreach (CheckoutLineItem item in items)
                            {
                                invoiceItemsDt.Rows.Add(item.ProductName, item.ShopName, item.Quantity, item.UnitPrice, item.Subtotal);
                            }

                            completedOrderId = newOrderId;
                            currentInvoiceText = InvoiceHelper.BuildInvoiceText(newOrderId, orderDate, customerName, paymentMethod, "Completed", invoiceItemsDt, grandTotal);

                            checkoutCompleted = true;
                            txtInvoice.Text = currentInvoiceText;
                            btnConfirmPay.Enabled = false;
                            btnConfirmPay.Text = "Order #" + newOrderId + " Paid & Confirmed";
                            cmbPaymentMethod.Enabled = false;
                            btnPrintInvoice.Enabled = true;
                            btnSaveReceiptTxt.Enabled = true;
                            btnBack.Text = "Done";

                            MessageBox.Show("Payment successful! Order #" + newOrderId + " has been placed. You can now print or save your invoice.", "Order Confirmed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError("Checkout failed: " + ex.Message);
            }
        }

        private void NavigateBack()
        {
            isClosingHandled = true;
            RestorePreviousScreen();
            Close();
        }

        private void RestorePreviousScreen()
        {
            if (checkoutCompleted)
            {
                if (cartForm != null && !cartForm.IsDisposed)
                {
                    cartForm.SuppressParentRestoreAndClose();
                }

                if (postCheckoutTargetForm is CustomerBrowseForm)
                {
                    CustomerBrowseForm browse = (CustomerBrowseForm)postCheckoutTargetForm;
                    browse.RefreshMenuAndCartBadge();
                    browse.Show();
                }
                else if (postCheckoutTargetForm is CustomerDashboardForm)
                {
                    CustomerDashboardForm dash = (CustomerDashboardForm)postCheckoutTargetForm;
                    dash.RefreshHeader();
                    dash.Show();
                }
            }
            else
            {
                if (cartForm != null && !cartForm.IsDisposed)
                {
                    cartForm.RefreshCart();
                    cartForm.Show();
                }
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            if (!isClosingHandled)
            {
                RestorePreviousScreen();
            }
        }
    }
}
