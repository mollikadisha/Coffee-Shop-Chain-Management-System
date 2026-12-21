using System;
using System.Drawing;
using System.Windows.Forms;
using CoffeeShopChain.Data;
using CoffeeShopChain.UI;
using Microsoft.Data.SqlClient;

namespace CoffeeShopChain.Forms
{
    public class SignUpForm : Form
    {
        private readonly LoginForm loginForm;
        private bool returningToLogin = false;

        private ComboBox cmbRole;
        private TextBox txtFullName;
        private TextBox txtEmail;
        private TextBox txtPassword;
        private TextBox txtConfirmPassword;
        private TextBox txtPhone;
        private TextBox txtAddress;

        private Panel pnlShopDetails;
        private TextBox txtShopName;
        private TextBox txtLocation;
        private TextBox txtShopAddress;
        private TextBox txtShopPhone;

        private Label lblError;

        public SignUpForm(LoginForm parentLoginForm)
        {
            loginForm = parentLoginForm;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            ThemeHelper.ApplyFormTheme(this, "Coffee Shop Chain Management System - Sign Up", 540, 640);

            Panel headerPanel = ThemeHelper.CreateHeaderPanel("Create an Account", "Register as a Customer or apply as a Branch Shop Owner", 82);
            Controls.Add(headerPanel);

            Panel accountCard = new Panel();
            accountCard.Location = new Point(30, 100);
            accountCard.Size = new Size(480, 415);
            accountCard.BackColor = ThemeHelper.CardBackground;
            accountCard.BorderStyle = BorderStyle.FixedSingle;

            Label lblAccountHeader = new Label();
            lblAccountHeader.Text = "Personal & Login Details";
            lblAccountHeader.Font = ThemeHelper.SectionFont;
            lblAccountHeader.ForeColor = ThemeHelper.DarkEspresso;
            lblAccountHeader.AutoSize = true;
            lblAccountHeader.Location = new Point(22, 14);
            accountCard.Controls.Add(lblAccountHeader);

            AddLabel(accountCard, "Register As (Role)", 22, 48);
            cmbRole = new ComboBox();
            cmbRole.Location = new Point(22, 70);
            cmbRole.Size = new Size(434, 28);
            cmbRole.Font = ThemeHelper.InputFont;
            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.Items.Add("Customer");
            cmbRole.Items.Add("Shop Owner");
            cmbRole.SelectedIndex = 0;
            cmbRole.SelectedIndexChanged += CmbRole_SelectedIndexChanged;
            accountCard.Controls.Add(cmbRole);

            AddLabel(accountCard, "Full Name", 22, 106);
            txtFullName = AddTextBox(accountCard, 22, 128, 434);

            AddLabel(accountCard, "Email Address", 22, 162);
            txtEmail = AddTextBox(accountCard, 22, 184, 434);

            AddLabel(accountCard, "Password (min 6 chars)", 22, 218);
            txtPassword = AddTextBox(accountCard, 22, 240, 204);
            txtPassword.UseSystemPasswordChar = true;

            AddLabel(accountCard, "Confirm Password", 252, 218);
            txtConfirmPassword = AddTextBox(accountCard, 252, 240, 204);
            txtConfirmPassword.UseSystemPasswordChar = true;

            AddLabel(accountCard, "Phone Number", 22, 276);
            txtPhone = AddTextBox(accountCard, 22, 298, 434);

            AddLabel(accountCard, "Address", 22, 334);
            txtAddress = AddTextBox(accountCard, 22, 356, 434);

            Controls.Add(accountCard);

            // Shop owner details panel
            pnlShopDetails = new Panel();
            pnlShopDetails.Location = new Point(530, 100);
            pnlShopDetails.Size = new Size(420, 415);
            pnlShopDetails.BackColor = ThemeHelper.CardBackground;
            pnlShopDetails.BorderStyle = BorderStyle.FixedSingle;
            pnlShopDetails.Visible = false;

            Label lblShopHeader = new Label();
            lblShopHeader.Text = "Coffee Shop Branch Details";
            lblShopHeader.Font = ThemeHelper.SectionFont;
            lblShopHeader.ForeColor = ThemeHelper.DarkEspresso;
            lblShopHeader.AutoSize = true;
            lblShopHeader.Location = new Point(22, 14);
            pnlShopDetails.Controls.Add(lblShopHeader);

            AddLabel(pnlShopDetails, "Shop / Branch Name", 22, 48);
            txtShopName = AddTextBox(pnlShopDetails, 22, 70, 374);
            txtShopName.PlaceholderText = "e.g. Bean & Brew - Mirpur Branch";

            AddLabel(pnlShopDetails, "Branch Location (Area/City)", 22, 106);
            txtLocation = AddTextBox(pnlShopDetails, 22, 128, 374);
            txtLocation.PlaceholderText = "e.g. Mirpur, Dhaka";

            AddLabel(pnlShopDetails, "Full Shop Address", 22, 162);
            txtShopAddress = AddTextBox(pnlShopDetails, 22, 184, 374);

            AddLabel(pnlShopDetails, "Shop Contact Phone", 22, 218);
            txtShopPhone = AddTextBox(pnlShopDetails, 22, 240, 374);

            Label lblPendingNotice = new Label();
            lblPendingNotice.Text = "Note: Shop Owner registrations are created with 'Pending' status. You will be able to log in once the Super Admin approves your branch.";
            lblPendingNotice.Font = ThemeHelper.SubtitleFont;
            lblPendingNotice.ForeColor = ThemeHelper.TextMuted;
            lblPendingNotice.Location = new Point(22, 295);
            lblPendingNotice.Size = new Size(374, 80);
            pnlShopDetails.Controls.Add(lblPendingNotice);

            Controls.Add(pnlShopDetails);

            lblError = ThemeHelper.CreateErrorLabel(30, 524, 480);
            Controls.Add(lblError);

            Button btnRegister = new Button();
            btnRegister.Text = "Sign Up";
            btnRegister.Location = new Point(30, 572);
            btnRegister.Size = new Size(232, 40);
            ThemeHelper.StylePrimaryButton(btnRegister);
            btnRegister.Click += BtnRegister_Click;
            Controls.Add(btnRegister);

            Button btnBackToLogin = new Button();
            btnBackToLogin.Text = "Back to Login";
            btnBackToLogin.Location = new Point(278, 572);
            btnBackToLogin.Size = new Size(232, 40);
            ThemeHelper.StyleSecondaryButton(btnBackToLogin);
            btnBackToLogin.Click += BtnBackToLogin_Click;
            Controls.Add(btnBackToLogin);
        }

        private void AddLabel(Control parent, string text, int x, int y)
        {
            Label label = new Label();
            label.Text = text;
            label.Font = ThemeHelper.LabelFont;
            label.ForeColor = ThemeHelper.TextDark;
            label.AutoSize = true;
            label.Location = new Point(x, y);
            parent.Controls.Add(label);
        }

        private TextBox AddTextBox(Control parent, int x, int y, int width)
        {
            TextBox textBox = new TextBox();
            textBox.Location = new Point(x, y);
            textBox.Size = new Size(width, 28);
            textBox.Font = ThemeHelper.InputFont;
            parent.Controls.Add(textBox);
            return textBox;
        }

        private void CmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {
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

            CenterToScreen();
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

            string selectedRole = cmbRole.SelectedItem.ToString();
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
