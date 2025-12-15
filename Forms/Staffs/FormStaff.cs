using ProjectLibrary.Shares;
using System;
using ProjectLibrary.Models;
using ProjectLibrary.Services;
using System.Text.RegularExpressions;
using ProjectLibrary.Factories;

namespace ProjectLibrary.Forms.Staffs
{
    public partial class FormStaff : BaseFormSave
    {
        private Staff _staff;
        private bool _isSaving = false;
        private StaffService staffService = new StaffService();
        public FormStaff()
        {
            InitializeComponent();
            Helper.LoadProvinceComboBox(cbProvince);
            if (string.IsNullOrEmpty(lblStaffID.Text.Trim()))
            {
                label_staffId.Visible = false;
            }
            else
            {
                label_staffId.Visible = true;
            }
            btnCancel.Enabled = false;
        }
        public FormStaff(Staff staff)
        {
            lblTitle.Text = "កែប្រែព័ត៌មានបុគ្គលិក";
            InitializeComponent();
            _staff = staff;
            PopulateStaffFields();
        }
        private void PopulateStaffFields()
        {
            Helper.LoadProvinceComboBox(cbProvince);
            // Populate text boxes with the staff's data
            lblStaffID.Text = _staff.ID.ToString();
            txtStaffFirstName.Text = _staff.FirstName;
            txtStaffLastName.Text = _staff.LastName;
            txtPosition.Text = _staff.StaffPosition;
            txtPhoneNumber.Text = _staff.PhoneNumber;
            dtpHiredDate.Value = _staff.HiredDate;
            if (_staff.Gender == "Male")
            {
                radioStaffMale.Checked = true;
                radioStaffFemale.Checked = false;
            }
            else
            {
                radioStaffFemale.Checked = true;
                radioStaffMale.Checked = false;
            }
            txtSalary.Text = _staff.Salary.ToString();
            if(_staff.StopWork == true)
            {
                checkStopWork.Checked = true;
            }
            cbProvince.Text = _staff.Province;
            cbDistrict.Text = _staff.Khann;
            cbCommune.Text = _staff.Sangkat;
            txtVillage.Text = _staff.Village;
            txtStreetNo.Text = _staff.StreetNo;
            txtHouseNo.Text = _staff.HouseNo;

            if (_staff != null && _staff.Photo != null)
            {
                ptbStaffPhoto.Image = Person.CloneImage(_staff.Photo); // Clone to avoid file locking issues
            }
            else
            {
                ptbStaffPhoto.Image = null;
            }
        }
        protected override bool ValidateInputs(out string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(txtStaffFirstName.Text))
            {
                errorMessage = "First name is required.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtStaffLastName.Text))
            {
                errorMessage = "Last name is required.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPosition.Text))
            {
                errorMessage = "Staff position is required.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtSalary.Text))
            {
                errorMessage = "Salary is required.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPhoneNumber.Text))
            {
                errorMessage = "Phone number is required.";
                return false;
            }

            if (!Regex.IsMatch(txtPhoneNumber.Text, @"^\d{9,15}$")) // Phone number validation (e.g., 9 to 15 digits)
            {
                errorMessage = "Invalid Phone Number format.";
                return false;
            }

            errorMessage = null;
            return true;
        }

        protected override bool CreateOrUpdateEntity()
        {
            PersonFactory factory = new StaffFactory();
            Staff newStaff = (Staff)factory.CreatePerson();
            newStaff.FirstName = txtStaffFirstName.Text;
            newStaff.LastName = txtStaffLastName.Text;
            newStaff.StaffPosition = txtPosition.Text;
            newStaff.Salary = decimal.Parse(txtSalary.Text);
            newStaff.PhoneNumber = txtPhoneNumber.Text;
            newStaff.Gender = radioStaffMale.Checked ? "Male" : "Female";
            newStaff.Bod = dtpBirthDate.Value;
            newStaff.HiredDate = dtpHiredDate.Value;
            newStaff.StopWork = checkStopWork.Checked;
            newStaff.HouseNo = txtHouseNo.Text;
            newStaff.StreetNo = txtStreetNo.Text;
            newStaff.Village = txtVillage.Text;
            newStaff.Sangkat = cbCommune.SelectedItem?.ToString();
            newStaff.Khann = cbDistrict.SelectedItem?.ToString();
            newStaff.Province = cbProvince.SelectedItem?.ToString();

            if (ptbStaffPhoto.Image != null)
            {
                newStaff.Photo = Person.CloneImage(ptbStaffPhoto.Image); // Keep it as Image type
            }
            else
            {
                newStaff.Photo = null;
            }

            if (string.IsNullOrEmpty(lblStaffID.Text.Trim()))
            {
                return staffService.AddStaff(newStaff);
            }
            else
            {
                newStaff.ID = int.Parse(lblStaffID.Text.Trim());
                return staffService.UpdateStaff(newStaff);
            }
        }

        protected override void Cancel(object sender, EventArgs e) => PopulateStaffFields();
        private void FormStaff_Load(object sender, EventArgs e)
        {
            Helper.AttachNavigationEvents(this);
        }
        private void cbProvince_SelectedIndexChanged(object sender, EventArgs e)
        {
            cbDistrict.Items.Clear();
            cbCommune.Items.Clear();

            if (cbProvince.SelectedItem != null)
            {
                int selectedProvinceID = ((ComboBoxItem)cbProvince.SelectedItem).ID;
                Helper.LoadDistrictComboBox(selectedProvinceID, cbDistrict);
            }
            cbDistrict.Text = "";
            cbCommune.Text = "";
        }
        private void cbDistrict_SelectedIndexChanged(object sender, EventArgs e)
        {
            cbCommune.Items.Clear();
            if (cbDistrict.SelectedItem != null)
            {
                int selectedKhannID = ((ComboBoxItem)cbDistrict.SelectedItem).ID;
                Helper.LoadCommuneComboBox(selectedKhannID, cbCommune);
            }
            cbCommune.Text = "";
            txtVillage.Text = "";
        }
        private void cbCommune_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtVillage.Text = "";
        }
        private void btnChoosePhoto_Click(object sender, EventArgs e)
        {
            Helper.SelectPhoto(openFileDialogPhoto, ptbStaffPhoto);
        }
    }
}
