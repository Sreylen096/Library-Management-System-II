using System;
using System.Data;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using ProjectLibrary.Repositories;
using ProjectLibrary.Models;
using ProjectLibrary.Services;
using ProjectLibrary.Shares;

namespace ProjectLibrary.Forms.Book
{
    public partial class FormBorrowBook : BaseFormCRUD
    {
        protected override Guna2TextBox IdentifierText => txtBorrowID;
        private Borrow borrowOriginal;
        private BorrowDetail borrowDetailOriginal;
        private BorrowService borrowService = new BorrowService();
        private bool isInsertButtonClicked = true;
        private DataTable borrowDetailsTable;
        private DataTable searchBorrow;
        private BindingSource borrowBindingSource = new BindingSource();
        private int borrowedBookCountInSession = 0;
        public FormBorrowBook()
        {
            InitializeComponent();
            InitializeBookDetailsTable();
            BindDataToDataGridView();
            Helper.AttachNavigationEvents(this);
        }
        private void StoreOriginalData()
        {
            if (borrowOriginal == null)
            {
                borrowOriginal = new Borrow(); // Replace 'Import' with the actual type of _imp
            }

            StoreOriginalBorrowDetial();
            borrowOriginal.BorrowDate = dpBorrowDate.Value;
            borrowOriginal.MemberID = int.Parse(cboMemberID.Text);
            borrowOriginal.MemberName = txtMemberName.Text;
            borrowOriginal.StaffID = short.Parse(cboStaffID.Text);
            borrowOriginal.StaffName = txtStaffName.Text;

            txtBorrowID.ReadOnly = true;
        }
        private void StoreOriginalBorrowDetial()
        {
            if (borrowDetailOriginal == null)
            {
                borrowDetailOriginal = new BorrowDetail();
            }
            borrowDetailOriginal.BookCode = int.Parse(cboBookCode.Text);
            borrowDetailOriginal.BookTitle = txtBookTitle.Text;
            borrowDetailOriginal.DueDate = dpDueDate.Value;
        }
        private void FormBorrowBook_Load(object sender, EventArgs e)
        {
            LoadMemberCmb();
            LoadStaffCmb();
            LoadBookCodeCmb();

            dgvBorrowBook.AutoGenerateColumns = false;
            dgvBorrowBook.Columns.Clear();

            dgvBorrowBook.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "លេខកូដសៀវភៅ", DataPropertyName = "BookCode" });
            dgvBorrowBook.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "ចំណងជើងសៀវភៅ", DataPropertyName = "BookTitle" });
            dgvBorrowBook.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "ថ្ងៃខ្ចីសៀវភៅ", DataPropertyName = "BorrowDate" });
            dgvBorrowBook.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "ថ្ងៃសងសៀវភៅ", DataPropertyName = "DueDate" });


            dgvBorrowBook.ClearSelection();
            dpBorrowDate.Value = DateTime.Now;
            dpDueDate.Value = DateTime.Now;
            txtMemberName.TextChanged += txtMemberName_TextChanged;
            cboBookCode.TextChanged += cmbBCode_TextChanged;
            Clear(sender, e);
        }
        private void LoadMemberCmb()
        {
            string query = "SELECT * FROM vGetMemberIDName";
            Helper.LoadCombobox(query, "MemberID", "MemberID", cboMemberID);
        }
        private void LoadStaffCmb()
        {
            string query = "SELECT * FROM vGetStaffIDNamePosition";
            Helper.LoadCombobox(query, "StaffID", "StaffID", cboStaffID);
        }
        private void LoadBookCodeCmb()
        {
            string query = "SELECT * FROM vGetBookTitle";
            Helper.LoadCombobox(query, "BookCode", "BookCode", cboBookCode);

        }
        private void InitializeBookDetailsTable()
        {
            borrowDetailsTable = new DataTable();
            borrowDetailsTable.Columns.Add("BookCode", typeof(int));
            borrowDetailsTable.Columns.Add("BookTitle", typeof(string));
            borrowDetailsTable.Columns.Add("BorrowDate", typeof(DateTime));
            borrowDetailsTable.Columns.Add("DueDate", typeof(DateTime));
        }
        private void AddBorrowDetail(BorrowDetail bd)
        {
            DataRow row = borrowDetailsTable?.NewRow();
            if (bd?.BookCode != null)
                row["BookCode"] = bd.BookCode;
            else
                row["BookCode"] = DBNull.Value;

            // BookTitle
            if (bd?.BookTitle != null)
                row["BookTitle"] = bd.BookTitle;
            else
                row["BookTitle"] = DBNull.Value;

            // BorrowDate
            if (bd?.BorrowDate != null)
                row["BorrowDate"] = bd.BorrowDate;
            else
                row["BorrowDate"] = DBNull.Value;
            // DueDate
            if (bd?.DueDate != null)
                row["DueDate"] = bd.DueDate;
            else
                row["DueDate"] = DBNull.Value;

            borrowDetailsTable?.Rows.Add(row);
            RefreshDataGridView();
        }
        private void BindDataToDataGridView()
        {
            string query = "SELECT * FROM vBorrowDetails;";
            //DataTable dataTable = Borrow.GetBorrowDetails(query);
            DataTable dataTable = borrowService.GetBorrowDetails(query);
            dgvBorrowBook.DataSource = dataTable;
        }
        private BorrowDetail CreateBorrowDetail()
        {
            int bCode;
            if (cboBookCode.Text == DBNull.Value.ToString() || string.IsNullOrWhiteSpace(cboBookCode.Text))
            {
                MessageBox.Show("Please enter a book Code.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
            else if (!int.TryParse(cboBookCode.Text, out bCode))
            {
                MessageBox.Show("Invalid Book Code. Please enter a valid integer value.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
            string bTitle = txtBookTitle.Text;
            if (string.IsNullOrWhiteSpace(bTitle))
            {
                MessageBox.Show("Please enter a book title.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
            DateTime dueDate = dpDueDate.Value;
            DateTime borrowDate = dpBorrowDate.Value;
            return new BorrowDetail
            {
                BookCode = bCode,
                BookTitle = bTitle,
                BorrowDate = borrowDate,
                DueDate = dueDate
            };
        }

        private Borrow CreateBorrow()
        {
            DateTime borrowDate;
            if (!DateTime.TryParse(dpBorrowDate.Value.ToString(), out borrowDate))
            {
                MessageBox.Show("Invalid Borrow Date.");
                return null;
            }

            int memberID;
            if (string.IsNullOrWhiteSpace(cboMemberID.Text) || !int.TryParse(cboMemberID.Text, out memberID))
            {
                MessageBox.Show("Invalid Member ID.");
                return null;
            }

            short staffID;
            if (string.IsNullOrWhiteSpace(cboStaffID.Text) || cboStaffID.SelectedValue == null || cboStaffID.SelectedValue == DBNull.Value || !short.TryParse(cboStaffID.SelectedValue.ToString(), out staffID))
            {
                MessageBox.Show("Invalid Staff ID.");
                return null;
            }

            string staffName = txtStaffName.Text;
            //string staffPosition = txtStaffPosition.Text;
            string memberName = txtMemberName.Text;
            return new Borrow
            {
                BorrowDate = borrowDate,
                MemberID = memberID,
                StaffID = staffID,
                StaffName = staffName,
                //staffPosition = staffPosition,
                MemberName = memberName
            };
        }

        private void RefreshDataGridView()
        {
            dgvBorrowBook.DataSource = null;
            dgvBorrowBook.DataSource = borrowDetailsTable;
        }
        private void cboBookCode_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboBookCode.SelectedValue != null)
            {
                DataRowView selectedRow = (DataRowView)cboBookCode.SelectedItem;
                string bookTilte = selectedRow["BookTitle"].ToString();
                txtBookTitle.Text = bookTilte;
            }
        }
        private void cboMemberID_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboMemberID.SelectedValue != null)
            {
                //int selectedMemberID = (int)cboMemberID.SelectedValue;
                DataRowView selectedRow = (DataRowView)cboMemberID.SelectedItem;
                string memberName = selectedRow["MemberName"].ToString();
                txtMemberName.Text = memberName;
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
        private void dgvBorrowBook_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            Helper.AttachNavigationEvents(dgvBorrowBook);
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                dgvBorrowBook.SelectionChanged += dgvBorrowBook_SelectionChanged;
                dgvBorrowBook_SelectionChanged(sender, e);
            }
            //StoreOriginalData();
        }
        private void dgvBorrowBook_SelectionChanged(object sender, EventArgs e)
        {
            btnUpdateDetail.Enabled = true;
            btnDeleteDetail.Enabled = true;
            if (dgvBorrowBook.SelectedRows.Count > 0)
            {
                if (isInsertButtonClicked == true)
                {
                    DataGridViewRow selectedRow = dgvBorrowBook.SelectedRows[0];
                    DataRowView rowView = selectedRow.DataBoundItem as DataRowView;

                    if (rowView != null)
                    {
                        DataRow row = rowView.Row;
                        DisplayBorrow(row);
                        StoreOriginalData();
                    }
                }
                else
                {
                    DataGridViewRow selectedRow = dgvBorrowBook.SelectedRows[0];
                    txtBookTitle.Text = selectedRow.Cells[1].Value.ToString();
                    cboBookCode.Text = selectedRow.Cells[0].Value.ToString();
                    dpDueDate.Value = Convert.ToDateTime(selectedRow.Cells[3].Value);
                    StoreOriginalBorrowDetial();
                }
                //StoreOriginalData();
            }
        }
        private void DisplayBorrow(DataRow row)
        {
            txtBorrowID.Text = row[0].ToString();
            dpBorrowDate.Value = DateTime.Parse(row["BorrowDate"].ToString());
            cboMemberID.Text = row["MemberID"].ToString();
            txtMemberName.Text = row["MemberName"].ToString();
            cboStaffID.Text = row["StaffID"].ToString();
            txtStaffName.Text = row["StaffName"].ToString();
            //txtStaffPosition.Text = row["StaffPosition"].ToString();
            txtBookTitle.Text = row["BookTitle"].ToString();
            cboBookCode.Text = row["BookCode"].ToString();
            dpDueDate.Value = DateTime.Parse(row["DueDate"].ToString());
        }
        private void txtBorrowSearch_TextChanged(object sender, EventArgs e)
        {
            int borrowID;
            if (string.IsNullOrEmpty(txtBorrowSearch.Text.Trim()))
            {
                BindDataToDataGridView();
                Clear(sender, e);
                return;
            }
            if (int.TryParse(txtBorrowSearch.Text.Trim(), out borrowID))
            {
                string query = "SELECT * FROM fnSearchBorrowByBorrowID(@BorrowID)";
                searchBorrow = Helper.Search(query, "@BorrowID", borrowID); ;
                //DataTable resultTable = Helper.SearchByID(query, "@BorrowID", borrowID);
                dgvBorrowBook.DataSource = null;
                dgvBorrowBook.DataSource = searchBorrow;
            }
        }

        private void txtBorrowSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                int borrowID;
                if (int.TryParse(txtBorrowSearch.Text.Trim(), out borrowID))
                {
                    string query = "SELECT * FROM fnSearchBorrowByBorrowID(@BorrowID)";
                    DataTable resultTable = Helper.Search(query, "@BorrowID", borrowID);

                    if (resultTable != null && resultTable.Rows.Count > 0)
                    {
                        dgvBorrowBook.DataSource = null;
                        dgvBorrowBook.DataSource = resultTable;
                    }
                    else
                    {
                        MessageBox.Show($"No records found for the provided Borrow ID {borrowID}.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Clear(sender, e); return;
                    }
                }
                else
                {
                    MessageBox.Show("Please enter a valid integer value for Borrow ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                e.SuppressKeyPress = true;
            }
        }

        private void cboMemberID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.PageDown)
            {
                cboMemberID_Leave(sender, e);
                e.SuppressKeyPress = true;
            }
        }
        private void EnableControl()
        {
            cboStaffID.Enabled = true;
            cboMemberID.Enabled = true;
            cboBookCode.Enabled = true;
            dgvBorrowBook.Enabled = true;
            dpBorrowDate.Enabled = true;
            dpDueDate.Enabled = true;
            btnBorrowDetailInsert.Enabled = true;
            btnUpdateDetail.Enabled = true;
            btnInsert.Enabled = true;
            btnUpdate.Enabled = true;
        }
        private void btnInsert_Click(object sender, EventArgs e)
        {
            Borrow borrow = CreateBorrow();
            if (borrowBindingSource.Current == null)
            {
                MessageBox.Show("Please enter borrow details first.");
                return;
            }

            if (borrow != null)
            {
                if (borrowDetailsTable?.Rows.Count == 0)
                {
                    MessageBox.Show("Please insert at least one book detail.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int rowsAffected;
                // Insert the borrow record with details using the BorrowService
                int borrowID = borrowService.InsertBorrowWithDetails(borrow, borrowDetailsTable, out rowsAffected);

                MessageBox.Show($"Borrow record created with ID: {borrowID}. Rows affected: {rowsAffected}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Reset the form and UI state
                borrowDetailsTable.Clear();
                borrowBindingSource.ResetBindings(false);
                BindDataToDataGridView();

                cboStaffID.Enabled = true;
                cboMemberID.Enabled = true;
                Helper.ClearControls(this);
                cboStaffID.SelectedIndex = -1;
                cboMemberID.SelectedIndex = -1;
                dgvBorrowBook.ClearSelection();

                // Reset the buttons and state
                isInsertButtonClicked = true;
                btnDeleteDetail.Enabled = false;
                btnUpdateDetail.Enabled = false;
            }
        }
        private void btnBorrowDetailInsert_Click(object sender, EventArgs e)
        {
            isInsertButtonClicked = true;
            if (!int.TryParse(cboMemberID.Text.Trim(), out int memberID))
            {
                MessageBox.Show("Please enter a valid Member ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cboMemberID.Focus();
                return;
            }

            // Get the count of borrowed books from the database
            int borrowedBookCountFromDatabase = BorrowRepository.GetBorowedBookCount(memberID);

            // Calculate the total number of borrowed books
            int totalBorrowedBooks = borrowedBookCountFromDatabase + borrowedBookCountInSession;

            // Check if the member has reached the borrow limit
            if (totalBorrowedBooks > 5)
            {
                MessageBox.Show("Member has reached the borrow limit and cannot borrow more items.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cboMemberID.Focus();
                isInsertButtonClicked = false;
                return;
            }
            /////////////////////////////////////////////////////////////////////////
            BorrowDetail borrowDetail = CreateBorrowDetail();

            if (borrowDetail == null)
                return;
            if (borrowDetailsTable == null)
            {
                InitializeBookDetailsTable();
            }
            if (Helper.IsBookAlreadyInDetails(borrowDetail.BookCode, borrowDetailsTable))
            {
                isInsertButtonClicked = false;
                MessageBox.Show("This book has already been added to the borrow details.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(txtBorrowID.Text))
            {
                bool hasBook = Helper.MemberHasBook(memberID, borrowDetail.BookCode);

                if (hasBook)
                {
                    isInsertButtonClicked = false;
                    MessageBox.Show("The member already has this book borrowed.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                isInsertButtonClicked = false;
                AddBorrowDetail(borrowDetail);

                borrowedBookCountInSession++;
                borrowBindingSource.DataSource = borrowDetailsTable;

                RefreshDataGridView();
                cboStaffID.Enabled = false;
                cboMemberID.Enabled = false;
                btnUpdateDetail.Enabled = true;
                btnDeleteDetail.Enabled = true;
            }
            else
            {
                MessageBox.Show("You can not add more item to existed data in database. \n Please contact your IT department to sovle problem.", "Wanning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            isInsertButtonClicked = false;
        }
        private void UpdateBorrowDetail(BorrowDetail borrowData)
        {
            try
            {
                borrowData = CreateBorrowDetail();

                if (borrowData != null)
                {
                    if (string.IsNullOrEmpty(txtBorrowID.Text.Trim()))
                    {
                        DataRow[] rows = borrowDetailsTable.Select($"BookCode = {borrowData.BookCode}");
                        if (rows.Length > 0)
                        {
                            DataRow row = rows[0];

                            row["BookTitle"] = borrowData.BookTitle ?? (object)DBNull.Value;
                            row["DueDate"] = borrowData.DueDate;

                            RefreshDataGridView();
                        }
                        else
                        {
                            MessageBox.Show("Book not found in the details table.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else
                    {
                        //bool isUpdateDetail = borrowService.UpdateBorrowDetail(borrowData);
                        //if (isUpdateDetail)
                        //{
                        //    MessageBox.Show("BorrowDetail was updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        //}
                        //MessageBox.Show("You can not update item to existed data in database. \n Please contact your IT Department to update.", "Wanning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
            btnUpdateDetail.Enabled = false;
        }
        private void btnUpdateDetail_Click(object sender, EventArgs e)
        {
            isInsertButtonClicked = false;
            BorrowDetail borrowDetail = CreateBorrowDetail();
            if (borrowDetail == null)
                return;
            //UpdateBorrowDetail(borrowDetail);
            if (!string.IsNullOrEmpty(txtBorrowID.Text.Trim()))
            {
                borrowDetail.BorrowId = int.Parse(txtBorrowID.Text);
                bool isUpdateDetail = borrowService.UpdateBorrowDetail(borrowDetail);
                if (isUpdateDetail)
                {
                    MessageBox.Show("BorrowDetail was updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _isSaving = true;
                }
                BindDataToDataGridView();
            }
            else
            {
                UpdateBorrowDetail(borrowDetail);
                RefreshDataGridView();
            }
            cboStaffID.Enabled = false;
            cboMemberID.Enabled = false;
            isInsertButtonClicked = false;
        }
        private void btnDeleteDetail_Click(object sender, EventArgs e)
        {
            try
            {
                int bc, borrowID;
                if (!int.TryParse(cboBookCode.Text, out bc))
                {
                    MessageBox.Show("Invalid BookCode. Please enter a valid number.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var confirmResult = MessageBox.Show("Are you sure you want to delete this borrow record?",
                                                    "Confirm Delete",
                                                    MessageBoxButtons.YesNo,
                                                    MessageBoxIcon.Question);

                if (confirmResult == DialogResult.Yes)
                {
                    if (!string.IsNullOrEmpty(txtBorrowID.Text.Trim()))
                    {
                        if (!int.TryParse(txtBorrowID.Text, out borrowID))
                        {
                            MessageBox.Show("Invalid BorrowID. Please enter a valid number.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        DeleteFromDatabase(borrowID, bc);
                        BindDataToDataGridView();
                    }
                    else
                    {
                        DeleteFromDetails(bc);
                    }
                    btnDeleteDetail.Enabled = false;
                    isInsertButtonClicked = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void DeleteFromDetails(int bc)
        {
            if (!Helper.IsBookAlreadyInDetails(bc, borrowDetailsTable))
            {
                MessageBox.Show("This Book Code didn't exist in the import details list.", "Invalid", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cboBookCode.Focus();
                return;
            }

            if (dgvBorrowBook.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a row to delete.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int bookCode = Convert.ToInt32(dgvBorrowBook.SelectedRows[0].Cells[0].Value);
            DataRow[] rowsToDelete = borrowDetailsTable.Select($"BookCode = {bookCode}");

            if (rowsToDelete.Length > 0)
            {
                foreach (var row in rowsToDelete)
                {
                    borrowDetailsTable.Rows.Remove(row);
                }
                RefreshDataGridView();
                MessageBox.Show("Row deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("BookCode not found in the import details list.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void DeleteFromDatabase(int borrowID, int bc)
        {
            bool isDeletedFromDatabase = borrowService.DeleteBorrowDetail(borrowID, bc);
            string message = isDeletedFromDatabase
                ? "Row deleted from database successfully."
                : "Error deleting from database.";
            MessageBox.Show(message, isDeletedFromDatabase ? "Success" : "Error", MessageBoxButtons.OK, isDeletedFromDatabase ? MessageBoxIcon.Information : MessageBoxIcon.Error);
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtBorrowSearch.Text))
            {
                Helper.ShowMessage("Please input BorrowID to Update !!!", "Update Borrow", txtBorrowSearch);
                return;
            }
            Borrow borrow = CreateBorrow();
            int borrowID;

            // Validate the BorrowID input
            if (!int.TryParse(txtBorrowID.Text, out borrowID) || string.IsNullOrWhiteSpace(txtBorrowID.Text.Trim()))
            {
                MessageBox.Show("Invalid BorrowID. Please enter a valid number.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Set the BorrowID and validate if Borrow object is created successfully
            borrow.BorrowID = borrowID;
            if (borrow != null)
            {
                // Use the BorrowService to update the borrow record
                bool isSuccess = borrowService.UpdateBorrow(borrow);

                // Provide feedback to the user based on success or failure
                if (isSuccess)
                {
                    MessageBox.Show($"Borrow record updated with ID: {borrowID}.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _isSaving = true;
                }
                else
                {
                    MessageBox.Show($"Error updating Borrow Record with ID: {borrowID}.", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                // Refresh the data grid view and bindings
                borrowBindingSource.ResetBindings(false);
                BindDataToDataGridView();
            }

            // Reset UI elements to their initial state
            cboStaffID.Enabled = true;
            cboMemberID.Enabled = true;
            Helper.ClearControls(this);
            cboStaffID.SelectedIndex = -1;
            cboMemberID.SelectedIndex = -1;
            dgvBorrowBook.ClearSelection();

            isInsertButtonClicked = true;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtBorrowSearch.Text.Trim()))
            {
                MessageBox.Show("Please Search BorrowID to delete !!!", "Error Deleting", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!string.IsNullOrEmpty(txtBorrowID.Text.Trim()))
            {
                var confirmResult = MessageBox.Show("Are you sure you want to delete this borrow record?",
                                                    "Confirm Delete",
                                                    MessageBoxButtons.YesNo,
                                                    MessageBoxIcon.Question);

                if (confirmResult == DialogResult.Yes)
                {
                    int borrowID = int.Parse(txtBorrowID.Text.Trim());
                    borrowService.DeleteBorrow(borrowID);
                    MessageBox.Show($"Borrow record {borrowID} was deleted !!!", "Delete Borrow Record", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    BindDataToDataGridView();
                }
            }
        }

        private void cboMemberID_Leave(object sender, EventArgs e)
        {
            Helper.ValidateAndFetchData(cboMemberID, txtMemberName, "MemberID", "MemberName");
        }

        private void cboBookCode_Leave(object sender, EventArgs e)
        {
            Helper.ValidateAndFetchData(cboBookCode, txtBookTitle, "BookCode", "BookTitle");
        }

        private void txtMemberName_TextChanged(object sender, EventArgs e)
        {
            cmbBCode_TextChanged(sender, e);
        }

        private void cmbBCode_TextChanged(object sender, EventArgs e) { }
        protected override void Clear(object sender, EventArgs e)
        {
            if (borrowDetailsTable != null)
            {
                borrowDetailsTable.Clear();
            }

            RefreshDataGridView();
            BindDataToDataGridView();
            dpBorrowDate.Value = DateTime.Now;
            dpDueDate.Value = DateTime.Now;
            dgvBorrowBook.ClearSelection();
            EnableControl();
            isInsertButtonClicked = true;
            btnUpdateDetail.Enabled = false;
            btnDeleteDetail.Enabled = false;
            base.Clear(sender, e);
            cboBookCode.SelectedIndex = -1;
            cboMemberID.SelectedIndex = -1;
            cboStaffID.SelectedIndex = -1;
        }
        protected override void CancelData()
        {
            dpBorrowDate.Value = borrowOriginal.BorrowDate;
            cboMemberID.Text = borrowOriginal.MemberID.ToString();
            txtMemberName.Text = borrowOriginal.MemberName;
            cboStaffID.Text = borrowOriginal.StaffID.ToString();
            txtStaffName.Text = borrowOriginal.StaffName;
            CancelDetail();
            cboBookCode.SelectedIndex = -1;
            cboMemberID.SelectedIndex = -1;
            cboStaffID.SelectedIndex = -1;
            txtBorrowID.ReadOnly = true;
        }
        protected override void CancelDetail()
        {
            cboBookCode.Text = borrowDetailOriginal.BookCode.ToString();
            txtBookTitle.Text = borrowDetailOriginal.BookTitle;
            dpDueDate.Value = borrowDetailOriginal.DueDate;
        }
    }
}
