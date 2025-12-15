using ProjectLibrary.BaseDataLoader;
using ProjectLibrary.Forms.Users;
using ProjectLibrary.Forms.Users.Strategies;
using ProjectLibrary.Interface;
using ProjectLibrary.Models;
using ProjectLibrary.Services;
using ProjectLibrary.Shares;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjectLibrary.Forms.Invoices
{
    public partial class FrmInvoice : FrmBase
    {
        
        private InvoiceService invoiceService = new InvoiceService();
        public FrmInvoice()
        {
            InitializeComponent();
            InitializeDataLoader(dgvInvoice);
          
        }

        private void LoadInvoiceView()
        {
            dataLoader.LoadData("Invoice", EditInvoice, DeleteInvoice);
            // Get member counts and display above the DataGridView
            var (invoices, supplier, users) = GetCounts();

            lblTotalInvoice.Text = $"{invoices}";

        }

        private void EditInvoice(dynamic InvoiceNo)
        {
            var invoice = dataLoader.GetEntityById<Invoice>(InvoiceNo);
            if (invoice == null) return;

            FormInvoice editForm = new FormInvoice(invoice);
            if (editForm.ShowDialog() == DialogResult.OK)
            RefreshForm();
        }

        private void DeleteInvoice(dynamic InvoiceNo)
        {
            var result = MessageBox.Show(
                 "Are you sure you want to delete this Invoice?",
                 "Confirm Delete",
                 MessageBoxButtons.YesNo,
                 MessageBoxIcon.Warning
             );

            // Proceed only if the user confirms deletion
            if (result == DialogResult.Yes)
            {
                bool isDeleted = dataLoader.DeleteEntityById<Invoice>(InvoiceNo);

                if (isDeleted)
                {

                    Helper.ShowSuccess("User was deleted successfully.", "Deleting Invoice");
                    RefreshForm();
                }
                else
                {
                    Helper.ShowError("Failed to delete the Invoice. Please try again.", "Error Deleting Invoice");
                }
            }
        }

        private void RefreshForm()
        {
            dgvInvoice.DataSource = null;
            var invoices = invoiceService.GetAllInvoices();
            dgvInvoice.DataSource = invoices;
            dgvInvoice.Refresh();
            var (invoiceCount, supplier, users) = GetCounts();
            lblTotalInvoice.Text = $"{invoiceCount}";
            dgvInvoice.ClearSelection();
        }
        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (string.IsNullOrEmpty(txtSearch.Text.Trim()))
                {
                    Helper.ShowMessage("Please input Invocie No or to search!!!!", "Search Invoice", txtSearch);
                    return;
                }
                string searchTerm = txtSearch.Text.Trim();

                ISearchStrategy strategy = new SearchInvoice();
                SearchContext context = new SearchContext(strategy);
                DataTable results = context.ExecuteSearch(searchTerm);

                if (results != null && results.Rows.Count > 0)
                {
                    dgvInvoice.DataSource = results; // Bind data
                    dgvInvoice.ClearSelection(); // Clear any existing selection
                    dgvInvoice.Refresh(); // Refresh the DataGridView to reflect the changes
                }
                else
                {
                    dgvInvoice.DataSource = null; // Clear data if no results
                    MessageBox.Show($"No Invoice found for the given search {searchTerm}.", "Search Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

                ISearchStrategy strategy = new SearchInvoice();
                SearchContext context = new SearchContext(strategy);
                DataTable results = context.ExecuteSearch(searchTerm);

                dgvInvoice.DataSource = null;
                dgvInvoice.DataSource = results;
                dgvInvoice.ClearSelection();
                dgvInvoice.Refresh();
            }
        }
        private void FrmInvoice_Load(object sender, EventArgs e)
        {
            LoadInvoiceView();
        }
    }
}
