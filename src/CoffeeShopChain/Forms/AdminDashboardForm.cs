using System;
using System.Windows.Forms;
using CoffeeShopChain.Data;

namespace CoffeeShopChain.Forms
{
    public partial class AdminDashboardForm : Form
    {
        private LoginForm loginForm;
        private bool isLoggingOut = false;

        public AdminDashboardForm()
        {
            InitializeComponent();
        }

        public AdminDashboardForm(LoginForm parentLoginForm) : this()
        {
            loginForm = parentLoginForm;
        }

        private void AdminDashboardForm_Load(object sender, EventArgs e)
        {
            if (this.DesignMode)
            {
                return;
            }

            RefreshHeader();
        }

        public void RefreshHeader()
        {
            string branchName = "Assigned Branch";
            if (!string.IsNullOrWhiteSpace(Session.CurrentShopName))
            {
                branchName = Session.CurrentShopName;
            }

            string ownerName = "Branch Admin";
            if (Session.CurrentUser != null)
            {
                ownerName = Session.CurrentUser.FullName;
            }

            string shopIdDisplay = "N/A";
            if (Session.CurrentShopId.HasValue)
            {
                shopIdDisplay = Session.CurrentShopId.Value.ToString();
            }

            lblHeaderTitle.Text = "Branch Dashboard - " + branchName;
            lblHeaderSubtitle.Text = "Shop ID: " + shopIdDisplay + " | Manager: " + ownerName;
            lblMenuHeading.Text = branchName + " - Management Modules";
        }

        private void BtnManageProducts_Click(object sender, EventArgs e)
        {
            OpenChildForm(new AdminProductForm(this));
        }

        private void BtnInventory_Click(object sender, EventArgs e)
        {
            OpenChildForm(new AdminInventoryForm(this));
        }

        private void BtnEarnings_Click(object sender, EventArgs e)
        {
            OpenChildForm(new AdminEarningsForm(this));
        }

        private void BtnOffers_Click(object sender, EventArgs e)
        {
            OpenChildForm(new AdminOffersForm(this));
        }

        private void BtnReviews_Click(object sender, EventArgs e)
        {
            OpenChildForm(new AdminReviewsForm(this));
        }

        private void BtnProfile_Click(object sender, EventArgs e)
        {
            OpenChildForm(new AdminProfileForm(this));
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
