using ProjectLibrary.Forms.Members.Strategies;
using ProjectLibrary.Models;
using ProjectLibrary.Services;
using ProjectLibrary.Shares;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace ProjectLibrary.Forms.Members
{
    public partial class FrmMember : FrmBase
    {
        private bool isFormMemberOpen = false;
        private bool isDeleteInProgress = false;
        private MemberService memberService = new MemberService();
        public FrmMember()
        {
            InitializeComponent();
            InitializeDataLoader(dgvMember);
        }
        private void RefreshForm()
        {
            dgvMember.DataSource = null;
            var members = memberService.GetAllMembers();
            dgvMember.DataSource = members;
            dgvMember.Refresh();

            var (totalCount, femaleCount, maleCount) = memberService.GetMemberCounts();

            lblTotalMember.Text = $"{totalCount}";
            lblTotalFemale.Text = $"{femaleCount}";
            lblTotalMale.Text = $"{maleCount}";
            dgvMember.ClearSelection();
            txtSearch.Text = "";
        }
        public void LoadMemberView()
        {
            dataLoader.LoadData("Member", EditMember, DeleteMember);
            // Get member counts and display above the DataGridView
            var (totalCount, femaleCount, maleCount) = memberService.GetMemberCounts();

            lblTotalMember.Text = $"{totalCount}";
            lblTotalFemale.Text = $"{femaleCount}";
            lblTotalMale.Text = $"{maleCount}";
            //dgvMember.ClearSelection();
            //dgvMember.Refresh();
        }
        private void DeleteMember(dynamic memberID)
        {
            if (isDeleteInProgress) return; // Prevent multiple delete operations
            isDeleteInProgress = true;

            var result = MessageBox.Show(
                 "Are you sure you want to delete this member?",
                 "Confirm Delete",
                 MessageBoxButtons.YesNo,
                 MessageBoxIcon.Warning
             );

            if (result == DialogResult.Yes)
            {
                bool isDeleted = dataLoader.DeleteEntityById<Member>(memberID);

                if (isDeleted)
                {
                    Helper.ShowSuccess("Member was deleted successfully.", "Deleting Member");
                    RefreshForm();
                }
                else
                {
                    Helper.ShowError("Failed to delete the member. Please try again.", "Error Deleting Member");
                }
            }

            isDeleteInProgress = false;
        }
        private void FrmMember_Load(object sender, EventArgs e)
        {
            LoadMemberView();
        }
        private void EditMember(dynamic memberID)
        {
            var member = dataLoader.GetEntityById<Member>(memberID);
            if (member == null) return;

            // Clone the image to avoid GDI+ issues
            if (member.Photo != null)
            {
                try
                {
                    member.Photo = (Image)member.Photo.Clone();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error handling the member's photo: {ex.Message}", "Image Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    member.Photo = null; // Fallback to no image
                }
            }
            FormMember editForm = new FormMember(member);
            editForm.ShowDialog();
            RefreshForm();
        }
        private void btnInsert_Click(object sender, EventArgs e)
        {
            FormMember addForm = new FormMember();
            addForm.ShowDialog();
            RefreshForm();
        }
        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (string.IsNullOrEmpty(txtSearch.Text.Trim()))
                {
                    Helper.ShowMessage("Please input MemberName or PhoneNumber to search!!!!", "Search Member", txtSearch);
                    return;
                }
                string searchTerm = txtSearch.Text.Trim();

                ISearchStrategy strategy = new SearchMember();
                SearchContext context = new SearchContext(strategy);
                DataTable results = context.ExecuteSearch(searchTerm);

                if (results != null && results.Rows.Count > 0)
                {
                    dgvMember.DataSource = results; // Bind data
                    dgvMember.ClearSelection(); // Clear any existing selection
                    dgvMember.Refresh(); // Refresh the DataGridView to reflect the changes
                }
                else
                {
                    dgvMember.DataSource = null; // Clear data if no results
                    MessageBox.Show($"No Member found for the given search {searchTerm}.", "Search Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

                ISearchStrategy strategy = new SearchMember();

                // Create and use context
                SearchContext context = new SearchContext(strategy);
                DataTable results = context.ExecuteSearch(searchTerm);

                dgvMember.DataSource = null;
                dgvMember.DataSource = results;
                dgvMember.ClearSelection();
                dgvMember.Refresh();
            }
        }
    }
}
