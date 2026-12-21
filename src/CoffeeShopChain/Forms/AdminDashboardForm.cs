using System;
using System.Drawing;
using System.Windows.Forms;
using CoffeeShopChain.Data;
using CoffeeShopChain.UI;

namespace CoffeeShopChain.Forms
{
    public class AdminDashboardForm : Form
    {
        private readonly LoginForm loginForm;
        private bool isLoggingOut = false;

        private Label lblHeaderTitle;
        private Label lblHeaderSubtitle;
        private Label lblMenuHeading;

        public AdminDashboardForm(LoginForm parentLoginForm)
        {
            loginForm = parentLoginForm;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            ThemeHelper.ApplyFormTheme(this, "Coffee Shop Chain - Branch Admin Dashboard", 860, 540);

            Panel headerPanel = new Panel();
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Height = 88;
            headerPanel.BackColor = ThemeHelper.DarkEspresso;
            headerPanel.Padding = new Padding(24, 14, 24, 14);

            lblHeaderTitle = new Label();
            lblHeaderTitle.Font = ThemeHelper.TitleFont;
            lblHeaderTitle.ForeColor = Color.White;
            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Location = new Point(24, 14);
            headerPanel.Controls.Add(lblHeaderTitle);

            lblHeaderSubtitle = new Label();
            lblHeaderSubtitle.Font = ThemeHelper.SubtitleFont;
            lblHeaderSubtitle.ForeColor = ThemeHelper.WarmCream;
            lblHeaderSubtitle.AutoSize = true;
            lblHeaderSubtitle.Location = new Point(26, 48);
            headerPanel.Controls.Add(lblHeaderSubtitle);

            Button btnHeaderLogout = new Button();
            btnHeaderLogout.Text = "Logout";
            btnHeaderLogout.Size = new Size(115, 38);
            btnHeaderLogout.Location = new Point(715, 25);
            ThemeHelper.StyleAccentButton(btnHeaderLogout);
            btnHeaderLogout.Click += BtnLogout_Click;
            headerPanel.Controls.Add(btnHeaderLogout);

            Controls.Add(headerPanel);

            Panel cardPanel = new Panel();
            cardPanel.Location = new Point(35, 118);
            cardPanel.Size = new Size(790, 385);
            cardPanel.BackColor = ThemeHelper.CardBackground;
            cardPanel.BorderStyle = BorderStyle.FixedSingle;

            lblMenuHeading = new Label();
            lblMenuHeading.Font = ThemeHelper.SectionFont;
            lblMenuHeading.ForeColor = ThemeHelper.DarkEspresso;
            lblMenuHeading.AutoSize = true;
            lblMenuHeading.Location = new Point(28, 22);
            cardPanel.Controls.Add(lblMenuHeading);

            Label lblMenuSub = new Label();
            lblMenuSub.Text = "Manage your branch menu, stock alerts, earnings, discount offers, and customer reviews:";
            lblMenuSub.Font = ThemeHelper.SubtitleFont;
            lblMenuSub.ForeColor = ThemeHelper.TextMuted;
            lblMenuSub.AutoSize = true;
            lblMenuSub.Location = new Point(28, 52);
            cardPanel.Controls.Add(lblMenuSub);

            AddModuleButton(cardPanel, "Manage Menu Items (CRUD)", 28, 100, BtnManageProducts_Click);
            AddModuleButton(cardPanel, "Stock & Low-Stock Alert", 279, 100, BtnInventory_Click);
            AddModuleButton(cardPanel, "Branch Earnings Report", 530, 100, BtnEarnings_Click);

            AddModuleButton(cardPanel, "Discount Offers", 28, 185, BtnOffers_Click);
            AddModuleButton(cardPanel, "Branch Reviews", 279, 185, BtnReviews_Click);
            AddModuleButton(cardPanel, "Profile / Password", 530, 185, BtnProfile_Click);

            Button btnCardLogout = new Button();
            btnCardLogout.Text = "Logout";
            btnCardLogout.Location = new Point(28, 275);
            btnCardLogout.Size = new Size(232, 54);
            ThemeHelper.StyleAccentButton(btnCardLogout);
            btnCardLogout.Click += BtnLogout_Click;
            cardPanel.Controls.Add(btnCardLogout);

            Controls.Add(cardPanel);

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
