using System;
using System.Windows.Forms;
using CoffeeShopChain.Data;

namespace CoffeeShopChain.Forms
{
    public partial class CustomerDashboardForm : Form
    {
        private LoginForm loginForm;
        private bool isLoggingOut = false;

        public CustomerDashboardForm()
        {
            InitializeComponent();
        }

        public CustomerDashboardForm(LoginForm parentLoginForm) : this()
        {
            loginForm = parentLoginForm;
        }

        private void CustomerDashboardForm_Load(object sender, EventArgs e)
        {
            if (this.DesignMode)
            {
                return;
            }

            RefreshHeader();
        }

        public void RefreshHeader()
        {
            string customerName = "Customer";
            if (Session.CurrentUser != null)
            {
                customerName = Session.CurrentUser.FullName;
                lblHeaderTitle.Text = Session.CurrentUser.GetDashboardTitle();
            }
            else
            {
                lblHeaderTitle.Text = "Customer Dashboard - Welcome, " + customerName;
            }

            lblHeaderSubtitle.Text = "Customer: " + customerName + " | Explore fresh coffee & active offers across our branches";
        }

        private void BtnBrowse_Click(object sender, EventArgs e)
        {
            OpenChildForm(new CustomerBrowseForm(this));
        }

        private void BtnCart_Click(object sender, EventArgs e)
        {
            OpenChildForm(new CustomerCartForm(this));
        }

        private void BtnOrderHistory_Click(object sender, EventArgs e)
        {
            OpenChildForm(new CustomerOrderHistoryForm(this));
        }

        private void BtnProfile_Click(object sender, EventArgs e)
        {
            OpenChildForm(new CustomerProfileForm(this));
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
