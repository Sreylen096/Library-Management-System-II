using ProjectLibrary.BaseDataLoader;
using ProjectLibrary.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ProjectLibrary.Interface;
using ProjectLibrary.Models;
using ProjectLibrary.Forms.Users.Strategies;
using ProjectLibrary.Shares;

namespace ProjectLibrary.Forms.Users
{
    public partial class FrmUser : FrmBase
    {
        private UserService userService = new UserService();

        public FrmUser()
        {
            InitializeComponent();
            InitializeDataLoader(dgvUser);
        }
        private void LoadUserView()
        {
            dataLoader.LoadData("User", EditUser, DeleteUser);
            // Get member counts and display above the DataGridView
            var (invoices, supplier, users) = GetCounts();

            lblTotalUser.Text = $"{users}";
        }
        private void EditUser(dynamic userID)
        {
            var user = dataLoader.GetEntityById<User>(userID);
            if (user == null) return;

            FormUser editForm = new FormUser(user);
            if (editForm.ShowDialog() == DialogResult.OK) LoadUserView();
        }

        private void DeleteUser(dynamic userID)
        {
            var result = MessageBox.Show(
                 "Are you sure you want to delete this user?",
                 "Confirm Delete",
                 MessageBoxButtons.YesNo,
                 MessageBoxIcon.Warning
             );

            // Proceed only if the user confirms deletion
            if (result == DialogResult.Yes)
            {
                bool isDeleted = dataLoader.DeleteEntityById<User>(userID);

                if (isDeleted)
                {

                    Helper.ShowSuccess("User was deleted successfully.", "Deleting User");
                    // Refresh the view only after attempting the delete action
                    LoadUserView();
                }
                else
                {
                    Helper.ShowError("Failed to delete the User. Please try again.", "Error Deleting User");
                }
            }
        }

        private void RefreshForm()
        {
            dgvUser.DataSource = null;
            var users = userService.GetAllUsers();
            dgvUser.DataSource = users;
            dgvUser.Refresh();
            var (invoiceCount, supplier, userCount) = GetCounts();
            lblTotalUser.Text = $"{userCount}";
            dgvUser.ClearSelection();
        }

        private void FrmUser_Load(object sender, EventArgs e)
        {
            LoadUserView();
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            FormUser formUser = new FormUser();
            formUser.ShowDialog();
            RefreshForm();
        }

       

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (string.IsNullOrEmpty(txtSearch.Text.Trim()))
                {
                    Helper.ShowMessage("Please input User Name or ID to search!!!!", "Search User", txtSearch);
                    return;
                }
                string searchTerm = txtSearch.Text.Trim();

                ISearchStrategy strategy = new SearchUser();
                SearchContext context = new SearchContext(strategy);
                DataTable results = context.ExecuteSearch(searchTerm);

                if (results != null && results.Rows.Count > 0)
                {
                    dgvUser.DataSource = results; // Bind data
                    dgvUser.ClearSelection(); // Clear any existing selection
                    dgvUser.Refresh(); // Refresh the DataGridView to reflect the changes
                }
                else
                {
                    dgvUser.DataSource = null; // Clear data if no results
                    MessageBox.Show($"No User found for the given search {searchTerm}.", "Search Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtSearch.Clear(); // Optionally clear the search box
                }
                e.SuppressKeyPress = true;
            }
        }
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtSearch.Text.Trim()))
            {
                RefreshForm();
            }
            else
            {
                string searchTerm = txtSearch.Text.Trim();

                ISearchStrategy strategy = new SearchUser();
                SearchContext context = new SearchContext(strategy);
                DataTable results = context.ExecuteSearch(searchTerm);

                dgvUser.DataSource = null;
                dgvUser.DataSource = results;
                dgvUser.ClearSelection();
                dgvUser.Refresh();
            }
        }
    }
}
