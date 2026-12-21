using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using CoffeeShopChain.Data;
using CoffeeShopChain.UI;
using Microsoft.Data.SqlClient;

namespace CoffeeShopChain.Forms
{
    public class SuperAdminCategoriesForm : Form
    {
        private readonly SuperAdminDashboardForm dashboardForm;
        private bool returningToDashboard = false;

        private DataGridView dgvCategories;
        private TextBox txtCurrentCategory;
        private TextBox txtNewCategory;
        private Label lblError;

        public SuperAdminCategoriesForm(SuperAdminDashboardForm parentDashboard)
        {
            dashboardForm = parentDashboard;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            ThemeHelper.ApplyFormTheme(this, "Super Admin - Manage Menu Categories", 860, 520);

            Panel headerPanel = ThemeHelper.CreateHeaderPanel(
                "Manage Menu Categories",
                "View product counts per category and rename or standardize category names chain-wide",
                86);

            Button btnHeaderBack = new Button();
            btnHeaderBack.Text = "Back";
            btnHeaderBack.Size = new Size(115, 38);
            btnHeaderBack.Location = new Point(715, 24);
            ThemeHelper.StyleAccentButton(btnHeaderBack);
            btnHeaderBack.Click += BtnBack_Click;
            headerPanel.Controls.Add(btnHeaderBack);
            Controls.Add(headerPanel);

            Panel gridCard = new Panel();
            gridCard.Location = new Point(24, 106);
            gridCard.Size = new Size(455, 386);
            gridCard.BackColor = ThemeHelper.CardBackground;
            gridCard.BorderStyle = BorderStyle.FixedSingle;

            Label lblListHeader = new Label();
            lblListHeader.Text = "Active Menu Categories";
            lblListHeader.Font = ThemeHelper.SectionFont;
            lblListHeader.ForeColor = ThemeHelper.DarkEspresso;
            lblListHeader.AutoSize = true;
            lblListHeader.Location = new Point(16, 14);
            gridCard.Controls.Add(lblListHeader);

            Button btnRefresh = new Button();
            btnRefresh.Text = "Refresh";
            btnRefresh.Location = new Point(342, 10);
            btnRefresh.Size = new Size(96, 30);
            ThemeHelper.StyleSecondaryButton(btnRefresh);
            btnRefresh.Click += BtnRefresh_Click;
            gridCard.Controls.Add(btnRefresh);

            dgvCategories = new DataGridView();
            dgvCategories.Location = new Point(16, 48);
            dgvCategories.Size = new Size(422, 320);
            ThemeHelper.StyleDataGridView(dgvCategories);
            dgvCategories.SelectionChanged += DgvCategories_SelectionChanged;
            dgvCategories.CellClick += DgvCategories_CellClick;
            gridCard.Controls.Add(dgvCategories);

            Controls.Add(gridCard);

            Panel renameCard = new Panel();
            renameCard.Location = new Point(497, 106);
            renameCard.Size = new Size(339, 386);
            renameCard.BackColor = ThemeHelper.CardBackground;
            renameCard.BorderStyle = BorderStyle.FixedSingle;

            Label lblRenameTitle = new Label();
            lblRenameTitle.Text = "Standardize / Rename Category";
            lblRenameTitle.Font = ThemeHelper.SectionFont;
            lblRenameTitle.ForeColor = ThemeHelper.DarkEspresso;
            lblRenameTitle.AutoSize = true;
            lblRenameTitle.Location = new Point(20, 16);
            renameCard.Controls.Add(lblRenameTitle);

            Label lblCurrent = new Label();
            lblCurrent.Text = "Selected Category (Current Name)";
            lblCurrent.Font = ThemeHelper.LabelFont;
            lblCurrent.ForeColor = ThemeHelper.TextDark;
            lblCurrent.AutoSize = true;
            lblCurrent.Location = new Point(20, 62);
            renameCard.Controls.Add(lblCurrent);

            txtCurrentCategory = new TextBox();
            txtCurrentCategory.Location = new Point(20, 84);
            txtCurrentCategory.Size = new Size(298, 28);
            txtCurrentCategory.Font = ThemeHelper.InputFont;
            txtCurrentCategory.ReadOnly = true;
            txtCurrentCategory.BackColor = ThemeHelper.WarmCream;
            renameCard.Controls.Add(txtCurrentCategory);

            Label lblNew = new Label();
            lblNew.Text = "New Category Name";
            lblNew.Font = ThemeHelper.LabelFont;
            lblNew.ForeColor = ThemeHelper.TextDark;
            lblNew.AutoSize = true;
            lblNew.Location = new Point(20, 130);
            renameCard.Controls.Add(lblNew);

            txtNewCategory = new TextBox();
            txtNewCategory.Location = new Point(20, 152);
            txtNewCategory.Size = new Size(298, 28);
            txtNewCategory.Font = ThemeHelper.InputFont;
            txtNewCategory.PlaceholderText = "e.g. Artisanal Pastry";
            renameCard.Controls.Add(txtNewCategory);

            Label lblHint = new Label();
            lblHint.Text = "Tip: Renaming updates all menu products currently assigned to the selected category across every branch.";
            lblHint.Font = ThemeHelper.SubtitleFont;
            lblHint.ForeColor = ThemeHelper.TextMuted;
            lblHint.Location = new Point(20, 192);
            lblHint.Size = new Size(298, 56);
            renameCard.Controls.Add(lblHint);

            lblError = ThemeHelper.CreateErrorLabel(20, 250, 298);
            renameCard.Controls.Add(lblError);

            Button btnRenameCategory = new Button();
            btnRenameCategory.Text = "Rename Category";
            btnRenameCategory.Location = new Point(20, 294);
            btnRenameCategory.Size = new Size(298, 40);
            ThemeHelper.StylePrimaryButton(btnRenameCategory);
            btnRenameCategory.Click += BtnRenameCategory_Click;
            renameCard.Controls.Add(btnRenameCategory);

            Button btnBottomBack = new Button();
            btnBottomBack.Text = "Back to Super Admin Dashboard";
            btnBottomBack.Location = new Point(20, 340);
            btnBottomBack.Size = new Size(298, 34);
            ThemeHelper.StyleSecondaryButton(btnBottomBack);
            btnBottomBack.Click += BtnBack_Click;
            renameCard.Controls.Add(btnBottomBack);

            Controls.Add(renameCard);

            Load += SuperAdminCategoriesForm_Load;
        }

        private void SuperAdminCategoriesForm_Load(object sender, EventArgs e)
        {
            if (Session.CurrentUser == null || Session.CurrentUser.UserType != "SuperAdmin")
            {
                MessageBox.Show("Unauthorized access. Super Admin login required.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                NavigateBack();
                return;
            }

            LoadCategories();
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadCategories();
        }

        private void DgvCategories_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            SyncSelectedCategoryToInput();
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

        private void LoadCategories()
        {
            try
            {
                ClearError();

                string query = "SELECT Category, COUNT(ProductId) AS ProductCount " +
                               "FROM Products GROUP BY Category ORDER BY Category ASC;";

                DataTable dt = DbHelper.ExecuteQuery(query);
                if (dt == null)
                {
                    return;
                }

                dgvCategories.DataSource = dt;

                if (dgvCategories.Columns.Contains("Category"))
                {
                    dgvCategories.Columns["Category"].HeaderText = "Category Name";
                    dgvCategories.Columns["Category"].FillWeight = 160;
                }
                if (dgvCategories.Columns.Contains("ProductCount"))
                {
                    dgvCategories.Columns["ProductCount"].HeaderText = "Product Count";
                    dgvCategories.Columns["ProductCount"].FillWeight = 90;
                }

                SyncSelectedCategoryToInput();
            }
            catch (Exception ex)
            {
                ShowError("Failed to load categories: " + ex.Message);
            }
        }

        private void DgvCategories_SelectionChanged(object sender, EventArgs e)
        {
            SyncSelectedCategoryToInput();
        }

        private void SyncSelectedCategoryToInput()
        {
            if (dgvCategories.CurrentRow == null || dgvCategories.CurrentRow.Index < 0)
            {
                txtCurrentCategory.Clear();
                return;
            }

            object catVal = dgvCategories.CurrentRow.Cells["Category"].Value;
            if (catVal != null && catVal != DBNull.Value)
            {
                txtCurrentCategory.Text = catVal.ToString();
            }
            else
            {
                txtCurrentCategory.Text = "";
            }
        }

        private void BtnRenameCategory_Click(object sender, EventArgs e)
        {
            try
            {
                ClearError();

                string oldName = txtCurrentCategory.Text.Trim();
                string newName = txtNewCategory.Text.Trim();

                if (string.IsNullOrEmpty(oldName))
                {
                    ShowError("Please select an existing category from the table first.");
                    return;
                }

                if (string.IsNullOrEmpty(newName))
                {
                    ShowError("Please enter a new category name.");
                    return;
                }

                if (newName.Length > 50)
                {
                    ShowError("Category name cannot exceed 50 characters.");
                    return;
                }

                if (oldName == newName)
                {
                    ShowError("New category name is identical to the current name.");
                    return;
                }

                DialogResult confirm = MessageBox.Show(
                    "Rename category '" + oldName + "' to '" + newName + "' across all matching products?",
                    "Confirm Rename Category",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm != DialogResult.Yes)
                {
                    return;
                }

                int affected = DbHelper.ExecuteNonQuery(
                    "UPDATE Products SET Category = @NewName WHERE Category = @OldName;",
                    new SqlParameter[]
                    {
                        new SqlParameter("@NewName", newName),
                        new SqlParameter("@OldName", oldName)
                    });

                if (affected >= 0)
                {
                    txtNewCategory.Clear();
                    LoadCategories();
                    MessageBox.Show("Category '" + oldName + "' renamed to '" + newName + "' (" + affected + " product(s) updated).", "Category Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                ShowError("Rename failed: " + ex.Message);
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
