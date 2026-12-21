using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using CoffeeShopChain.Data;
using CoffeeShopChain.UI;
using Microsoft.Data.SqlClient;

namespace CoffeeShopChain.Forms
{
    public class CustomerProfileForm : Form
    {
        private readonly CustomerDashboardForm dashboardForm;
        private bool returningToDashboard = false;

        private TextBox txtEmailReadOnly;
        private TextBox txtFullName;
        private TextBox txtPhone;
        private TextBox txtAddress;
        private Label lblProfileError;

        private TextBox txtCurrentPassword;
        private TextBox txtNewPassword;
        private TextBox txtConfirmPassword;
        private Label lblPasswordError;

        public CustomerProfileForm(CustomerDashboardForm parentDashboard)
        {
            dashboardForm = parentDashboard;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            ThemeHelper.ApplyFormTheme(this, "My Profile & Password Settings", 880, 560);

            Panel headerPanel = ThemeHelper.CreateHeaderPanel(
                "My Profile & Account Security",
                "Update your contact details or change your account password",
                86);

            Button btnHeaderBack = new Button();
            btnHeaderBack.Text = "Back";
            btnHeaderBack.Size = new Size(115, 38);
            btnHeaderBack.Location = new Point(735, 24);
            ThemeHelper.StyleAccentButton(btnHeaderBack);
            btnHeaderBack.Click += BtnBack_Click;
            headerPanel.Controls.Add(btnHeaderBack);
            Controls.Add(headerPanel);

            Panel profileCard = new Panel();
            profileCard.Location = new Point(28, 106);
            profileCard.Size = new Size(400, 426);
            profileCard.BackColor = ThemeHelper.CardBackground;
            profileCard.BorderStyle = BorderStyle.FixedSingle;

            Label lblProfileHeader = new Label();
            lblProfileHeader.Text = "1. Personal Information";
            lblProfileHeader.Font = ThemeHelper.SectionFont;
            lblProfileHeader.ForeColor = ThemeHelper.DarkEspresso;
            lblProfileHeader.AutoSize = true;
            lblProfileHeader.Location = new Point(22, 16);
            profileCard.Controls.Add(lblProfileHeader);

            AddLabel(profileCard, "Email Address (Read-Only)", 22, 54);
            txtEmailReadOnly = AddTextBox(profileCard, 22, 76, 354);
            txtEmailReadOnly.ReadOnly = true;
            txtEmailReadOnly.BackColor = ThemeHelper.WarmCream;

            AddLabel(profileCard, "Full Name", 22, 114);
            txtFullName = AddTextBox(profileCard, 22, 136, 354);

            AddLabel(profileCard, "Phone Number", 22, 174);
            txtPhone = AddTextBox(profileCard, 22, 196, 354);

            AddLabel(profileCard, "Delivery / Home Address", 22, 234);
            txtAddress = AddTextBox(profileCard, 22, 256, 354);

            lblProfileError = ThemeHelper.CreateErrorLabel(22, 298, 354);
            profileCard.Controls.Add(lblProfileError);

            Button btnSaveProfile = new Button();
            btnSaveProfile.Text = "Save Profile Changes";
            btnSaveProfile.Location = new Point(22, 354);
            btnSaveProfile.Size = new Size(354, 42);
            ThemeHelper.StylePrimaryButton(btnSaveProfile);
            btnSaveProfile.Click += BtnSaveProfile_Click;
            profileCard.Controls.Add(btnSaveProfile);

            Controls.Add(profileCard);

            Panel passwordCard = new Panel();
            passwordCard.Location = new Point(452, 106);
            passwordCard.Size = new Size(400, 426);
            passwordCard.BackColor = ThemeHelper.CardBackground;
            passwordCard.BorderStyle = BorderStyle.FixedSingle;

            Label lblPasswordHeader = new Label();
            lblPasswordHeader.Text = "2. Change Password";
            lblPasswordHeader.Font = ThemeHelper.SectionFont;
            lblPasswordHeader.ForeColor = ThemeHelper.DarkEspresso;
            lblPasswordHeader.AutoSize = true;
            lblPasswordHeader.Location = new Point(22, 16);
            passwordCard.Controls.Add(lblPasswordHeader);

            AddLabel(passwordCard, "Current Password", 22, 54);
            txtCurrentPassword = AddTextBox(passwordCard, 22, 76, 354);
            txtCurrentPassword.UseSystemPasswordChar = true;

            AddLabel(passwordCard, "New Password (min 6 characters)", 22, 114);
            txtNewPassword = AddTextBox(passwordCard, 22, 136, 354);
            txtNewPassword.UseSystemPasswordChar = true;

            AddLabel(passwordCard, "Confirm New Password", 22, 174);
            txtConfirmPassword = AddTextBox(passwordCard, 22, 196, 354);
            txtConfirmPassword.UseSystemPasswordChar = true;

            lblPasswordError = ThemeHelper.CreateErrorLabel(22, 248, 354);
            passwordCard.Controls.Add(lblPasswordError);

            Button btnChangePassword = new Button();
            btnChangePassword.Text = "Update Password";
            btnChangePassword.Location = new Point(22, 304);
            btnChangePassword.Size = new Size(354, 42);
            ThemeHelper.StyleAccentButton(btnChangePassword);
            btnChangePassword.Click += BtnChangePassword_Click;
            passwordCard.Controls.Add(btnChangePassword);

            Button btnBottomBack = new Button();
            btnBottomBack.Text = "Back to Customer Dashboard";
            btnBottomBack.Location = new Point(22, 358);
            btnBottomBack.Size = new Size(354, 38);
            ThemeHelper.StyleSecondaryButton(btnBottomBack);
            btnBottomBack.Click += BtnBack_Click;
            passwordCard.Controls.Add(btnBottomBack);

            Controls.Add(passwordCard);

            Load += CustomerProfileForm_Load;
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

        private void CustomerProfileForm_Load(object sender, EventArgs e)
        {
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
