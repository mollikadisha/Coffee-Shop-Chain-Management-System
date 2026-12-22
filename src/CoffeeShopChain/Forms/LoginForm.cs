using System;
using System.Data;
using System.Windows.Forms;
using CoffeeShopChain.Data;
using CoffeeShopChain.Models;
using Microsoft.Data.SqlClient;

namespace CoffeeShopChain.Forms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            if (this.DesignMode)
            {
                return;
            }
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
