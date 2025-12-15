using Guna.UI2.WinForms;
using System;
using System.Windows.Forms;

namespace ProjectLibrary.Shares
{
    public partial class BaseFormCRUD : Form
    {
        protected bool _isSaving = false;
        protected virtual Guna2TextBox IdentifierText { get; }
        public BaseFormCRUD()
        {
            this.Icon = Properties.Resources.LibraryLogo;
            InitializeComponent();
            InitializeEvent();
        }
        protected void InitializeEvent()
        {
            btnCancel.Click += Cancel;
            llblClear.Click += Clear;
        }

        protected virtual void Cancel(object sender, EventArgs e)
        {
            if (!_isSaving)
            {
                if (string.IsNullOrEmpty(IdentifierText.Text.Trim()))
                {
                    CancelDetail();
                }
                else
                {
                    CancelData();
                }
            }
        }
        protected virtual void CancelDetail() { }
        protected virtual void CancelData() { }
        protected virtual void Clear(object sender, EventArgs e)
        {
            Helper.ClearControls(this);
        }
    }
}
