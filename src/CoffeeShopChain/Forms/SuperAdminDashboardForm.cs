using System;
using System.Drawing;
using System.Windows.Forms;
using CoffeeShopChain.Data;
using CoffeeShopChain.UI;

namespace CoffeeShopChain.Forms
{
    public class SuperAdminDashboardForm : Form
    {
        private readonly LoginForm loginForm;
        private bool isLoggingOut = false;

        public SuperAdminDashboardForm(LoginForm parentLoginForm)
        {
            loginForm = parentLoginForm;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            ThemeHelper.ApplyFormTheme(this, "Coffee Shop Chain - Super Admin Dashboard", 860, 540);

            string adminName = "Super Admin";
            string headerTitle = "Super Admin Dashboard";
            if (Session.CurrentUser != null)
            {
                adminName = Session.CurrentUser.FullName;
                headerTitle = Session.CurrentUser.GetDashboardTitle();
            }

            Panel headerPanel = ThemeHelper.CreateHeaderPanel(
                headerTitle,
                "Logged in as: " + adminName + " | Role: Platform Super Admin",
                88);

            Button btnLogout = new Button();
            btnLogout.Text = "Logout";
            btnLogout.Size = new Size(115, 38);
            btnLogout.Location = new Point(715, 25);
            ThemeHelper.StyleAccentButton(btnLogout);
            btnLogout.Click += BtnLogout_Click;
            headerPanel.Controls.Add(btnLogout);

            Controls.Add(headerPanel);

            Panel cardPanel = new Panel();
            cardPanel.Location = new Point(35, 118);
            cardPanel.Size = new Size(790, 385);
            cardPanel.BackColor = ThemeHelper.CardBackground;
            cardPanel.BorderStyle = BorderStyle.FixedSingle;

            Label lblMenuHeading = new Label();
            lblMenuHeading.Text = "Super Admin Governance & Analytics Modules";
            lblMenuHeading.Font = ThemeHelper.SectionFont;
            lblMenuHeading.ForeColor = ThemeHelper.DarkEspresso;
            lblMenuHeading.AutoSize = true;
            lblMenuHeading.Location = new Point(28, 22);
            cardPanel.Controls.Add(lblMenuHeading);

            Label lblMenuSub = new Label();
            lblMenuSub.Text = "Select a module below to manage branches, users, sales & commission, ratings, reviews, and categories:";
            lblMenuSub.Font = ThemeHelper.SubtitleFont;
            lblMenuSub.ForeColor = ThemeHelper.TextMuted;
            lblMenuSub.AutoSize = true;
            lblMenuSub.Location = new Point(28, 52);
            cardPanel.Controls.Add(lblMenuSub);

            AddModuleButton(cardPanel, "Manage Shops", 28, 100, BtnManageShops_Click);
            AddModuleButton(cardPanel, "View Users", 279, 100, BtnViewUsers_Click);
            AddModuleButton(cardPanel, "Platform Sales & Commission", 530, 100, BtnSales_Click);

            AddModuleButton(cardPanel, "Low-Rated Shops", 28, 185, BtnLowRated_Click);
            AddModuleButton(cardPanel, "Moderate Reviews", 279, 185, BtnReviews_Click);
            AddModuleButton(cardPanel, "Manage Categories", 530, 185, BtnCategories_Click);

            Button btnCardLogout = new Button();
            btnCardLogout.Text = "Logout";
            btnCardLogout.Location = new Point(28, 275);
            btnCardLogout.Size = new Size(232, 54);
            ThemeHelper.StyleAccentButton(btnCardLogout);
            btnCardLogout.Click += BtnLogout_Click;
            cardPanel.Controls.Add(btnCardLogout);

            Controls.Add(cardPanel);
        }

        private void AddModuleButton(Control parent, string title, int x, int y, EventHandler clickHandler)
        {
            Button button = new Button();
            button.Text = title;
            button.Location = new Point(x, y);
            button.Size = new Size(232, 62);
            ThemeHelper.StylePrimaryButton(button);
            button.Click += clickHandler;
            parent.Controls.Add(button);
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
