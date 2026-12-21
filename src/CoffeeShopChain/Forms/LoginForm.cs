using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using CoffeeShopChain.Data;
using CoffeeShopChain.Models;
using CoffeeShopChain.UI;
using Microsoft.Data.SqlClient;

namespace CoffeeShopChain.Forms
{
    public class LoginForm : Form
    {
        private TextBox txtEmail;
        private TextBox txtPassword;
        private Label lblError;

        public LoginForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            ThemeHelper.ApplyFormTheme(this, "Coffee Shop Chain Management System - Login", 500, 470);

            Panel headerPanel = ThemeHelper.CreateHeaderPanel("Bean & Brew Coffee Chain", "Sign in to access your dashboard", 85);
            Controls.Add(headerPanel);

            Panel cardPanel = new Panel();
            cardPanel.Location = new Point(45, 110);
            cardPanel.Size = new Size(410, 325);
            cardPanel.BackColor = ThemeHelper.CardBackground;
            cardPanel.BorderStyle = BorderStyle.FixedSingle;

            Label lblSection = new Label();
            lblSection.Text = "Account Login";
            lblSection.Font = ThemeHelper.SectionFont;
            lblSection.ForeColor = ThemeHelper.DarkEspresso;
            lblSection.AutoSize = true;
            lblSection.Location = new Point(28, 20);
            cardPanel.Controls.Add(lblSection);

            Label lblEmail = new Label();
            lblEmail.Text = "Email Address";
            lblEmail.Font = ThemeHelper.LabelFont;
            lblEmail.ForeColor = ThemeHelper.TextDark;
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(28, 60);
            cardPanel.Controls.Add(lblEmail);

            txtEmail = new TextBox();
            txtEmail.Location = new Point(28, 84);
            txtEmail.Size = new Size(352, 28);
            txtEmail.Font = ThemeHelper.InputFont;
            txtEmail.PlaceholderText = "e.g. superadmin@coffee.com";
            cardPanel.Controls.Add(txtEmail);

            Label lblPassword = new Label();
            lblPassword.Text = "Password";
            lblPassword.Font = ThemeHelper.LabelFont;
            lblPassword.ForeColor = ThemeHelper.TextDark;
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(28, 124);
            cardPanel.Controls.Add(lblPassword);

            txtPassword = new TextBox();
            txtPassword.Location = new Point(28, 148);
            txtPassword.Size = new Size(352, 28);
            txtPassword.Font = ThemeHelper.InputFont;
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.PlaceholderText = "Enter your password";
            cardPanel.Controls.Add(txtPassword);

            lblError = ThemeHelper.CreateErrorLabel(28, 184, 352);
            cardPanel.Controls.Add(lblError);

            Button btnLogin = new Button();
            btnLogin.Text = "Login";
            btnLogin.Location = new Point(28, 228);
            btnLogin.Size = new Size(352, 38);
            ThemeHelper.StylePrimaryButton(btnLogin);
            btnLogin.Click += BtnLogin_Click;
            cardPanel.Controls.Add(btnLogin);

            Button btnSignUp = new Button();
            btnSignUp.Text = "Create New Account (Sign Up)";
            btnSignUp.Location = new Point(28, 274);
            btnSignUp.Size = new Size(352, 34);
            ThemeHelper.StyleAccentButton(btnSignUp);
            btnSignUp.Click += BtnSignUp_Click;
            cardPanel.Controls.Add(btnSignUp);

            Controls.Add(cardPanel);
            AcceptButton = btnLogin;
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

        public void ResetForm()
        {
            txtPassword.Clear();
            ClearError();
            txtEmail.Focus();
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            ClearError();

            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ShowError("Please enter both your email address and password.");
                return;
            }

            string query = "SELECT u.UserId, u.FullName, u.Email, u.Password, u.Phone, u.Address, u.UserType, u.Status, " +
                           "s.ShopId, s.ShopName, s.Status AS ShopStatus " +
                           "FROM Users u " +
                           "LEFT JOIN Shops s ON u.UserId = s.OwnerId " +
                           "WHERE u.Email = @Email AND u.Password = @Password;";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Email", email),
                new SqlParameter("@Password", password)
            };

            DataTable dt = DbHelper.ExecuteQuery(query, parameters);
            if (dt == null)
            {
                return;
            }

            if (dt.Rows.Count == 0)
            {
                ShowError("Invalid email or password. Please try again.");
                return;
            }

            DataRow row = dt.Rows[0];
            int userId = Convert.ToInt32(row["UserId"]);
            string fullName = row["FullName"].ToString();
            string userEmail = row["Email"].ToString();

            string phone = "";
            if (row["Phone"] != DBNull.Value)
            {
                phone = row["Phone"].ToString();
            }

            string address = "";
            if (row["Address"] != DBNull.Value)
            {
                address = row["Address"].ToString();
            }

            string userType = row["UserType"].ToString();
            string userStatus = row["Status"].ToString();

            string shopStatus = "";
            if (row["ShopStatus"] != DBNull.Value)
            {
                shopStatus = row["ShopStatus"].ToString();
            }

            // Check account status
            if (userStatus == "Pending" || (userType == "Admin" && shopStatus == "Pending"))
            {
                ShowError("Your Shop Owner account is Pending approval by the Super Admin.");
                return;
            }

            if (userStatus == "Suspended" || (userType == "Admin" && shopStatus == "Suspended"))
            {
                ShowError("Your account or shop branch is Suspended. Please contact Super Admin.");
                return;
            }

            Session.Clear();
            Form nextDashboard = null;

            if (userType == "SuperAdmin")
            {
                Session.CurrentUser = new SuperAdmin(userId, fullName, userEmail, password, phone, address, userStatus);
                nextDashboard = new SuperAdminDashboardForm(this);
            }
            else if (userType == "Admin")
            {
                int shopId = 0;
                if (row["ShopId"] != DBNull.Value)
                {
                    shopId = Convert.ToInt32(row["ShopId"]);
                }

                string shopName = "Unassigned Branch";
                if (row["ShopName"] != DBNull.Value)
                {
                    shopName = row["ShopName"].ToString();
                }

                Session.CurrentUser = new ShopOwner(userId, fullName, userEmail, password, phone, address, userStatus, shopId, shopName);
                if (shopId > 0)
                {
                    Session.CurrentShopId = shopId;
                }
                else
                {
                    Session.CurrentShopId = null;
                }
                Session.CurrentShopName = shopName;
                nextDashboard = new AdminDashboardForm(this);
            }
            else if (userType == "Customer")
            {
                Session.CurrentUser = new Customer(userId, fullName, userEmail, password, phone, address, userStatus);
                nextDashboard = new CustomerDashboardForm(this);
            }
            else
            {
                ShowError("Unrecognized user role: " + userType);
                return;
            }

            Hide();
            nextDashboard.Show();
        }

        private void BtnSignUp_Click(object sender, EventArgs e)
        {
            ClearError();
            SignUpForm signUpForm = new SignUpForm(this);
            Hide();
            signUpForm.Show();
        }
    }
}
