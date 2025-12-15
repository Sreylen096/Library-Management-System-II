using System;
using System.Windows.Forms;

namespace ProjectLibrary.Shares
{
    public abstract partial class BaseFormSave : Form
    {
        public BaseFormSave()
        {
            this.Icon = Properties.Resources.LibraryLogo;
            InitializeComponent();
            InitializeEvent();
        }

        protected void InitializeEvent()
        {
            btnCancel.Click += Cancel;
            btnSave.Click += Save;
            llblClear.Click += Clear;
        }

        // Template Method - Defines the structure of the save process
        protected void ProcessSave()
        {
            if (!ValidateInputs(out string errorMessage))
            {
                MessageBox.Show(errorMessage, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                if (CreateOrUpdateEntity())
                {
                    Helper.ShowSuccess("Operation completed successfully.", "Success");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    Helper.ShowError("Failed to complete the operation.", "Error");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Abstract methods to be implemented by subclasses
        protected abstract bool ValidateInputs(out string errorMessage);
        protected abstract bool CreateOrUpdateEntity();

        // Event handlers
        protected virtual void Save(object sender, EventArgs e) => ProcessSave();
        protected virtual void Cancel(object sender, EventArgs e) { }
        protected virtual void Clear(object sender, EventArgs e) => Helper.ClearControls(this);
    }
}

