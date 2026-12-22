using System;
using System.Data;
using System.Windows.Forms;
using CoffeeShopChain.Data;
using CoffeeShopChain.Models;
using Microsoft.Data.SqlClient;

namespace CoffeeShopChain.Forms
{
    public partial class AdminProfileForm : Form
    {
        private AdminDashboardForm dashboardForm;
        private bool returningToDashboard = false;

        public AdminProfileForm()
        {
            InitializeComponent();
        }

        public AdminProfileForm(AdminDashboardForm parentDashboard) : this()
        {
            dashboardForm = parentDashboard;
        }

        private void AdminProfileForm_Load(object sender, EventArgs e)
        {
            if (this.DesignMode)
            {
                return;
            }

            string branchName = "Branch";
            if (!string.IsNullOrEmpty(Session.CurrentShopName))
            {
                branchName = Session.CurrentShopName;
            }

            Text = "Branch Profile & Password - " + branchName;
            lblHeaderSubtitle.Text = "Branch: " + branchName + " (Shop ID: " + Session.CurrentShopId + ") - Update branch details, owner info, or password";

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
