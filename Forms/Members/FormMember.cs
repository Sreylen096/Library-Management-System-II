using ProjectLibrary.Models;
using ProjectLibrary.Services;
using ProjectLibrary.Shares;
using System;
using System.Text.RegularExpressions;
using ProjectLibrary.Factories;

namespace ProjectLibrary.Forms.Members
{
    public partial class FormMember : BaseFormSave
    {
        private Member _member;
        private MemberService memberService = new MemberService();
        public FormMember()
        {
            InitializeComponent();
            Helper.LoadProvinceComboBox(cboProvince);
            btnCancel.Enabled = false;
        }
        public FormMember(Member member)
        {
            InitializeComponent();
            _member = member;
            PopulateFields();
        }
        public void PopulateFields()
        {
            Helper.LoadProvinceComboBox(cboProvince);

            txtMemberID.Text = _member.ID.ToString();
            txtFirstName.Text = _member.FirstName;
            txtLastName.Text = _member.LastName;
            rdoFemale.Checked = (_member.Gender?.Trim().ToLower() == "female");
            rdoMale.Checked = (_member.Gender?.Trim().ToLower() == "male");
            dtpBod.Value = _member.Bod;
            cboProvince.Text = _member.Province;
            cboKhann.Text = _member.Khann;
            cboSangkat.Text = _member.Sangkat;
            txtPhoneNumber.Text = _member.PhoneNumber;
            if (_member != null && _member.Photo != null)
            {
                ptbPhoto.Image = Person.CloneImage(_member.Photo); // Clone to avoid file locking issues
            }
            else
            {
                ptbPhoto.Image = null;
            }
        }
        protected override bool ValidateInputs(out string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                errorMessage = "First Name is required.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                errorMessage = "Last Name is required.";
                return false;
            }

            if (!rdoMale.Checked && !rdoFemale.Checked)
            {
                errorMessage = "Gender must be selected.";
                return false;
            }

            if (dtpBod.Value >= DateTime.Now)
            {
                errorMessage = "Birthdate must be in the past.";
                return false;
            }

            if (cboProvince.SelectedItem == null)
            {
                errorMessage = "Please select a province.";
                return false;
            }
            if (cboKhann.SelectedItem == null)
            {
                errorMessage = "Please select a district.";
                return false;
            }
            if (cboSangkat.SelectedItem == null)
            {
                errorMessage = "Please select a sangkat.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtPhoneNumber.Text))
            {
                errorMessage = "Phone Number is required.";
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
            PersonFactory factory = new MemberFactory();
            Member newMember = (Member)factory.CreatePerson();

            newMember.FirstName = txtFirstName.Text;
            newMember.LastName = txtLastName.Text;
            newMember.Gender = rdoFemale.Checked ? "Female" : "Male";
            newMember.Bod = dtpBod.Value;
            newMember.Province = cboProvince.SelectedItem.ToString();
            newMember.Khann = cboKhann.SelectedItem.ToString();
            newMember.Sangkat = cboSangkat.SelectedItem.ToString();
            newMember.PhoneNumber = txtPhoneNumber.Text;
            if (ptbPhoto.Image != null)
            {
                newMember.Photo = Person.CloneImage(ptbPhoto.Image); // Keep it as Image type
            }
            else
            {
                newMember.Photo = null;
            }

            if (string.IsNullOrEmpty(txtMemberID.Text.Trim()))
            {
                return memberService.AddMember(newMember);
            }
            else
            {
                newMember.MemberID = int.Parse(txtMemberID.Text.Trim());
                return memberService.UpdateMember(newMember);
            }
        }

        protected override void Cancel(object sender, EventArgs e) => PopulateFields();
        private void cboProvince_SelectedIndexChanged(object sender, EventArgs e)
        {
            cboKhann.Items.Clear();
            if (cboProvince.SelectedItem != null)
            {
                int selectedProvinceID = ((ComboBoxItem)cboProvince.SelectedItem).ID;
                Helper.LoadDistrictComboBox(selectedProvinceID, cboKhann);
            }
            cboKhann.Text = "";
            cboSangkat.Text = "";
        }
        private void cboKhann_SelectedIndexChanged(object sender, EventArgs e)
        {
            cboSangkat.Items.Clear();
            if (cboKhann.SelectedItem != null)
            {
                int selectedKhannID = ((ComboBoxItem)cboKhann.SelectedItem).ID;
                Helper.LoadCommuneComboBox(selectedKhannID, cboSangkat);
            }
            cboSangkat.Text = "";
        }
        private void btn_chooseImage_Click(object sender, EventArgs e)
        {
            Helper.SelectPhoto(openFileDialogPhoto, ptbPhoto);
        }
        private void FormMember_Load(object sender, EventArgs e)
        {
            Helper.AttachNavigationEvents(this);
        }
    }
}
