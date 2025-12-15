using System;
using System.Data;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using ProjectLibrary.Models;
using ProjectLibrary.Services;
using ProjectLibrary.Shares;

namespace ProjectLibrary.Forms.Book
{
    public partial class FormImportBook : BaseFormCRUD
    {
        protected override Guna2TextBox IdentifierText => txtImpID;
        private Import _imp;
        private ImportDetail _impD; // Store the book data
        private ImportService importService = new ImportService();
        private bool isInsertButtonClicked = true;
        private DataTable importDetailsTable = null;
        private BindingSource importBindingSource = new BindingSource();
        public FormImportBook()
        {
            InitializeComponent();
            InitializeBookDetailsTable();
            LoadSupplierCmb();
            LoadStaffCmb();
            LoadBookCodeCmb();
            BindDataToDataGridView();

            Helper.ClearControls(this);
        }
        private void StoreOriginalData()
        {
            if (_imp == null)
            {
                _imp = new Import(); // Replace 'Import' with the actual type of _imp
            }
            StoreImportDetail();
            _imp.ImportDate = dtpImpDate.Value;
            _imp.TotalAmount = decimal.Parse(txtTotalAmount.Text);
            _imp.SupplierID = byte.Parse(cboSupplierID.Text);
            _imp.SupplierName = txtSupplierName.Text;
            _imp.StaffID = short.Parse(cboStaffID.Text);
            _imp.StaffName = txtStaffName.Text;
        }
        private void StoreImportDetail()
        {
            if (_impD == null)
            {
                _impD = new ImportDetail(); // Replace 'Import' with the actual type of _imp
            }
            _impD.BookCode = int.Parse(cboBookID.Text);
            _impD.BookTitle = txtBookTitle.Text;
            _impD.UnitPrice = decimal.Parse(txtUnitPrice.Text);
            _impD.ImportQty = byte.Parse(txtQuantity.Text);
            _impD.Amount = decimal.Parse(txtAmount.Text);
        }

        private void FormImportBook_Load(object sender, EventArgs e)
        {
            cboStaffID.Refresh();
            cboSupplierID.Refresh();
            cboBookID.Refresh();

            dgvImportBook.AutoGenerateColumns = false;
            dgvImportBook.Columns.Clear();


            dgvImportBook.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "លេខកូដសៀវភៅ", DataPropertyName = "BookCode" });
            dgvImportBook.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "ចំណងសៀវភៅ", DataPropertyName = "BookTitle" });
            dgvImportBook.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "ចំនួននាំចូល", DataPropertyName = "ImportQty" });
            dgvImportBook.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "តម្លៃសៀវភៅមួយក្បាល", DataPropertyName = "UnitPrice" });
            dgvImportBook.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "តម្លៃសរុប", DataPropertyName = "Amount" });


            dgvImportBook.ClearSelection();
            Helper.ClearControls(this);

            Helper.AttachNavigationEvents(this);
            Clear(sender, e);
        }
        private void InitializeBookDetailsTable()
        {
            importDetailsTable = new DataTable();
            importDetailsTable.Columns.Add("BookCode", typeof(int));
            importDetailsTable.Columns.Add("BookTitle", typeof(string));
            importDetailsTable.Columns.Add("ImportQty", typeof(byte)); // Ensure these columns exist
            importDetailsTable.Columns.Add("UnitPrice", typeof(decimal));
            importDetailsTable.Columns.Add("Amount", typeof(decimal));
        }
        private void AddImportDetail(ImportDetail id)
        {
            DataRow row = importDetailsTable.NewRow();
            if (id?.BookCode != null)
                row["BookCode"] = id.BookCode;
            else
                row["BookCode"] = DBNull.Value;

            // BookTitle
            if (id?.BookTitle != null)
                row["BookTitle"] = id.BookTitle;
            else
                row["BookTitle"] = DBNull.Value;

            // BorrowDate
            if (id?.ImportQty != null)
                row["ImportQty"] = id.ImportQty;
            else
                row["ImportQty"] = DBNull.Value;
            // DueDate
            if (id?.UnitPrice != null)
                row["UnitPrice"] = id.UnitPrice;
            else
                row["UnitPrice"] = DBNull.Value;
            if (id?.Amount != null)
                row["Amount"] = id.Amount;
            else
                row["Amount"] = DBNull.Value;

            importDetailsTable.Rows.Add(row);
            RefreshDataGridView(); // Assuming this method refreshes the DataGridView
        }
        
        private void BindDataToDataGridView()
        {
            string query = "SELECT * FROM vImportDetails;";
            DataTable dataTable = importService.GetImportDetails(query);
            dgvImportBook.DataSource = dataTable;
        }
        private Import CreateImport()
        {
            short staffID;
            byte supplierID;
            decimal totalAmount;
            DateTime importDate;
            string staffName, supplierName;

            if (string.IsNullOrEmpty(cboStaffID.Text))
            {
                MessageBox.Show("Please Select Staff ID", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboStaffID.Focus();
                return null;
            }
            else
            {
                if (!short.TryParse(cboStaffID.Text, out staffID))
                {
                    MessageBox.Show("Invalid Staff ID format.");
                    cboStaffID.Focus();
                }
            }
            staffName = txtStaffName.Text;


            if (string.IsNullOrEmpty(cboSupplierID.Text))
            {
                MessageBox.Show("Please Select Supplier ID", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboSupplierID.Focus();
                return null;
            }
            else
            {
                if (!byte.TryParse(cboSupplierID.Text, out supplierID))
                {
                    MessageBox.Show("Invalid Supplier ID format.");
                    cboSupplierID.Focus();
                    return null;
                }
            }
            supplierName = txtSupplierName.Text;
            importDate = DateTime.Now;
            if (!decimal.TryParse(txtTotalAmount.Text, out totalAmount))
            {
                MessageBox.Show("Please Input Validate TotalAmount.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            return new Import
            {
                ImportDate = importDate,
                TotalAmount = totalAmount,
                StaffID = staffID,
                StaffName = staffName,
                SupplierID = supplierID,
                SupplierName = supplierName,

            };
        }

        private ImportDetail CreateImportDetail()
        {
            int bookCode = 0;
            if (string.IsNullOrEmpty(cboBookID.Text))
            {
                MessageBox.Show("Please Select Book Code", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboBookID.Focus();
                return null;
            }
            else
            {
                if (!int.TryParse(cboBookID.Text, out bookCode))
                {
                    MessageBox.Show("Invalid Book Code format.");
                    cboBookID.Focus();
                    return null;
                }
            }
            string bookTile = null;
            if (string.IsNullOrEmpty(txtBookTitle.Text))
            {
                MessageBox.Show("Invalid Book Title format.");
                txtBookTitle.Focus();
                return null;
            }
            else
            {
                bookTile = txtBookTitle.Text;
            }
            // Validate and parse ImportQty
            byte importQty;
            if (!byte.TryParse(txtQuantity.Text, out importQty))
            {
                MessageBox.Show("Invalid Book Quantity format.");
                txtQuantity.Focus();
                return null;
            }
            // Validate and parse UnitPrice
            decimal unitPrice;
            if (!decimal.TryParse(txtUnitPrice.Text, out unitPrice))
            {
                MessageBox.Show("Invalid Unit Price format.");
                return null;
            }
            decimal amount = importQty * unitPrice;
            //txtAmount.Text = amount.ToString("F");

            return new ImportDetail
            {
                BookCode = bookCode,
                BookTitle = bookTile,
                ImportQty = importQty,
                UnitPrice = unitPrice,
                Amount = amount
            };
        }

        private void RefreshDataGridView()
        {
            dgvImportBook.DataSource = null;
            dgvImportBook.DataSource = importDetailsTable;
        }
        private void LoadSupplierCmb()
        {
            string query = "SELECT * FROM vGetSuppliersName";
            Helper.LoadCombobox(query, "SupplierID", "SupplierID", cboSupplierID);
        }
        private void LoadStaffCmb()
        {
            string query = "SELECT * FROM vGetStaffIDNamePosition";
            Helper.LoadCombobox(query, "StaffID", "StaffID", cboStaffID);
        }
        private void LoadBookCodeCmb()
        {
            string query = "SELECT * FROM vGetBookTitle";
            Helper.LoadCombobox(query, "BookCode", "BookCode", cboBookID);
        }
        private decimal CalculateTotalAmount(DataTable importDetailsTable)
        {
            decimal totalAmount = 0;

            foreach (DataRow row in importDetailsTable.Rows)
            {
                if (row["Amount"] != DBNull.Value)
                {
                    totalAmount += Convert.ToDecimal(row["Amount"]);
                }
            }

            return totalAmount;
        }
        private void btnImportDetailInsert_Click(object sender, EventArgs e)
        {
            isInsertButtonClicked = false;
            ImportDetail impDetail = CreateImportDetail();
            //int bookCode = int.Parse(cboBookID.Text);

            if (impDetail == null)
                return;
            int bookCode = impDetail.BookCode;
            bool hasBook = Helper.IsBookAlreadyInDetails(bookCode, importDetailsTable);
            if (hasBook)
            {
                MessageBox.Show("This Book Code already exists in the import details list.", "Invalid", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cboBookID.Focus();
                return;
            }
            if (string.IsNullOrEmpty(txtImpID.Text))
            {
                AddImportDetail(impDetail);
                decimal totalAmount = CalculateTotalAmount(importDetailsTable);
                txtTotalAmount.Text = totalAmount.ToString("F2");

                importBindingSource.DataSource = importDetailsTable;

                RefreshDataGridView();
            }
            else
            {
                if (!int.TryParse(txtImpID.Text, out int impD) || impD <= 0)
                {
                    MessageBox.Show("Please enter a valid Import ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtImpID.Focus();
                }
                impDetail.ImportID = impD;
                bool isSuccess = importService.InsertExistedImportDetail(impDetail);
                if (isSuccess)
                {
                    string query = "SELECT * FROM fnSearchImportByImportID(@ImportID)";
                    DataTable resultTable = Helper.Search(query, "@ImportID", impDetail.ImportID);
                    dgvImportBook.DataSource = null;
                    dgvImportBook.DataSource = resultTable;
                    decimal totalAmount = CalculateTotalAmount(resultTable);
                    txtTotalAmount.Text = totalAmount.ToString("F2");
                }
                else
                {
                    MessageBox.Show("ImportDetail was not inserted.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            btnUpdateDetail.Enabled = true;
            btnDeleteDetail.Enabled = true;
            cboStaffID.Enabled = false;
            cboSupplierID.Enabled = false;
        }
        private void UpdateImportDetail(ImportDetail importData)
        {
            try
            {
                importData = CreateImportDetail();

                if (importData != null)
                {
                    //if (string.IsNullOrEmpty(txtImpID.Text.Trim()))
                    //{
                    // Update in DataTable if ImportID is empty
                    DataRow[] rows = importDetailsTable.Select($"BookCode = {importData.BookCode}");
                    if (rows.Length > 0)
                    {
                        DataRow row = rows[0];

                        row["ImportQty"] = importData.ImportQty;
                        row["UnitPrice"] = importData.UnitPrice;
                        row["Amount"] = importData.Amount;

                        RefreshDataGridView();
                    }
                    else
                    {
                        MessageBox.Show("Book not found in the details table.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    //}
                    //else
                    //{
                    // Inform the user about database update restrictions
                    //MessageBox.Show(
                    //    "You cannot update this item in the database. \nPlease contact your IT Department for further assistance.",
                    //    "Warning",
                    //    MessageBoxButtons.OK,
                    //    MessageBoxIcon.Warning
                    //);
                    //}
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            btnUpdateDetail.Enabled = false;
        }

        private void btnUpdateDetail_Click(object sender, EventArgs e)
        {
            isInsertButtonClicked = false;
            ImportDetail importDetail = CreateImportDetail();
            if (importDetail == null)
                return;
            if (!string.IsNullOrEmpty(txtImpID.Text.Trim()))
            {
                if (string.IsNullOrEmpty(txtImportSearch.Text))
                {
                    Helper.ShowMessage("Please input ImportID to Update !!!", "Update ImportDetial", txtImportSearch);
                    return;
                }

                // Update in database if ImportID is provided
                importDetail.ImportID = int.Parse(txtImpID.Text);
                bool isUpdateDetail = importService.UpdateImportDetail(importDetail);

                if (isUpdateDetail)
                {
                    MessageBox.Show("ImportDetail was updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtImportSearch.Text = "";
                }

                BindDataToDataGridView();
            }
            else
            {
                // Update in DataTable
                UpdateImportDetail(importDetail);
                RefreshDataGridView();
            }

            cboSupplierID.Enabled = false;
            dtpImpDate.Enabled = false;
            isInsertButtonClicked = false;
            _isSaving = true;
        }

        private void btnDeleteDetail_Click(object sender, EventArgs e)
        {
            try
            {
                int bc, importID;

                //if(string.IsNullOrEmpty(txtImportSearch.Text) )
                //{
                //    ShowMessage("Please input ImportID to Delete !!!", "Delete ImportDetial", txtImportSearch);
                //    return;
                //}

                // Confirm delete action
                var confirmResult = MessageBox.Show("Are you sure you want to delete this import record?",
                                                    "Confirm Delete",
                                                    MessageBoxButtons.YesNo,
                                                    MessageBoxIcon.Question);

                if (confirmResult == DialogResult.Yes)
                {
                    // Validate BookCode
                    if (!int.TryParse(cboBookID.Text, out bc))
                    {
                        MessageBox.Show("Invalid BookCode. Please enter a valid number.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    if (!string.IsNullOrEmpty(txtImpID.Text.Trim()))
                    {
                        // Validate ImportID
                        if (!int.TryParse(txtImpID.Text, out importID))
                        {
                            MessageBox.Show("Invalid ImportID. Please enter a valid number.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        // Delete from database
                        DeleteFromDatabase(importID, bc);
                        BindDataToDataGridView();
                    }
                    else
                    {
                        // Delete from DataTable
                        DeleteFromDetails(bc);
                    }

                    btnDeleteDetail.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteFromDetails(int bc)
        {
            if (!Helper.IsBookAlreadyInDetails(bc, importDetailsTable))
            {
                MessageBox.Show("This Book Code does not exist in the import details list.", "Invalid", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cboBookID.Focus();
                return;
            }

            if (dgvImportBook.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a row to delete.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int bookCode = Convert.ToInt32(dgvImportBook.SelectedRows[0].Cells[0].Value);
            DataRow[] rowsToDelete = importDetailsTable.Select($"BookCode = {bookCode}");

            if (rowsToDelete.Length > 0)
            {
                foreach (var row in rowsToDelete)
                {
                    importDetailsTable.Rows.Remove(row);
                }

                RefreshDataGridView();
                MessageBox.Show("Row deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("BookCode not found in the import details list.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteFromDatabase(int importID, int bc)
        {
            bool isDeletedFromDatabase = importService.DeleteImportDetail(importID, bc);
            string message = isDeletedFromDatabase
                ? "Row deleted from database successfully."
                : "Error deleting from database.";

            MessageBox.Show(message, isDeletedFromDatabase ? "Success" : "Error", MessageBoxButtons.OK,
                isDeletedFromDatabase ? MessageBoxIcon.Information : MessageBoxIcon.Error);
        }
        private void btnInsert_Click(object sender, EventArgs e)
        {
            Import import = CreateImport();
            if (importBindingSource.Current == null)
            {
                MessageBox.Show("Please enter import details first.");
                return;
            }

            if (import != null)
            {
                if (importDetailsTable?.Rows.Count == 0)
                {
                    MessageBox.Show("Please insert at least one book detail.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int rowsAffected;
                int importID = importService.InsertImportWithDetails(import, importDetailsTable, out rowsAffected);


                MessageBox.Show($"Import record created with ID: {importID}. Rows affected: {rowsAffected}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                importDetailsTable.Clear();
                importBindingSource.ResetBindings(false);
                BindDataToDataGridView();
            }
            cboStaffID.Enabled = true;
            cboSupplierID.Enabled = true;
            Helper.ClearControls(this);
            dgvImportBook.ClearSelection();

            isInsertButtonClicked = true;
            btnUpdateDetail.Enabled = false;
            btnDeleteDetail.Enabled = false;
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtImportSearch.Text))
                {
                    Helper.ShowMessage("Please input ImportID to Update !!!", "Update Import", txtImportSearch);
                    return;
                }
                Import impData = CreateImport();

                if (impData != null)
                {
                    if (!int.TryParse(txtImpID.Text, out int impD) || impD <= 0)
                    {
                        MessageBox.Show("Please enter a valid Import ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtImpID.Focus();
                    }
                    impData.ImportID = impD;
                    bool isSuccess = importService.UpdateImport(impData);
                    if (isSuccess)
                    {
                        MessageBox.Show("Import Update successfully...", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Clear(sender, e);
                        _isSaving = true;
                    }
                    else
                    {
                        MessageBox.Show("ImportDetail was not Updated.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtImportSearch.Text.Trim()))
            {
                MessageBox.Show("Please search ImportID to delete!", "Error Deleting", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!string.IsNullOrEmpty(txtImpID.Text.Trim()))
            {
                var confirmResult = MessageBox.Show("Are you sure you want to delete this import record?",
                                                    "Confirm Delete",
                                                    MessageBoxButtons.YesNo,
                                                    MessageBoxIcon.Question);

                if (confirmResult == DialogResult.Yes)
                {
                    int importID = int.Parse(txtImpID.Text.Trim());
                    bool isDeleted = importService.DeleteImport(importID);

                    if (isDeleted)
                    {
                        MessageBox.Show($"Import record {importID} was deleted!", "Delete Import Record", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        BindDataToDataGridView();
                    }
                    else
                    {
                        MessageBox.Show($"Failed to delete Import record {importID}.", "Delete Import Record", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        private void btnNew_Click(object sender, EventArgs e)
        {
            if (importDetailsTable != null)
            {
                importDetailsTable.Clear();
            }
            BindDataToDataGridView();
            dgvImportBook.ClearSelection();
            btnDeleteDetail.Enabled = false;
            btnUpdateDetail.Enabled = false;
            cboStaffID.Enabled = true;
            cboSupplierID.Enabled = true;
            isInsertButtonClicked = true;
            Helper.ClearControls(this);
            dtpImpDate.Value = DateTime.Now;
        }
        private void DisplayImport(DataRow row)
        {
            txtImpID.Text = row["ImportID"].ToString();
            dtpImpDate.Value = DateTime.Parse(row["ImportDate"].ToString());
            txtTotalAmount.Text = row["TotalAmount"] != DBNull.Value ? ((decimal)row["TotalAmount"]).ToString("F2") : "0.00";
            cboSupplierID.Text = row["SupplierID"].ToString();
            txtSupplierName.Text = row["SupplierName"].ToString();
            cboStaffID.Text = row["StaffID"].ToString();
            txtStaffName.Text = row["StaffName"].ToString();
            cboBookID.Text = row["BookCode"].ToString();
            txtBookTitle.Text = row["BookTitle"].ToString();
            txtQuantity.Text = row["ImportQty"].ToString();
            txtUnitPrice.Text = ((decimal)row["UnitPrice"]).ToString("F2");
            txtAmount.Text = ((decimal)row["Amount"]).ToString("F2");
        }
        private void dgvImportBook_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            Helper.AttachNavigationEvents(dgvImportBook);
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                dgvImportBook.SelectionChanged += dgvImpDetail_SelectionChanged;
                dgvImpDetail_SelectionChanged(sender, e);
            }
            btnDeleteDetail.Enabled = true;
            btnUpdateDetail.Enabled = true;
        }

        private void dgvImpDetail_SelectionChanged(object sender, EventArgs e)
        {
            btnDeleteDetail.Enabled = true;
            btnUpdateDetail.Enabled = true;
            if (dgvImportBook.SelectedRows.Count > 0)
            {
                if (isInsertButtonClicked == true)
                {
                    DataGridViewRow selectedRow = dgvImportBook.SelectedRows[0];
                    DataRowView rowView = selectedRow.DataBoundItem as DataRowView;

                    if (rowView != null)
                    {
                        DataRow row = rowView.Row;
                        DisplayImport(row);
                        StoreOriginalData();
                    }
                }
                else
                {
                    btnUpdateDetail.Enabled = true;
                    btnDeleteDetail.Enabled = true;
                    DataGridViewRow selectedRow = dgvImportBook.SelectedRows[0];
                    cboBookID.Text = selectedRow.Cells[0].Value.ToString();
                    txtBookTitle.Text = selectedRow.Cells[1].Value.ToString();
                    txtQuantity.Text = selectedRow.Cells[2].Value.ToString();
                    txtUnitPrice.Text = selectedRow.Cells[3].Value.ToString();
                    txtAmount.Text = selectedRow.Cells[4].Value.ToString();
                    StoreImportDetail();
                }
            }
        }

        private void cboSupplierID_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cboSupplierID.SelectedValue != null)
            {
                DataRowView selectdRow = (DataRowView)cboSupplierID.SelectedItem;
                string supplierName = selectdRow["SupplierName"].ToString();
                txtSupplierName.Text = supplierName;
            }

        }

        private void cboStaffID_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboStaffID.SelectedValue != null)
            {
                DataRowView selectedRow = (DataRowView)cboStaffID.SelectedItem;
                string staffName = selectedRow["StaffName"].ToString();
                txtStaffName.Text = staffName;
            }
        }

        private void CalculateAmount()
        {
            if (int.TryParse(txtQuantity.Text, out int bookQty) && decimal.TryParse(txtUnitPrice.Text, out decimal unitPrice))
            {
                decimal amount = bookQty * unitPrice;
                txtAmount.Text = amount.ToString("0.00");
            }
            else
            {
                txtAmount.Clear();
            }
        }
        private void txtQuantity_TextChanged(object sender, EventArgs e)
        {
            CalculateAmount();
        }

        private void txtUnitPrice_TextChanged(object sender, EventArgs e)
        {
            CalculateAmount();
        }

        private void cboSupplierID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.PageDown)
            {
                cmbSupID_Leave(sender, e);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void cboBookID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.PageDown)
            {
                cmbBCode_Leave(sender, e);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void cboBookID_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboBookID.SelectedValue != null)
            {
                DataRowView selectedRow = (DataRowView)cboBookID.SelectedItem;
                string bookTilte = selectedRow["BookTitle"].ToString();
                txtBookTitle.Text = bookTilte;
            }
            txtUnitPrice.Text = "";
            txtQuantity.Text = "";
            txtAmount.Text = "";
        }

        private void cmbBCode_Leave(object sender, EventArgs e)
        {
            bool isValidate = Helper.ValidateAndFetchData(cboBookID, txtBookTitle, "BookCode", "BookTitle");
            if (!isValidate)
            {
                //FormBook book = new FormBook();
                //book.ShowDialog();
                LoadBookCodeCmb();
                cboBookID.SelectedIndex = (cboBookID.Items.Count) - 1;
            }
        }

        private void cmbSupID_Leave(object sender, EventArgs e)
        {
            bool isValidate = Helper.ValidateAndFetchData(cboSupplierID, txtSupplierName, "SupplierID", "SupplierName");
            if (!isValidate)
            {
                //FormSupplier supplier = new FormSupplier();
                //supplier.ShowDialog();
                LoadSupplierCmb();
                cboSupplierID.SelectedIndex = (cboSupplierID.Items.Count) - 1;
            }
        }

        private void txtImportSearch_TextChanged(object sender, EventArgs e)
        {
            int importID;
            if (!string.IsNullOrEmpty(txtImportSearch.Text))
            {
                if (int.TryParse(txtImportSearch.Text.Trim(), out importID))
                {
                    string query = "SELECT * FROM fnSearchImportByImportID(@ImportID)";
                    DataTable resultTable = Helper.Search(query, "@ImportID", importID);
                    dgvImportBook.DataSource = null;
                    dgvImportBook.DataSource = resultTable;
                }
                else
                {
                    return;
                }
            }
            else
            {
                Clear(sender, e);
            }
        }

        private void txtImportSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.PageDown)
            {
                if (!string.IsNullOrEmpty(txtImportSearch.Text))
                {
                    int importID;
                    if (int.TryParse(txtImportSearch.Text.Trim(), out importID))
                    {
                        string query = "SELECT * FROM fnSearchImportByImportID(@ImportID)";
                        DataTable resultTable = Helper.Search(query, "@ImportID", importID);

                        if (resultTable != null && resultTable.Rows.Count > 0)
                        {
                            dgvImportBook.DataSource = null;
                            dgvImportBook.DataSource = resultTable;
                        }
                        else
                        {
                            MessageBox.Show($"No records found for the provided Import ID {importID}.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Clear(sender, e);
                            return;
                        }
                    }
                    else
                    {
                        MessageBox.Show("Please enter a valid integer value for Import ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    Clear(sender, e);
                }
                e.SuppressKeyPress = true;
            }
        }
        private void EnableControl()
        {
            cboStaffID.Enabled = true;
            cboSupplierID.Enabled = true;
            cboBookID.Enabled = true;
            dgvImportBook.Enabled = true;
            dtpImpDate.Enabled = true;
            btnImportDetailInsert.Enabled = true;
            btnInsert.Enabled = true;
            btnUpdate.Enabled = true;
        }
        protected override void Clear(object sender, EventArgs e)
        {
            if (importDetailsTable != null)
            {
                importDetailsTable.Clear();
            }

            RefreshDataGridView();
            BindDataToDataGridView();
            dtpImpDate.Value = DateTime.Now;
            dgvImportBook.ClearSelection();
            EnableControl();
            cboBookID.SelectedIndex = -1;
            cboSupplierID.SelectedIndex = -1;
            cboStaffID.SelectedIndex = -1;
            btnUpdateDetail.Enabled = false;
            btnDeleteDetail.Enabled = false;
            base.Clear(sender, e);
        }
        //pr
        protected override void CancelData()
        {
            // Populate text boxes with the book data
            dtpImpDate.Value = _imp.ImportDate;
            txtTotalAmount.Text = _imp.TotalAmount.ToString();
            cboSupplierID.Text = _imp.SupplierID.ToString();
            txtSupplierName.Text = _imp.SupplierName.ToString();
            cboStaffID.Text = _imp.StaffID.ToString();
            txtStaffName.Text = _imp.StaffName.ToString();
            CancelDetail();

            // Optionally, make txtBookCode readonly if it shouldn't be edited
            txtImpID.ReadOnly = true;
        }
        protected override void CancelDetail()
        {
            cboBookID.Text = _impD.BookCode.ToString();
            txtBookTitle.Text = _impD.BookTitle.ToString();
            txtUnitPrice.Text = _impD.UnitPrice.ToString("F2");
            txtQuantity.Text = _impD.ImportQty.ToString();
            txtAmount.Text = _impD.Amount.ToString();
        }
    }
}
