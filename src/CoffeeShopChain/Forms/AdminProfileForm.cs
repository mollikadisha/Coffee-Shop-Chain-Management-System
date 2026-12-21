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
    public class AdminProfileForm : Form
    {
        private readonly AdminDashboardForm dashboardForm;
        private bool returningToDashboard = false;

        private TextBox txtShopName;
        private TextBox txtLocation;
        private TextBox txtShopAddress;
        private TextBox txtShopPhone;
        private Label lblShopError;

        private TextBox txtEmailReadOnly;
        private TextBox txtOwnerFullName;
        private TextBox txtOwnerPhone;
        private TextBox txtOwnerAddress;
        private Label lblUserError;

        private TextBox txtCurrentPassword;
        private TextBox txtNewPassword;
        private TextBox txtConfirmPassword;
        private Label lblPasswordError;

        public AdminProfileForm(AdminDashboardForm parentDashboard)
        {
            dashboardForm = parentDashboard;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            string branchName = "Branch";
            if (!string.IsNullOrEmpty(Session.CurrentShopName))
            {
                branchName = Session.CurrentShopName;
            }

            ThemeHelper.ApplyFormTheme(this, "Branch Profile & Password - " + branchName, 1020, 620);

            Panel headerPanel = ThemeHelper.CreateHeaderPanel(
                "Branch Profile & Account Security",
                "Branch: " + branchName + " (Shop ID: " + Session.CurrentShopId + ") - Update branch details, owner info, or password",
                86);

            Button btnBack = new Button();
            btnBack.Text = "Back";
            btnBack.Size = new Size(115, 38);
            btnBack.Location = new Point(875, 24);
            ThemeHelper.StyleAccentButton(btnBack);
            btnBack.Click += BtnBack_Click;
            headerPanel.Controls.Add(btnBack);
            Controls.Add(headerPanel);

            Panel shopCard = new Panel();
            shopCard.Location = new Point(24, 106);
            shopCard.Size = new Size(315, 486);
            shopCard.BackColor = ThemeHelper.CardBackground;
            shopCard.BorderStyle = BorderStyle.FixedSingle;

            Label lblShopHeader = new Label();
            lblShopHeader.Text = "1. Shop Branch Profile";
            lblShopHeader.Font = ThemeHelper.SectionFont;
            lblShopHeader.ForeColor = ThemeHelper.DarkEspresso;
            lblShopHeader.AutoSize = true;
            lblShopHeader.Location = new Point(18, 16);
            shopCard.Controls.Add(lblShopHeader);

            AddLabel(shopCard, "Shop / Branch Name", 18, 56);
            txtShopName = AddTextBox(shopCard, 18, 78, 276);

            AddLabel(shopCard, "Location (Area/City)", 18, 118);
            txtLocation = AddTextBox(shopCard, 18, 140, 276);

            AddLabel(shopCard, "Branch Address", 18, 180);
            txtShopAddress = AddTextBox(shopCard, 18, 202, 276);

            AddLabel(shopCard, "Branch Phone", 18, 242);
            txtShopPhone = AddTextBox(shopCard, 18, 264, 276);

            lblShopError = ThemeHelper.CreateErrorLabel(18, 310, 276);
            shopCard.Controls.Add(lblShopError);

            Button btnSaveShop = new Button();
            btnSaveShop.Text = "Save Shop Profile";
            btnSaveShop.Location = new Point(18, 366);
            btnSaveShop.Size = new Size(276, 40);
            ThemeHelper.StylePrimaryButton(btnSaveShop);
            btnSaveShop.Click += BtnSaveShop_Click;
            shopCard.Controls.Add(btnSaveShop);

            Controls.Add(shopCard);

            Panel ownerCard = new Panel();
            ownerCard.Location = new Point(353, 106);
            ownerCard.Size = new Size(315, 486);
            ownerCard.BackColor = ThemeHelper.CardBackground;
            ownerCard.BorderStyle = BorderStyle.FixedSingle;

            Label lblOwnerHeader = new Label();
            lblOwnerHeader.Text = "2. Owner Personal Details";
            lblOwnerHeader.Font = ThemeHelper.SectionFont;
            lblOwnerHeader.ForeColor = ThemeHelper.DarkEspresso;
            lblOwnerHeader.AutoSize = true;
            lblOwnerHeader.Location = new Point(18, 16);
            ownerCard.Controls.Add(lblOwnerHeader);

            AddLabel(ownerCard, "Login Email (Read-Only)", 18, 56);
            txtEmailReadOnly = AddTextBox(ownerCard, 18, 78, 276);
            txtEmailReadOnly.ReadOnly = true;
            txtEmailReadOnly.BackColor = ThemeHelper.WarmCream;

            AddLabel(ownerCard, "Owner Full Name", 18, 118);
            txtOwnerFullName = AddTextBox(ownerCard, 18, 140, 276);

            AddLabel(ownerCard, "Personal Phone", 18, 180);
            txtOwnerPhone = AddTextBox(ownerCard, 18, 202, 276);

            AddLabel(ownerCard, "Personal Address", 18, 242);
            txtOwnerAddress = AddTextBox(ownerCard, 18, 264, 276);

            lblUserError = ThemeHelper.CreateErrorLabel(18, 310, 276);
            ownerCard.Controls.Add(lblUserError);

            Button btnSaveUser = new Button();
            btnSaveUser.Text = "Save Personal Profile";
            btnSaveUser.Location = new Point(18, 366);
            btnSaveUser.Size = new Size(276, 40);
            ThemeHelper.StylePrimaryButton(btnSaveUser);
            btnSaveUser.Click += BtnSaveUser_Click;
            ownerCard.Controls.Add(btnSaveUser);

            Controls.Add(ownerCard);

            Panel passwordCard = new Panel();
            passwordCard.Location = new Point(682, 106);
            passwordCard.Size = new Size(314, 486);
            passwordCard.BackColor = ThemeHelper.CardBackground;
            passwordCard.BorderStyle = BorderStyle.FixedSingle;

            Label lblPasswordHeader = new Label();
            lblPasswordHeader.Text = "3. Change Password";
            lblPasswordHeader.Font = ThemeHelper.SectionFont;
            lblPasswordHeader.ForeColor = ThemeHelper.DarkEspresso;
            lblPasswordHeader.AutoSize = true;
            lblPasswordHeader.Location = new Point(18, 16);
            passwordCard.Controls.Add(lblPasswordHeader);

            AddLabel(passwordCard, "Current Password", 18, 56);
            txtCurrentPassword = AddTextBox(passwordCard, 18, 78, 276);
            txtCurrentPassword.UseSystemPasswordChar = true;

            AddLabel(passwordCard, "New Password (min 6 chars)", 18, 118);
            txtNewPassword = AddTextBox(passwordCard, 18, 140, 276);
            txtNewPassword.UseSystemPasswordChar = true;

            AddLabel(passwordCard, "Confirm New Password", 18, 180);
            txtConfirmPassword = AddTextBox(passwordCard, 18, 202, 276);
            txtConfirmPassword.UseSystemPasswordChar = true;

            lblPasswordError = ThemeHelper.CreateErrorLabel(18, 310, 276);
            passwordCard.Controls.Add(lblPasswordError);

            Button btnChangePassword = new Button();
            btnChangePassword.Text = "Update Password";
            btnChangePassword.Location = new Point(18, 366);
            btnChangePassword.Size = new Size(276, 40);
            ThemeHelper.StyleAccentButton(btnChangePassword);
            btnChangePassword.Click += BtnChangePassword_Click;
            passwordCard.Controls.Add(btnChangePassword);

            Button btnBottomBack = new Button();
            btnBottomBack.Text = "Back to Branch Dashboard";
            btnBottomBack.Location = new Point(18, 422);
            btnBottomBack.Size = new Size(276, 38);
            ThemeHelper.StyleSecondaryButton(btnBottomBack);
            btnBottomBack.Click += BtnBack_Click;
            passwordCard.Controls.Add(btnBottomBack);

            Controls.Add(passwordCard);

            Load += AdminProfileForm_Load;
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

        private void AdminProfileForm_Load(object sender, EventArgs e)
        {
            if (!EnsureValidShopSession())
            {
                return;
            }
            LoadProfileData();
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            NavigateBack();
        }

        private bool EnsureValidShopSession()
        {
            if (Session.CurrentUser == null || !Session.CurrentShopId.HasValue)
            {
                MessageBox.Show("Branch session expired or missing. Please log in again.", "Session Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                NavigateBack();
                return false;
            }
            return true;
        }

        private void ShowLabelError(Label label, string message)
        {
            label.Text = message;
            label.Visible = true;
        }

        private void ClearAllErrors()
        {
            lblShopError.Text = "";
            lblShopError.Visible = false;
            lblUserError.Text = "";
            lblUserError.Visible = false;
            lblPasswordError.Text = "";
            lblPasswordError.Visible = false;
        }

        private void LoadProfileData()
        {
            try
            {
                ClearAllErrors();
                int shopId = Session.CurrentShopId.Value;
                int userId = Session.CurrentUser.UserId;

                // Load shop and owner profile
                DataTable shopDt = DbHelper.ExecuteQuery(
                    "SELECT ShopName, Location, Address, Phone FROM Shops WHERE ShopId = @ShopId AND OwnerId = @UserId;",
                    new SqlParameter[]
                    {
                        new SqlParameter("@ShopId", shopId),
                        new SqlParameter("@UserId", userId)
                    });

                if (shopDt != null && shopDt.Rows.Count > 0)
                {
                    DataRow sRow = shopDt.Rows[0];
                    txtShopName.Text = sRow["ShopName"].ToString();
                    txtLocation.Text = sRow["Location"].ToString();
                    txtShopAddress.Text = sRow["Address"].ToString();
                    txtShopPhone.Text = sRow["Phone"].ToString();
                }

                DataTable userDt = DbHelper.ExecuteQuery(
                    "SELECT Email, FullName, Phone, Address FROM Users WHERE UserId = @UserId;",
                    new SqlParameter[] { new SqlParameter("@UserId", userId) });

                if (userDt != null && userDt.Rows.Count > 0)
                {
                    DataRow uRow = userDt.Rows[0];
                    txtEmailReadOnly.Text = uRow["Email"].ToString();
                    txtOwnerFullName.Text = uRow["FullName"].ToString();

                    if (uRow["Phone"] != DBNull.Value)
                    {
                        txtOwnerPhone.Text = uRow["Phone"].ToString();
                    }
                    else
                    {
                        txtOwnerPhone.Text = "";
                    }

                    if (uRow["Address"] != DBNull.Value)
                    {
                        txtOwnerAddress.Text = uRow["Address"].ToString();
                    }
                    else
                    {
                        txtOwnerAddress.Text = "";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load profile data: " + ex.Message, "Profile Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSaveShop_Click(object sender, EventArgs e)
        {
            try
            {
                ClearAllErrors();
                if (!EnsureValidShopSession())
                {
                    return;
                }

                string shopName = txtShopName.Text.Trim();
                string location = txtLocation.Text.Trim();
                string shopAddress = txtShopAddress.Text.Trim();
                string shopPhone = txtShopPhone.Text.Trim();

                if (string.IsNullOrEmpty(shopName) || string.IsNullOrEmpty(location) ||
                    string.IsNullOrEmpty(shopAddress) || string.IsNullOrEmpty(shopPhone))
                {
                    ShowLabelError(lblShopError, "All shop branch fields are required.");
                    return;
                }

                int shopId = Session.CurrentShopId.Value;
                int userId = Session.CurrentUser.UserId;

                object duplicateObj = DbHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM Shops WHERE ShopName = @ShopName AND ShopId <> @ShopId;",
                    new SqlParameter[]
                    {
                        new SqlParameter("@ShopName", shopName),
                        new SqlParameter("@ShopId", shopId)
                    });

                if (duplicateObj == null)
                {
                    return;
                }

                if (Convert.ToInt32(duplicateObj) > 0)
                {
                    ShowLabelError(lblShopError, "That Shop Name is already taken by another branch.");
                    return;
                }

                string updateShopQuery = "UPDATE Shops SET ShopName = @ShopName, Location = @Location, Address = @Address, Phone = @Phone " +
                                         "WHERE ShopId = @ShopId AND OwnerId = @UserId;";

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@ShopName", shopName),
                    new SqlParameter("@Location", location),
                    new SqlParameter("@Address", shopAddress),
                    new SqlParameter("@Phone", shopPhone),
                    new SqlParameter("@ShopId", shopId),
                    new SqlParameter("@UserId", userId)
                };

                int affected = DbHelper.ExecuteNonQuery(updateShopQuery, parameters);
                if (affected > 0)
                {
                    Session.CurrentShopName = shopName;
                    if (Session.CurrentUser is ShopOwner)
                    {
                        ShopOwner owner = (ShopOwner)Session.CurrentUser;
                        owner.ShopName = shopName;
                    }

                    MessageBox.Show("Shop branch profile updated successfully!", "Shop Profile Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                ShowLabelError(lblShopError, ex.Message);
            }
        }

        private void BtnSaveUser_Click(object sender, EventArgs e)
        {
            try
            {
                ClearAllErrors();
                if (!EnsureValidShopSession())
                {
                    return;
                }

                string fullName = txtOwnerFullName.Text.Trim();
                string phone = txtOwnerPhone.Text.Trim();
                string address = txtOwnerAddress.Text.Trim();

                if (string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(phone) || string.IsNullOrEmpty(address))
                {
                    ShowLabelError(lblUserError, "Full Name, Phone, and Address are required.");
                    return;
                }

                int userId = Session.CurrentUser.UserId;

                string updateUserQuery = "UPDATE Users SET FullName = @FullName, Phone = @Phone, Address = @Address WHERE UserId = @UserId;";
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@FullName", fullName),
                    new SqlParameter("@Phone", phone),
                    new SqlParameter("@Address", address),
                    new SqlParameter("@UserId", userId)
                };

                int affected = DbHelper.ExecuteNonQuery(updateUserQuery, parameters);
                if (affected > 0)
                {
                    Session.CurrentUser.FullName = fullName;
                    Session.CurrentUser.Phone = phone;
                    Session.CurrentUser.Address = address;

                    MessageBox.Show("Personal profile updated successfully!", "Personal Profile Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                ShowLabelError(lblUserError, ex.Message);
            }
        }

        private void BtnChangePassword_Click(object sender, EventArgs e)
        {
            try
            {
                ClearAllErrors();
                if (!EnsureValidShopSession())
                {
                    return;
                }

                string currentPwd = txtCurrentPassword.Text;
                string newPwd = txtNewPassword.Text;
                string confirmPwd = txtConfirmPassword.Text;

                if (string.IsNullOrEmpty(currentPwd) || string.IsNullOrEmpty(newPwd) || string.IsNullOrEmpty(confirmPwd))
                {
                    ShowLabelError(lblPasswordError, "Please fill in all three password fields.");
                    return;
                }

                if (newPwd.Length < 6)
                {
                    ShowLabelError(lblPasswordError, "New password must be at least 6 characters.");
                    return;
                }

                if (newPwd != confirmPwd)
                {
                    ShowLabelError(lblPasswordError, "New password and Confirm password do not match.");
                    return;
                }

                int userId = Session.CurrentUser.UserId;

                object dbPwdObj = DbHelper.ExecuteScalar(
                    "SELECT Password FROM Users WHERE UserId = @UserId;",
                    new SqlParameter[] { new SqlParameter("@UserId", userId) });

                if (dbPwdObj == null)
                {
                    return;
                }

                string actualCurrentPassword = dbPwdObj.ToString();
                if (currentPwd != actualCurrentPassword)
                {
                    ShowLabelError(lblPasswordError, "Current password is incorrect.");
                    return;
                }

                int affected = DbHelper.ExecuteNonQuery(
                    "UPDATE Users SET Password = @NewPassword WHERE UserId = @UserId;",
                    new SqlParameter[]
                    {
                        new SqlParameter("@NewPassword", newPwd),
                        new SqlParameter("@UserId", userId)
                    });

                if (affected > 0)
                {
                    Session.CurrentUser.Password = newPwd;
                    txtCurrentPassword.Clear();
                    txtNewPassword.Clear();
                    txtConfirmPassword.Clear();

                    MessageBox.Show("Your password has been changed successfully!", "Password Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                ShowLabelError(lblPasswordError, ex.Message);
            }
        }

        private void NavigateBack()
        {
            returningToDashboard = true;
            if (dashboardForm != null)
            {
                dashboardForm.RefreshHeader();
                dashboardForm.Show();
            }
            Close();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            if (!returningToDashboard && dashboardForm != null)
            {
                dashboardForm.RefreshHeader();
                dashboardForm.Show();
            }
        }
    }
}
