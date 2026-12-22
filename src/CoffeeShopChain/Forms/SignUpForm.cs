using System;
using System.Drawing;
using System.Windows.Forms;
using CoffeeShopChain.Data;
using Microsoft.Data.SqlClient;

namespace CoffeeShopChain.Forms
{
    public partial class SignUpForm : Form
    {
        private LoginForm loginForm;
        private bool returningToLogin = false;

        public SignUpForm()
        {
            InitializeComponent();
        }

        public SignUpForm(LoginForm parentLoginForm) : this()
        {
            loginForm = parentLoginForm;
        }

        private void SignUpForm_Load(object sender, EventArgs e)
        {
            if (this.DesignMode)
            {
                return;
            }

            if (cmbRole.Items.Count > 0 && cmbRole.SelectedIndex < 0)
            {
                cmbRole.SelectedIndex = 0;
            }
        }

        private void CmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.DesignMode)
            {
                return;
            }

            ClearError();
            bool isShopOwner = false;
            if (cmbRole.SelectedItem != null && cmbRole.SelectedItem.ToString() == "Shop Owner")
            {
                isShopOwner = true;
            }

            pnlShopDetails.Visible = isShopOwner;

            if (isShopOwner)
            {
                ClientSize = new Size(980, 640);
                lblError.Width = 920;
            }
            else
            {
                ClientSize = new Size(540, 640);
                lblError.Width = 480;
            }

            if (Visible)
            {
                CenterToScreen();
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

        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email) || email.Contains(" "))
            {
                return false;
            }

            int atIndex = email.IndexOf('@');
            int lastDotIndex = email.LastIndexOf('.');
            if (atIndex > 0 && lastDotIndex > atIndex + 1 && lastDotIndex < email.Length - 1)
            {
                return true;
            }
            return false;
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            ClearError();

            string selectedRole = "Customer";
            if (cmbRole.SelectedItem != null)
            {
                selectedRole = cmbRole.SelectedItem.ToString();
            }
            bool isShopOwner = selectedRole == "Shop Owner";

            string fullName = txtFullName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;
            string phone = txtPhone.Text.Trim();
            string address = txtAddress.Text.Trim();

            string shopName = txtShopName.Text.Trim();
            string location = txtLocation.Text.Trim();
            string shopAddress = txtShopAddress.Text.Trim();
            string shopPhone = txtShopPhone.Text.Trim();

            if (string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password) ||
                string.IsNullOrEmpty(confirmPassword) || string.IsNullOrEmpty(phone) || string.IsNullOrEmpty(address))
            {
                ShowError("Please fill in all personal and login fields.");
                return;
            }

            if (isShopOwner)
            {
                if (string.IsNullOrEmpty(shopName) || string.IsNullOrEmpty(location) ||
                    string.IsNullOrEmpty(shopAddress) || string.IsNullOrEmpty(shopPhone))
                {
                    ShowError("Please fill in all coffee shop branch details.");
                    return;
                }
            }

            if (!IsValidEmail(email))
            {
                ShowError("Please enter a valid email address (e.g. user@coffee.com).");
                return;
            }

            if (password.Length < 6)
            {
                ShowError("Password must be at least 6 characters long.");
                return;
            }

            if (password != confirmPassword)
            {
                ShowError("Password and Confirm Password do not match.");
                return;
            }

            object existingEmailObj = DbHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Users WHERE Email = @Email;",
                new SqlParameter[] { new SqlParameter("@Email", email) });

            if (existingEmailObj == null)
            {
                return;
            }

            if (Convert.ToInt32(existingEmailObj) > 0)
            {
                ShowError("This email address is already registered. Please use another email.");
                return;
            }

            if (isShopOwner)
            {
                object existingShopObj = DbHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM Shops WHERE ShopName = @ShopName;",
                    new SqlParameter[] { new SqlParameter("@ShopName", shopName) });

                if (existingShopObj == null)
                {
                    return;
                }

                if (Convert.ToInt32(existingShopObj) > 0)
                {
                    ShowError("This Shop / Branch Name already exists. Please choose a unique branch name.");
                    return;
                }
            }

            // Set initial role and status
            string dbUserType = "Customer";
            string initialStatus = "Active";
            if (isShopOwner)
            {
                dbUserType = "Admin";
                initialStatus = "Pending";
            }

            string insertUserQuery = "INSERT INTO Users (FullName, Email, Password, Phone, Address, UserType, Status) " +
                                     "VALUES (@FullName, @Email, @Password, @Phone, @Address, @UserType, @Status);";

            SqlParameter[] userParams = new SqlParameter[]
            {
                new SqlParameter("@FullName", fullName),
                new SqlParameter("@Email", email),
                new SqlParameter("@Password", password),
                new SqlParameter("@Phone", phone),
                new SqlParameter("@Address", address),
                new SqlParameter("@UserType", dbUserType),
                new SqlParameter("@Status", initialStatus)
            };

            int userRows = DbHelper.ExecuteNonQuery(insertUserQuery, userParams);
            if (userRows <= 0)
            {
                return;
            }

            if (isShopOwner)
            {
                object newUserIdObj = DbHelper.ExecuteScalar(
                    "SELECT UserId FROM Users WHERE Email = @Email;",
                    new SqlParameter[] { new SqlParameter("@Email", email) });

                if (newUserIdObj == null)
                {
                    return;
                }

                int newOwnerId = Convert.ToInt32(newUserIdObj);

                string insertShopQuery = "INSERT INTO Shops (OwnerId, ShopName, Location, Address, Phone, Status) " +
                                         "VALUES (@OwnerId, @ShopName, @Location, @Address, @Phone, 'Pending');";

                SqlParameter[] shopParams = new SqlParameter[]
                {
                    new SqlParameter("@OwnerId", newOwnerId),
                    new SqlParameter("@ShopName", shopName),
                    new SqlParameter("@Location", location),
                    new SqlParameter("@Address", shopAddress),
                    new SqlParameter("@Phone", shopPhone)
                };

                int shopRows = DbHelper.ExecuteNonQuery(insertShopQuery, shopParams);
                if (shopRows <= 0)
                {
                    return;
                }

                MessageBox.Show("Shop Owner registration submitted! Your account is Pending Super Admin approval.", "Registration Pending", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Customer registration successful! You can now log in.", "Registration Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            NavigateBackToLogin();
        }

        private void BtnBackToLogin_Click(object sender, EventArgs e)
        {
            NavigateBackToLogin();
        }

        private void NavigateBackToLogin()
        {
            returningToLogin = true;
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
            if (!returningToLogin && loginForm != null)
            {
                loginForm.ResetForm();
                loginForm.Show();
            }
        }
    }
}
