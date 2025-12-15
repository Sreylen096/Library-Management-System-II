using ProjectLibrary.Models;
using ProjectLibrary.Services;
using ProjectLibrary.Shares;
using System;
using System.Data;
using System.Windows.Forms;

namespace ProjectLibrary.Forms.Invoices
{
    public partial class FormInvoice : BaseFormSave
    {
        private Return _return;
        private Invoice _invoice;
        private bool _isSaving = false;
        private InvoiceService invoiceService = new InvoiceService();
        public FormInvoice()
        {
            InitializeComponent();

            LoadMemberCmb();
            LoadStaffCmb();
            btnCancel.Enabled = false;
        }
        public FormInvoice(int returnID, int staffID, int memberID, decimal amount)
        {
            InitializeComponent();
            //_return = returnInfo;

            LoadMemberCmb();
            LoadStaffCmb();
            DatePicker.Value = DateTime.Now;
            textbox_totalAmount.Text = amount.ToString();
            txt_returnId.Text = returnID.ToString();
            cb_memberId.Text = memberID.ToString();
            cb_staffId.Text = staffID.ToString();
            btnCancel.Enabled = false;
        }
        public FormInvoice(Invoice invoice)
        {
            InitializeComponent();
            _invoice = invoice;

            LoadMemberCmb();
            LoadStaffCmb();
            PopulateInvoiceFields();
        }

        private void LoadMemberCmb()
        {
            string query = "SELECT * FROM vGetMemberIDName";
            Helper.LoadCombobox(query, "MemberID", "MemberID", cb_memberId);
        }
        private void LoadStaffCmb()
        {
            string query = "SELECT * FROM vGetStaffIDNamePosition";
            Helper.LoadCombobox(query, "StaffID", "StaffID", cb_staffId);
        }
        private void cb_memberId_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cb_memberId.SelectedValue != null)
            {
                DataRowView selectedRow = (DataRowView)cb_memberId.SelectedItem;
                string memberName = selectedRow["MemberName"].ToString();
                txt_memberName.Text = memberName;
            }
            else
            {
                txt_memberName.Text = "";
            }
        }

        private void cb_staffId_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cb_staffId.SelectedValue != null)
            {
                DataRowView selectedRow = (DataRowView)cb_staffId.SelectedItem;
                string staffName = selectedRow["StaffName"].ToString();
                string staffPosition = selectedRow["StaffPosition"].ToString();
                txt_staffName.Text = staffName;
                txt_staffPosition.Text = staffPosition;
            }
            else
            {
                txt_staffName.Text = "";
                txt_staffPosition.Text = "";
            }

        }

        private void cb_memberId_Leave(object sender, EventArgs e)
        {
            DataTable resultTable = new DataTable();
            Helper.ValidateAndFetchMemberData(cb_memberId, txt_memberName, out resultTable);
        }

        private void cb_memberId_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.PageDown)
            {
                DataTable resultTable = new DataTable();
                Helper.ValidateAndFetchMemberData(cb_memberId, txt_memberName, out resultTable);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }
        private void PopulateInvoiceFields()
        {
            DatePicker.Value = _invoice.InvoiceDate;
            textbox_totalAmount.Text = _invoice.TotalAmount.ToString();
            txt_returnId.Text = _invoice.ReturnID.ToString();
            cb_memberId.Text = _invoice.MemberID.ToString();
            cb_staffId.Text = _invoice.StaffID.ToString();
            
        }
        protected override bool ValidateInputs(out string errorMessage)
        {
            // Validate Date (DateTimePicker)
            if (DatePicker.Checked == false)
            {
                errorMessage = "Date is required.";
                return false;
            }

            if (DatePicker.Value > DateTime.Now)
            {
                errorMessage = "The selected date cannot be in the future.";
                return false;
            }



            if (string.IsNullOrWhiteSpace(txt_returnId.Text))
            {
                errorMessage = "Return ID is required.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(cb_memberId.Text))
            {
                errorMessage = "Member ID is required.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(cb_staffId.Text))
            {
                errorMessage = "Staff ID is required.";
                return false;
            }


            errorMessage = null;
            return true;
        }

        protected override bool CreateOrUpdateEntity()
        {
            Invoice newInvoice = new Invoice
            {
                InvoiceDate = DatePicker.Value,
                ReturnID = int.Parse(txt_returnId.Text),
                MemberID = int.Parse(cb_memberId.Text),
                TotalAmount = decimal.Parse(textbox_totalAmount.Text),
                StaffID = (short)Convert.ToInt32(cb_staffId.Text),
            };

            if (string.IsNullOrEmpty(textbox_invoiceNo.Text.Trim()))
            {
                return invoiceService.AddInvoice(newInvoice);
            }
            else
            {
                newInvoice.InvoiceNo = int.Parse(textbox_invoiceNo.Text.Trim());
                return invoiceService.UpdateInvoice(newInvoice);
            }
        }

        protected override void Cancel(object sender, EventArgs e) => PopulateInvoiceFields();

        private void FormInvoice_Load(object sender, EventArgs e)
        {
            cb_staffId.Refresh();
            cb_memberId.Refresh();
        }
    }
}
