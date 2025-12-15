using ProjectLibrary.Forms.Staffs.Strategies;
using ProjectLibrary.Models;
using ProjectLibrary.Services;
using ProjectLibrary.Shares;
using System;
using System.Data;
using System.Windows.Forms;

namespace ProjectLibrary.Forms.Staffs
{
    public partial class FrmStaff : FrmBase
    {
        private StaffService staffService = new StaffService();
        public FrmStaff()
        {
            InitializeComponent(); // This method will be generated in the designer
            InitializeDataLoader(dgvStaff);
        }
        private void RefreshForm()
        {
            dgvStaff.DataSource = null;
            var updatedStaffList = staffService.GetAllStaff(); 

            // Bind updated list to DataGridView
            dgvStaff.DataSource = updatedStaffList;
            dgvStaff.Refresh();

            var (allStaff, femaleStaff, maleStaff) = staffService.GetStaffCounts();
            lblCountAllStaff.Text = $"{allStaff}";
            lblCountFemale.Text = $"{femaleStaff}";
            lblCountMale.Text = $"{maleStaff}";
        }

        private void LoadStaffView()
        {
            dataLoader.LoadData("Staff", EditStaff, DeleteStaff);
            // Get member counts and display above the DataGridView
            var (allStaff, femaleStaff, maleStaff) = staffService.GetStaffCounts();
            lblCountAllStaff.Text = $"{allStaff}";
            lblCountFemale.Text = $"{femaleStaff}";
            lblCountMale.Text = $"{maleStaff}";

        }

        private void EditStaff(dynamic staffID)
        {

            var staff = dataLoader.GetEntityById<Staff>(staffID);
            if (staff == null) return;

            FormStaff formStaff = new FormStaff(staff);
            if (formStaff.ShowDialog() == DialogResult.OK)
            {
                RefreshForm();
            }

        }
        private void DeleteStaff(dynamic staffID)
        {
            var result = MessageBox.Show(
                 "Are you sure you want to delete this staff?",
                 "Confirm Delete",
                 MessageBoxButtons.YesNo,
                 MessageBoxIcon.Warning
             );

            // Proceed only if the user confirms deletion
            if (result == DialogResult.Yes)
            {
                bool isDeleted = dataLoader.DeleteEntityById<Staff>(staffID);

                if (isDeleted)
                {

                    Helper.ShowSuccess("Staff was deleted successfully.", "Deleting Staff");
                    RefreshForm();
                }
                else
                {
                    Helper.ShowError("Failed to delete the Staff. Please try again.", "Error Deleting Staff");
                }
            }
        }

        private void BtnInsert_Click(object sender, EventArgs e)
        {
            FormStaff formStaff = new FormStaff();
            if (formStaff.ShowDialog() == DialogResult.OK)
            {
                RefreshForm();
            }

        }
        private void FrmStaff_Load(object sender, EventArgs e)
        {
            LoadStaffView();
        }
        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (string.IsNullOrEmpty(txtSearch.Text.Trim()))
                {
                    Helper.ShowMessage("Please input StaffID or StaffName to search!!!!", "Search Staff", txtSearch);
                    return;
                }
                string searchTerm = txtSearch.Text.Trim();

                ISearchStrategy strategy = new SearchStaff();
                SearchContext context = new SearchContext(strategy);
                DataTable results = context.ExecuteSearch(searchTerm);

                if (results != null && results.Rows.Count > 0)
                {
                    dgvStaff.DataSource = results; // Bind data
                    dgvStaff.ClearSelection(); // Clear any existing selection
                    dgvStaff.Refresh(); // Refresh the DataGridView to reflect the changes
                }
                else
                {
                    dgvStaff.DataSource = null; // Clear data if no results
                    MessageBox.Show($"No Staff found for the given search {searchTerm}.", "Search Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

                ISearchStrategy strategy = new SearchStaff();
                SearchContext context = new SearchContext(strategy);
                DataTable results = context.ExecuteSearch(searchTerm);

                dgvStaff.DataSource = null;
                dgvStaff.DataSource = results;
                dgvStaff.ClearSelection();
                dgvStaff.Refresh();
            }
        }
    }
}
