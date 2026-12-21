using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using CoffeeShopChain.Data;
using CoffeeShopChain.UI;
using Microsoft.Data.SqlClient;

namespace CoffeeShopChain.Forms
{
    public class AdminOffersForm : Form
    {
        private readonly AdminDashboardForm dashboardForm;
        private bool returningToDashboard = false;
        private int selectedOfferId = 0;

        private DataGridView dgvOffers;
        private ComboBox cmbProducts;
        private TextBox txtDiscountPercent;
        private DateTimePicker dtpStartDate;
        private DateTimePicker dtpEndDate;
        private Label lblError;

        public AdminOffersForm(AdminDashboardForm parentDashboard)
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

            ThemeHelper.ApplyFormTheme(this, "Discount Offers - " + branchName, 1020, 600);

            Panel headerPanel = ThemeHelper.CreateHeaderPanel(
                "Branch Discount Offers & Promotions",
                "Branch: " + branchName + " (Shop ID: " + Session.CurrentShopId + ") - Create and manage discounts (1%-90%)",
                86);

            Button btnHeaderBack = new Button();
            btnHeaderBack.Text = "Back";
            btnHeaderBack.Size = new Size(115, 38);
            btnHeaderBack.Location = new Point(875, 24);
            ThemeHelper.StyleAccentButton(btnHeaderBack);
            btnHeaderBack.Click += BtnBack_Click;
            headerPanel.Controls.Add(btnHeaderBack);
            Controls.Add(headerPanel);

            Panel gridCard = new Panel();
            gridCard.Location = new Point(24, 104);
            gridCard.Size = new Size(630, 472);
            gridCard.BackColor = ThemeHelper.CardBackground;
            gridCard.BorderStyle = BorderStyle.FixedSingle;

            Label lblListHeader = new Label();
            lblListHeader.Text = "Branch Discount Offers";
            lblListHeader.Font = ThemeHelper.SectionFont;
            lblListHeader.ForeColor = ThemeHelper.DarkEspresso;
            lblListHeader.AutoSize = true;
            lblListHeader.Location = new Point(16, 14);
            gridCard.Controls.Add(lblListHeader);

            dgvOffers = new DataGridView();
            dgvOffers.Location = new Point(16, 48);
            dgvOffers.Size = new Size(596, 406);
            ThemeHelper.StyleDataGridView(dgvOffers);
            dgvOffers.CellClick += DgvOffers_CellClick;
            gridCard.Controls.Add(dgvOffers);

            Controls.Add(gridCard);

            Panel formCard = new Panel();
            formCard.Location = new Point(670, 104);
            formCard.Size = new Size(326, 472);
            formCard.BackColor = ThemeHelper.CardBackground;
            formCard.BorderStyle = BorderStyle.FixedSingle;

            Label lblFormTitle = new Label();
            lblFormTitle.Text = "Create / Manage Offer";
            lblFormTitle.Font = ThemeHelper.SectionFont;
            lblFormTitle.ForeColor = ThemeHelper.DarkEspresso;
            lblFormTitle.AutoSize = true;
            lblFormTitle.Location = new Point(20, 14);
            formCard.Controls.Add(lblFormTitle);

            AddLabel(formCard, "Select Branch Product", 20, 52);
            cmbProducts = new ComboBox();
            cmbProducts.Location = new Point(20, 74);
            cmbProducts.Size = new Size(284, 28);
            cmbProducts.Font = ThemeHelper.InputFont;
            cmbProducts.DropDownStyle = ComboBoxStyle.DropDownList;
            formCard.Controls.Add(cmbProducts);

            AddLabel(formCard, "Discount Percent (1 to 90%)", 20, 114);
            txtDiscountPercent = new TextBox();
            txtDiscountPercent.Location = new Point(20, 136);
            txtDiscountPercent.Size = new Size(284, 28);
            txtDiscountPercent.Font = ThemeHelper.InputFont;
            txtDiscountPercent.PlaceholderText = "e.g. 15";
            formCard.Controls.Add(txtDiscountPercent);

            AddLabel(formCard, "Start Date", 20, 176);
            dtpStartDate = new DateTimePicker();
            dtpStartDate.Location = new Point(20, 198);
            dtpStartDate.Size = new Size(284, 28);
            dtpStartDate.Font = ThemeHelper.InputFont;
            dtpStartDate.Format = DateTimePickerFormat.Short;
            dtpStartDate.Value = DateTime.Today;
            formCard.Controls.Add(dtpStartDate);

            AddLabel(formCard, "End Date", 20, 238);
            dtpEndDate = new DateTimePicker();
            dtpEndDate.Location = new Point(20, 260);
            dtpEndDate.Size = new Size(284, 28);
            dtpEndDate.Font = ThemeHelper.InputFont;
            dtpEndDate.Format = DateTimePickerFormat.Short;
            dtpEndDate.Value = DateTime.Today.AddDays(14);
            formCard.Controls.Add(dtpEndDate);

            lblError = ThemeHelper.CreateErrorLabel(20, 298, 284);
            formCard.Controls.Add(lblError);

            Button btnAddOffer = new Button();
            btnAddOffer.Text = "Add Offer";
            btnAddOffer.Location = new Point(20, 344);
            btnAddOffer.Size = new Size(284, 38);
            ThemeHelper.StylePrimaryButton(btnAddOffer);
            btnAddOffer.Click += BtnAddOffer_Click;
            formCard.Controls.Add(btnAddOffer);

            Button btnDeleteOffer = new Button();
            btnDeleteOffer.Text = "Delete Selected Offer";
            btnDeleteOffer.Location = new Point(20, 388);
            btnDeleteOffer.Size = new Size(284, 36);
            ThemeHelper.StyleSecondaryButton(btnDeleteOffer);
            btnDeleteOffer.ForeColor = ThemeHelper.ErrorRed;
            btnDeleteOffer.FlatAppearance.BorderColor = ThemeHelper.ErrorRed;
            btnDeleteOffer.Click += BtnDeleteOffer_Click;
            formCard.Controls.Add(btnDeleteOffer);

            Button btnBack = new Button();
            btnBack.Text = "Back to Branch Dashboard";
            btnBack.Location = new Point(20, 429);
            btnBack.Size = new Size(284, 34);
            ThemeHelper.StyleSecondaryButton(btnBack);
            btnBack.Click += BtnBack_Click;
            formCard.Controls.Add(btnBack);

            Controls.Add(formCard);

            Load += AdminOffersForm_Load;
        }

        private void AddLabel(Control parent, string text, int x, int y)
        {
            Label label = new Label();
            label.Text = text;
            label.Font = ThemeHelper.LabelFont;
            label.ForeColor = ThemeHelper.TextDark;
            label.AutoSize = true;
            label.Location = new Point(x, y);
            parent.Controls.Add(label);
        }

        private void AdminOffersForm_Load(object sender, EventArgs e)
        {
            if (!EnsureValidShopSession())
            {
                return;
            }

            LoadBranchProductsComboBox();
            LoadOffers();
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

        private void LoadBranchProductsComboBox()
        {
            try
            {
                int shopId = Session.CurrentShopId.Value;
                string query = "SELECT ProductId, CONCAT(Name, ' (BDT ', Price, ')') AS DisplayName " +
                               "FROM Products WHERE ShopId = @ShopId ORDER BY Name ASC;";

                DataTable dt = DbHelper.ExecuteQuery(query, new SqlParameter[] { new SqlParameter("@ShopId", shopId) });
                if (dt != null)
                {
                    cmbProducts.DataSource = dt;
                    cmbProducts.DisplayMember = "DisplayName";
                    cmbProducts.ValueMember = "ProductId";
                }
            }
            catch (Exception ex)
            {
                ShowError("Could not load branch products: " + ex.Message);
            }
        }

        // Load branch offers
        private void LoadOffers()
        {
            try
            {
                if (!Session.CurrentShopId.HasValue)
                {
                    return;
                }

                int shopId = Session.CurrentShopId.Value;

                string query = "SELECT o.OfferId, p.Name AS ProductName, p.Price AS OriginalPrice, o.DiscountPercent, " +
                               "CAST(ROUND(p.Price - (p.Price * o.DiscountPercent / 100.0), 2) AS DECIMAL(10, 2)) AS DiscountedPrice, " +
                               "o.StartDate, o.EndDate, " +
                               "CASE WHEN CAST(GETDATE() AS DATE) BETWEEN o.StartDate AND o.EndDate THEN 'Active' " +
                               "WHEN CAST(GETDATE() AS DATE) > o.EndDate THEN 'Expired' ELSE 'Upcoming' END AS Status " +
                               "FROM Offers o " +
                               "INNER JOIN Products p ON o.ProductId = p.ProductId " +
                               "WHERE p.ShopId = @ShopId " +
                               "ORDER BY o.OfferId DESC;";

                DataTable dt = DbHelper.ExecuteQuery(query, new SqlParameter[] { new SqlParameter("@ShopId", shopId) });

                if (dt != null)
                {
                    dgvOffers.DataSource = dt;

                    if (dgvOffers.Columns.Contains("OfferId"))
                    {
                        dgvOffers.Columns["OfferId"].Visible = false;
                    }
                    if (dgvOffers.Columns.Contains("ProductName"))
                    {
                        dgvOffers.Columns["ProductName"].HeaderText = "Product Name";
                        dgvOffers.Columns["ProductName"].FillWeight = 135;
                    }
                    if (dgvOffers.Columns.Contains("OriginalPrice"))
                    {
                        dgvOffers.Columns["OriginalPrice"].HeaderText = "Original";
                        dgvOffers.Columns["OriginalPrice"].DefaultCellStyle.Format = "N2";
                        dgvOffers.Columns["OriginalPrice"].FillWeight = 75;
                    }
                    if (dgvOffers.Columns.Contains("DiscountPercent"))
                    {
                        dgvOffers.Columns["DiscountPercent"].HeaderText = "Disc %";
                        dgvOffers.Columns["DiscountPercent"].FillWeight = 60;
                    }
                    if (dgvOffers.Columns.Contains("DiscountedPrice"))
                    {
                        dgvOffers.Columns["DiscountedPrice"].HeaderText = "New Price";
                        dgvOffers.Columns["DiscountedPrice"].DefaultCellStyle.Format = "N2";
                        dgvOffers.Columns["DiscountedPrice"].FillWeight = 80;
                    }
                    if (dgvOffers.Columns.Contains("StartDate"))
                    {
                        dgvOffers.Columns["StartDate"].HeaderText = "Start";
                        dgvOffers.Columns["StartDate"].DefaultCellStyle.Format = "yyyy-MM-dd";
                        dgvOffers.Columns["StartDate"].FillWeight = 82;
                    }
                    if (dgvOffers.Columns.Contains("EndDate"))
                    {
                        dgvOffers.Columns["EndDate"].HeaderText = "End";
                        dgvOffers.Columns["EndDate"].DefaultCellStyle.Format = "yyyy-MM-dd";
                        dgvOffers.Columns["EndDate"].FillWeight = 82;
                    }
                    if (dgvOffers.Columns.Contains("Status"))
                    {
                        dgvOffers.Columns["Status"].FillWeight = 70;
                    }
                }

                selectedOfferId = 0;
                dgvOffers.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load discount offers: " + ex.Message, "Offers Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvOffers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0 || e.RowIndex >= dgvOffers.Rows.Count)
                {
                    return;
                }

                ClearError();
                DataGridViewRow row = dgvOffers.Rows[e.RowIndex];
                selectedOfferId = Convert.ToInt32(row.Cells["OfferId"].Value);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void BtnAddOffer_Click(object sender, EventArgs e)
        {
            try
            {
                ClearError();
                if (!EnsureValidShopSession())
                {
                    return;
                }

                if (cmbProducts.SelectedValue == null)
                {
                    ShowError("Please add a product to your branch before creating an offer.");
                    return;
                }

                int discountPercent;
                if (!int.TryParse(txtDiscountPercent.Text.Trim(), out discountPercent) || discountPercent < 1 || discountPercent > 90)
                {
                    ShowError("Discount Percent must be an integer between 1 and 90.");
                    return;
                }

                DateTime startDate = dtpStartDate.Value.Date;
                DateTime endDate = dtpEndDate.Value.Date;

                if (endDate < startDate)
                {
                    ShowError("End Date must be greater than or equal to Start Date.");
                    return;
                }

                int productId = Convert.ToInt32(cmbProducts.SelectedValue);
                int shopId = Session.CurrentShopId.Value;

                // Insert branch offer
                string query = "INSERT INTO Offers (ProductId, DiscountPercent, StartDate, EndDate) " +
                               "SELECT ProductId, @DiscountPercent, @StartDate, @EndDate " +
                               "FROM Products WHERE ProductId = @ProductId AND ShopId = @ShopId;";

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@DiscountPercent", discountPercent),
                    new SqlParameter("@StartDate", startDate),
                    new SqlParameter("@EndDate", endDate),
                    new SqlParameter("@ProductId", productId),
                    new SqlParameter("@ShopId", shopId)
                };

                int affected = DbHelper.ExecuteNonQuery(query, parameters);
                if (affected > 0)
                {
                    MessageBox.Show("Discount offer (" + discountPercent + "% off) created!", "Offer Created", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtDiscountPercent.Clear();
                    LoadOffers();
                }
                else if (affected == 0)
                {
                    ShowError("Unauthorized product selection for this branch.");
                }
            }
            catch (Exception ex)
            {
                ShowError("Failed to add offer: " + ex.Message);
            }
        }

        private void BtnDeleteOffer_Click(object sender, EventArgs e)
        {
            try
            {
                ClearError();
                if (!EnsureValidShopSession())
                {
                    return;
                }

                if (selectedOfferId <= 0)
                {
                    ShowError("Please select an offer row from the table to delete.");
                    return;
                }

                DialogResult confirm = MessageBox.Show(
                    "Are you sure you want to delete the selected discount offer?",
                    "Confirm Delete Offer",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm != DialogResult.Yes)
                {
                    return;
                }

                int shopId = Session.CurrentShopId.Value;

                // Delete branch offer
                string query = "DELETE o FROM Offers o INNER JOIN Products p ON o.ProductId = p.ProductId " +
                               "WHERE o.OfferId = @OfferId AND p.ShopId = @ShopId;";

                int affected = DbHelper.ExecuteNonQuery(query, new SqlParameter[]
                {
                    new SqlParameter("@OfferId", selectedOfferId),
                    new SqlParameter("@ShopId", shopId)
                });

                if (affected > 0)
                {
                    MessageBox.Show("Discount offer deleted successfully.", "Offer Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadOffers();
                }
            }
            catch (Exception ex)
            {
                ShowError("Failed to delete offer: " + ex.Message);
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
