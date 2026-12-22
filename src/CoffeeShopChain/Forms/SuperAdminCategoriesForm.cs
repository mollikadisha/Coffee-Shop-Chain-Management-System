using System;
using System.Data;
using System.Windows.Forms;
using CoffeeShopChain.Data;
using CoffeeShopChain.UI;
using Microsoft.Data.SqlClient;

namespace CoffeeShopChain.Forms
{
    public partial class SuperAdminCategoriesForm : Form
    {
        private readonly SuperAdminDashboardForm dashboardForm;
        private bool returningToDashboard = false;

        public SuperAdminCategoriesForm() : this(null)
        {
        }

        public SuperAdminCategoriesForm(SuperAdminDashboardForm parentDashboard)
        {
            dashboardForm = parentDashboard;
            InitializeComponent();
        }

        private void SuperAdminCategoriesForm_Load(object sender, EventArgs e)
        {
            if (DesignMode)
            {
                return;
            }

            ThemeHelper.StyleDataGridView(dgvCategories);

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
            if (DesignMode)
            {
                return;
            }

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
            if (DesignMode)
            {
                return;
            }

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