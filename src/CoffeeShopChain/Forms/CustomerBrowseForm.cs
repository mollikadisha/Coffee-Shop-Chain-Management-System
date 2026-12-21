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
    public class CustomerBrowseForm : Form
    {
        private readonly CustomerDashboardForm dashboardForm;
        private bool returningToDashboard = false;
        private bool isLoadingFilters = false;

        private TextBox txtKeyword;
        private ComboBox cmbCategory;
        private ComboBox cmbLocation;
        private ComboBox cmbPriceRange;
        private ComboBox cmbAvailability;

        private DataGridView dgvProducts;
        private Label lblError;
        private Button btnGoToCart;

        public CustomerBrowseForm(CustomerDashboardForm parentDashboard)
        {
            dashboardForm = parentDashboard;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            ThemeHelper.ApplyFormTheme(this, "Browse Coffee Menu & Active Offers", 1080, 650);

            Panel headerPanel = ThemeHelper.CreateHeaderPanel(
                "Browse Menu & Active Offers",
                "Explore coffee, pastries, and live discounts across all active Bean & Brew branches",
                86);

            Button btnHeaderBack = new Button();
            btnHeaderBack.Text = "Back";
            btnHeaderBack.Size = new Size(115, 38);
            btnHeaderBack.Location = new Point(935, 24);
            ThemeHelper.StyleAccentButton(btnHeaderBack);
            btnHeaderBack.Click += BtnBack_Click;
            headerPanel.Controls.Add(btnHeaderBack);
            Controls.Add(headerPanel);

            Panel filterCard = new Panel();
            filterCard.Location = new Point(22, 100);
            filterCard.Size = new Size(1036, 126);
            filterCard.BackColor = ThemeHelper.CardBackground;
            filterCard.BorderStyle = BorderStyle.FixedSingle;

            AddFilterLabel(filterCard, "Keyword Search (Name / Description):", 16, 16);
            txtKeyword = new TextBox();
            txtKeyword.Location = new Point(282, 13);
            txtKeyword.Size = new Size(420, 28);
            txtKeyword.Font = ThemeHelper.InputFont;
            txtKeyword.PlaceholderText = "Search espresso, latte, mocha, muffin...";
            txtKeyword.KeyDown += TxtKeyword_KeyDown;
            filterCard.Controls.Add(txtKeyword);

            Button btnApply = new Button();
            btnApply.Text = "Apply Filters";
            btnApply.Location = new Point(718, 10);
            btnApply.Size = new Size(146, 34);
            ThemeHelper.StylePrimaryButton(btnApply);
            btnApply.Click += BtnApply_Click;
            filterCard.Controls.Add(btnApply);

            Button btnReset = new Button();
            btnReset.Text = "Reset Filters";
            btnReset.Location = new Point(874, 10);
            btnReset.Size = new Size(144, 34);
            ThemeHelper.StyleSecondaryButton(btnReset);
            btnReset.Click += BtnReset_Click;
            filterCard.Controls.Add(btnReset);

            AddFilterLabel(filterCard, "1) Category", 16, 56);
            cmbCategory = CreateFilterComboBox(filterCard, 16, 78, 232);

            AddFilterLabel(filterCard, "2) Branch / Location", 268, 56);
            cmbLocation = CreateFilterComboBox(filterCard, 268, 78, 232);

            AddFilterLabel(filterCard, "3) Price Range", 520, 56);
            cmbPriceRange = CreateFilterComboBox(filterCard, 520, 78, 240);
            cmbPriceRange.Items.Add("All");
            cmbPriceRange.Items.Add("Under 200 BDT");
            cmbPriceRange.Items.Add("200 - 300 BDT");
            cmbPriceRange.Items.Add("Above 300 BDT");

            AddFilterLabel(filterCard, "4) Availability & Offers", 780, 56);
            cmbAvailability = CreateFilterComboBox(filterCard, 780, 78, 238);
            cmbAvailability.Items.Add("All");
            cmbAvailability.Items.Add("In Stock Only");
            cmbAvailability.Items.Add("Active Offers Only");

            Controls.Add(filterCard);

            Panel gridCard = new Panel();
            gridCard.Location = new Point(22, 238);
            gridCard.Size = new Size(1036, 326);
            gridCard.BackColor = ThemeHelper.CardBackground;
            gridCard.BorderStyle = BorderStyle.FixedSingle;

            dgvProducts = new DataGridView();
            dgvProducts.Location = new Point(14, 14);
            dgvProducts.Size = new Size(1006, 296);
            ThemeHelper.StyleDataGridView(dgvProducts);
            dgvProducts.CellDoubleClick += DgvProducts_CellDoubleClick;
            gridCard.Controls.Add(dgvProducts);
            Controls.Add(gridCard);

            lblError = ThemeHelper.CreateErrorLabel(22, 570, 390);
            Controls.Add(lblError);

            Button btnViewDetails = new Button();
            btnViewDetails.Text = "View Details & Reviews";
            btnViewDetails.Location = new Point(422, 578);
            btnViewDetails.Size = new Size(210, 44);
            ThemeHelper.StylePrimaryButton(btnViewDetails);
            btnViewDetails.Click += BtnViewDetails_Click;
            Controls.Add(btnViewDetails);

            Button btnQuickAdd = new Button();
            btnQuickAdd.Text = "Add to Cart (Qty 1)";
            btnQuickAdd.Location = new Point(644, 578);
            btnQuickAdd.Size = new Size(190, 44);
            ThemeHelper.StyleAccentButton(btnQuickAdd);
            btnQuickAdd.Click += BtnQuickAdd_Click;
            Controls.Add(btnQuickAdd);

            btnGoToCart = new Button();
            btnGoToCart.Text = "Go to Cart";
            btnGoToCart.Location = new Point(846, 578);
            btnGoToCart.Size = new Size(115, 44);
            ThemeHelper.StylePrimaryButton(btnGoToCart);
            btnGoToCart.Click += BtnGoToCart_Click;
            Controls.Add(btnGoToCart);

            Button btnBottomBack = new Button();
            btnBottomBack.Text = "Back";
            btnBottomBack.Location = new Point(971, 578);
            btnBottomBack.Size = new Size(87, 44);
            ThemeHelper.StyleSecondaryButton(btnBottomBack);
            btnBottomBack.Click += BtnBack_Click;
            Controls.Add(btnBottomBack);

            Load += CustomerBrowseForm_Load;
        }

        private void AddFilterLabel(Control parent, string text, int x, int y)
        {
            Label label = new Label();
            label.Text = text;
            label.Font = ThemeHelper.LabelFont;
            label.ForeColor = ThemeHelper.TextDark;
            label.AutoSize = true;
            label.Location = new Point(x, y);
            parent.Controls.Add(label);
        }

        private ComboBox CreateFilterComboBox(Control parent, int x, int y, int width)
        {
            ComboBox combo = new ComboBox();
            combo.Location = new Point(x, y);
            combo.Size = new Size(width, 28);
            combo.Font = ThemeHelper.InputFont;
            combo.DropDownStyle = ComboBoxStyle.DropDownList;
            combo.SelectedIndexChanged += FilterCombo_SelectedIndexChanged;
            parent.Controls.Add(combo);
            return combo;
        }

        private void FilterCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!isLoadingFilters)
            {
                LoadMenuProducts();
            }
        }

        private void TxtKeyword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                LoadMenuProducts();
            }
        }

        private void BtnApply_Click(object sender, EventArgs e)
        {
            LoadMenuProducts();
        }

        private void DgvProducts_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                OpenSelectedProductDetails();
            }
        }

        private void BtnViewDetails_Click(object sender, EventArgs e)
        {
            OpenSelectedProductDetails();
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            NavigateBack();
        }

        private void CustomerBrowseForm_Load(object sender, EventArgs e)
        {
            if (Session.CurrentUser == null)
            {
                NavigateBack();
                return;
            }

            PopulateFilterDropdowns();
            RefreshMenuAndCartBadge();
        }

        public void RefreshMenuAndCartBadge()
        {
            LoadMenuProducts();
            UpdateCartButtonBadge();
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

        private void PopulateFilterDropdowns()
        {
            try
            {
                isLoadingFilters = true;

                cmbCategory.Items.Clear();
                cmbCategory.Items.Add("All");

                DataTable catDt = DbHelper.ExecuteQuery(
                    "SELECT DISTINCT p.Category FROM Products p " +
                    "INNER JOIN Shops s ON p.ShopId = s.ShopId " +
                    "WHERE s.Status = 'Active' ORDER BY p.Category ASC;");

                if (catDt != null)
                {
                    foreach (DataRow row in catDt.Rows)
                    {
                        if (row["Category"] != DBNull.Value)
                        {
                            string category = row["Category"].ToString();
                            if (!string.IsNullOrWhiteSpace(category))
                            {
                                cmbCategory.Items.Add(category);
                            }
                        }
                    }
                }
                cmbCategory.SelectedIndex = 0;

                cmbLocation.Items.Clear();
                cmbLocation.Items.Add("All");

                DataTable locDt = DbHelper.ExecuteQuery(
                    "SELECT DISTINCT Location FROM Shops WHERE Status = 'Active' ORDER BY Location ASC;");

                if (locDt != null)
                {
                    foreach (DataRow row in locDt.Rows)
                    {
                        if (row["Location"] != DBNull.Value)
                        {
                            string location = row["Location"].ToString();
                            if (!string.IsNullOrWhiteSpace(location))
                            {
                                cmbLocation.Items.Add(location);
                            }
                        }
                    }
                }
                cmbLocation.SelectedIndex = 0;

                cmbPriceRange.SelectedIndex = 0;
                cmbAvailability.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                ShowError("Filter load error: " + ex.Message);
            }
            finally
            {
                isLoadingFilters = false;
            }
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            isLoadingFilters = true;
            txtKeyword.Clear();

            if (cmbCategory.Items.Count > 0)
            {
                cmbCategory.SelectedIndex = 0;
            }
            if (cmbLocation.Items.Count > 0)
            {
                cmbLocation.SelectedIndex = 0;
            }
            if (cmbPriceRange.Items.Count > 0)
            {
                cmbPriceRange.SelectedIndex = 0;
            }
            if (cmbAvailability.Items.Count > 0)
            {
                cmbAvailability.SelectedIndex = 0;
            }

            isLoadingFilters = false;
            LoadMenuProducts();
        }

        // Load filtered menu items
        private void LoadMenuProducts()
        {
            try
            {
                ClearError();

                string query = "SELECT p.ProductId, p.Name, s.ShopName AS Branch, s.Location, p.Category, " +
                               "p.Price AS OriginalPrice, ISNULL(ao.DiscountPercent, 0) AS DiscountPercent, " +
                               "ROUND(p.Price - (p.Price * ISNULL(ao.DiscountPercent, 0) / 100.0), 2) AS FinalPrice, p.Stock " +
                               "FROM Products p " +
                               "INNER JOIN Shops s ON p.ShopId = s.ShopId " +
                               "LEFT JOIN (SELECT ProductId, MAX(DiscountPercent) AS DiscountPercent FROM Offers " +
                               "WHERE CAST(GETDATE() AS DATE) BETWEEN StartDate AND EndDate GROUP BY ProductId) ao ON p.ProductId = ao.ProductId " +
                               "WHERE s.Status = 'Active'";

                List<SqlParameter> parameters = new List<SqlParameter>();

                string keyword = txtKeyword.Text.Trim();
                if (!string.IsNullOrEmpty(keyword))
                {
                    query += " AND (p.Name LIKE @Keyword OR ISNULL(p.Description, '') LIKE @Keyword)";
                    parameters.Add(new SqlParameter("@Keyword", "%" + keyword + "%"));
                }

                if (cmbCategory.SelectedIndex > 0 && cmbCategory.SelectedItem != null)
                {
                    query += " AND p.Category = @Category";
                    parameters.Add(new SqlParameter("@Category", cmbCategory.SelectedItem.ToString()));
                }

                if (cmbLocation.SelectedIndex > 0 && cmbLocation.SelectedItem != null)
                {
                    query += " AND s.Location = @Location";
                    parameters.Add(new SqlParameter("@Location", cmbLocation.SelectedItem.ToString()));
                }

                string priceFilter = "All";
                if (cmbPriceRange.SelectedItem != null)
                {
                    priceFilter = cmbPriceRange.SelectedItem.ToString();
                }

                string finalPriceExpr = "ROUND(p.Price - (p.Price * ISNULL(ao.DiscountPercent, 0) / 100.0), 2)";
                if (priceFilter == "Under 200 BDT")
                {
                    query += " AND " + finalPriceExpr + " < 200.00";
                }
                else if (priceFilter == "200 - 300 BDT")
                {
                    query += " AND " + finalPriceExpr + " BETWEEN 200.00 AND 300.00";
                }
                else if (priceFilter == "Above 300 BDT")
                {
                    query += " AND " + finalPriceExpr + " > 300.00";
                }

                string availabilityFilter = "All";
                if (cmbAvailability.SelectedItem != null)
                {
                    availabilityFilter = cmbAvailability.SelectedItem.ToString();
                }

                if (availabilityFilter == "In Stock Only")
                {
                    query += " AND p.Stock > 0";
                }
                else if (availabilityFilter == "Active Offers Only")
                {
                    query += " AND ISNULL(ao.DiscountPercent, 0) > 0";
                }

                query += " ORDER BY s.Location ASC, p.Name ASC;";

                DataTable dt = DbHelper.ExecuteQuery(query, parameters.ToArray());
                if (dt != null)
                {
                    dgvProducts.DataSource = dt;

                    if (dgvProducts.Columns.Contains("ProductId"))
                    {
                        dgvProducts.Columns["ProductId"].HeaderText = "ID";
                        dgvProducts.Columns["ProductId"].FillWeight = 42;
                    }
                    if (dgvProducts.Columns.Contains("Name"))
                    {
                        dgvProducts.Columns["Name"].HeaderText = "Product Name";
                        dgvProducts.Columns["Name"].FillWeight = 135;
                    }
                    if (dgvProducts.Columns.Contains("Branch"))
                    {
                        dgvProducts.Columns["Branch"].HeaderText = "Branch";
                        dgvProducts.Columns["Branch"].FillWeight = 140;
                    }
                    if (dgvProducts.Columns.Contains("Location"))
                    {
                        dgvProducts.Columns["Location"].FillWeight = 78;
                    }
                    if (dgvProducts.Columns.Contains("Category"))
                    {
                        dgvProducts.Columns["Category"].FillWeight = 88;
                    }
                    if (dgvProducts.Columns.Contains("OriginalPrice"))
                    {
                        dgvProducts.Columns["OriginalPrice"].HeaderText = "Original (BDT)";
                        dgvProducts.Columns["OriginalPrice"].DefaultCellStyle.Format = "N2";
                        dgvProducts.Columns["OriginalPrice"].FillWeight = 82;
                    }
                    if (dgvProducts.Columns.Contains("DiscountPercent"))
                    {
                        dgvProducts.Columns["DiscountPercent"].HeaderText = "Disc %";
                        dgvProducts.Columns["DiscountPercent"].FillWeight = 58;
                    }
                    if (dgvProducts.Columns.Contains("FinalPrice"))
                    {
                        dgvProducts.Columns["FinalPrice"].HeaderText = "Final (BDT)";
                        dgvProducts.Columns["FinalPrice"].DefaultCellStyle.Format = "N2";
                        dgvProducts.Columns["FinalPrice"].FillWeight = 82;
                    }
                    if (dgvProducts.Columns.Contains("Stock"))
                    {
                        dgvProducts.Columns["Stock"].FillWeight = 55;
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError("Failed to load menu: " + ex.Message);
            }
        }

        private void UpdateCartButtonBadge()
        {
            try
            {
                if (Session.CurrentUser == null)
                {
                    return;
                }

                object countObj = DbHelper.ExecuteScalar(
                    "SELECT ISNULL(SUM(Quantity), 0) FROM Cart WHERE CustomerId = @CustomerId;",
                    new SqlParameter[] { new SqlParameter("@CustomerId", Session.CurrentUser.UserId) });

                int count = 0;
                if (countObj != null)
                {
                    count = Convert.ToInt32(countObj);
                }

                if (count > 0)
                {
                    btnGoToCart.Text = "Go to Cart (" + count + ")";
                }
                else
                {
                    btnGoToCart.Text = "Go to Cart";
                }
            }
            catch
            {
                btnGoToCart.Text = "Go to Cart";
            }
        }

        private bool TryGetSelectedProductId(out int productId)
        {
            productId = 0;
            if (dgvProducts.CurrentRow == null || dgvProducts.CurrentRow.Index < 0)
            {
                ShowError("Please select a menu item from the table first.");
                return false;
            }

            productId = Convert.ToInt32(dgvProducts.CurrentRow.Cells["ProductId"].Value);
            return true;
        }

        private void OpenSelectedProductDetails()
        {
            try
            {
                ClearError();
                int productId;
                if (!TryGetSelectedProductId(out productId))
                {
                    return;
                }

                CustomerProductDetailForm detailForm = new CustomerProductDetailForm(this, productId);
                Hide();
                detailForm.Show();
            }
            catch (Exception ex)
            {
                ShowError("Could not open item details: " + ex.Message);
            }
        }

        private void BtnQuickAdd_Click(object sender, EventArgs e)
        {
            try
            {
                ClearError();
                if (Session.CurrentUser == null)
                {
                    return;
                }

                int productId;
                if (!TryGetSelectedProductId(out productId))
                {
                    return;
                }

                int customerId = Session.CurrentUser.UserId;

                DataTable prodDt = DbHelper.ExecuteQuery(
                    "SELECT p.Name, p.Stock FROM Products p INNER JOIN Shops s ON p.ShopId = s.ShopId " +
                    "WHERE p.ProductId = @ProductId AND s.Status = 'Active';",
                    new SqlParameter[] { new SqlParameter("@ProductId", productId) });

                if (prodDt == null || prodDt.Rows.Count == 0)
                {
                    ShowError("Selected product is no longer available.");
                    return;
                }

                string productName = prodDt.Rows[0]["Name"].ToString();
                int availableStock = Convert.ToInt32(prodDt.Rows[0]["Stock"]);

                if (availableStock <= 0)
                {
                    ShowError("'" + productName + "' is currently out of stock.");
                    return;
                }

                // Check existing cart item
                DataTable cartDt = DbHelper.ExecuteQuery(
                    "SELECT CartId, Quantity FROM Cart WHERE CustomerId = @CustomerId AND ProductId = @ProductId;",
                    new SqlParameter[]
                    {
                        new SqlParameter("@CustomerId", customerId),
                        new SqlParameter("@ProductId", productId)
                    });

                if (cartDt == null)
                {
                    return;
                }

                if (cartDt.Rows.Count > 0)
                {
                    int cartId = Convert.ToInt32(cartDt.Rows[0]["CartId"]);
                    int existingQty = Convert.ToInt32(cartDt.Rows[0]["Quantity"]);

                    if (existingQty + 1 > availableStock)
                    {
                        ShowError("Only " + availableStock + " in stock (you already have " + existingQty + " in cart).");
                        return;
                    }

                    DbHelper.ExecuteNonQuery(
                        "UPDATE Cart SET Quantity = Quantity + 1, AddedDate = GETDATE() WHERE CartId = @CartId AND CustomerId = @CustomerId;",
                        new SqlParameter[]
                        {
                            new SqlParameter("@CartId", cartId),
                            new SqlParameter("@CustomerId", customerId)
                        });
                }
                else
                {
                    DbHelper.ExecuteNonQuery(
                        "INSERT INTO Cart (CustomerId, ProductId, Quantity) VALUES (@CustomerId, @ProductId, 1);",
                        new SqlParameter[]
                        {
                            new SqlParameter("@CustomerId", customerId),
                            new SqlParameter("@ProductId", productId)
                        });
                }

                UpdateCartButtonBadge();
                MessageBox.Show("Added 1 x '" + productName + "' to your cart!", "Added to Cart", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ShowError("Could not add to cart: " + ex.Message);
            }
        }

        private void BtnGoToCart_Click(object sender, EventArgs e)
        {
            ClearError();
            CustomerCartForm cartForm = new CustomerCartForm(this, dashboardForm);
            Hide();
            cartForm.Show();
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
