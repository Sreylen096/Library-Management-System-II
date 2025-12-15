using ProjectLibrary.Forms.Invoices;
using ProjectLibrary.Forms.Login;
using ProjectLibrary.Forms.Members;
using ProjectLibrary.Forms.Staffs;
using ProjectLibrary.Forms.Suppliers;
using ProjectLibrary.Forms.Users;
using System;
using System.Windows.Forms;

namespace ProjectLibrary
{
    public partial class FrmMain : Form
    {
        public static Form currentForm = new Form();
        public static FormLogin loginForm = new FormLogin();
        private Timer loginTimer = null;

        public FrmMain()
        {
            InitializeComponent();
            loginTimer = new Timer();
            loginTimer.Interval = 500;
            loginTimer.Tick += LoginTimer_Tick;

        }
        private void PopUpForm(Form form)
        {
            currentForm = form;

            form.TopLevel = false;
            form.Dock = DockStyle.Fill;
            form.FormBorderStyle = FormBorderStyle.None;

            FormContentPanel.Controls.Clear();
            FormContentPanel.Controls.Add(form);

            form.Show();
        }

        private void btnBook_Click(object sender, EventArgs e)
        {
            FrmBook frmBook = new FrmBook();
            PopUpForm(frmBook);
        }

        private void BtnStaff_Click(object sender, EventArgs e)
        {
            FrmStaff frmStaff= new FrmStaff();
            PopUpForm(frmStaff);
        }

        private void BtnMember_Click(object sender, EventArgs e)
        {
            FrmMember frmMember = new FrmMember();
            PopUpForm(frmMember);
        }

        private void BtnUser_Click(object sender, EventArgs e)
        {
            FrmUser frmUser = new FrmUser();
            PopUpForm(frmUser);
        }

        private void BtnInvoice_Click(object sender, EventArgs e)
        {
            FrmInvoice frmInvoice = new FrmInvoice();
            PopUpForm(frmInvoice);
        }

        private void BtnSupplier_Click(object sender, EventArgs e)
        {
            FrmSupplier frmSupplier = new FrmSupplier();
            PopUpForm(frmSupplier);
        }

        private void LoginTimer_Tick(object sender, EventArgs e)
        {
            loginTimer.Stop();
            Helper.PerformLogin();
        }
        private void FrmMain_Load(object sender, EventArgs e)
        {
            loginTimer.Start();
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Do You Want to Logout?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                loginTimer.Stop();
                Helper.PerformLogin();
                loginTimer.Tick += LoginTimer_Tick;
            }
            else
            {
                return;
            }
        }

        private void BtnHome_Click(object sender, EventArgs e)
        {
            // Dispose of the current form if it is not null
            if (currentForm != null && !currentForm.IsDisposed)
            {
                FormContentPanel.Controls.Remove(currentForm);
                currentForm.Dispose();
                currentForm = null; // Reset the reference to avoid stale objects
            }

            // Clear any other controls in the panel
            FormContentPanel.Controls.Clear();

            // Add and display the home panel
            FormContentPanel.Controls.Add(panelHome);
            panelHome.Dock = DockStyle.Fill; // Ensure it fills the panel
            panelHome.BringToFront(); // Bring it to the front
        }
    }
}
