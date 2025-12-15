using ProjectLibrary.BaseDataLoader;
using ProjectLibrary.Forms.Members;
using ProjectLibrary.Interface;
using ProjectLibrary.Models;
using ProjectLibrary.Services;
using System;
using System.Data;
using System.Windows.Forms;

namespace ProjectLibrary.Forms.Suppliers
{
    public partial class FrmSupplier : FrmBase
    {
        private SupplierService supplierService = new SupplierService();
        public FrmSupplier()
        {
            InitializeComponent();
            InitializeDataLoader(dgvSupplier);
        }
        private void RefreshForm()
        {
            dgvSupplier.ClearSelection();
            dgvSupplier.DataSource = null;
            dgvSupplier.DataSource = supplierService.GetAllSuppliers();
            dgvSupplier.ClearSelection();
            var (invoices, supplier, users) = GetCounts();

            lblTotalSup.Text = $"{supplier}";
            dgvSupplier.Refresh();
        }
        private void LoadSupplierView()
        {
            dataLoader.LoadData("Supplier", EditSupplier, DeleteSupplier);
            var (invoices, supplier, users) = GetCounts();

            lblTotalSup.Text = $"{supplier}";
        }
        private void EditSupplier(dynamic supplierID)
        {
            var supplier = dataLoader.GetEntityById<Supplier>(supplierID);
            if (supplier == null) return;

            FormSupplier editForm = new FormSupplier(supplier);
            editForm.ShowDialog(); RefreshForm();
        }

        private void DeleteSupplier(dynamic supplierID)
        {
            var result = MessageBox.Show(
                 "Are you sure you want to delete this supplier?",
                 "Confirm Delete",
                 MessageBoxButtons.YesNo,
                 MessageBoxIcon.Warning
             );

            // Proceed only if the user confirms deletion
            if (result == DialogResult.Yes)
            {
                bool isDeleted = dataLoader.DeleteEntityById<Supplier>(supplierID);

                if (isDeleted)
                {

                    Helper.ShowSuccess("Supplier was deleted successfully.", "Deleting Supplier");
                    RefreshForm();
                }
                else
                {
                    Helper.ShowError("Failed to delete the Supplier. Please try again.", "Error Deleting Supplier");
                }
            }
        }

        private void FrmSupplier_Load(object sender, EventArgs e)
        {
            LoadSupplierView();
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            FormSupplier formSupplier = new FormSupplier();
            formSupplier.ShowDialog();
            RefreshForm();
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
                string query = "SELECT * FROM fnSearchSuppliers (N'" + searchTerm + "');";
                DataTable suppliers = Helper.Search(query, "@Search", searchTerm);
                dgvSupplier.DataSource = null;
                dgvSupplier.DataSource = suppliers;
                dgvSupplier.ClearSelection();
                dgvSupplier.Refresh();
            }
        }
        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (string.IsNullOrEmpty(txtSearch.Text.Trim()))
                {
                    Helper.ShowMessage("Please input supplierName or PhoneNumber to search!!!!", "Search Supplier", txtSearch);
                    return;
                }
                string searchTerm = txtSearch.Text.Trim();
                string query = "SELECT * FROM fnSearchSuppliers (N'" + searchTerm + "');";
                DataTable suppliers = Helper.Search(query, "@Search", searchTerm);

                if (suppliers != null && suppliers.Rows.Count > 0)
                {
                    dgvSupplier.DataSource = suppliers; // Bind data
                    dgvSupplier.ClearSelection(); // Clear any existing selection
                    dgvSupplier.Refresh(); // Refresh the DataGridView to reflect the changes
                }
                else
                {
                    dgvSupplier.DataSource = null; // Clear data if no results
                    MessageBox.Show($"No Supplier found for the given search {searchTerm}.", "Search Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtSearch.Clear(); // Optionally clear the search box
                }
                e.SuppressKeyPress = true;
            }
        }
    }
}
