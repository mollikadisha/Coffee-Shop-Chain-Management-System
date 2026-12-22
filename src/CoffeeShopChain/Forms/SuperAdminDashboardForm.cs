using System;
using System.Windows.Forms;
using CoffeeShopChain.Data;

namespace CoffeeShopChain.Forms
{
    public partial class SuperAdminDashboardForm : Form
    {
        private LoginForm loginForm;
        private bool isLoggingOut = false;

        public SuperAdminDashboardForm()
        {
            InitializeComponent();
        }

        public SuperAdminDashboardForm(LoginForm parentLoginForm) : this()
        {
            loginForm = parentLoginForm;
        }

        private void SuperAdminDashboardForm_Load(object sender, EventArgs e)
        {
            if (this.DesignMode)
            {
                return;
            }

            RefreshHeader();
        }

        public void RefreshHeader()
        {
            string adminName = "Super Admin";
            string headerTitle = "Super Admin Dashboard";
            if (Session.CurrentUser != null)
            {
                adminName = Session.CurrentUser.FullName;
                headerTitle = Session.CurrentUser.GetDashboardTitle();
            }

            lblHeaderTitle.Text = headerTitle;
            lblHeaderSubtitle.Text = "Logged in as: " + adminName + " | Role: Platform Super Admin";
        }

        private void BtnManageShops_Click(object sender, EventArgs e)
        {
            OpenChildForm(new SuperAdminShopsForm(this));
        }

        private void BtnViewUsers_Click(object sender, EventArgs e)
        {
            OpenChildForm(new SuperAdminUsersForm(this));
        }

        private void BtnSales_Click(object sender, EventArgs e)
        {
            OpenChildForm(new SuperAdminSalesForm(this));
        }

        private void BtnLowRated_Click(object sender, EventArgs e)
        {
            OpenChildForm(new SuperAdminLowRatedForm(this));
        }

        private void BtnReviews_Click(object sender, EventArgs e)
        {
            OpenChildForm(new SuperAdminReviewsForm(this));
        }

        private void BtnCategories_Click(object sender, EventArgs e)
        {
            OpenChildForm(new SuperAdminCategoriesForm(this));
        }

        private void OpenChildForm(Form childForm)
        {
            try
            {
                Hide();
                childForm.Show();
            }
            catch (Exception ex)
            {
                Show();
                MessageBox.Show("Could not open module: " + ex.Message, "Navigation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            isLoggingOut = true;
            Session.Clear();

            if (loginForm != null)
            {
                loginForm.ResetForm();
                loginForm.Show();
            }

            Close();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            if (!isLoggingOut)
            {
                Application.Exit();
            }
        }
    }
}
