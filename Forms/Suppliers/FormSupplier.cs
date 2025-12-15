using ProjectLibrary.Models;
using ProjectLibrary.Services;
using ProjectLibrary.Shares;
using System;
using System.Text.RegularExpressions;

namespace ProjectLibrary.Forms.Suppliers
{
    public partial class FormSupplier : BaseFormSave
    {
        private Supplier _supplier;
        private readonly SupplierService supplierService = new SupplierService();

        public FormSupplier()
        {
            InitializeComponent();
            btnCancel.Enabled = false;
        }

        public FormSupplier(Supplier supplier)
        {
            InitializeComponent();
            _supplier = supplier ?? throw new ArgumentNullException(nameof(supplier));
            PopulateSupplierFields();
        }

        private void PopulateSupplierFields()
        {
            txt_supplierId.Text = _supplier.SupplierID.ToString();
            txt_supplierName.Text = _supplier.SupplierName;
            txt_supplierAddress.Text = _supplier.SupplierAddr;
            txtPhoneNumber.Text = _supplier.SupPhone;
            txt_supplierId.ReadOnly = true;
        }

        protected override bool ValidateInputs(out string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(txt_supplierName.Text))
            {
                errorMessage = "Supplier Name is required.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(txt_supplierAddress.Text))
            {
                errorMessage = "Supplier Address is required.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtPhoneNumber.Text) || !Regex.IsMatch(txtPhoneNumber.Text, @"^\d{9,15}$"))
            {
                errorMessage = "Invalid Phone Number format.";
                return false;
            }
            errorMessage = null;
            return true;
        }

        protected override bool CreateOrUpdateEntity()
        {
            var supplier = new Supplier
            {
                SupplierName = txt_supplierName.Text.Trim(),
                SupplierAddr = txt_supplierAddress.Text.Trim(),
                SupPhone = txtPhoneNumber.Text.Trim()
            };

            if (string.IsNullOrEmpty(txt_supplierId.Text.Trim()))
            {
                return supplierService.AddSupplier(supplier);
            }
            else
            {
                supplier.SupplierID = byte.Parse(txt_supplierId.Text.Trim());
                return supplierService.UpdateSupplier(supplier);
            }
        }

        protected override void Cancel(object sender, EventArgs e) => PopulateSupplierFields();
        private void FormSupplier_Load(object sender, EventArgs e)
        {
            Helper.AttachNavigationEvents(this);
        }
    }
}
