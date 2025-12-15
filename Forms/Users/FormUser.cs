using ProjectLibrary.Repositories;
using ProjectLibrary.Models;
using ProjectLibrary.Services;
using ProjectLibrary.Shares;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace ProjectLibrary.Forms.Users
{
    public partial class FormUser : BaseFormSave
    {
        private User _user;
        private bool _isSaving = false;
        private UserService userService = new UserService();
        private List<Staff> stffList = new List<Staff>();
        public FormUser()
        {
            InitializeComponent();
            UserRepository.LoadStaffData(stffList, cb_staffId);
            cb_staffId.Refresh();
            cb_staffId.SelectedIndex = -1;
            btnCancel.Enabled = false;
        }

        private void FormUser_Load(object sender, EventArgs e)
        {
            Helper.AttachNavigationEvents(this);
        }

        private void cb_staffId_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cb_staffId.SelectedItem is Staff selectedStaff)
            {
                textbox_staffName.Text = selectedStaff.StaffName;
                textbox_staffPosition.Text = selectedStaff.StaffPosition;
            }
            else
            {
                textbox_staffName.Text = "";
                textbox_staffPosition.Text = "";
            }
        }

        public FormUser(User user)
        {
            InitializeComponent();
            UserRepository.LoadStaffData(stffList, cb_staffId);
            _user = user;
            PopulateUserFields();
        }
        private void PopulateUserFields()
        {

            // Populate text boxes with the user's data
            textbox_userId.Text = _user.UserID.ToString();
            textbox_userName.Text = _user.UserName;
            textbox_password.Text = _user.Password;
            cb_staffId.Text = _user.StaffID.ToString();
            textbox_staffName.Text = _user.StaffName;
            textbox_staffPosition.Text = _user.StaffPosition;
            // Optionally, make txtSupplierID readonly if it shouldn't be editable
            textbox_userId.ReadOnly = true;
            textbox_staffName.ReadOnly = true;
            textbox_staffPosition.ReadOnly = true;
        }
        protected override bool ValidateInputs(out string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(textbox_userName.Text))
            {
                errorMessage = "Name is required.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(cb_staffId.Text))
            {
                errorMessage = "Staff ID is required.";
                return false;
            }

            if (!Regex.IsMatch(textbox_password.Text, @"^[A-Za-z\d]{8,}$"))
            {
                errorMessage = "Password must be alphanumeric and at least 8 characters long.";
                return false;
            }

            errorMessage = null;
            return true;
        }

        protected override bool CreateOrUpdateEntity()
        {
            User newUser = new User
            {
                UserName = textbox_userName.Text,
                Password = textbox_password.Text,
                StaffID = (short)Convert.ToInt32(cb_staffId.Text),
            };

            if (string.IsNullOrEmpty(textbox_userId.Text.Trim()))
            {
                return userService.AddUser(newUser);
            }
            else
            {
                newUser.UserID = int.Parse(textbox_userId.Text.Trim());
                return userService.UpdateUser(newUser);
            }
        }

        protected override void Cancel(object sender, EventArgs e) => PopulateUserFields();
        private void ptbHide_Click(object sender, EventArgs e)
        {
            textbox_password.PasswordChar = '\0';
            ptbShow.Visible = true;
            ptbHide.Visible = false;
        }

        private void ptbShow_Click(object sender, EventArgs e)
        {
            textbox_password.PasswordChar = '*';
            ptbShow.Visible = false;
            ptbHide.Visible = true;
        }
    }
}
