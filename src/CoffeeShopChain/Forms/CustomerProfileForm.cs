using System;
using System.Data;
using System.Windows.Forms;
using CoffeeShopChain.Data;
using Microsoft.Data.SqlClient;

namespace CoffeeShopChain.Forms
{
    public partial class CustomerProfileForm : Form
    {
        private CustomerDashboardForm dashboardForm;
        private bool returningToDashboard = false;

        public CustomerProfileForm()
        {
            InitializeComponent();
        }

        public CustomerProfileForm(CustomerDashboardForm parentDashboard) : this()
        {
            dashboardForm = parentDashboard;
        }

        private void CustomerProfileForm_Load(object sender, EventArgs e)
        {
            if (this.DesignMode)
            {
                return;
            }

            if (Session.CurrentUser == null)
            {
                NavigateBack();
                return;
            }
            LoadCustomerProfile();
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            NavigateBack();
        }

        private void ShowLabelError(Label label, string message)
        {
            label.Text = message;
            label.Visible = true;
        }

        private void ClearErrors()
        {
            lblProfileError.Text = "";
            lblProfileError.Visible = false;
            lblPasswordError.Text = "";
            lblPasswordError.Visible = false;
        }

        private void LoadCustomerProfile()
        {
            try
            {
                ClearErrors();
                int userId = Session.CurrentUser.UserId;

                DataTable dt = DbHelper.ExecuteQuery(
                    "SELECT Email, FullName, Phone, Address FROM Users WHERE UserId = @UserId;",
                    new SqlParameter[] { new SqlParameter("@UserId", userId) });

                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    txtEmailReadOnly.Text = row["Email"].ToString();
                    txtFullName.Text = row["FullName"].ToString();

                    if (row["Phone"] != DBNull.Value)
                    {
                        txtPhone.Text = row["Phone"].ToString();
                    }
                    else
                    {
                        txtPhone.Text = "";
                    }

                    if (row["Address"] != DBNull.Value)
                    {
                        txtAddress.Text = row["Address"].ToString();
                    }
                    else
                    {
                        txtAddress.Text = "";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load profile: " + ex.Message, "Profile Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSaveProfile_Click(object sender, EventArgs e)
        {
            try
            {
                ClearErrors();
                if (Session.CurrentUser == null)
                {
                    return;
                }

                string fullName = txtFullName.Text.Trim();
                string phone = txtPhone.Text.Trim();
                string address = txtAddress.Text.Trim();

                if (string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(phone) || string.IsNullOrEmpty(address))
                {
                    ShowLabelError(lblProfileError, "Full Name, Phone Number, and Address are all required.");
                    return;
                }

                int userId = Session.CurrentUser.UserId;

                int affected = DbHelper.ExecuteNonQuery(
                    "UPDATE Users SET FullName = @FullName, Phone = @Phone, Address = @Address WHERE UserId = @UserId;",
                    new SqlParameter[]
                    {
                        new SqlParameter("@FullName", fullName),
                        new SqlParameter("@Phone", phone),
                        new SqlParameter("@Address", address),
                        new SqlParameter("@UserId", userId)
                    });

                if (affected > 0)
                {
                    Session.CurrentUser.FullName = fullName;
                    Session.CurrentUser.Phone = phone;
                    Session.CurrentUser.Address = address;

                    MessageBox.Show("Your profile details have been updated!", "Profile Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                ShowLabelError(lblProfileError, ex.Message);
            }
        }

        private void BtnChangePassword_Click(object sender, EventArgs e)
        {
            try
            {
                ClearErrors();
                if (Session.CurrentUser == null)
                {
                    return;
                }

                string currentPwd = txtCurrentPassword.Text;
                string newPwd = txtNewPassword.Text;
                string confirmPwd = txtConfirmPassword.Text;

                if (string.IsNullOrEmpty(currentPwd) || string.IsNullOrEmpty(newPwd) || string.IsNullOrEmpty(confirmPwd))
                {
                    ShowLabelError(lblPasswordError, "Please fill in Current, New, and Confirm password fields.");
                    return;
                }

                if (newPwd.Length < 6)
                {
                    ShowLabelError(lblPasswordError, "New password must be at least 6 characters long.");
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

                if (currentPwd != dbPwdObj.ToString())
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

                    MessageBox.Show("Your password has been updated successfully!", "Password Changed", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
