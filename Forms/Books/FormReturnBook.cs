using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using ProjectLibrary.Fine;
using ProjectLibrary.Forms.Invoices;
using ProjectLibrary.Models;
using ProjectLibrary.Services;
using ProjectLibrary.Shares;

namespace ProjectLibrary.Forms.Book
{
    public partial class FormReturnBook : BaseFormCRUD
    {
        protected override Guna2TextBox IdentifierText => txtReturnID;
        private Return _return;
        private ReturnDetail _returnDetail; // Store the book data
        private  readonly ReturnService returnService = new ReturnService();
        private bool isInsertButtonClicked = true;
        private bool isCalculatingFine = false;
        private DataTable returnDetailsTable;
        private BindingSource borrowBindingSource = new BindingSource();
        public FormReturnBook()
        {
            InitializeComponent();
            InitializeReturnDetailsTable();
            BindDataToDataGridView();
        }
        private void FormReturnBook_Load(object sender, EventArgs e)
        {
            LoadMemberCmb();
            LoadStaffCmb();
            LoadBookCmb();
            cboStaffID.Refresh();
            dpReturnDetailDueDate.ValueChanged += (s, args) => ShowFineAmount();
            cbRipped.CheckedChanged += (s, args) => ShowFineAmount();
            //cboBorrowID.SelectedIndexChanged += (s, args) => ShowFineAmount();
            txtBorrowID.TextChanged += (s, args) => ShowFineAmount();
            txtBookCode.TextChanged += (s, args) => ShowFineAmount();


            dgvReturnBook.AutoGenerateColumns = false;
            dgvReturnBook.Columns.Clear();
            dgvReturnBook.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "លេខកូដខ្ចីសៀវភៅ", DataPropertyName = "BorrowID" });
            dgvReturnBook.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "លេខកូដសៀវភៅ", DataPropertyName = "BookCode" });
            dgvReturnBook.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "ចំណងជើងសៀវភៅ", DataPropertyName = "BookTitle" });
            dgvReturnBook.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "ថ្ងៃខ្ចីសៀវភៅ", DataPropertyName = "BorrowDate" });
            dgvReturnBook.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "ថ្ងៃសងសៀវភៅ", DataPropertyName = "DueDate" });
            dgvReturnBook.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "រហែក/បាត់", DataPropertyName = "Ripped" });
            dgvReturnBook.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "ទឹកប្រាក់ផាកពិន័យ", DataPropertyName = "FineAmount" });


            dgvReturnBook.ClearSelection();
            dpReturnDate.Value = DateTime.Now;
            dpBorrowDate.Value = DateTime.Now;
            dpReturnDetailDueDate.Value = DateTime.Now;
            txtBorrowID.Text = "";
            Clear(sender, e);
            cboMemberID.SelectedIndexChanged += cboMemberID_SelectedIndexChanged;
            dgvReturnBook.SelectionChanged += dgvReturnBook_SelectionChanged;
            btnCancel.Enabled = false;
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
        private void LoadBookCmb()
        {
            string query = "SELECT * FROM vGetBookTitle";
            Helper.LoadCombobox(query, "BookTitle", "BookCode", cboBookTitle);

        }
        private void cboMemberID_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboMemberID.SelectedValue != null)
            {
                int selectedMemberID = (int)cboMemberID.SelectedValue;
                DataRowView selectedRow = (DataRowView)cboMemberID.SelectedItem;
                string memberName = selectedRow["MemberName"].ToString();
                txtMemberName.Text = memberName;
                txtBorrowID.Text = "";

                //PopulateBookTitleComboBox(selectedMemberID);
                //UpdateBookTitles();  // Update book titles
            }
            else
            {
                txtMemberName.Clear();
                txtBorrowID.Text = "";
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

        private void cboBookTitle_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbBookTitle_TextChanged(sender, e);
        }
        private void GetBorrowAndDueDate()
        {
            // Check if either txtBorrowID or txtBookCode is empty
            if (string.IsNullOrEmpty(txtBorrowID.Text) || string.IsNullOrEmpty(txtBookCode.Text))
            {
                // No BorrowID or BookCode provided, exit method
                return;
            }

            // Try parsing BorrowID and BookCode
            if (int.TryParse(txtBorrowID.Text, out int borrowID) && int.TryParse(txtBookCode.Text, out int bookCode))
            {
                // Retrieve the return details using the borrowID and bookCode
                ReturnDetail detail = returnService.GetBorrowAndDueDateByBorrowID(borrowID, bookCode);

                if (detail != null)
                {
                    // Populate the date fields if return details are found
                    dpReturnDetailDueDate.Text = detail.DueDate.ToString("yyyy-MM-dd");
                    dpBorrowDate.Text = detail.BorrowDate.ToString("yyyy-MM-dd");
                }
                else
                {
                    // If no data is found, clear the date fields
                    dpBorrowDate.Text = string.Empty;
                    dpReturnDetailDueDate.Text = string.Empty;
                }
            }
            else
            {
                // Show a warning if BorrowID or BookCode is invalid
                MessageBox.Show("Please enter valid BorrowID and BookCode.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Caculate FineAmount
        //public decimal CalculateFine(int borrowID, int bookCode, DateTime dueDate, DateTime returnDate, bool isRipped)
        //{
        //    decimal fineAmount = 0;
        //    if (isRipped)
        //    {
        //        fineAmount = returnService.GetBookPriceByBookCode(bookCode);
        //    }
        //    else
        //    {
        //        //decimal lateFee = returnService.GetLateFeeByBookCode(bookCode);
        //        decimal lateFee = 1;
        //        if (returnDate <= dueDate)
        //        {
        //            return 0; // No fine if returned on or before the due date
        //        }

        //        int daysLate = (returnDate - dueDate).Days;
        //        fineAmount = daysLate * lateFee;

        //    }
        //    return fineAmount;
        //}
        private void ShowFineAmount()
        {
            //if (isCalculatingFine)
            //    return;

            //isCalculatingFine = true;

            //// Use txtBorrowID.Text for BorrowID and validate the fields
            //if (int.TryParse(txtBorrowID.Text, out int borrowID) &&
            //    int.TryParse(txtBookCode.Text, out int bookCode) &&
            //    DateTime.TryParse(dpReturnDetailDueDate.Text, out DateTime dueDate) &&
            //    DateTime.TryParse(dpReturnDate.Text, out DateTime returnDate))
            //{
            //    try
            //    {
            //        bool isRipped = cbRipped.Checked;
            //        decimal fineAmount = CalculateFine(borrowID, bookCode, dueDate, returnDate, isRipped);
            //        txtFineAmount.Text = fineAmount.ToString("F2");
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show($"Error calculating fine amount: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    }
            //}
            //else
            //{
            //    txtFineAmount.Text = string.Empty; // Clear fine amount if inputs are invalid
            //}

            //isCalculatingFine = false;

            if (isCalculatingFine)
                return;

            isCalculatingFine = true;

            if (int.TryParse(txtBorrowID.Text, out int borrowID) &&
                int.TryParse(txtBookCode.Text, out int bookCode) &&
                DateTime.TryParse(dpReturnDetailDueDate.Text, out DateTime dueDate) &&
                DateTime.TryParse(dpReturnDate.Text, out DateTime returnDate))
            {
                try
                {
                    // Create the base fine calculator
                    IFineCalculator fineCalculator = new BaseFineCalculator();

                    // Apply the ripped book fine if the checkbox is checked
                    if (cbRipped.Checked)
                    {
                        fineCalculator = new RippedBookFineDecorator(fineCalculator, returnService);
                    }

                    // Calculate and display the fine
                    decimal fineAmount = fineCalculator.CalculateFine(borrowID, bookCode, dueDate, returnDate);
                    txtFineAmount.Text = fineAmount.ToString("F2");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error calculating fine amount: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                txtFineAmount.Text = string.Empty;
            }

            isCalculatingFine = false;
        }

        private void InitializeReturnDetailsTable()
        {
            returnDetailsTable = new DataTable();
            returnDetailsTable.Columns.Add("BorrowID", typeof(int));
            returnDetailsTable.Columns.Add("BookCode", typeof(int));
            returnDetailsTable.Columns.Add("BookTitle", typeof(string));
            returnDetailsTable.Columns.Add("BorrowDate", typeof(DateTime));
            returnDetailsTable.Columns.Add("DueDate", typeof(DateTime));
            returnDetailsTable.Columns.Add("Ripped", typeof(bool));
            returnDetailsTable.Columns.Add("FineAmount", typeof(decimal));
        }
        private void AddReturnDetail(ReturnDetail rd)
        {
            DataRow row = returnDetailsTable.NewRow();
            row["BorrowID"] = rd.BorrowID;
            row["BookCode"] = rd.BookCode;
            row["BookTitle"] = rd.BookTitle;
            row["BorrowDate"] = rd.BorrowDate;
            row["DueDate"] = rd.DueDate;
            //row["ReturnDate"] = rd.returnDate;
            row["Ripped"] = rd.CheckRipped;
            row["FineAmount"] = rd.FineAmount;

            returnDetailsTable.Rows.Add(row);
            RefreshDataGridView(); // Assuming this method refreshes the DataGridView
        }
        private void BindDataToDataGridView()
        {
            string query = "SELECT * FROM vReturnDetails;";
            DataTable dataTable = returnService.GetReturnDetails(query);
            dgvReturnBook.DataSource = dataTable;
        }
        private void RefreshDataGridView()
        {
            dgvReturnBook.DataSource = null;
            dgvReturnBook.DataSource = returnDetailsTable;
        }
        private ReturnDetail CreateReturnDetail()
        {
            int borrowID;

            // Check if Borrow ID is valid from the TextBox (txtBorrowID)
            if (string.IsNullOrWhiteSpace(txtBorrowID.Text) || !int.TryParse(txtBorrowID.Text, out borrowID))
            {
                MessageBox.Show("Invalid Borrow ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtBorrowID.Focus();
                return null;
            }

            int bCode;
            // Check if Book Code is valid
            if (string.IsNullOrWhiteSpace(txtBookCode.Text) || !int.TryParse(txtBookCode.Text, out bCode))
            {
                MessageBox.Show("Please enter a valid book code.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtBookCode.Focus();
                return null;
            }

            string bTitle = cboBookTitle.Text;
            // Check if Book Title is valid
            if (string.IsNullOrWhiteSpace(bTitle))
            {
                MessageBox.Show("Please enter a book title.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cboBookTitle.Focus();
                return null;
            }

            DateTime dueDate = dpReturnDetailDueDate.Value;
            DateTime borrowDate = dpBorrowDate.Value;

            bool isRipped = cbRipped.Checked;

            decimal fineAmount = 0;
            // Check if Fine Amount is valid
            if (string.IsNullOrWhiteSpace(txtFineAmount.Text) || !decimal.TryParse(txtFineAmount.Text, out fineAmount))
            {
                MessageBox.Show("Invalid fine amount. Please enter a valid numeric value.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtFineAmount.Focus();
                return null;
            }

            // If ReturnID is empty, create a new ReturnDetail
            if (string.IsNullOrWhiteSpace(txtReturnID.Text) || txtReturnID.Text == DBNull.Value.ToString())
            {
                return new ReturnDetail
                {
                    BorrowID = borrowID,
                    BookCode = bCode,
                    BookTitle = bTitle,
                    BorrowDate = borrowDate,
                    DueDate = dueDate,
                    CheckRipped = isRipped,
                    FineAmount = fineAmount
                };
            }
            else
            {
                int returnID;
                // Check if Return ID is valid
                if (!int.TryParse(txtReturnID.Text, out returnID))
                {
                    MessageBox.Show("Invalid Return ID. Please enter a valid integer value.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return null;
                }

                return new ReturnDetail
                {
                    ReturnID = returnID,
                    BorrowID = borrowID,
                    BookCode = bCode,
                    BookTitle = bTitle,
                    BorrowDate = borrowDate,
                    DueDate = dueDate,
                    CheckRipped = isRipped,
                    FineAmount = fineAmount
                };
            }
        }
        private Return CreateReturn()
        {
            DateTime returnDate = dpReturnDate.Value;

            int memberID;
            if (cboMemberID.SelectedValue == null || cboMemberID.SelectedValue == DBNull.Value || !int.TryParse(cboMemberID.Text.ToString(), out memberID))
            {
                MessageBox.Show("Invalid Member ID.");
                cboMemberID.Focus();
                return null;
            }

            short staffID;
            if (cboStaffID.SelectedValue == null || cboStaffID.SelectedValue == DBNull.Value || !short.TryParse(cboStaffID.Text.ToString(), out staffID))
            {
                MessageBox.Show("Invalid Staff ID.");
                cboStaffID.Focus();
                return null;
            }
            return new Return
            {
                ReturnDate = returnDate,
                MemberID = memberID,
                StaffID = staffID
            };
        }
        private void dgvReturnBook_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            Helper.AttachNavigationEvents(dgvReturnBook);
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                cboBookTitle.DropDownStyle = ComboBoxStyle.DropDown;
                dgvReturnBook.SelectionChanged += dgvReturnBook_SelectionChanged;
                //dgvReturnBook_SelectionChanged(sender, e);
                //cboBookTitle.DropDownStyle = ComboBoxStyle.DropDownList;
                btnCancel.Enabled = true;
            }
            //StoreOriginalReturnData();
        }
        private void DisplayReturn(DataRow row)
        {
            // Set ReturnID and other details
            txtReturnID.Text = row[0].ToString();
            dpReturnDate.Value = DateTime.Parse(row["ReturnDate"].ToString());
            cboMemberID.Text = row["MemberID"].ToString();
            txtMemberName.Text = row["MemberName"].ToString();
            cboStaffID.Text = row["StaffID"].ToString();
            txtStaffName.Text = row["StaffName"].ToString();

            // Set the BorrowID directly into a TextBox
            txtBorrowID.Text = row["BorrowID"].ToString();

            // Set Book details
            txtBookCode.Text = row["BookCode"].ToString();
            cboBookTitle.Text = row["BookTitle"].ToString();

            // Set BorrowDate and DueDate
            dpBorrowDate.Value = DateTime.Parse(row["BorrowDate"].ToString());
            dpReturnDetailDueDate.Value = DateTime.Parse(row["DueDate"].ToString());

            // Set FineAmount
            txtFineAmount.Text = row["FineAmount"] != DBNull.Value
                ? ((decimal)row["FineAmount"]).ToString("F2")
                : "0.00";

            // Set Ripped checkbox if column exists
            if (row.Table.Columns.Contains("Ripped") && row["Ripped"] != DBNull.Value)
            {
                cbRipped.Checked = Convert.ToBoolean(row["Ripped"]);
            }
            else
            {
                cbRipped.Checked = false; // Default value if Ripped is not provided
            }
        }

        private void dgvReturnBook_SelectionChanged(object sender, EventArgs e)
        {
            btnUpdateDetail.Enabled = true;
            btnDeleteDetail.Enabled = true;
            //cboBookTitle.DropDownStyle = ComboBoxStyle.DropDown;
            if (dgvReturnBook.SelectedRows.Count > 0)
            {
                cboBookTitle.DropDownStyle = ComboBoxStyle.DropDown;
                if (isInsertButtonClicked == true)
                {
                    DataGridViewRow selectedRow = dgvReturnBook.SelectedRows[0];
                    DataRowView rowView = selectedRow.DataBoundItem as DataRowView;

                    if (rowView != null)
                    {
                        DataRow row = rowView.Row;
                        DisplayReturn(row);
                        StoreOriginalReturnData();
                    }
                }
                else
                {
                    DataGridViewRow selectedRow = dgvReturnBook.SelectedRows[0];
                    //cboBorrowID.Text = selectedRow.Cells[0].Value.ToString();
                    txtBorrowID.Text = selectedRow.Cells[0].Value.ToString();
                    txtBookCode.Text = selectedRow.Cells[1].Value.ToString();
                    cboBookTitle.Text = selectedRow.Cells[2].Value.ToString();
                    dpBorrowDate.Value = Convert.ToDateTime(selectedRow.Cells[3].Value);
                    dpReturnDetailDueDate.Value = Convert.ToDateTime(selectedRow.Cells[4].Value);
                    if (selectedRow.Cells[5].Value != DBNull.Value)
                    {
                        cbRipped.Checked = Convert.ToBoolean(selectedRow.Cells[5].Value);
                    }
                    else
                    {
                        cbRipped.Checked = false; // Default value if the cell is null
                    }
                    txtFineAmount.Text = selectedRow.Cells[6].Value.ToString();
                    StoreReturnDetail();
                }
                //StoreOriginalReturnData();
            }
            else
            {
                cboBookTitle.DropDownStyle = ComboBoxStyle.DropDownList;
            }
        }

        private void txtReturnSearch_TextChanged(object sender, EventArgs e)
        {
            int returnID;
            if (string.IsNullOrEmpty(txtReturnSearch.Text))
            {
                Clear(sender, e);
            }
            else
            {
                if (int.TryParse(txtReturnSearch.Text.Trim(), out returnID))
                {
                    string query = "SELECT * FROM fnSearchReturnByReturnID(@ReturnID)";
                    DataTable resultTable = Helper.Search(query, "@ReturnID", returnID);
                    dgvReturnBook.DataSource = null;
                    dgvReturnBook.DataSource = resultTable;
                }
                else
                {
                    return;
                }
            }
        }
        private void txtReturnSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (string.IsNullOrEmpty(txtReturnSearch.Text))
                {
                    Clear(sender, e); return;
                }
                else
                {
                    int returnID;
                    if (int.TryParse(txtReturnSearch.Text.Trim(), out returnID))
                    {
                        string query = "SELECT * FROM fnSearchReturnByReturnID(@ReturnID)";
                        DataTable resultTable = Helper.Search(query, "@ReturnID", returnID);

                        if (resultTable != null && resultTable.Rows.Count > 0)
                        {
                            dgvReturnBook.DataSource = null;
                            dgvReturnBook.DataSource = resultTable;
                        }
                        else
                        {
                            MessageBox.Show($"No records found for the provided Return ID {returnID}.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Clear(sender, e); return;
                        }
                    }
                    else
                    {
                        MessageBox.Show("Please enter a valid integer value for Return ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                e.SuppressKeyPress = true;
            }
        }
        private void cboMemberID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.PageDown)
            {
                DataTable resultTable;
                bool isValidate = Helper.ValidateAndFetchMemberData(cboMemberID, txtMemberName, out resultTable);
                if (isValidate)
                {
                    Helper.ShowInCombobox(resultTable, cboBookTitle, "BookTitle");
                    //Helper.Helper.ShowInCombobox(resultTable, cboBorrowID, "BorrowID");
                }
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }
        private void cboMemberID_Leave(object sender, EventArgs e)
        {
            // Fetch updated data only if the user actually leaves the cboMemberID control
            UpdateBookTitles();
        }

        private void UpdateBookTitles()
        {
            DataTable resultTable;
            bool isValidate = Helper.ValidateAndFetchMemberData(cboMemberID, txtMemberName, out resultTable);
            if (isValidate)
            {
                Helper.ShowInCombobox(resultTable, cboBookTitle, "BookTitle");
            }
            cboBookTitle.SelectedIndexChanged += cboBookTitle_SelectedIndexChanged;
        }
        private void btnReturnDetailInsert_Click(object sender, EventArgs e)
        {
            isInsertButtonClicked = false;
            ReturnDetail returnDetail = CreateReturnDetail();

            if (returnDetail == null)
                return;

            int bookCode = returnDetail.BookCode;
            bool hasBook = Helper.IsBookAlreadyInDetails(bookCode, returnDetailsTable);

            if (hasBook)
            {
                MessageBox.Show("This Book Code already exists in the Return details list.", "Invalid", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtBookCode.Focus();
                return;
            }

            if (string.IsNullOrEmpty(txtReturnID.Text))
            {
                AddReturnDetail(returnDetail);
                borrowBindingSource.DataSource = returnDetailsTable;

                RefreshDataGridView();
            }
            else
            {
                if (!int.TryParse(txtReturnID.Text, out int returnID) || returnID <= 0)
                {
                    MessageBox.Show("Please enter a valid Return ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtReturnID.Focus();
                    return;
                }

                returnDetail.ReturnID = returnID;
                bool isSuccess = returnService.InsertExistedReturnDetail(returnDetail);

                if (isSuccess)
                {
                    string query = "SELECT * FROM fnSearchReturnByReturnID(@ReturnID)";
                    DataTable resultTable = Helper.Search(query, "@ReturnID", returnDetail.ReturnID);
                    dgvReturnBook.DataSource = null;
                    dgvReturnBook.DataSource = resultTable;
                }
                else
                {
                    MessageBox.Show("ReturnDetail was not inserted.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            btnUpdateDetail.Enabled = true;
            btnDeleteDetail.Enabled = true;
            txtBookCode.Enabled = false;
            txtReturnID.Enabled = false;
            cboMemberID.Enabled = false;
        }
        private void btnInsert_Click(object sender, EventArgs e)
        {
            Return r = CreateReturn();
            if (borrowBindingSource.Current == null)
            {
                MessageBox.Show("Please enter Return details first.");
                return;
            }

            if (r != null)
            {
                if (returnDetailsTable.Rows.Count == 0)
                {
                    MessageBox.Show("Please insert at least one book detail.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int rowsAffected;
                int returnID = returnService.InsertReturnWithDetails(r, returnDetailsTable, out rowsAffected);

                decimal FineAmount = returnDetailsTable.AsEnumerable().Sum(row => row.Field<decimal>("FineAmount"));
                if (FineAmount == 0)
                {
                    MessageBox.Show("No Invoice");
                }
                else
                {
                    FormInvoice formInvoice = new FormInvoice(returnID, r.StaffID, r.MemberID, FineAmount);
                    formInvoice.ShowDialog();
                }

                //MessageBox.Show($"Return record created with ID: {returnID}. Rows affected: {rowsAffected}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //FormPayment formPayment = new FormPayment(returnID, r.memberID, r.staffID, FineAmount);
                //formPayment.ShowDialog();

                //FormInvoice invoiceForm = new FormInvoice(r.memberID, r.staffID, returnID, totalFineAmount);
                //invoiceForm.ShowDialog();

                returnDetailsTable.Clear();
                borrowBindingSource.ResetBindings(false);
                BindDataToDataGridView();
                Helper.ClearControls(this);
                dgvReturnBook.ClearSelection();
                isInsertButtonClicked = true;
            }
            cboStaffID.Enabled = true;
            cboMemberID.Enabled = true;

            isInsertButtonClicked = true;
        }
        private void UpdateReturnDetail(ReturnDetail returnData)
        {
            try
            {
                // Create updated ReturnDetail data from user inputs
                returnData = CreateReturnDetail();
                if (returnData == null)
                    return;

                // Check if the BookCode exists in the details table
                DataRow[] rows = returnDetailsTable.Select($"BookCode = {returnData.BookCode}");
                if (rows.Length > 0)
                {
                    DataRow row = rows[0];

                    // Update relevant fields in the DataRow
                    row["Ripped"] = returnData.CheckRipped;
                    row["FineAmount"] = returnData.FineAmount;

                    // Refresh the DataGridView to show updates
                    RefreshDataGridView();
                }
                else
                {
                    MessageBox.Show("Book not found in the Return details list.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // Disable the update button after completing the update
            btnUpdateDetail.Enabled = false;
        }
        private void btnUpdateDetail_Click(object sender, EventArgs e)
        {
            try
            {
                // Create ReturnDetail instance from input fields
                ReturnDetail returnDetail = CreateReturnDetail();
                if (returnDetail == null)
                    return;

                // If there's a ReturnID provided, perform an update to the database
                if (!string.IsNullOrEmpty(txtReturnID.Text.Trim()))
                {
                    // Update the ReturnDetail in the database if the ReturnID is provided
                    bool isUpdateSuccessful = returnService.UpdateReturnDetail(returnDetail);
                    if (isUpdateSuccessful)
                    {
                        MessageBox.Show("ReturnDetail was updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        BindDataToDataGridView();
                        Clear(sender, e);
                        txtReturnSearch.Text = ""; // Clear the ReturnID field

                    }
                }
                else
                {
                    // If no ReturnID is provided, update in the DataTable instead
                    UpdateReturnDetail(returnDetail);
                    RefreshDataGridView();
                }
                // Disable fields and reset the state
                cboMemberID.Enabled = false;
                dpReturnDate.Enabled = false;
                btnUpdateDetail.Enabled = false;
                btnDeleteDetail.Enabled = false;
                _isSaving = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                // Ensure the Return ID is provided and valid
                if (string.IsNullOrWhiteSpace(txtReturnID.Text))
                {
                    MessageBox.Show("Please input Return ID to Update.", "Update Return", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Return returnData = CreateReturn();
                if (returnData != null)
                {
                    // Validate the ReturnID
                    if (!int.TryParse(txtReturnID.Text, out int returnID) || returnID <= 0)
                    {
                        MessageBox.Show("Invalid ReturnID. Please enter a valid number.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtReturnID.Focus();
                        return;
                    }

                    returnData.ReturnID = returnID;

                    // Update the Return record in the database
                    bool isSuccess = returnService.UpdateReturn(returnData);
                    if (isSuccess)
                    {
                        MessageBox.Show("Return record updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Optional: Reset fields and clear selections after success
                        Clear(sender, e);
                        _isSaving = true;
                    }
                    else
                    {
                        MessageBox.Show("Return record was not updated.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                    // Refresh data and UI elements
                    borrowBindingSource.ResetBindings(false);
                    BindDataToDataGridView();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // Reset controls and fields after the update attempt
            cboStaffID.Enabled = true;
            cboMemberID.Enabled = true;
            dgvReturnBook.ClearSelection();
            isInsertButtonClicked = true;
        }
        private void DeleteFromDetails(int bookCode)
        {
            if (!Helper.IsBookAlreadyInDetails(bookCode, returnDetailsTable))
            {
                MessageBox.Show("This Book Code doesn't exist in the Return details list.", "Invalid", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtBookCode.Focus();
                return;
            }

            if (dgvReturnBook.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a row to delete.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Select rows to delete
            DataGridViewRow selectedRow = dgvReturnBook.SelectedRows[0];
            DataRow[] rowsToDelete = returnDetailsTable.Select($"BookCode = {bookCode}");

            if (rowsToDelete.Length > 0)
            {
                foreach (var row in rowsToDelete)
                {
                    returnDetailsTable.Rows.Remove(row);
                }

                RefreshDataGridView();
                MessageBox.Show("Row deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("BookCode not found in the Return details list.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void DeleteFromDatabase(int returnID, int bookCode)
        {
            bool isDeletedFromDatabase = returnService.DeleteReturnDetail(returnID, bookCode);
            string message = isDeletedFromDatabase
                ? "Row deleted from the database successfully."
                : "Error deleting from the database.";

            MessageBox.Show(message, isDeletedFromDatabase ? "Success" : "Error", MessageBoxButtons.OK,
                isDeletedFromDatabase ? MessageBoxIcon.Information : MessageBoxIcon.Error);
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            // Check if the ReturnID is provided for deletion
            if (string.IsNullOrEmpty(txtReturnSearch.Text.Trim()))
            {
                MessageBox.Show("Please search for ReturnID to delete !!!", "Error Deleting", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // If ReturnID is available, ask for confirmation before deletion
            if (!string.IsNullOrEmpty(txtReturnID.Text.Trim()))
            {
                var confirmResult = MessageBox.Show("Are you sure you want to delete this return record?",
                                                    "Confirm Delete",
                                                    MessageBoxButtons.YesNo,
                                                    MessageBoxIcon.Question);

                if (confirmResult == DialogResult.Yes)
                {
                    // Parse the ReturnID and delete the record
                    int returnID = int.Parse(txtReturnID.Text.Trim());
                    bool isDeleted = returnService.DeleteReturn(returnID); // Assuming delete logic in the service

                    if (isDeleted)
                    {
                        MessageBox.Show($"Return record {returnID} was deleted successfully!", "Delete Return Record", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        BindDataToDataGridView(); // Refresh data grid
                        Clear(sender, e);
                        txtReturnSearch.Text = "";
                    }
                    else
                    {
                        MessageBox.Show("Failed to delete the return record.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        protected override void Clear(object sender, EventArgs e)
        {
            if (returnDetailsTable != null)
            {
                returnDetailsTable.Clear();
            }

            RefreshDataGridView();
            BindDataToDataGridView();
            isInsertButtonClicked = true;
            cboMemberID.Enabled = true;
            cboStaffID.Enabled = true;
            dpReturnDate.Value = DateTime.Now;
            dpBorrowDate.Value = DateTime.Now;
            dpReturnDetailDueDate.Value = DateTime.Now;
            dgvReturnBook.ClearSelection();
            cboBookTitle.SelectedIndex = -1;
            cboStaffID.SelectedIndex = -1;
            cboMemberID.SelectedIndex = -1;
            txtFineAmount.Text = "";
            btnUpdateDetail.Enabled = false;
            btnDeleteDetail.Enabled = false;
            base.Clear(sender, e);
        }
        private void StoreOriginalReturnData()
        {
            if (_return == null)
            {
                _return = new Return(); // Replace 'Return' with the actual type of _return
            }
            StoreReturnDetail();
            // Assuming your controls are named similarly as in the import case
            _return.ReturnDate = dpReturnDate.Value; // DateTimePicker for return date
            _return.MemberID = int.Parse(cboMemberID.Text); // ComboBox for MemberID
            _return.StaffID = short.Parse(cboStaffID.Text); // ComboBox for StaffID
        }
        private void StoreReturnDetail()
        {
            if (_returnDetail == null)
            {
                _returnDetail = new ReturnDetail(); // Replace 'ReturnDetail' with the actual type of _returnDetail
            }
            _returnDetail.BookCode = int.Parse(txtBookCode.Text); // ComboBox for BookCode
            _returnDetail.BookTitle = cboBookTitle.Text; // TextBox for BookTitle
            _returnDetail.BorrowDate = dpBorrowDate.Value; // DateTimePicker for BorrowDate
            _returnDetail.DueDate = dpReturnDetailDueDate.Value; // DateTimePicker for DueDate
            _returnDetail.CheckRipped = cbRipped.Checked; // CheckBox for Ripped status
            //_returnDetail.FineAmount = decimal.Parse(txtFineAmount.Text); // TextBox for FineAmount
            decimal fineAmount;
            if (decimal.TryParse(txtFineAmount.Text, out fineAmount))
            {
                _returnDetail.FineAmount = fineAmount;
            }
            else
            {
                MessageBox.Show("Invalid fine amount. Please enter a valid number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtFineAmount.Focus();
                return; // Exit method if the fine amount is invalid
            }
        }
        protected override void CancelData()
        {
            // Populate form fields with the return data
            dpReturnDate.Value = _return.ReturnDate; // DateTimePicker for ReturnDate
            cboMemberID.Text = _return.MemberID.ToString(); // ComboBox for MemberID
            cboStaffID.Text = _return.StaffID.ToString(); // ComboBox for StaffID
            CancelDetail();
            cboBookTitle.SelectedIndex = -1;
            cboMemberID.SelectedIndex = -1;
            cboStaffID.SelectedIndex = -1;
            txtReturnID.ReadOnly = true; // Example, if ReturnID should not be edited
        }
        protected override void CancelDetail()
        {
            cboBookTitle.Text = _returnDetail.BookTitle; // ComboBox for BookCode
            txtBookCode.Text = _returnDetail.BookCode.ToString(); // TextBox for BookTitle
            dpBorrowDate.Value = _returnDetail.BorrowDate; // DateTimePicker for BorrowDate
            dpReturnDetailDueDate.Value = _returnDetail.DueDate; // DateTimePicker for DueDate
            cbRipped.Checked = _returnDetail.CheckRipped; // CheckBox for Ripped status
            txtFineAmount.Text = _returnDetail.FineAmount.ToString("F2"); // TextBox for FineAmount
        }
        private void cmbBookTitle_TextChanged(object sender, EventArgs e)
        {
            if (cboBookTitle.SelectedValue != null)
            {
                DataRowView selectedRow = (DataRowView)cboBookTitle.SelectedItem;
                int bookCode = (int)selectedRow["BookCode"];
                txtBookCode.Text = bookCode.ToString();

                // Execute the query to get BorrowID
                string query = "SELECT BorrowID FROM fnGetBorrowIDByBookCode(@BookCode)";
                DataTable resultTable = Helper.Search(query, "@BookCode", bookCode);

                // If the query returns a result, update the TextBox
                if (resultTable.Rows.Count > 0)
                {
                    txtBorrowID.Text = resultTable.Rows[0]["BorrowID"].ToString();
                }
                else
                {
                    // If no result, clear the TextBox or set a default value
                    txtBorrowID.Text = string.Empty;
                }

                // Update BorrowDate and DueDate
                GetBorrowAndDueDate();
            }
        }


        private void btnDeleteDetail_Click(object sender, EventArgs e)
        {
            try
            {
                int bookCode, returnID;

                // Ensure the ReturnID is provided
                //if (string.IsNullOrEmpty(txtReturnID.Text))
                //{
                //    MessageBox.Show("Please input ReturnID to delete.", "Delete Return Detail", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                //    return;
                //}

                // Confirm delete action
                var confirmResult = MessageBox.Show("Are you sure you want to delete this return detail?",
                                                    "Confirm Delete",
                                                    MessageBoxButtons.YesNo,
                                                    MessageBoxIcon.Question);

                if (confirmResult == DialogResult.Yes)
                {
                    // Validate BookCode
                    if (!int.TryParse(txtBookCode.Text, out bookCode))
                    {
                        MessageBox.Show("Invalid BookCode. Please enter a valid number.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // If ReturnID is provided, delete from database
                    if (!string.IsNullOrEmpty(txtReturnID.Text.Trim()))
                    {
                        // Validate ReturnID
                        if (!int.TryParse(txtReturnID.Text, out returnID))
                        {
                            MessageBox.Show("Invalid ReturnID. Please enter a valid number.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        // Delete from database
                        DeleteFromDatabase(returnID, bookCode);
                        BindDataToDataGridView();
                        Clear(sender, e);
                        txtReturnSearch.Text = "";
                    }
                    else
                    {
                        // Delete from DataTable
                        DeleteFromDetails(bookCode);
                        Clear(sender, e);
                    }

                    btnDeleteDetail.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


    }
}
